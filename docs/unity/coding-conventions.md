# Coding Conventions - Unity

Quy ước code và asset cho Unity client `src/Recreate_The_World`. Mục tiêu: code nhất quán, review nhanh, diff sạch, scene/prefab ít lỗi.

Quy ước chung của repo (Git, commit, PR, tài liệu) theo [`AGENTS.md`](../../AGENTS.md) và [`docs/coding-conventions.md`](../coding-conventions.md). Tài liệu này chỉ bổ sung chi tiết Unity.

## 1. Format

- CSharpier theo `.csharpierrc.json`: print width 100, 4 space, LF.
- `.editorconfig` root: UTF-8, LF, 4 space, newline cuối file, không trailing whitespace (trừ `.meta` và `.md`).
- Không format lại code bên thứ ba trong `Assets/ThirdParty/`.

```bash
dotnet tool restore          # cài đúng version CSharpier
npm run format:csharp        # format toàn bộ C# trong Assets
npm run check:csharp         # chỉ kiểm tra, không sửa
npm run check:format         # kiểm tra text + parse JSON/asmdef/YAML
```

CI chặn PR nếu `.cs` chưa format hoặc vi phạm `.editorconfig`.

## 2. Namespace và asmdef

- Namespace gốc lấy đúng `rootNamespace` của asmdef, cộng đường dẫn thư mục, bỏ qua segment `Scripts`.
- Dùng **block namespace**:

```csharp
namespace Game.Modules.Enemy.Slime
{
    public sealed class SlimeController : MonoBehaviour
    {
    }
}
```

- Không dùng file-scoped namespace `namespace X;` vì Unity 6 dùng C# 9.
- Không để type ở namespace global.
- Không đặt tên type trùng segment namespace, ví dụ tránh `Game.Modules.Player.Player`.
- Mỗi file một class public chính; file trùng tên class.
- Script phải nằm trong thư mục có asmdef. Script ngoài asmdef bị CI báo lỗi.
- Không tạo asmdef mới nếu chưa có nhu cầu tách biên dịch; asmdef mới phải được review như thay đổi kiến trúc.

| Thư mục | Namespace |
|---|---|
| `Core/Bootstrap` | `Game.Core.Bootstrap` |
| `Core/Services` | `Game.Core.Services` |
| `Modules/Player/Default/Scripts` | `Game.Modules.Player.Default` |
| `Modules/Enemy/Slime/Scripts` | `Game.Modules.Enemy.Slime` |
| `UI/MainMenu` | `Game.UI.MainMenu` |
| `World/Environment` | `Game.World.Environment` |
| `Assets/Tests/EditMode` | `Game.Tests.EditMode` |
| `Assets/Tests/PlayMode` | `Game.Tests.PlayMode` |

## 3. Đặt tên

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Class/struct/enum | `PascalCase` | `PlayerController`, `EnemyState` |
| Interface | `I` + `PascalCase` | `IDamageable`, `IPoolable` |
| Method | `PascalCase` | `TakeDamage()`, `SpawnWave()` |
| Property | `PascalCase` | `CurrentHealth` |
| Private field | `_camelCase` | `_moveSpeed`, `_animator` |
| Hằng số | `PascalCase` | `MaxHealth`, `DefaultGravity` |
| Event | `On` + `PascalCase` | `OnDeath`, `OnWaveCleared` |
| File | Trùng tên class chính | `PlayerController.cs` |
| Prefab | `PF_` | `PF_Player`, `PF_Slime` |
| ScriptableObject | `SO_` | `SO_SlimeConfig` |

Không dùng public field để expose Inspector. Dùng:

```csharp
[SerializeField] private float _moveSpeed = 2f;
```

Nếu đổi tên field đã serialize, giữ dữ liệu cũ bằng:

```csharp
[FormerlySerializedAs("_speed")]
[SerializeField] private float _moveSpeed = 2f;
```

## 4. Style C# và MonoBehaviour

- Class không có ý định kế thừa nên `sealed`.
- Constructor injection cho class thuần; `MonoBehaviour` nhận dependency qua `[SerializeField]`, service locator hoặc bootstrap rõ ràng.
- Cache component trong `Awake`, không `GetComponent` trong `Update`.
- Dùng `TryGetComponent` thay vì `GetComponent` + null check khi có thể.
- Không dùng `GameObject.Find`, `FindObjectOfType`, `Camera.main` trong `Update`/vòng lặp nóng; cache hoặc inject.
- Không dùng `public` field; không dùng `static` mutable state cho gameplay.
- Method dài quá khoảng 50 dòng nên tách.
- Không dùng `#region`.
- Không dùng `async void` cho logic gameplay; ưu tiên coroutine hoặc state machine rõ ràng.
- Hủy đăng ký event trong `OnDisable`/`OnDestroy`; dừng coroutine khi object bị disable nếu hành vi phụ thuộc.
- Không hard-code chỉ số gameplay; đưa vào ScriptableObject.

Ví dụ:

```csharp
namespace Game.Modules.Player.Default
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 4f;
        [SerializeField] private Rigidbody2D _body;

        private void Awake()
        {
            if (_body == null)
            {
                _body = GetComponent<Rigidbody2D>();
            }
        }

        private void FixedUpdate()
        {
            _body.linearVelocity = new Vector2(_moveSpeed, _body.linearVelocity.y);
        }
    }
}
```

## 5. Unity API và hiệu năng

- Không dùng null-conditional (`?.`) trên `UnityEngine.Object` vì "fake null" của Unity; dùng `if (obj == null)` hoặc `if (obj)`.
- So sánh tag bằng `CompareTag("Player")`, không dùng `tag == "Player"`.
- Không cấp phát bộ nhớ trong `Update`/`FixedUpdate`: tránh LINQ, string concat, mảng mới, `GetComponents`.
- Dùng `Time.deltaTime` cho gameplay; `Time.unscaledDeltaTime` cho UI/pause nếu cần.
- Physics 2D xử lý trong `FixedUpdate`; input đọc trong `Update` rồi áp dụng ở `FixedUpdate` khi cần.
- Không lạm dụng `Instantiate`/`Destroy` liên tục; dùng pool khi có nhiều object ngắn hạn.
- Không bật `Find`/`Resources.Load` trong vòng lặp; cache hoặc dùng reference trực tiếp.
- Không sửa `Time.timeScale` toàn cục mà không khôi phục; UI pause phải set lại khi resume.
- Kiểm tra `Application.isPlaying` trước khi chạy logic runtime trong Editor tool nếu cần.

## 6. Serialization và Inspector

- Field serialize phải có `[SerializeField] private`; không dùng public field.
- Dùng `[Header]`, `[Tooltip]`, `[Range]`, `[Min]` để Inspector dễ đọc.
- Không serialize reference tới object scene nếu có thể truyền qua bootstrap/event.
- Không gán asset bằng đường dẫn string; dùng reference trực tiếp hoặc ScriptableObject.
- ScriptableObject chỉ chứa dữ liệu tĩnh; không giữ state runtime thay đổi giữa các lần chơi.
- Dùng `OnValidate` chỉ để clamp/validate nhẹ; không chạy logic nặng hoặc tạo object trong Editor.
- Không sửa trực tiếp file `.asset` bằng tay khi Unity đang mở.

## 7. ScriptableObject và dữ liệu

- Dữ liệu của feat con đặt trong `Modules/<Module>/<FeatCon>/Data/`.
- Cấu hình dùng chung toàn game đặt trong `Shared/Data/Config/`.
- Không dùng thư mục `ScriptableObjects/` tập trung.
- Tên asset theo prefix `SO_`, ví dụ `SO_SlimeConfig.asset`.
- Không hard-code cân bằng gameplay trong code; nếu cần giá trị mặc định, đặt hằng số có tên rõ ràng trong Core.
- ScriptableObject không gọi scene, không `Instantiate`, không giữ tham chiếu `MonoBehaviour` runtime.

## 8. Asset

### 8.1 Prefix

| Loại | Prefix | Ví dụ |
|---|---|---|
| Sprite nhân vật | `CHR_` | `CHR_Player_Idle_01` |
| Sprite kẻ địch | `ENM_` | `ENM_Slime_Walk` |
| Môi trường | `ENV_` | `ENV_Forest_Tree_01` |
| UI | `UI_` | `UI_HUD_HealthBar` |
| Material | `MAT_` | `MAT_Player_Outline` |
| Animation clip | `ANIM_` | `ANIM_Player_Jump` |
| Animator Controller | `AC_` | `AC_Player` |
| Prefab | `PF_` | `PF_Player`, `PF_Slime` |
| ScriptableObject | `SO_` | `SO_SlimeConfig` |
| SFX | `SFX_` | `SFX_Player_Jump` |
| Nhạc nền | `BGM_` | `BGM_MainTheme` |
| Texture | `TEX_` | `TEX_UI_Panel` |

Không dấu tiếng Việt, không khoảng trắng trong tên file. Đánh số `_01`, `_02` khi có biến thể.

### 8.2 Vị trí

- Asset riêng của feature nằm trong `Modules/<Module>/<FeatCon>/<Loại>/`.
- Asset dùng bởi từ hai module trở lên nằm trong `Assets/_Project/Shared/`.
- UI toàn cục nằm trong `Assets/_Project/UI/`; UI riêng của feature nằm trong feat con.
- Không tạo thư mục dùng chung ở cấp module.
- Không lồng quá 5 tầng; thư mục rỗng dùng `.gitkeep`.

### 8.3 `.meta` và Git LFS

- **Luôn commit `.meta`** đi cùng file/folder. Không xóa `.meta` để Unity tạo lại.
- Di chuyển asset bằng Unity hoặc `git mv` kèm `.meta`.
- File binary (`.png`, `.psd`, `.aseprite`, `.wav`, `.ttf`, `.fbx`...) đi qua Git LFS theo `.gitattributes`.
- Cài `git lfs install` trước khi clone/pull.
- Không commit asset chưa import hoặc file tạm Unity sinh ra.

## 9. Scene và prefab

- Không sửa scene/prefab của người khác khi chưa thống nhất; ưu tiên prefab nhỏ, thay đổi độc lập.
- Mở prefab bằng Prefab Mode để tránh sửa ngoài ý muốn.
- Không để `Missing` reference; kiểm tra Console sau khi merge scene/prefab.
- Không đưa scene test vào `ProjectSettings/EditorBuildSettings.asset`.
- Scene build lấy từ `EditorBuildSettings.asset`; thêm/bớt scene phải commit thay đổi.
- Prefab variant dùng khi chỉ khác vài giá trị; không copy prefab nguyên bản.
- Không đổi tên field serialize mà không có `[FormerlySerializedAs]`.
- Không commit thay đổi YAML hàng loạt do mở sai Unity version.

UnityYAMLMerge có thể giảm conflict scene/prefab, nhưng cần cấu hình driver local theo hướng dẫn trong `.gitattributes`; không bật khi cả nhóm chưa thống nhất.

## 10. UI

- UI toàn cục nằm trong `Assets/_Project/UI/`; UI riêng feature nằm trong feat con.
- UI không gọi trực tiếp logic gameplay; đi qua event/interface trong `Game.Core`.
- Không tìm gameplay object bằng `Find` trong `Start` của UI; inject hoặc đăng ký event.
- Hủy đăng ký event khi UI bị destroy.
- Không hard-code text/string hiển thị nếu cần đa ngôn ngữ sau này; gom vào nơi cấu hình phù hợp.
- Kiểm tra layout ở độ phân giải mặc định `1920x1080` và WebGL `960x600` khi có UI mới.

## 11. Comment và logging

- Comment giải thích **vì sao**, không kể lại code.
- Chỉ comment khi code không tự nói rõ: business rule, workaround, trade-off, ràng buộc Unity.
- Viết tiếng Việt có dấu, UTF-8; thuật ngữ kỹ thuật giữ tiếng Anh. Không emoji/icon.
- Không để code comment-out; xóa và dựa vào git history.
- Không dùng `Debug.Log` tràn lan trong code gameplay. Log phải có ngữ cảnh và tắt/bớt trước khi merge.
- Không log thông tin nhạy cảm hoặc log mỗi frame.

## 12. Test

- Logic trong `Game.Core` phải có EditMode test.
- `MonoBehaviour`/scene/prefab có hành vi quan trọng cần PlayMode test.
- Tên test: `Method_Scenario_ExpectedResult`.
- Test phải deterministic, không phụ thuộc frame/time/random không seed.
- Không sửa test đang pass để che lỗi.
- Chi tiết cấu trúc, category và cách chạy xem [`testing.md`](testing.md).

## 13. Checklist trước khi commit

```text
[ ] Namespace khớp rootNamespace + đường dẫn
[ ] Dùng block namespace, không file-scoped
[ ] Script nằm trong thư mục có asmdef
[ ] Game.Core không dùng UnityEngine/UnityEditor
[ ] Không thêm reference module → module/UI/World
[ ] Không dùng public field; field serialize là [SerializeField] private
[ ] Component được cache trong Awake, không GetComponent trong Update
[ ] Không hard-code chỉ số gameplay; dùng ScriptableObject
[ ] Asset đúng prefix và đúng feat con/Shared
[ ] Asset mới có .meta; file binary nằm trong LFS
[ ] Không có Missing reference trong scene/prefab
[ ] Không commit Library/, Temp/, Logs/, UserSettings/, Builds/, csproj, sln
[ ] Có test cho logic mới hoặc thay đổi hành vi
[ ] Chạy check:unity, check:csharp, check:format
[ ] Tài liệu liên quan đã cập nhật
```

## 14. Liên kết

- Tech stack Unity: [`tech-stack.md`](tech-stack.md)
- Kiến trúc Unity: [`architecture.md`](architecture.md)
- Workflow Unity: [`workflow.md`](workflow.md)
- Kiểm thử Unity: [`testing.md`](testing.md)
- Quy ước chung của repo: [`docs/coding-conventions.md`](../coding-conventions.md)
- Review checklist: [`docs/review.md`](../review.md)
