# Workflow - Unity

Quy trình làm việc hằng ngày cho Unity client `src/Recreate_The_World`.

Quy trình Git, commit, PR và kiểm tra chung của repo theo [`AGENTS.md`](../../AGENTS.md) và [`docs/coding-conventions.md`](../coding-conventions.md). Tài liệu này tập trung vào công việc trong Unity Editor, asset, build và CI/CD của game.

## 1. Yêu cầu môi trường

| Thành phần | Yêu cầu |
|---|---|
| Unity Hub | Bản mới nhất |
| Unity Editor | `6000.3.29f1` (Unity 6.3) |
| Git | `>= 2.30` |
| Git LFS | Bắt buộc |
| Node.js | `>= 20.19.0` |
| .NET SDK | `8.0` (chạy CSharpier) |
| IDE | Rider `3.1.0` hoặc Visual Studio `2.0.26` |
| Docker | Chỉ cần khi chạy CI/GameCI local; không bắt buộc để mở Unity |

Không tự nâng Unity version. Mở project bằng version khác có thể khiến Unity upgrade `ProjectSettings` và làm lệch cấu hình của nhóm.

## 2. Mở project

1. Cài **Unity Hub** và editor **`6000.3.29f1`**
2. Unity Hub → `Add project from disk`.
3. Chọn thư mục chứa file này (`src/Recreate_The_World`).
4. Chờ Unity import package lần đầu.
5. Mở `Assets/_Project/Scenes/SampleScene.unity` → **Play**.

> **Lưu ý**: Không tự nâng version Unity. Nếu mở bằng version khác, Unity sẽ upgrade `ProjectSettings` và làm lệch cấu hình so với nhóm.

## 2. Chuẩn bị lần đầu

```bash
git lfs install
npm ci
dotnet tool restore
```

Mở project:

1. Mở Unity Hub.
2. Chọn `Add project from disk`.
3. Chọn thư mục `src/Recreate_The_World`.
4. Chờ Unity import package lần đầu.
5. Mở `Assets/_Project/Scenes/SampleScene.unity`.
6. Bấm Play để kiểm tra pipeline.

Kiểm tra nhanh trước khi code:

```bash
npm run check:unity
npm run check:format:unity
npm run check:format
```

## 3. Quy trình làm feature

```text
1. Chọn module và feat con phù hợp trong Assets/_Project/Modules/<Module>/<FeatCon>/
2. Tạo/sửa script trong <FeatCon>/Scripts/
3. Tạo prefab, animation, sprite, audio, material trong đúng thư mục của feat con
4. Tạo ScriptableObject cấu hình trong <FeatCon>/Data/
5. Đặt UI riêng của feature trong feat con; UI toàn cục trong Assets/_Project/UI/
6. Kiểm tra asmdef, namespace, reference
7. Chạy scene/prefab và Test Runner
8. Chạy check:unity, check:format:unity, check:format
9. Cập nhật tài liệu nếu kiến trúc/tech stack đổi
```

Quy tắc vị trí:

- `Modules/<Module>/` chỉ chứa asmdef và các `<FeatCon>/`.
- Không tạo `Scripts/`, `Prefabs/`, `Data/` ở cấp module.
- Asset dùng bởi từ hai module trở lên chuyển sang `Assets/_Project/Shared/`.
- Không copy asset giữa các module; đưa lên `Shared/`.
- Không tạo scene test trong build settings.

### Thêm feat con

Ví dụ thêm `Goblin` vào module Enemy:

```text
Modules/Enemy/
├── Game.Modules.Enemy.asmdef
├── Slime/
└── Goblin/
    ├── Scripts/
    ├── Prefabs/
    ├── Animations/
    ├── Sprites/
    ├── Audio/          # nếu có
    ├── Materials/      # nếu có
    └── Data/
```

- Chỉ tạo thư mục khi có asset loại đó; thư mục rỗng dùng `.gitkeep`.
- Namespace: `Game.Modules.Enemy.Goblin`.
- Không sửa asmdef module nếu không cần thêm package/reference.

### Thêm module

Thêm module là thay đổi kiến trúc:

1. Tạo `Assets/_Project/Modules/<Module>/Game.Modules.<Module>.asmdef` với reference `Game.Core`.
2. Tạo feat con đầu tiên và cấu trúc thư mục cần thiết.
3. Cập nhật test assembly nếu cần test module mới.
4. Cập nhật `docs/unity/architecture.md` và README Unity.
5. Chạy `npm run check:unity`, mở Unity compile và test.
6. PR riêng, mô tả rõ lý do tách module.

Không thêm reference module → module. Contract dùng chung đặt trong `Game.Core`.

## 4. Quy trình sửa scene/prefab

1. Mở scene hoặc Prefab Mode, không sửa YAML bằng tay khi Unity đang mở.
2. Kiểm tra Console sau khi lưu; không để `Missing` reference.
3. Không đổi tên field serialize nếu chưa thêm `[FormerlySerializedAs]`.
4. Không commit thay đổi hàng loạt do mở sai Unity version.
5. Nếu scene/prefab conflict:
   - Giữ thay đổi của mình, mở lại Unity kiểm tra.
   - Không tự chọn "mine/theirs" toàn bộ nếu chưa đọc diff.
   - Có thể dùng UnityYAMLMerge sau khi cả nhóm thống nhất cấu hình trong `.gitattributes`.
6. Chạy scene thử và Test Runner trước khi commit.
7. Scene mới chỉ thêm vào `ProjectSettings/EditorBuildSettings.asset` khi thật sự thuộc build.

## 5. Thêm hoặc nâng package

Sửa qua **Window ▸ Package Manager** hoặc `Packages/manifest.json`.

Bắt buộc:

- Commit **cả** `Packages/manifest.json` và `Packages/packages-lock.json`.
- Kiểm tra package tương thích Unity `6000.3.29f1`.
- Không chỉnh `Library/PackageCache`.
- Không thêm package chỉ để dùng một hàm nhỏ.
- Cập nhật `docs/unity/tech-stack.md` nếu package thuộc stack chính.
- Mở Unity lại, chờ resolve package và kiểm tra Console.

Nếu package lỗi:

```bash
# Đóng Unity trước, sau đó kiểm tra manifest/lock và resolve lại
# Không xóa Library khi chưa thử đóng/mở lại Unity và kiểm tra package.
```

## 5.1 Thêm package mới

Thêm package mới thông qua **Window ▸ Package Manager** hoặc sửa trực tiếp `Packages/manifest.json`. Lưu ý:

- Luôn commit cả `manifest.json` và `packages-lock.json` để cả nhóm dùng đúng version.
- Package ngoài (Git URL) khai báo trong `manifest.json`; plugin/asset mua hoặc tải tay đặt trong `Assets/ThirdParty/<TenNhaCungCap>/`.
- Package là `com.unity.*` nằm trong Package Manager; package tùy chỉnh đặt trong `Assets/ThirdParty/`.
- Không thêm package chỉ để dùng một hàm nhỏ; ưu tiên BCL và code hiện có.

Chỉ xóa `Library/` (thư mục sinh tự động) khi cache hỏng và đã thử cách nhẹ hơn; lần import sau sẽ lâu hơn.

## 6. Chạy và kiểm tra trong Editor

- Mở scene: `Assets/_Project/Scenes/SampleScene.unity`.
- Chạy game: nút Play.
- Chạy test: **Window ▸ General ▸ Test Runner**.
  - EditMode: unit test logic/Core.
  - PlayMode: test scene, prefab, MonoBehaviour.
- Kiểm tra Console: không có error, không có `Missing` reference.
- Kiểm tra Game view ở `1920x1080`; kiểm tra thêm tỉ lệ WebGL `960x600` nếu có UI.

Chi tiết test xem [`testing.md`](testing.md).

## 7. Build

### Build local

1. **File ▸ Build Profiles** (Unity 6) hoặc **File ▸ Build Settings**.
2. Chọn platform: Windows/Linux/macOS hoặc WebGL.
3. Chọn scene từ `EditorBuildSettings.asset`.
4. Build ra ngoài project, ví dụ `src/Recreate_The_World/Builds/`.
5. Không commit thư mục `Builds/` hoặc file build.

### Build tự động

- `.github/workflows/cd.yml` build WebGL sau khi CI trên `main` xanh.
- Artifact: `webgl-<short-sha>`, giữ 30 ngày.
- Có thể chạy tay bằng `workflow_dispatch` với ref cụ thể.
- Thiếu Unity license thì CD fail, không được xanh giả.
- Chưa có pipeline build desktop.

Chi tiết CI/CD xem [`docs/ci.md`](../ci.md) và [`docs/cd.md`](../cd.md).

## 8. CI của Unity

Các job liên quan khi diff có file trong `src/Recreate_The_World/{Assets,ProjectSettings,Packages}`:

| Job | Kiểm tra |
|---|---|
| `unity_project` | `.meta`, asmdef, hướng phụ thuộc, namespace, `Game.Core` thuần C# |
| `csharp_format` | CSharpier trên `Assets` |
| `unity_compile` | Compile + EditMode test qua GameCI |

Lưu ý:

- `unity_compile` cần Unity license trong GitHub Secrets.
- Nếu thiếu license, bước test bị skip nhưng job có thể vẫn success; chỉ `unity_project` và `csharp_format` là gate chắc chắn.
- Chưa có PlayMode test trên CI.
- Job `ci_result` là required check duy nhất trên GitHub.

Lệnh local tương ứng:

```bash
npm run check:unity
npm run check:format:unity
npm run format:unity
npm run check:format
```

## 9. Lỗi thường gặp

### Thiếu `.meta` hoặc `.meta` mồ côi

Chạy:

```bash
npm run check:unity
```

- Không xóa `.meta` để Unity tạo lại.
- Nếu file gốc bị xóa, xóa luôn `.meta` tương ứng bằng `git rm`.
- Nếu di chuyển asset, dùng Unity hoặc `git mv` kèm `.meta`.

### Namespace không khớp

`check:unity` báo namespace mong đợi. Sửa namespace theo `rootNamespace` + đường dẫn, bỏ qua `Scripts`. Không dùng file-scoped namespace.

### `Game.Core` báo dùng UnityEngine

Chuyển code dùng engine sang module/UI/World. `Game.Core` chỉ dùng C# thuần và `System.*`.

### Asmdef reference không resolve

- Kiểm tra tên assembly trong asmdef có đúng không.
- Kiểm tra asmdef đích có tồn tại và đã import.
- Không thêm reference module → module/UI/World.
- Mở Unity để resolve lại trước khi commit.

### Material hồng/tím

- Kiểm tra shader có thuộc URP 2D không.
- Kiểm tra `Assets/Settings` và Renderer2D.
- Không sửa file template URP nếu không có yêu cầu.

### Missing reference trong scene/prefab

- Mở object bị lỗi trong Prefab Mode.
- Kiểm tra asset bị xóa/đổi GUID.
- Khôi phục asset/.meta từ git history; không gán lại GUID tùy tiện.

### Unity CI bị skip

Thiếu secret `UNITY_LICENSE`, `UNITY_SERIAL` hoặc cặp `UNITY_EMAIL` + `UNITY_PASSWORD`. Liên hệ owner repo để cấu hình; không tự thêm secret vào file.

### Package hoặc Library lỗi

- Đóng Unity.
- Kiểm tra `manifest.json`, `packages-lock.json` và Console log.
- Mở lại Unity để resolve.
- Chỉ xóa `Library/` khi cache hỏng và đã thử cách nhẹ hơn; đây là thư mục sinh tự động, không commit.

## 10. Không làm

- Không sửa `Assets/Settings/` trừ khi task yêu cầu rõ.
- Không xóa/tạo lại `.meta`.
- Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, `*.csproj`, `*.sln`, `*.slnx`.
- Không commit file build (`*.apk`, `*.aab`, `*.exe`).
- Không dùng `Game.Core` cho code phụ thuộc Unity.
- Không để module tham chiếu module khác/UI/World.
- Không hard-code chỉ số gameplay.
- Không thêm package mà không cập nhật lock file.
- Không tự nâng Unity version.
- Không push trực tiếp `main`/`dev`.

## 11. Lệnh nhanh

```bash
# Chuẩn bị
git lfs install
npm ci
dotnet tool restore

# Kiểm tra
npm run check:unity
npm run check:format:unity
npm run check:format
npm run check:ci

# Format
npm run format:unity

# Git
git switch -c feat/<ten-ngan>
git fetch origin
git rebase origin/dev
npm run check:branch
git lfs ls-files
```

## 12. Liên kết

- Tech stack Unity: [`tech-stack.md`](tech-stack.md)
- Kiến trúc Unity: [`architecture.md`](architecture.md)
- Quy ước code Unity: [`coding-conventions.md`](coding-conventions.md)
- Kiểm thử Unity: [`testing.md`](testing.md)
- Lệnh trong dự án: [`docs/command.md`](../command.md)
- CI: [`docs/ci.md`](../ci.md)
- CD: [`docs/cd.md`](../cd.md)
- Docs Unity: [`docs/unity/`](../../docs/unity/)
  - Kiến trúc: `architecture.md`
  - Quy ước code: `coding-conventions.md`
  - Tech stack: `tech-stack.md`
  - Testing: `testing.md`
  - Workflow: `workflow.md` (tài liệu này)
