# Tech Stack - Unity

Tài liệu riêng cho Unity client tại `src/Recreate_The_World`. Phạm vi: engine, package, nền tảng build và công cụ kiểm tra code Unity.

Tech stack chung của repo (backend, web, tooling) xem [`docs/tech-stack.md`](../tech-stack.md). Khi có mâu thuẫn, quy ước repo và [`AGENTS.md`](../../AGENTS.md) thắng cho quy trình Git, bảo mật và format chung; tài liệu này thắng cho chi tiết Unity.

## 1. Phiên bản engine và package

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| Unity Editor | `6000.3.29f1` (Unity 6.3) | Ghim theo `ProjectSettings/ProjectVersion.txt` |
| Universal RP | `17.3.0` | Dùng 2D Renderer trong `Assets/Settings` |
| Input System | `1.20.1` | Action map tại `Assets/Settings/InputSystem_Actions.inputactions` |
| uGUI | `2.0.0` | UI runtime |
| 2D Animation | `13.0.6` | Skeletal/sprite animation |
| Aseprite Importer | `3.0.2` | Import `.aseprite` |
| PSD Importer | `12.0.2` | Import `.psd` nhiều layer |
| 2D SpriteShape | `13.0.0` | Địa hình dạng spline |
| 2D Tilemap | `1.0.0` | Tilemap cơ bản |
| 2D Tilemap Extras | `6.0.3` | Rule tile, brush, tile tiện ích |
| 2D Tooling | `1.0.4` | Công cụ 2D của Unity |
| Test Framework | `1.6.0` | NUnit, EditMode + PlayMode |
| Timeline | `1.8.13` | Cutscene/sequence |
| Visual Scripting | `1.9.13` | Chỉ dùng khi thật cần; ưu tiên C# |
| Collab Proxy | `2.14.0` | Mặc định của template, không dùng cho workflow nhóm |
| Rider | `3.1.0` | IDE khuyến nghị |
| Visual Studio | `2.0.26` | IDE thay thế |

Danh sách đầy đủ và chính xác nằm trong:

- `src/Recreate_The_World/Packages/manifest.json`
- `src/Recreate_The_World/Packages/packages-lock.json`

Không tự thêm, xóa hoặc nâng package chỉ để sửa một lỗi nhỏ. Mọi thay đổi package phải commit **cả** `manifest.json` và `packages-lock.json`.

## 2. Ngôn ngữ và nền tảng

| Hạng mục | Lựa chọn | Ghi chú |
|---|---|---|
| Ngôn ngữ | C# 9 | Unity 6 chưa hỗ trợ file-scoped namespace của C# 10 |
| Namespace | Block namespace | `namespace Game.Modules.Player { }` |
| API compatibility | .NET Standard 2.1 | Theo cấu hình mặc định của Unity 6 |
| Input | Input System package | Không dùng legacy Input cho code mới |
| Color space | Linear | Cấu hình trong `ProjectSettings/ProjectSettings.asset` |
| Độ phân giải mặc định | `1920x1080` | WebGL mặc định `960x600` |
| Nền tảng build | WebGL, desktop | CD hiện build WebGL; desktop build local khi cần |

Quy ước C#:

- `Game.Core` là C# thuần, không dùng `UnityEngine`/`UnityEditor`.
- Code runtime dùng `MonoBehaviour`, `ScriptableObject` hoặc API Unity đặt trong module/UI/World.
- Không dùng file-scoped namespace vì CI và Unity 6 chỉ hỗ trợ C# 9.
- Không dùng `#region`.

## 3. Rendering và pipeline 2D

- URP `17.3.0` với **2D Renderer**; asset cấu hình nằm trong `Assets/Settings/`.
- Không sửa `Assets/Settings/` trừ khi task yêu cầu rõ, vì đây là file template URP dùng chung.
- Sprite dùng `Sprite (2D and UI)`; pixel art cấu hình Point filter, compression phù hợp trong Inspector hoặc preset import.
- Animation 2D dùng 2D Animation/Aseprite Importer; không tự sinh sprite sheet thủ công nếu importer đã làm được.
- Material dùng shader URP 2D; không dùng shader Built-in RP.
- UI dùng uGUI; không trộn UI Toolkit vào màn hình đang dùng uGUI nếu chưa có kế hoạch chuyển đổi.

## 4. Kiểm thử và công cụ kiểm tra

| Công cụ | Phiên bản | Vai trò |
|---|---|---|
| Unity Test Framework | `1.6.0` | Chạy EditMode/PlayMode test |
| NUnit | Đi kèm Test Framework | Framework assertion/test |
| CSharpier | `0.30.6` | Format C# theo `.csharpierrc.json` |
| Node.js | `>= 20.19.0` | Chạy script kiểm tra repo |
| Git LFS | Bắt buộc | Quản lý file binary lớn |
| `scripts/check-unity-project.mjs` | Trong repo | Kiểm tra `.meta`, asmdef, namespace, `Game.Core` thuần C# |

Các lệnh kiểm tra Unity:

```bash
npm run check:unity       # .meta, asmdef, namespace, Game.Core
npm run check:csharp      # CSharpier chỉ kiểm tra
npm run format:csharp     # CSharpier tự sửa
npm run check:format      # .editorconfig + parse JSON/asmdef/YAML
```

Chi tiết quy ước và cách chạy test xem [`coding-conventions.md`](coding-conventions.md) và [`testing.md`](testing.md).

## 5. Build và môi trường phát hành

| Mục | Giá trị |
|---|---|
| Scene trong build | `Assets/_Project/Scenes/SampleScene.unity` |
| Danh sách scene | `ProjectSettings/EditorBuildSettings.asset` |
| Thư mục build local | `src/Recreate_The_World/Builds/` (không commit) |
| Build tự động | WebGL qua `.github/workflows/cd.yml` sau khi CI trên `main` xanh |
| Artifact WebGL | `webgl-<short-sha>`, giữ 30 ngày |
| Nền tảng desktop | Build local khi cần kiểm tra, không có pipeline CD |

Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, `*.csproj`, `*.sln`, `*.slnx` hoặc file build (`*.apk`, `*.aab`, `*.exe`).

## 6. Quy tắc nâng cấp

- Không nâng Unity version tùy ý. Nâng version phải có PR riêng, cả nhóm thống nhất, chạy lại EditMode/PlayMode test và build thử.
- Không chỉnh sửa trực tiếp trong `Library/PackageCache`; mọi tùy biến phải nằm trong `Assets/` hoặc package nhúng.
- Package mới phải được kiểm tra tương thích Unity 6.3 và không trùng chức năng với package đã có.
- Khi nâng package, cập nhật `manifest.json`, `packages-lock.json` và tài liệu này trong cùng PR.
- Không thêm package chỉ để dùng một hàm nhỏ; ưu tiên BCL và code hiện có.

## 7. Liên kết

- Kiến trúc Unity: [`architecture.md`](architecture.md)
- Quy ước code Unity: [`coding-conventions.md`](coding-conventions.md)
- Workflow Unity: [`workflow.md`](workflow.md)
- Kiểm thử Unity: [`testing.md`](testing.md)
- Tech stack toàn repo: [`docs/tech-stack.md`](../tech-stack.md)
- README Unity project: [`src/Recreate_The_World/README.md`](../../src/Recreate_The_World/README.md)
