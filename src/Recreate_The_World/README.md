# Recreate The World — Unity Project

Project Unity của đồ án tốt nghiệp **Recreate The World** (game 2D, URP 2D).

---

## Phiên bản

| Thành phần | Phiên bản |
|---|---|
| Unity Editor | `6000.3.29f1` (Unity 6.3) — xem `ProjectSettings/ProjectVersion.txt` |
| Render Pipeline | Universal RP `17.3.0`, Renderer2D |
| Input System | `1.20.1` |
| UI | uGUI `2.0.0` |
| 2D | 2D Animation `13.0.6`, Aseprite Importer `3.0.2`, PSD Importer `12.0.2`, Tilemap Extras `6.0.3` |
| Test | Test Framework `1.6.0` |

Danh sách package đầy đủ: `Packages/manifest.json` và `Packages/packages-lock.json`.

---

## Mở project

1. Cài **Unity Hub** và editor **`6000.3.29f1`**
2. Unity Hub → `Add project from disk`
3. Chọn thư mục chứa file này (`src/Recreate_The_World`)
4. Mở project, chờ Unity import package lần đầu
5. Mở `Assets/_Project/Scenes/SampleScene.unity` → **Play**

> Không tự nâng version Unity. Nếu mở bằng version khác, Unity sẽ upgrade `ProjectSettings` và làm lệch cấu hình so với nhóm.

---

## Cấu trúc `Assets`

```
Assets/
├── _Project/                      # asset & code của đồ án
│   ├── Core/                      # Game.Core — C# thuần, không dùng UnityEngine
│   │   ├── Bootstrap/             # composition root, thứ tự khởi tạo
│   │   ├── Managers/              # điều phối state toàn cục
│   │   ├── Events/                # event bus, struct event
│   │   ├── Interfaces/            # contract dùng chung giữa module
│   │   ├── Services/              # dịch vụ thuần C#
│   │   └── Utilities/             # helper không trạng thái
│   ├── Modules/                      # 7 module, mỗi module = 1 asmdef + các feat con
│   │   ├── Player/                   # nhân vật người chơi
│   │   │   ├── Game.Modules.Player.asmdef # asmdef cho cả cây module
│   │   │   └── <FeatCon>/            # feat con của module
│   │   │       ├── Scripts/           # code riêng của feat con
│   │   │       ├── Prefabs/           # prefab của feat con
│   │   │       ├── Animations/        # animation clip + controller
│   │   │       ├── Sprites/           # sprite, atlas, tileset
│   │   │       └── Data/              # ScriptableObject cấu hình
│   │   ├── Combat/                   # damage, hitbox, trạng thái trúng đòn
│   │   │   ├── Game.Modules.Combat.asmdef # asmdef cho cả cây module
│   │   │   └── <FeatCon>/            # feat con của module
│   │   │       ├── Scripts/           # code riêng của feat con
│   │   │       ├── Prefabs/           # prefab của feat con
│   │   │       ├── Animations/        # animation clip + controller
│   │   │       ├── Sprites/           # sprite, atlas, tileset
│   │   │       └── Data/              # ScriptableObject cấu hình
│   │   ├── Enemy/                    # kẻ địch
│   │   │   ├── Game.Modules.Enemy.asmdef # asmdef cho cả cây module
│   │   │   └── <FeatCon>/            # feat con của module
│   │   │       ├── Scripts/           # code riêng của feat con
│   │   │       ├── Prefabs/           # prefab của feat con
│   │   │       ├── Animations/        # animation clip + controller
│   │   │       ├── Sprites/           # sprite, atlas, tileset
│   │   │       └── Data/              # ScriptableObject cấu hình
│   │   ├── Inventory/                # túi đồ, vật phẩm, trang bị
│   │   │   ├── Game.Modules.Inventory.asmdef # asmdef cho cả cây module
│   │   │   └── <FeatCon>/            # feat con của module
│   │   │       ├── Scripts/           # code riêng của feat con
│   │   │       ├── Prefabs/           # prefab của feat con
│   │   │       ├── Animations/        # animation clip + controller
│   │   │       ├── Sprites/           # sprite, atlas, tileset
│   │   │       └── Data/              # ScriptableObject cấu hình
│   │   ├── Quest/                    # nhiệm vụ, điều kiện, thưởng
│   │   │   ├── Game.Modules.Quest.asmdef # asmdef cho cả cây module
│   │   │   └── <FeatCon>/            # feat con của module
│   │   │       ├── Scripts/           # code riêng của feat con
│   │   │       ├── Prefabs/           # prefab của feat con
│   │   │       ├── Animations/        # animation clip + controller
│   │   │       ├── Sprites/           # sprite, atlas, tileset
│   │   │       └── Data/              # ScriptableObject cấu hình
│   │   ├── Dialogue/                 # hội thoại, cây lựa chọn
│   │   │   ├── Game.Modules.Dialogue.asmdef # asmdef cho cả cây module
│   │   │   └── <FeatCon>/            # feat con của module
│   │   │       ├── Scripts/           # code riêng của feat con
│   │   │       ├── Prefabs/           # prefab của feat con
│   │   │       ├── Animations/        # animation clip + controller
│   │   │       ├── Sprites/           # sprite, atlas, tileset
│   │   │       └── Data/              # ScriptableObject cấu hình
│   │   └── Skills/                   # kỹ năng, hiệu ứng, hồi chiêu
│   │       ├── Game.Modules.Skills.asmdef # asmdef cho cả cây module
│   │       └── <FeatCon>/            # feat con của module
│   │           ├── Scripts/           # code riêng của feat con
│   │           ├── Prefabs/           # prefab của feat con
│   │           ├── Animations/        # animation clip + controller
│   │           ├── Sprites/           # sprite, atlas, tileset
│   │           └── Data/              # ScriptableObject cấu hình
│   ├── UI/                        # Game.UI — màn hình toàn cục
│   │   ├── MainMenu/              # menu chính
│   │   ├── HUD/                   # HUD in-game
│   │   ├── Settings/              # cài đặt
│   │   ├── Common/                # widget/asset dùng chung cho UI
│   │   └── Scripts/               # code UI toàn cục
│   ├── World/                     # Game.World — map & môi trường
│   │   ├── Maps/                  # scene/map data
│   │   ├── Environment/           # Tilesets/, Props/, Backgrounds/
│   │   └── Interactables/         # cửa, rương, NPC trigger
│   ├── Shared/                    # asset dùng bởi ≥ 2 module
│   │   ├── Sprites/               # icon, UI sprite dùng chung
│   │   ├── Audio/                 # Music/, Ambience/
│   │   ├── Fonts/
│   │   ├── Materials/
│   │   ├── VFX/                   # effect dùng nhiều module
│   │   ├── Systems/               # prefab hệ thống (audio manager, camera rig...)
│   │   └── Data/Config/           # ScriptableObject cấu hình toàn cục
│   └── Scenes/
│       ├── SampleScene.unity
│       └── TestScenes/
├── Settings/                      # URP 2D, Input Actions (template-generated)
├── Tests/
│   └── <Module>/                  # Modules: Player, Combat, Enemy, Inventory, Quest, Dialogue, Skills
│       ├── Runtime/
│       │   ├── <Module>.Runtime.asmdef
│       │   ├── <Module>Slot.cs
│       │   ├── <Module>Service.cs
│       │   └── <Module>View.cs
│       └── Tests/
│           ├── EditMode/
│           │   ├── <Module>.Tests.EditMode.asmdef
│           │   └── <Module>ServiceTests.cs
│           └── PlayMode/
│               ├── <Module>.Tests.PlayMode.asmdef
│               └── <Module>ViewPlayTests.cs
├── ThirdParty/                    # plugin / asset bên ngoài
└── Resources/                     # chỉ asset load động bắt buộc
```

Quy ước: **module → feat con → loại asset**. Mỗi feat con là một gói khép kín; module không có thư mục `Scripts/`, `Prefabs/`, `Data/` hay thư mục dùng chung riêng. Không lồng quá 5 tầng; thư mục rỗng có `.gitkeep`. Chi tiết kiến trúc: `docs/architecture.md` mục 2.

## Module và feat con

**Module** là một ranh giới biên dịch (một asmdef). Module không chứa code/asset trực tiếp mà chia thành các **feat con** (`<FeatCon>/`) — mỗi feat con là một gói khép kín: script, prefab, art, audio, data của nó nằm bên trong chính nó. Danh sách đầy đủ module và feat con nằm trong cây `Assets` ở trên.

Thư mục bên trong một feat con và nội dung của nó:

| Thư mục | Nội dung | Ví dụ trong `Enemy/Slime/` |
|---|---|---|
| `Scripts/` | code riêng của feat con, vẫn thuộc assembly module | `SlimeAI.cs`, `SlimeController.cs` |
| `Prefabs/` | prefab | `Slime.prefab` |
| `Animations/` | clip + controller | `Slime_Idle.anim`, `Slime.controller` |
| `Sprites/` | sprite/atlas/tileset | `ENM_Slime_Walk.png` |
| `Data/` | ScriptableObject | `SO_SlimeConfig.asset` |

Mỗi feat con dùng đúng bộ 5 mục ở trên; không có `README.md` riêng, tài liệu tập trung trong file README của Unity. `<FeatCon>` trong cây là placeholder: mỗi module có thể có nhiều feat con thực tế (vd Enemy có Slime, Goblin). Nếu feat con có SFX/material thì thêm `Audio/`, `Materials/`; thư mục chưa có nội dung thì để `.gitkeep`.

Quy tắc:

- Không đặt `Scripts/`, `Prefabs/`, `Data/`... ở cấp module và không có thư mục dùng chung cấp module.
- Asset dùng bởi từ hai module trở lên → `Assets/_Project/Shared/` (font, nhạc, VFX toàn cục).
- Namespace của feat con: `Game.Modules.<Module>.<FeatCon>` (ví dụ `Game.Modules.Enemy.Slime`).
- UI riêng của feature (panel inventory, popup quest...) đặt trong feat con đó, không đưa vào `UI/`; `UI/` chỉ chứa màn hình toàn cục (main menu, HUD, settings, widget dùng chung).

## Core (`Game.Core`)

`Game.Core` là assembly C# thuần dùng chung: không dùng `UnityEngine`/`UnityEditor` (kể cả `Vector2`, `Debug`, `Random`, `Time`), không tham chiếu assembly nào, không biết scene/`GameObject`/`MonoBehaviour`. Cần engine thì đặt ở module hoặc tách assembly riêng.

| Thư mục | Trách nhiệm |
|---|---|
| `Bootstrap/` | Composition root: tạo service, thứ tự khởi tạo |
| `Managers/` | Điều phối state toàn cục, vòng đời |
| `Events/` | Event bus, struct event, pub/sub giữa module |
| `Interfaces/` | Contract dùng chung để module không phụ thuộc nhau |
| `Services/` | Dịch vụ thuần C# (inject vào module) |
| `Utilities/` | Hàm tiện ích không trạng thái |

Chỉ thêm vào Core khi từ **hai module trở lên** dùng, hoặc là contract để tách hai module. Logic chỉ một feature dùng thì đặt trong feat con của module đó.

---

## Assembly Definition

```
Game.Core  ◄──  <Module>.Runtime (Player, Combat, Enemy, Inventory, Quest, Dialogue, Skills)
           ◄──  Game.UI / Game.World   (tầng ngoài, được ref runtime)

<Module>.Tests.EditMode / <Module>.Tests.PlayMode  ◄──  <Module>.Runtime + Game.Core
```

| Assembly | Vị trí | Vai trò | Phụ thuộc |
|---|---|---|---|
| `Game.Core` | `_Project/Core/Game.Core.asmdef` | logic + contract thuần C# | không có (kể cả `UnityEngine`) |
| `<Module>.Runtime` | `Tests/<Module>/Runtime/<Module>.Runtime.asmdef` | MonoBehaviour, controller, AI, UI của module | `Game.Core`, `Unity.InputSystem` khi cần |
| `Game.UI` | `_Project/UI/Game.UI.asmdef` | menu, HUD, bind trạng thái | `Game.Core`, module cần hiển thị |
| `Game.World` | `_Project/World/Game.World.asmdef` | map, environment, interactable | `Game.Core`, module cần tương tác |
| `<Module>.Tests.EditMode` | `Tests/<Module>/Tests/EditMode/` | unit test của module | `<Module>.Runtime`, `Game.Core`, TestRunner |
| `<Module>.Tests.PlayMode` | `Tests/<Module>/Tests/PlayMode/` | integration test của module | `<Module>.Runtime`, `Game.Core`, TestRunner |

Quy tắc (CI chặn vi phạm):

- `Game.Core` **không** dùng `UnityEngine` (`Vector2`, `Debug`, `Random`...) và không tham chiếu assembly nào.
- Module **không** tham chiếu module khác, `Game.UI` hay `Game.World`; contract dùng chung đặt trong `Game.Core`.
- Script runtime của module đặt trong `Tests/<Module>/Runtime/`; unit test ở `Tests/<Module>/Tests/EditMode/`, integration test ở `Tests/<Module>/Tests/PlayMode/`. Mỗi phần có asmdef riêng theo template.
- Namespace = `rootNamespace` của asmdef + đường dẫn thư mục (bỏ qua `Scripts`), ví dụ `Tests/Inventory/Tests/EditMode` → `Inventory.Tests.EditMode`. Dùng block namespace (Unity 6 là C# 9, không có file-scoped namespace). Script ngoài asmdef bị CI báo lỗi.

---

## Cấu hình project

| File / thư mục | Nội dung |
|---|---|
| `Assets/Settings/` | URP asset, Renderer2D, Volume Profile, Input Actions mặc định |
| `ProjectSettings/TagManager.asset` | Tags & Layers (thêm layer mới tại đây, commit thay đổi) |
| `ProjectSettings/Physics2DSettings.asset` | Layer collision matrix |
| `ProjectSettings/EditorBuildSettings.asset` | Danh sách scene trong build |
| `ProjectSettings/InputManager.asset` | Legacy Input (ưu tiên dùng Input System) |

Input dùng **Input System** (`Assets/Settings/InputSystem_Actions.inputactions`). Khi thêm action mới, sửa file này và commit.

---

## Thêm package

Sửa qua **Window ▸ Package Manager** hoặc `Packages/manifest.json`, sau đó **commit cả `manifest.json` và `packages-lock.json`** để cả nhóm dùng đúng version.

Package ngoài (Git URL) khai báo trong `manifest.json`; plugin/asset mua hoặc tải tay đặt trong `Assets/ThirdParty/<TenNhaCungCap>/`.

---

## Kiểm thử

**Window ▸ General ▸ Test Runner**

Test được nhóm theo từng module. Cây `Assets/Tests/<Module>` ở trên là template chung: thay `<Module>` bằng tên module cụ thể, ví dụ `Inventory`.

- `Runtime/`: code và `<Module>.Runtime.asmdef` của module được test.
- `Tests/<Module>/Tests/EditMode/`: unit test, dùng `<Module>.Tests.EditMode.asmdef`.
- `Tests/<Module>/Tests/PlayMode/`: integration test, dùng `<Module>.Tests.PlayMode.asmdef`.

Namespace lấy theo asmdef và đường dẫn, ví dụ `Tests/Inventory/Tests/EditMode` → `Inventory.Tests.EditMode`. Đây là cấu trúc đích; asmdef thật trong project hiện vẫn là `Game.EditModeTests`/`Game.PlayModeTests`, chưa có test case.

---

## Build

**File ▸ Build Profiles** (Unity 6) hoặc **File ▸ Build Settings**.

- Scene build lấy từ `ProjectSettings/EditorBuildSettings.asset`
- Build ra ngoài project (`Builds/`) và không commit
- `*.apk`, `*.aab`, `*.exe` được `.gitignore` bỏ qua

---

## Quy ước asset

| Loại | Prefix | Ví dụ |
|---|---|---|
| Sprite nhân vật | `CHR_` | `CHR_Player_Idle_01` |
| Sprite kẻ địch | `ENM_` | `ENM_Slime_Walk` |
| Môi trường | `ENV_` | `ENV_Forest_Tree_01` |
| UI | `UI_` | `UI_HUD_HealthBar` |
| Material | `MAT_` | `MAT_Player_Outline` |
| SFX | `SFX_` | `SFX_Player_Jump` |
| Nhạc nền | `BGM_` | `BGM_MainTheme` |

Bắt buộc:

- **Luôn commit file `.meta`** đi cùng asset. `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/` không commit.
- **Không xóa `.meta`** để Unity tạo lại — GUID đổi sẽ làm mất toàn bộ tham chiếu trong scene/prefab.
- File binary (png, psd, aseprite, wav, ttf, fbx...) đi qua **Git LFS** theo `.gitattributes` ở root repo. Cài `git lfs install` trước khi clone.
- Code style theo `.editorconfig` ở root repo: UTF-8, LF, 4 space, `_camelCase` private field, `IPascalCase` interface.
