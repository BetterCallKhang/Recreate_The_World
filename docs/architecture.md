# Architecture

Tài liệu mô tả kiến trúc tổng thể: cấu trúc game, luồng dữ liệu, và kiến trúc web tải game (dự kiến).

## 1. Tổng quan hệ thống

```
┌──────────────────────────────┐
│         Unity Game           │
│  Input → Gameplay → UI       │
│  Game.Core (logic thuần)     │
└──────────────┬───────────────┘
               │ build
               ▼
┌──────────────────────────────┐
│        Build artifacts       │
│  Windows / Linux / WebGL     │
└──────────────┬───────────────┘
               │ upload / release
               ▼
┌──────────────────────────────┐
│   Web giới thiệu & tải game  │
│   (src/download-web)         │
└──────────────────────────────┘
```

## 2. Kiến trúc code Unity

### 2.1 Assembly Definition

```
Game.Core  ◄──  <Module>.Runtime (Player, Combat, Enemy, Inventory, Quest, Dialogue, Skills)
           ◄──  Game.UI        ◄──  <Module>.Runtime (chỉ tầng ngoài được trỏ vào runtime)
           ◄──  Game.World     ◄──  <Module>.Runtime

<Module>.Tests.EditMode / <Module>.Tests.PlayMode  ◄──  <Module>.Runtime + Game.Core
```

| Assembly | Vị trí | Trách nhiệm | Được phép phụ thuộc |
|---|---|---|---|
| `Game.Core` | `Assets/_Project/Core/Game.Core.asmdef` | Contract dùng chung (interface/event), công thức, state machine, dữ liệu thuần C# | Không gì (kể cả `UnityEngine`), `noEngineReferences: true` |
| `<Module>.Runtime` | `Assets/Tests/<Module>/Runtime/<Module>.Runtime.asmdef` | Code runtime của module được test (input, AI, controller...) | `Game.Core`, package Unity cần thiết |
| `Game.UI` | `Assets/_Project/UI/Game.UI.asmdef` | Menu, HUD, bind trạng thái ra màn hình | `Game.Core`, package Unity, module cần hiển thị |
| `Game.World` | `Assets/_Project/World/Game.World.asmdef` | Map, environment, interactable | `Game.Core`, package Unity, module cần tương tác |
| `<Module>.Tests.EditMode` | `Assets/Tests/<Module>/Tests/EditMode/` | Unit test của module | `<Module>.Runtime`, `Game.Core`, TestRunner |
| `<Module>.Tests.PlayMode` | `Assets/Tests/<Module>/Tests/PlayMode/` | Integration test của module | `<Module>.Runtime`, `Game.Core`, TestRunner |

Đây là cấu trúc đích theo README của Unity project; asmdef thật trong project hiện vẫn là `Game.Modules.*`, `Game.EditModeTests`, `Game.PlayModeTests`.

Quy tắc dependency (CI trong `scripts/check-unity-project.mjs` chặn vi phạm):

- **Một chiều**: `Game.Core` ← module ← `Game.UI`/`Game.World` ← test.
- Module **không** tham chiếu trực tiếp module khác. Contract trao đổi (interface, event, struct dữ liệu) đặt trong `Game.Core`.
- Module **không** tham chiếu `Game.UI`/`Game.World`.
- `Game.Core` không tham chiếu assembly nào và không dùng `UnityEngine`/`UnityEditor`.

Lý do: folder chỉ giúp tìm code; **asmdef mới là ranh giới biên dịch**. Vi phạm coupling bị báo lỗi compile/CI ngay, không phụ thuộc việc người review nhớ luật.

Namespace: lấy `rootNamespace` của asmdef + đường dẫn thư mục (bỏ qua `Scripts`). Ví dụ `Modules/Enemy/Slime/Scripts` → `Game.Modules.Enemy.Slime`, `Core/Services` → `Game.Core.Services`. CI bắt buộc namespace khớp và cấm file-scoped namespace (Unity 6 dùng C# 9).

### 2.2 Cấu trúc thư mục (feature by module)

Mỗi module chỉ chứa **asmdef và các feature con** (`<FeatCon>/`). Mỗi feature con là một gói khép kín: code, prefab, art, audio, data của nó nằm bên trong chính nó, không có tầng asset dùng chung ở cấp module.

```
Assets/_Project/
├── Core/                        # Game.Core.asmdef — logic/contract thuần C#
│   ├── Bootstrap/               # composition root, thứ tự khởi tạo
│   ├── Managers/                # điều phối state toàn cục
│   ├── Events/                  # event bus, struct event
│   ├── Interfaces/              # contract dùng chung giữa module
│   ├── Services/                # dịch vụ thuần C# (inject vào module)
│   └── Utilities/               # helper không trạng thái
├── Modules/
│   ├── Player/
│   │   ├── Game.Modules.Player.asmdef
│   │   └── Default/             # <FeatCon>
│   │       ├── Scripts/
│   │       ├── Prefabs/
│   │       ├── Animations/
│   │       ├── Sprites/
│   │       ├── Audio/
│   │       ├── Materials/
│   │       └── Data/
│   ├── Enemy/
│   │   ├── Game.Modules.Enemy.asmdef
│   │   ├── Slime/               # <FeatCon>
│   │   └── Goblin/              # <FeatCon>
│   ├── Combat/
│   ├── Inventory/
│   ├── Quest/
│   ├── Dialogue/
│   └── Skills/
├── UI/                          # Game.UI.asmdef — màn hình toàn cục
│   ├── MainMenu/
│   ├── HUD/
│   ├── Settings/
│   ├── Common/{Sprites,Prefabs,Animations,Audio}
│   └── Scripts/
├── World/                       # Game.World.asmdef
│   ├── Maps/
│   ├── Environment/{Tilesets,Props,Backgrounds,Prefabs,Animations,Audio,Materials}
│   └── Interactables/
├── Shared/                      # asset dùng bởi ≥ 2 module
│   ├── Sprites/, Fonts/, Materials/
│   ├── Audio/{Music,Ambience}
│   ├── VFX/{Sprites,Materials}/
│   ├── Systems/                 # prefab hệ thống dùng chung
│   └── Data/Config/             # ScriptableObject cấu hình toàn cục
└── Scenes/
    ├── SampleScene.unity
    └── TestScenes/

Assets/
├── Settings/                    # URP template, không sửa tùy tiện
├── Tests/
│   └── <Module>/                # placeholder: Player, Combat, Enemy, Inventory, Quest, Dialogue, Skills
│       ├── Runtime/
│       │   ├── <Module>.Runtime.asmdef
│       │   └── <Module>*.cs
│       └── Tests/
│           ├── EditMode/
│           │   ├── <Module>.Tests.EditMode.asmdef
│           │   └── <Module>*Tests.cs
│           └── PlayMode/
│               ├── <Module>.Tests.PlayMode.asmdef
│               └── <Module>*PlayTests.cs
├── ThirdParty/
└── Resources/
```

`Assets/Tests/<Module>` là template chung: thay `<Module>` bằng tên module cụ thể. `Runtime/` chứa code và asmdef của module; `Tests/EditMode/` và `Tests/PlayMode/` mỗi phần dùng một asmdef riêng. Namespace đi theo asmdef và đường dẫn, ví dụ `Tests/Inventory/Tests/EditMode` → `Inventory.Tests.EditMode`.

Quy tắc đặt asset:

- `Modules/<Module>/` chỉ có `Game.Modules.<Module>.asmdef` và các `<FeatCon>/`. Không đặt `Scripts/`, `Prefabs/`, `Data/`... ở cấp module.
- Asset riêng của một đối tượng/chức năng → nằm trong feat con của nó.
- Không có thư mục dùng chung ở cấp module.
- Dùng bởi từ hai module trở lên → `Assets/_Project/Shared/`. Không copy sang nhiều module.
- UI riêng của feature (ví dụ panel inventory) đặt trong feat con tương ứng (`Modules/Inventory/Weapons/Scripts/UI/`, prefab ở `Modules/Inventory/Weapons/Prefabs/`), không đưa vào `UI/`.
- `UI/` chỉ chứa màn hình toàn cục: main menu, HUD, settings, common widget.
- Không lồng quá 5 tầng; thư mục rỗng có `.gitkeep`.

### 2.3 Feature con `<FeatCon>` trong module

Module có nhiều đối tượng cùng loại (Enemy có Slime, Goblin...) thì mỗi đối tượng là một feat con. Feat con là **đơn vị đóng gói**, không chia sẻ thư mục `Scripts/`/`Prefabs/` với feat con khác.

```
Modules/Enemy/
├── Game.Modules.Enemy.asmdef     # áp dụng cho toàn bộ cây Enemy/
├── Slime/                        # <FeatCon> — gói khép kín
│   ├── Scripts/                  # SlimeAI, SlimeController...
│   ├── Prefabs/
│   ├── Animations/
│   ├── Sprites/
│   ├── Audio/
│   ├── Materials/
│   └── Data/                     # SO_SlimeConfig...
├── Goblin/
│   └── ...
```

Mỗi feature con chỉ tạo thư mục khi có asset loại đó. Asmdef nằm ở gốc module nên script trong feat con vẫn thuộc cùng assembly:

| Thư mục | Dùng khi |
|---|---|
| `Scripts/` | Có hành vi riêng (vẫn thuộc assembly của module) |
| `Prefabs/` | Có prefab riêng |
| `Animations/` | Có animation clip/controller riêng |
| `Sprites/` | Có sprite/art riêng |
| `Audio/` | Có SFX/voice riêng |
| `Materials/` | Có material riêng |
| `Data/` | Có ScriptableObject riêng |

Quy tắc phân tầng asset: riêng feat con → trong `<FeatCon>/`; dùng từ hai module trở lên → `Assets/_Project/Shared/`. Không có thư mục dùng chung ở cấp module. Chi tiết: `src/Recreate_The_World/README.md` mục "Module và feat con".

### 2.4 Dữ liệu cấu hình

Dùng **ScriptableObject** cho dữ liệu tĩnh, không hard-code. Dữ liệu của feat con nào nằm trong `Data/` của feat con đó:

```
Modules/Player/Default/Data/      # chỉ số player
Modules/Enemy/Slime/Data/         # chỉ số Slime
Modules/Enemy/Goblin/Data/        # chỉ số Goblin
Modules/Inventory/Weapons/Data/   # item, trang bị
Shared/Data/Config/               # hằng số cân bằng dùng chung toàn game
```

Không dùng thư mục `ScriptableObjects/` tập trung: nó tách dữ liệu khỏi nơi dùng và tạo phụ thuộc chéo.

## 3. Cấu trúc scene (kế hoạch)

| Scene | Vai trò |
|---|---|
| `SampleScene` | Scene mẫu kiểm tra pipeline, đang nằm trong build settings |
| `BootstrapScene` (dự kiến) | Khởi tạo service, load scene tiếp theo |
| `MainMenuScene` (dự kiến) | Menu chính, setting |
| `GameplayScene` (dự kiến) | Scene chơi chính |
| `Environment` (dự kiến) | Additive: tilemap, background |
| `UI` (dự kiến) | Additive: HUD, pause |
| `TestScenes/` | Scene thử nghiệm, không đưa vào build |

Chiến lược: **additive scene** cho `Environment` và `UI` để tách dữ liệu nặng khỏi logic gameplay.

## 4. Luồng dữ liệu runtime (dự kiến)

```
InputSystem_Actions.inputactions
        │  (event)
        ▼
Modules/Player/Scripts (PlayerController)
        │  (gọi hàm thuần)
        ▼
Game.Core (PlayerState / DamageCalculator)
        │  (kết quả)
        ├──► Animator / SpriteRenderer
        ├──► AudioSource (SFX)
        └──► Game.UI (HUD)
```

Nguyên tắc:

- Input chỉ đọc ở tầng module/`Game.World`, không đọc trong `Game.Core`.
- `Game.Core` trả về dữ liệu/kết quả, không tự gọi `Debug.Log`, `Instantiate`, `FindObjectOfType`.
- UI không gọi trực tiếp logic gameplay; đi qua event hoặc interface trong `Game.Core`.

## 5. Web tải game (dự kiến)

```
src/download-web/
├── public/          # favicon, banner, file build
├── src/             # trang giới thiệu, changelog, hướng dẫn cài
├── tests/
├── Dockerfile       # multi-stage: build → serve static
└── package.json
```

Luồng deploy dự kiến:

```
PR vào dev → promotion dev → main
        │
        ▼
web-ci (lint + test + build)
        │
        ▼
web-cd (docker build → push image → deploy)
```

Build game được upload như release artifact và link tải hiển thị trên web.

## 6. Các quyết định kiến trúc (ADR ngắn)

| Quyết định | Lý do |
|---|---|
| Tách `Game.Core` khỏi Unity | Unit test nhanh, không cần scene |
| Feature by module (asset + code cùng chỗ) | Cohesion theo feature, thay feature không phải sửa nhiều thư mục theo loại asset |
| Mỗi module một asmdef | Ranh giới biên dịch thật, CI chặn coupling chéo |
| Cấm module → module | Tránh mạng phụ thuộc chéo; contract đặt trong `Game.Core` |
| Asset dùng chung đặt `Shared/` | Tránh nhân bản asset; chỉ chuyển khi ≥ 2 module dùng |
| `Assets/Settings` tách khỏi `_Project` | File URP do template sinh, không trộn với asset tác giả |
| Git LFS cho binary | Tránh phình repo, tránh conflict file nhị phân |
| `.meta` luôn commit | Giữ GUID, tránh mất tham chiếu |
