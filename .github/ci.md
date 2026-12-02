# CI của repo này làm gì

Tài liệu mô tả chi tiết `.github/workflows/ci.yml`: từng job kiểm tra gì, chạy khi nào, thời gian timeout và artifact sinh ra.

Nguồn luật của dự án vẫn là `AGENTS.md`; bảng tóm tắt ngắn nằm ở `docs/coding-conventions.md` mục 8. File này chỉ giải thích cơ chế của workflow.

## 1. Khi nào CI chạy

| Sự kiện | Điều kiện |
|---|---|
| `pull_request` | `opened`, `edited`, `reopened`, `synchronize` (sửa title cũng chạy lại) |
| `push` | Chỉ nhánh `dev` và `main` |

Cấu hình chung:

- `permissions`: `contents: read`, `checks: write` (để test runner tạo check run), `pull-requests: read`.
- `concurrency`: nhóm `ci-<workflow>-<ref>`, `cancel-in-progress: true` — push mới cùng nhánh sẽ hủy lần chạy cũ.
- Required check trên GitHub: chỉ cần bật job **`CI`** (`ci_result`), không bật từng job con.

## 2. Phân loại thay đổi

Job `changes` phân diff thành 2 nhóm độc lập:

| Nhóm | Phạm vi | Output |
|---|---|---|
| Unity | `src/Recreate_The_World/Assets`, `ProjectSettings`, `Packages` | `unity=true/false` |
| CI/script/tooling | `.github/workflows`, `scripts`, `.husky`, `.config`, `package.json`, `package-lock.json`, `.commitlintrc.cjs`, `.csharpierrc.json`, `.csharpierignore`, `.editorconfig` | `ci=true/false` |

Hệ quả:

- Chỉ sửa tài liệu (`.md`, `.txt`, `docs/`, `README`) → `unity=false`, `ci=false`: chỉ `format_check` chạy.
- Chỉ sửa CI/script/tooling → `ci=true`: chạy `format_check` + `ci_checks`, không chạy job Unity.
- Có sửa Unity → `unity=true`: chạy `format_check` + 3 job Unity.
- Sửa cả hai → chạy cả hai nhánh.

## 3. Bảng tổng hợp

| Job | Tên hiển thị | Chạy khi | Timeout |
|---|---|---|---|
| `commitlint` | Commit message | Luôn chạy | 10 phút |
| `branch_name` | Branch name and PR flow | Chỉ `pull_request` | 5 phút |
| `changes` | Detect changes | Luôn chạy | 5 phút |
| `format_check` | Format and syntax | Luôn chạy (sau commit/branch) | 10 phút |
| `unity_project` | Unity project rules | `unity=true` | 10 phút |
| `csharp_format` | C# format | `unity=true` | 10 phút |
| `ci_checks` | CI and scripts | `ci=true` | 10 phút |
| `unity_compile` | Unity compile and EditMode test | `unity=true` | 45 phút |
| `ci_result` | CI | Luôn chạy (`always()`) | 5 phút |

## 4. Chi tiết từng job

### 4.1 `commitlint` — Commit message

Không có `if`, luôn chạy ở cả PR và push.

Các bước:

1. `actions/checkout` với `fetch-depth: 0` (cần lịch sử để kiểm tra range commit).
2. Setup Node.js 20 + cache npm, chạy `npm ci`.
3. Xác định range commit:
   - PR: `from` = `pull_request.base.sha`, `to` = `pull_request.head.sha`.
   - Push: `from` = `github.event.before`, `to` = `github.sha`.
   - Nếu base rỗng hoặc toàn số `0` (nhánh mới), hoặc base không tồn tại trong clone thì fallback về `HEAD^`.
4. `commitlint --from <from> --to <to>` cho toàn bộ commit trong range.
5. Chỉ khi `pull_request`: kiểm tra thêm **PR title** bằng `commitlint`.

Fail khi: commit hoặc PR title không theo Conventional Commits (`<type>(scope): mô tả`). Log commitlint được đưa vào Step Summary.

### 4.2 `branch_name` — Branch name and PR flow

Chỉ chạy khi `github.event_name == 'pull_request'`. Khi push trực tiếp lên `dev`/`main`, job này bị **skip** và gate coi skip là hợp lệ.

Các bước:

1. `scripts/check-branch-name.sh "${{ github.head_ref }}"` — khớp regex nhánh:
   `main`, `dev`, `release/x.y.z`, `<type>/<ten>`, `dependabot/*`, `renovate/*`.
2. Kiểm tra luồng PR:
   - Vào `main`: chỉ chấp nhận `head` là `dev`.
   - Vào `dev`: chặn `head` là `main`.
   - Vào `release/*`: chặn `head` là `main`.
   - Đích khác: fail.

Fail khi: tên nhánh sai quy ước hoặc PR sai luồng.

### 4.3 `changes` — Detect changes

Luôn chạy. Quyết định job Unity và job CI/script có chạy hay không.

Cách tính:

1. Lấy `BASE_SHA` (`pull_request.base.sha` hoặc `github.event.before`), fallback `HEAD^` nếu rỗng/`0`/không tồn tại.
2. `MERGE_BASE = git merge-base BASE_SHA HEAD_SHA` (fallback `BASE_SHA`).
3. Chạy `git diff --name-only MERGE_BASE HEAD_SHA` hai lần, mỗi lần giới hạn path:
   - Unity: `src/Recreate_The_World/{Assets,ProjectSettings,Packages}`
   - CI/script/tooling: các path ở mục 2.
4. Ghi output `unity=true|false`, `ci=true|false` và in danh sách file của từng nhóm vào Step Summary.

### 4.4 `format_check` — Format and syntax

Chạy `scripts/check-format.sh`, không phụ thuộc loại thay đổi. Chỉ skip khi `commitlint` fail hoặc `branch_name` fail.

Áp dụng cho file text mà git track hoặc file mới chưa add (theo `.gitignore`), gồm `*.cs`, `*.asmdef`, `*.json`, `*.yml`, `*.yaml`, `*.md`, `*.sh`, `*.cjs`, `*.mjs`, `*.js`, `*.ts`, `*.tsx`.

Kiểm tra:

- Có newline ở cuối file.
- Chỉ dùng LF, không CRLF.
- Là UTF-8 hợp lệ.
- Không có khoảng trắng cuối dòng (trừ `*.md`).
- Không dùng tab để thụt lề.
- `*.json` và `*.asmdef` parse được bằng Node.
- `*.yml`/`*.yaml` parse được bằng Ruby.

Artifact: `format-log` (chỉ upload khi fail).

### 4.5 `unity_project` — Unity project rules

Chạy `scripts/check-unity-project.sh` trên `src/Recreate_The_World`, chỉ khi `unity=true`.

Kiểm tra:

1. Mỗi file/folder trong `Assets/` có `.meta` tương ứng, và không có `.meta` mồ côi.
2. Asmdef:
   - Reference dạng `GUID:` phải trỏ tới asmdef có thật trong project.
   - Assembly production không được tham chiếu assembly test (`*Test`, `*Tests`).
   - `Game.Core` (ở `_Project/Core`) không được tham chiếu assembly khác và phải có `"noEngineReferences": true`.
   - Module `Game.Modules.*` không được tham chiếu trực tiếp module khác (contract dùng chung đặt trong `Game.Core`), cũng không được tham chiếu `Game.UI`/`Game.World`.
3. Namespace:
   - Mỗi file `.cs` phải có block namespace (không dùng file-scoped `namespace X;` vì Unity 6 là C# 9).
   - Namespace phải bằng `rootNamespace` của asmdef gần nhất + các segment thư mục con (bỏ qua thư mục `Scripts`). Ví dụ `Modules/Enemy/Slime/Scripts` → `Game.Modules.Enemy.Slime`.
   - Script nằm ngoài thư mục có asmdef bị báo lỗi.
   - Bỏ qua code bên thứ ba trong `Assets/{ThirdParty,Plugins,Settings}`.
4. `Game.Core` không được xuất hiện `UnityEngine`/`UnityEditor` trong file `.cs`.
5. Không track `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, `*.csproj`, `*.sln`, `*.slnx`.

Artifact: `unity-project-log` (chỉ upload khi fail).

### 4.6 `csharp_format` — C# format

Chỉ khi `unity=true`.

1. Setup .NET SDK 8.
2. `dotnet tool restore` (tool khai báo trong `.config/dotnet-tools.json`).
3. `scripts/check-csharp-format.sh` chạy `dotnet csharpier --check src/Recreate_The_World/Assets --no-cache`.

Fail khi có file `.cs` chưa format. Cách sửa: `npm run format:csharp`.

Artifact: `csharp-format-log` (chỉ upload khi fail).

### 4.7 `ci_checks` — CI and scripts

Chỉ khi `ci=true`. Chạy `scripts/check-ci-scripts.sh`:

1. `bash -n` cho mọi file shell: `scripts/*.sh`, `.husky/commit-msg`, `.husky/pre-push`, `.husky/pre-commit` (nếu có).
2. ShellCheck với `--severity=error`:
   - `scripts/*.sh` dùng shebang của file.
   - Hook `.husky/*` không có shebang nên chạy với `-s sh`.
3. `node --check` cho mọi file `*.js`, `*.cjs`, `*.mjs` mà git track (ví dụ `.commitlintrc.cjs`).
4. Parse `*.yml`/`*.yaml` trong `.github/workflows` bằng Ruby.

Lưu ý:

- Runner GitHub đã cài sẵn `shellcheck`; máy local có thể không có, khi đó script chỉ cảnh báo và bỏ qua bước đó.
- Job này kiểm tra **cú pháp và lỗi ShellCheck nghiêm trọng**, không kiểm tra logic workflow (không dùng `actionlint`).

Artifact: `ci-scripts-log` (chỉ upload khi fail).

### 4.8 `unity_compile` — Unity compile and EditMode test

Chỉ khi `unity=true`. Đây là job duy nhất cần Unity license và Docker image.

Các bước:

1. `actions/checkout` với `lfs: true`, `fetch-depth: 1`.
2. **Check Unity license** — output `ready=true` nếu có một trong:
   - `UNITY_LICENSE`, hoặc
   - `UNITY_SERIAL`, hoặc
   - đồng thời `UNITY_EMAIL` + `UNITY_PASSWORD`.
   Nếu không có: ghi warning + Step Summary, `ready=false`.
3. **Cache Unity Library** — chỉ chạy khi `ready == 'true'`, dùng `actions/cache@v4`:
   - `path: src/Recreate_The_World/Library`
   - `key: Library-<os>-<hash ProjectVersion.txt>-<hash manifest.json + packages-lock.json>`
   - `restore-keys: Library-<os>-<hash ProjectVersion.txt>-` để dùng lại cache gần nhất khi vừa đổi package.
   - Cache hit: tải `Library/` có sẵn, bỏ qua import asset và tải package. Cache miss: Unity import lại, cuối job tự lưu cache mới nếu job thành công.
4. `docker pull unityci/editor:ubuntu-6000.3.29f1-linux-il2cpp-4` (bước này chạy kể cả khi thiếu license).
5. `game-ci/unity-test-runner@v4` — chỉ chạy khi `ready == 'true'`:
   - `unityVersion: 6000.3.29f1`
   - `projectPath: src/Recreate_The_World`
   - `testMode: editmode` (compile toàn project + chạy EditMode test)
   - `artifactsPath: artifacts/editmode`
   - `containerRegistryImageVersion: 4`
   - `checkName: Unity EditMode` (tạo GitHub check run)
6. Upload artifact `unity-editmode-results` (thư mục `artifacts/`) khi `always()` và có license.

Fail khi: compile lỗi hoặc test fail. Với CLI mới, job còn fail nếu Unity thoát code 0 nhưng không ghi file kết quả test (test không thực sự chạy).

Lưu ý quan trọng: nếu thiếu license, bước test bị **skip** nhưng job vẫn **success**, nên gate vẫn xanh. Muốn CI thực sự chặn lỗi compile thì phải cấu hình secret license.

### 4.9 `ci_result` — Gate

Luôn chạy (`if: always()`), phụ thuộc tất cả job trên. Không kiểm tra code, chỉ tổng hợp kết quả.

Bảng giá trị được chấp nhận:

| Job | Kết quả hợp lệ |
|---|---|
| `commitlint` | `success` |
| `branch_name` | `success` hoặc `skipped` (push trực tiếp) |
| `changes` | `success` |
| `format_check` | `success` |
| `unity_project` | `success` hoặc `skipped` |
| `csharp_format` | `success` hoặc `skipped` |
| `ci_checks` | `success` hoặc `skipped` |
| `unity_compile` | `success` hoặc `skipped` |

Quy tắc bổ sung:

- Nếu `changes.outputs.unity == 'true'`: `unity_project`, `csharp_format`, `unity_compile` bắt buộc `success`.
- Nếu `changes.outputs.ci == 'true'`: `ci_checks` bắt buộc `success`.

Kết quả từng job cũng được in thành bảng trong Step Summary.

## 5. Sơ đồ phụ thuộc

```mermaid
flowchart TD
    P[PR hoặc push dev/main] --> commitlint
    P --> branch_name
    P --> changes
    commitlint --> cd{commit + branch pass}
    branch_name --> cd
    cd --> format_check
    changes --> gate{Loại thay đổi}
    cd --> gate
    gate -->|unity=true| unity_project
    gate -->|unity=true| csharp_format
    gate -->|unity=true| unity_compile
    gate -->|ci=true| ci_checks
    gate -->|unity=false và ci=false| skip[Không chạy job Unity/CI]
    format_check --> ci_result
    unity_project --> ci_result
    csharp_format --> ci_result
    unity_compile --> ci_result
    ci_checks --> ci_result
    skip --> ci_result
    commitlint --> ci_result
    branch_name --> ci_result
    changes --> ci_result
```

Điều kiện chính xác:

```text
# format_check
always()
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# unity_project, csharp_format, unity_compile
always()
&& needs.changes.outputs.unity == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# ci_checks
always()
&& needs.changes.outputs.ci == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')
```

## 6. Chạy kiểm tra ở local

| Lệnh | Tương ứng job |
|---|---|
| `npm run check:branch` | `branch_name` |
| `npm run check:format` | `format_check` |
| `npm run check:unity` | `unity_project` |
| `npm run check:csharp` | `csharp_format` |
| `npm run check:ci` | `ci_checks` |
| `npm run format:csharp` | Sửa format C# (không phải kiểm tra) |
| `echo "feat(x): mo ta" \| npx commitlint` | `commitlint` (một message) |

`check:ci` cần `node`; `shellcheck` là tùy chọn (thiếu thì chỉ cảnh báo). `check:csharp` cần .NET SDK 8.

Compile + EditMode test cần Unity Editor hoặc Docker, không chạy được chỉ bằng lệnh Node. Trên máy có Unity, mở project `src/Recreate_The_World` và chạy Test Runner (EditMode).

## 7. Phạm vi hiện tại

CI hiện **chưa** làm những việc sau:

- Chưa chạy PlayMode test (chỉ EditMode).
- CI chưa build thử game; việc build WebGL nằm ở `cd.yml`, chỉ chạy sau khi merge vào `main`.
- Đã cache `Library/` theo `ProjectVersion.txt` + `manifest.json` + `packages-lock.json`; lần đầu hoặc khi đổi package vẫn phải import lại một lần.
- Chưa kiểm tra scene/prefab có `Missing` reference.
- Chưa gate coverage (report chỉ nằm trong artifact).
- `ci_checks` chưa dùng `actionlint`, chưa kiểm tra tính đúng đắn của expression/logic workflow.
- Chưa có file test nào trong `Assets/Tests/EditMode` và `Assets/Tests/PlayMode`, nên phần "test" hiện chủ yếu là compile.

Kế hoạch mở rộng được ghi ở `docs/tech-stack.md` mục 4 (`unity-build-playmode.yml`, `web-ci.yml`, `web-cd.yml`).

## 8. CD (`cd.yml`)

CD chỉ chạy **sau khi merge vào `main`**, không chạy trên PR (PR chưa merge, không có secrets, chưa phải bản phát hành).

### 8.1 Khi nào CD chạy

| Sự kiện | Điều kiện |
|---|---|
| `workflow_run` của `CI` | `types: [completed]`, `branches: [main]`, và chỉ build khi `conclusion == 'success'`, `event == 'push'`, `head_branch == 'main'` |
| `workflow_dispatch` | Chạy tay, nhập `ref` (branch/tag/SHA, mặc định `main`) |

CI đỏ thì job build bị **skip**, không có artifact. CD không chạy lại test: CI đã làm việc đó trên đúng commit `head_sha` của lần CI vừa xong.

### 8.2 Các bước

1. `actions/checkout` với `ref = workflow_run.head_sha` (hoặc `inputs.ref`), `lfs: true`, `fetch-depth: 0` (cần tag cho versioning).
2. Tính `short_sha`/`full_sha`, đặt tên artifact `webgl-<short_sha>`.
3. **Check Unity license** — thiếu license thì **fail** (không xanh giả), kèm hướng dẫn thêm secrets.
4. Cache `Library/` theo OS + `WebGL` + `ProjectVersion.txt` + `manifest.json`/`packages-lock.json`.
5. `game-ci/unity-builder@v4`: `targetPlatform: WebGL`, `projectPath: src/Recreate_The_World`, `buildsPath: src/Recreate_The_World/Builds`, `versioning: Semantic`.
6. Upload artifact `webgl-<sha>` từ `src/Recreate_The_World/Builds/WebGL`, giữ 30 ngày, `if-no-files-found: error`.
7. Ghi Step Summary: version, commit, trigger, tên artifact.

Output của build nằm trong `Builds/` (đã ignore ở `.gitignore` gốc) — **không commit**.

### 8.3 Cần cấu hình

Secrets (Settings ▸ Secrets and variables ▸ Actions): `UNITY_LICENSE` + `UNITY_EMAIL` + `UNITY_PASSWORD`, hoặc `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD`.

Không cần bật CD làm required check: CD là bước phát hành, không phải điều kiện merge.

### 8.4 Chưa làm

- Chưa tạo GitHub Release/tag tự động; artifact tải ở tab Actions. Có thể thêm `gh release create` khi chốt quy ước version.
- Chưa deploy web (`web-cd.yml` vẫn là dự kiến).
- Chưa build Windows/Linux; mở rộng bằng matrix `targetPlatform` nếu cần.
