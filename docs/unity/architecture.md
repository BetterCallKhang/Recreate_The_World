# Architecture - Unity

Tài liệu kiến trúc cho Unity client tại `src/Recreate_The_World`.

Tài liệu này mô tả game Unity: assembly, thư mục asset, luồng runtime, scene và dữ liệu cấu hình.

## 1. Mục tiêu

- Tách logic thuần C# khỏi engine để test nhanh bằng EditMode.
- Tổ chức code và asset theo module/feature để thay một feature không phải sửa nhiều thư mục theo loại asset.
- Dùng asmdef làm ranh giới biên dịch thật, không chỉ dựa vào folder.
- Không để module phụ thuộc chéo nhau.
- Cấu hình gameplay bằng ScriptableObject, không hard-code.
- Giữ scene/prefab ổn định, hạn chế conflict YAML khi làm nhóm.

## 2. Trạng thái hiện tại

Project đang ở giai đoạn khung:

- Đã có `Game.Core`, 7 module, `Game.UI`, `Game.World` và 2 assembly test.
- Chưa có file `.cs` runtime, prefab, animation hoặc ScriptableObject gameplay.
- Scene duy nhất trong build là `Assets/_Project/Scenes/SampleScene.unity`.
- Test mới có asmdef, **chưa có test case**.
- Cấu trúc đích trong README dùng `Assets/Tests/<Module>/Runtime` cho code module; cấu trúc hiện tại vẫn đặt asmdef module ở `Assets/_Project/Modules/<Module>/`. Khi chuyển sang cấu trúc đích phải cập nhật asmdef, namespace, CI và tài liệu trong cùng PR.

## 3. Assembly và phụ thuộc

### 3.1 Sơ đồ hiện tại

```text
Game.Core
   ▲
   ├── Game.Modules.Player
   ├── Game.Modules.Combat
   ├── Game.Modules.Enemy
   ├── Game.Modules.Inventory
   ├── Game.Modules.Quest
   ├── Game.Modules.Dialogue
   ├── Game.Modules.Skills
   ├── Game.UI
   └── Game.World

Game.EditModeTests ──► Game.Core + tất cả module + Game.UI + Game.World
Game.PlayModeTests ──► Game.Core + tất cả module + Game.UI + Game.World
```

### 3.2 Asmdef hiện có

| Assembly | Vị trí | Trách nhiệm | Phụ thuộc |
|---|---|---|---|
| `Game.Core` | `Assets/_Project/Core/Game.Core.asmdef` | Contract, công thức, state machine, dữ liệu thuần C# | Không gì; `noEngineReferences: true` |
| `Game.Modules.Player` | `Assets/_Project/Modules/Player/Game.Modules.Player.asmdef` | Input, điều khiển, trạng thái player | `Game.Core`, `Unity.InputSystem` |
| `Game.Modules.Combat` | `Assets/_Project/Modules/Combat/Game.Modules.Combat.asmdef` | Damage, hitbox, trạng thái trúng đòn | `Game.Core` |
| `Game.Modules.Enemy` | `Assets/_Project/Modules/Enemy/Game.Modules.Enemy.asmdef` | AI, hành vi kẻ địch | `Game.Core` |
| `Game.Modules.Inventory` | `Assets/_Project/Modules/Inventory/Game.Modules.Inventory.asmdef` | Túi đồ, vật phẩm, trang bị | `Game.Core` |
| `Game.Modules.Quest` | `Assets/_Project/Modules/Quest/Game.Modules.Quest.asmdef` | Nhiệm vụ, điều kiện, thưởng | `Game.Core` |
| `Game.Modules.Dialogue` | `Assets/_Project/Modules/Dialogue/Game.Modules.Dialogue.asmdef` | Hội thoại, cây lựa chọn | `Game.Core` |
| `Game.Modules.Skills` | `Assets/_Project/Modules/Skills/Game.Modules.Skills.asmdef` | Kỹ năng, hiệu ứng, hồi chiêu | `Game.Core` |
| `Game.UI` | `Assets/_Project/UI/Game.UI.asmdef` | Menu, HUD, bind trạng thái ra màn hình | `Game.Core`, `Unity.InputSystem` |
| `Game.World` | `Assets/_Project/World/Game.World.asmdef` | Map, environment, interactable | `Game.Core`, `Unity.InputSystem` |
| `Game.EditModeTests` | `Assets/Tests/EditMode/Game.EditModeTests.asmdef` | Unit test | Tất cả assembly production, `UnityEngine.TestRunner`, `UnityEditor.TestRunner` |
| `Game.PlayModeTests` | `Assets/Tests/PlayMode/Game.PlayModeTests.asmdef` | Integration/PlayMode test | Tất cả assembly production, `UnityEngine.TestRunner`, `UnityEditor.TestRunner` |

### 3.3 Quy tắc dependency

- **Một chiều**: `Game.Core` ← module ← `Game.UI`/`Game.World` ← test.
- Module không tham chiếu module khác.
- Module không tham chiếu `Game.UI` hoặc `Game.World`.
- `Game.Core` không tham chiếu assembly nào, không dùng `UnityEngine`/`UnityEditor`.
- Assembly production không tham chiếu assembly test.
- Contract trao đổi giữa module (interface, event, struct dữ liệu) đặt trong `Game.Core`, không đặt trong một module rồi module khác trỏ tới.

CI kiểm tra bằng `npm run check:unity` (`scripts/check-unity-project.mjs`):

- `.meta` thiếu hoặc mồ côi.
- asmdef reference không resolve.
- module tham chiếu module khác/UI/World.
- `Game.Core` có reference hoặc `noEngineReferences` khác `true`.
- namespace không khớp đường dẫn, dùng file-scoped namespace.
- script nằm ngoài asmdef.
- commit file sinh tự động.

## 4. Cấu trúc thư mục

### 4.1 Cây hiện tại

```text
src/Recreate_The_World/
├── Assets/
│   ├── _Project/
│   │   ├── Core/                    # Game.Core.asmdef
│   │   │   ├── Bootstrap/
│   │   │   ├── Managers/
│   │   │   ├── Events/
│   │   │   ├── Input/
│   │   │   ├── Interfaces/
│   │   │   ├── Services/
│   │   │   └── Utilities/
│   │   ├── Modules/
│   │   │   ├── Player/              # Game.Modules.Player.asmdef
│   │   │   ├── Combat/
│   │   │   ├── Enemy/
│   │   │   ├── Inventory/
│   │   │   ├── Quest/
│   │   │   ├── Dialogue/
│   │   │   └── Skills/
│   │   ├── UI/                      # Game.UI.asmdef
│   │   │   ├── MainMenu/
│   │   │   ├── HUD/
│   │   │   ├── Settings/
│   │   │   ├── Common/
│   │   │   └── Scripts/
│   │   ├── World/                   # Game.World.asmdef
│   │   │   ├── Maps/
│   │   │   ├── Environment/
│   │   │   └── Interactables/
│   │   ├── Shared/                  # asset dùng bởi ≥ 2 module
│   │   └── Scenes/
│   │       ├── SampleScene.unity
│   │       └── TestScenes/
│   ├── Settings/                    # URP, Input Actions (template)
│   ├── Tests/
│   │   ├── EditMode/
│   │   ├── PlayMode/
│   │   └── <Module>/                # placeholder cấu trúc đích
│   ├── ThirdParty/
│   └── Resources/
├── Packages/
├── ProjectSettings/
```

`Assets/Settings/` chứa file URP/Input template, không sửa tùy tiện. `Assets/Tests/` hiện có `EditMode/` và `PlayMode/`; các thư mục `Assets/Tests/<Module>/` là placeholder cho cấu trúc đích.

### 4.2 Cấu trúc đích theo README

```text
Assets/Tests/<Module>/
├── Runtime/
│   ├── <Module>.Runtime.asmdef
│   └── <Module>*.cs
└── Tests/
    ├── EditMode/
    │   ├── <Module>.Tests.EditMode.asmdef
    │   └── <Module>*Tests.cs
    └── PlayMode/
        ├── <Module>.Tests.PlayMode.asmdef
        └── <Module>*PlayTests.cs
```

Khi chuyển sang cấu trúc này:

1. Di chuyển code/asmdef bằng Unity hoặc `git mv` kèm `.meta`.
2. Cập nhật `rootNamespace`, reference asmdef, `Game.EditModeTests`/`Game.PlayModeTests`.
3. Cập nhật CI, `.csharpierignore` nếu cần và tài liệu.
4. Chạy compile + EditMode/PlayMode test trước khi merge.

Không tự ý đổi cấu trúc chỉ để "đẹp"; đây là thay đổi kiến trúc, cần PR riêng.

### 4.3 Module và feat con

Mỗi module chỉ chứa asmdef và các feat con. Mỗi feat con là gói khép kín:

```text
Modules/Enemy/
├── Game.Modules.Enemy.asmdef
├── Slime/
│   ├── Scripts/
│   ├── Prefabs/
│   ├── Animations/
│   ├── Sprites/
│   ├── Audio/          # nếu có
│   ├── Materials/      # nếu có
│   └── Data/
└── Goblin/
    └── ...
```

Quy tắc:

- Không đặt `Scripts/`, `Prefabs/`, `Data/` ở cấp module.
- Không có thư mục dùng chung ở cấp module.
- Asset riêng của feature nằm trong feat con.
- Asset dùng bởi từ hai module trở lên nằm trong `Assets/_Project/Shared/`.
- UI riêng của feature nằm trong feat con; `UI/` chỉ chứa màn hình toàn cục.
- Không lồng quá 5 tầng; thư mục rỗng dùng `.gitkeep`.

### 4.4 Namespace

Namespace = `rootNamespace` của asmdef + đường dẫn thư mục, bỏ qua segment `Scripts`.

| Thư mục | Namespace |
|---|---|
| `Core/Bootstrap` | `Game.Core.Bootstrap` |
| `Core/Services` | `Game.Core.Services` |
| `Modules/Player/Default/Scripts` | `Game.Modules.Player.Default` |
| `Modules/Enemy/Slime/Scripts` | `Game.Modules.Enemy.Slime` |
| `UI/MainMenu` | `Game.UI.MainMenu` |
| `World/Environment` | `Game.World.Environment` |
| Test trong `Assets/Tests/EditMode` | `Game.Tests.EditMode` |

Quy tắc:

- Mỗi file `.cs` phải có namespace; không dùng namespace global.
- Dùng block namespace, không dùng `namespace X;`.
- Không đặt tên type trùng segment namespace.
- Script phải nằm trong thư mục có asmdef.

## 5. Core (`Game.Core`)

`Game.Core` là shared kernel, chỉ chứa C# thuần:

| Thư mục | Trách nhiệm |
|---|---|
| `Bootstrap/` | Composition root, thứ tự khởi tạo |
| `Managers/` | Điều phối state toàn cục, vòng đời |
| `Events/` | Event bus, struct event, pub/sub giữa module |
| `Interfaces/` | Contract dùng chung để module không phụ thuộc nhau |
| `Services/` | Dịch vụ thuần C# inject vào module |
| `Utilities/` | Helper không trạng thái |

Không đặt trong `Game.Core`:

- `MonoBehaviour`, `ScriptableObject`, `GameObject`, `Transform`.
- `Vector2`, `Vector3`, `Debug`, `Random`, `Time`, `Mathf` của Unity.
- Gọi scene, prefab, asset, input, coroutine, physics.
- Logic chỉ một feature dùng.

Nếu cần engine, đặt ở module/UI/World và truyền dữ liệu thuần vào Core qua interface hoặc struct.

## 6. Dữ liệu cấu hình

Dùng ScriptableObject cho dữ liệu tĩnh:

```text
Modules/Player/Default/Data/SO_PlayerConfig.asset
Modules/Enemy/Slime/Data/SO_SlimeConfig.asset
Modules/Inventory/Weapons/Data/SO_WeaponData.asset
Shared/Data/Config/SO_GameBalance.asset
```

Quy tắc:

- Dữ liệu của feat con nào nằm trong `Data/` của feat con đó.
- Cấu hình dùng chung toàn game nằm trong `Shared/Data/Config/`.
- Không hard-code chỉ số gameplay trong `MonoBehaviour`.
- Không dùng thư mục `ScriptableObjects/` tập trung.
- SO chỉ chứa dữ liệu/công thức; không gọi scene, không giữ tham chiếu runtime tạm.

## 7. Scene và luồng runtime

### 7.1 Scene

| Scene | Vai trò | Trạng thái |
|---|---|---|
| `SampleScene` | Scene mẫu kiểm tra pipeline | Đang có, đang trong build settings |
| `BootstrapScene` | Khởi tạo service, load scene tiếp theo | Dự kiến |
| `MainMenuScene` | Menu chính, settings | Dự kiến |
| `GameplayScene` | Scene chơi chính | Dự kiến |
| `Environment` | Additive: tilemap, background | Dự kiến |
| `UI` | Additive: HUD, pause | Dự kiến |
| `TestScenes/` | Scene thử nghiệm | Không đưa vào build |

Chiến lược additive scene cho `Environment` và `UI` để tách dữ liệu nặng khỏi logic gameplay. Scene test không đưa vào `EditorBuildSettings`.

### 7.2 Luồng dữ liệu dự kiến

```text
InputSystem_Actions.inputactions
        │ event
        ▼
Module runtime (PlayerController, EnemyAI...)
        │ gọi hàm thuần
        ▼
Game.Core (state, công thức, event)
        │ kết quả
        ├──► Animator / SpriteRenderer / AudioSource
        └──► Game.UI (HUD) qua event/interface
```

Nguyên tắc:

- Input chỉ đọc ở module/`Game.World`, không đọc trong `Game.Core`.
- `Game.Core` trả dữ liệu/kết quả, không gọi `Debug.Log`, `Instantiate`, `FindObjectOfType`.
- UI không gọi trực tiếp logic gameplay; đi qua event hoặc interface trong `Game.Core`.
- Không để module A gọi trực tiếp class runtime của module B; dùng contract trong `Game.Core`.

## 8. Quyết định kiến trúc

| Quyết định | Lý do |
|---|---|
| Tách `Game.Core` khỏi Unity | Unit test nhanh, không cần scene, không phụ thuộc Editor |
| Feature by module, asset + code cùng chỗ | Cohesion theo feature, dễ xóa/sửa feature |
| Mỗi module một asmdef | Ranh giới biên dịch thật, CI chặn coupling |
| Cấm module → module | Tránh mạng phụ thuộc chéo; contract đặt trong Core |
| Asset dùng chung đặt `Shared/` | Tránh nhân bản; chỉ chuyển khi ≥ 2 module dùng |
| `Assets/Settings` tách khỏi `_Project` | File URP template không trộn với asset tác giả |
| ScriptableObject trong `Data/` của feat con | Dữ liệu gần nơi dùng, tránh thư mục tập trung |
| Git LFS cho binary | Tránh phình repo, giảm conflict file nhị phân |
| `.meta` luôn commit | Giữ GUID, tránh mất tham chiếu scene/prefab |

## 9. Liên kết

- Tech stack Unity: `tech-stack.md`
- Quy ước code Unity: `coding-conventions.md`
- Workflow Unity: `workflow.md`
- Kiểm thử Unity: `testing.md`
- Kiến trúc tổng repo: tài liệu kiến trúc chung của repo
- Docs Unity: `docs/unity/`
  - Kiến trúc: `architecture.md`
  - Quy ước code: `coding-conventions.md`
  - Tech stack: `tech-stack.md`
  - Kiểm thử: `testing.md`
  - Workflow: `workflow.md`
- File README đã di chuyển sang docs/unity (nguồn info tham khảo).

---

## Quy tắc khởi tạo & vòng đời (Awake / Start / Update / FixedUpdate)

Dự án chốt **Phương án tách Core thuần C# + Unity Host (`GameManagerHost`)** theo kiến trúc `noEngineReferences: true` của `Game.Core`:

- **Điểm khởi chạy:** `Assets/_Project/Scenes/BootstrapScene.unity` (index `0` trong `EditorBuildSettings.asset`) chứa duy nhất `GameManagerHost` (`Game.World.Bootstrap`).
- **Tách trách nhiệm vòng đời:**
  - `Awake()`: Kiểm tra trùng lặp instance (`Destroy(gameObject)` nếu đã tồn tại), gọi `DontDestroyOnLoad(gameObject)`, tạo `GameManager` với `UnitySceneLoader`, đăng ký `OnGameStateChanged` và gọi `GameManager.Initialize()`.
  - `Start()`: Chạy sau khi mọi `Awake()` hoàn tất; gọi `GameManager.Start()` (chỉ chuyển `Boot → _initialState` đúng 1 lần nhờ cờ `_isStarted`) và nạp scene đầu tiên (`MainMenuScene`) qua `GameManager.LoadScene(...)`.
  - `Update()`: Chuyển tiếp `GameManager.Tick(Time.deltaTime)` cho điều phối cấp hệ thống theo frame (không chứa logic Player/Enemy/World).
  - `FixedUpdate()`: Chuyển tiếp `GameManager.FixedTick(Time.fixedDeltaTime)` cho chu kỳ vật lý cố định (không chứa vật lý Player/Enemy/World).
  - `OnDestroy()`: Chỉ gọi `GameManager.ResetInstance()` và khôi phục `Time.timeScale = 1f` khi chính host đang giữ quyền sở hữu bị hủy.
- **Đồng bộ `TimeScale`:** `GameManager` tự động đặt `TimeScale = currentState == GameState.Paused ? 0f : 1f` trong `HandleStateChanged` và `GameManagerHost` đồng bộ ngay sang `Time.timeScale`, tránh kẹt `TimeScale = 0f` khi rời `Paused`.
