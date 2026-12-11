# CI của repo này làm gì

Tài liệu mô tả chi tiết `.github/workflows/ci.yml`: từng job kiểm tra gì, chạy khi nào, thời gian timeout và artifact sinh ra. Phần build phát hành sau khi merge vào `main` nằm ở `cd.md`.

File này chỉ giải thích cơ chế của workflow.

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

Job `changes` phân diff thành 8 nhóm độc lập:

| Nhóm | Phạm vi | Output |
|---|---|---|
| Unity | `src/Recreate_The_World/Assets`, `ProjectSettings`, `Packages` | `unity=true/false` |
| CI/script/tooling | `.github/workflows`, `scripts`, `.husky`, `.config`, `package.json`, `package-lock.json`, `.commitlintrc.cjs`, `.csharpierrc.json`, `.csharpierignore`, `.editorconfig` | `ci=true/false` |
| API contract | `api-contract` | `contract=true/false` |
| API | `src/RecreateTheWorld.Api` | `api=true/false` |
| API Tests | `src/RecreateTheWorld.Api.Tests` | `api_tests=true/false` |
| DB migration | `src/RecreateTheWorld.Api/Core/Persistence/Database/migrations`, `src/RecreateTheWorld.Api/Core/Persistence/Database/flyway.toml`, `scripts/db-flyway.mjs` | `db=true/false` |
| Web user | `src/recreate_the_world_user_web` | `web_user=true/false` |
| Web admin | `src/recreate_the_world_admin_web` | `web_admin=true/false` |

Hệ quả:

- Chỉ sửa tài liệu (`.md`, `.txt`, `docs/`, `README`) → `unity=false`, `ci=false`, `contract=false`, `api=false`, `api_tests=false`, `db=false`, `web_user=false`, `web_admin=false`: chỉ `format_check` chạy.
- Chỉ sửa CI/script/tooling → `ci=true`: chạy `format_check` + `ci_checks`, không chạy job Unity/API/DB/web.
- Chỉ sửa API contract (`api-contract`) → `contract=true`, `api=false`: chỉ chạy `api_contract` (export + lint + kiểm tra snapshot `openapi.json`), không chạy `api_format`/`api_build_and_test`.
- Sửa API code (`src/RecreateTheWorld.Api`) → `api=true`: chạy song song `api_format` và `api_contract`, sau đó tuần tự chạy `api_build_and_test` (build API + chạy `dotnet test` từ `RecreateTheWorld.Api.Tests`).
- Chỉ sửa project test (`src/RecreateTheWorld.Api.Tests`, mà API không đổi) → `api_tests=true`, `api=false`: chạy `api_tests_check` (check format + chạy `dotnet test` cho `RecreateTheWorld.Api.Tests`).
- Sửa migration Flyway / config Flyway / script DB → `db=true`: chạy `db_migration` (PostgreSQL sạch + `npm run db:migrate` + `npm run db:validate`). Nếu thay đổi nằm trong `src/RecreateTheWorld.Api` thì các job API liên quan cũng có thể chạy theo rule `api`.
- Có sửa Unity → `unity=true`: chạy song song `unity_project` và `csharp_format`, sau đó tuần tự chạy `unity_compile`.
- Sửa web user (`src/recreate_the_world_user_web`) → `web_user=true`: chạy `web_user_check` (Prettier check + lint + test + build).
- Sửa web admin (`src/recreate_the_world_admin_web`) → `web_admin=true`: chạy `web_admin_check` (Prettier check + lint + test + build).
- Sửa nhiều nhóm → các nhánh không liên quan chạy song song với nhau.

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
| `api_format` | API format | `api=true` | 10 phút |
| `api_contract` | OpenAPI contract | `contract=true` hoặc `api=true` | 15 phút |
| `api_build_and_test` | API build and test | `api=true` (sau `api_format` + `api_contract`) | 15 phút |
| `api_tests_check` | API test project format and test | `api_tests=true` và `api!=true` | 15 phút |
| `db_migration` | DB migration | `db=true` (sau `format_check`) | 10 phút |
| `web_user_check` | Web user format, lint, test and build | `web_user=true` | 15 phút |
| `web_admin_check` | Web admin format, lint, test and build | `web_admin=true` | 15 phút |
| `unity_compile` | Unity compile and EditMode test | `unity=true` (sau `unity_project` + `csharp_format`) | 45 phút |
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

1. `scripts/check-branch-name.mjs "${{ github.head_ref }}"` — khớp regex nhánh:
   `main`, `dev`, `release/x.y.z`, `<type>/<ten>`, `dependabot/*`, `renovate/*`.
2. Kiểm tra luồng PR:
   - Vào `main`: chỉ chấp nhận `head` là `dev`.
   - Vào `dev`: chặn `head` là `main`.
   - Vào `release/*`: chặn `head` là `main`.
   - Đích khác: fail.

Fail khi: tên nhánh sai quy ước hoặc PR sai luồng.

### 4.3 `changes` — Detect changes

Luôn chạy. Quyết định job Unity, job CI/script, job API, job DB migration và job web có chạy hay không.

Cách tính:

1. Lấy `BASE_SHA` (`pull_request.base.sha` hoặc `github.event.before`), fallback `HEAD^` nếu rỗng/`0`/không tồn tại.
2. `MERGE_BASE = git merge-base BASE_SHA HEAD_SHA` (fallback `BASE_SHA`).
3. Chạy `git diff --name-only MERGE_BASE HEAD_SHA` cho từng nhóm, mỗi lần giới hạn path:
   - Unity: `src/Recreate_The_World/{Assets,ProjectSettings,Packages}`
   - CI/script/tooling: các path ở mục 2.
   - API contract: `api-contract`.
   - API: `src/RecreateTheWorld.Api`.
   - API Tests: `src/RecreateTheWorld.Api.Tests`.
   - DB migration: `src/RecreateTheWorld.Api/Core/Persistence/Database/migrations`, `src/RecreateTheWorld.Api/Core/Persistence/Database/flyway.toml`, `scripts/db-flyway.mjs`.
   - Web user: `src/recreate_the_world_user_web`.
   - Web admin: `src/recreate_the_world_admin_web`.
4. Ghi output `unity=true|false`, `ci=true|false`, `contract=true|false`, `api=true|false`, `api_tests=true|false`, `db=true|false`, `web_user=true|false`, `web_admin=true|false` và in danh sách file của từng nhóm vào Step Summary.

### 4.4 `format_check` — Format and syntax

Chạy `scripts/check-format.mjs`, không phụ thuộc loại thay đổi. Chỉ skip khi `commitlint` fail hoặc `branch_name` fail.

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

Chạy `scripts/check-unity-project.mjs` trên `src/Recreate_The_World`, chỉ khi `unity=true`.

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
3. `scripts/check-csharp-format.mjs` chạy `dotnet csharpier --check src/Recreate_The_World/Assets --no-cache`.

Fail khi có file `.cs` chưa format. Cách sửa: `npm run format:csharp`.

Artifact: `csharp-format-log` (chỉ upload khi fail).

### 4.7 `ci_checks` — CI and scripts

Chỉ khi `ci=true`. Chạy `scripts/check-ci-scripts.mjs` (Node.js, chạy được trên Windows/macOS/Linux):

1. `bash -n` cho hook `.husky/commit-msg`, `.husky/pre-push`, `.husky/pre-commit` (nếu có) và mọi `scripts/*.sh` còn lại. Chỉ chạy khi tìm thấy `bash`; thiếu thì cảnh báo và bỏ qua.
2. ShellCheck với `--severity=error` cho các file shell ở trên (hook `.husky/*` chạy với `-s sh`).
3. `node --check` cho mọi file `*.js`, `*.cjs`, `*.mjs` (đã track hoặc mới tạo), gồm `.commitlintrc.cjs` và `scripts/*.mjs`.
4. Parse `*.yml`/`*.yaml` trong `.github/workflows` bằng Ruby nếu có.

Lưu ý:

- Runner GitHub đã cài sẵn `bash`, `shellcheck` và Ruby; máy local thiếu thì script chỉ cảnh báo và bỏ qua bước tương ứng.
- Job này kiểm tra **cú pháp và lỗi ShellCheck nghiêm trọng**, không kiểm tra logic workflow (không dùng `actionlint`).

Artifact: `ci-scripts-log` (chỉ upload khi fail).

### 4.8 `api_format` — API format

Chạy khi `api=true` (chỉ khi có thay đổi code API; song song với `api_contract`).

1. Setup .NET SDK 8 và `dotnet restore src/RecreateTheWorld.Api`.
2. `dotnet format src/RecreateTheWorld.Api --verify-no-changes --no-restore`.

Artifact: `api-format-log` (chỉ upload khi fail).

### 4.9 `api_contract` — OpenAPI contract (code-first)

Chạy khi `contract=true` hoặc `api=true`. Swashbuckle sinh OpenAPI từ code C#, export thành `api-contract/openapi.json`, rồi Redocly lint snapshot đó.

Các bước:

1. Setup Node.js 20 + cache npm.
2. `npm ci`.
3. Setup .NET SDK 8.
4. `dotnet tool restore` (Swashbuckle CLI + CSharpier).
5. `npm run check:api` — build API, export `api-contract/openapi.json`, rồi `redocly lint` với `api-contract/redocly.yaml`.
6. `git diff --exit-code -- api-contract/openapi.json` — fail nếu snapshot commit chưa được cập nhật.

Fail khi build API lỗi, export lỗi, spec không hợp lệ/vi phạm rule lint, hoặc snapshot lỗi thời so với code. Job này là **lint tài liệu sinh từ code**; chưa so response thật của backend với spec (contract test sẽ bổ sung sau). Với case chỉ sửa `api-contract`, job vẫn build/export từ code API để xác minh snapshot, nhưng không chạy `api_format`/`api_build_and_test`.

Artifact: `api-contract-log` (chỉ upload khi fail).

### 4.10 `api_build_and_test` — API build and test

Chạy tuần tự sau khi `api_format` và `api_contract` pass (khi `api=true`).

1. Setup .NET SDK 8 và `dotnet restore src/RecreateTheWorld.Api.Tests`.
2. Build API: `dotnet build src/RecreateTheWorld.Api --no-restore -c Release`.
3. Chạy test từ project test: `dotnet test src/RecreateTheWorld.Api.Tests --no-restore -c Release`.

Artifact: `api-build-test-log` (chỉ upload khi fail).

### 4.11 `api_tests_check` — API test project format and test

Chỉ chạy khi `api_tests=true` và `api!=true` (chỉ sửa project test, không sửa code API).

1. Setup .NET SDK 8 và `dotnet restore src/RecreateTheWorld.Api.Tests`.
2. Check format: `dotnet format src/RecreateTheWorld.Api.Tests --verify-no-changes --no-restore`.
3. Chạy test: `dotnet test src/RecreateTheWorld.Api.Tests --no-restore -c Release`.

Artifact: `api-tests-check-log` (chỉ upload khi fail).

### 4.12 `db_migration` — DB migration

Chạy khi `db=true` (có thay đổi migration Flyway, `flyway.toml` hoặc `scripts/db-flyway.mjs`).

Job chạy với PostgreSQL service container sạch (`postgres:16-alpine`, healthcheck `pg_isready`) và biến môi trường test (`POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_DB`, `POSTGRES_PORT`).

Các bước:

1. Setup Node.js 20.
2. Chạy `npm run db:migrate` (Flyway qua Docker) để áp toàn bộ migration lên database rỗng.
3. Chạy `npm run db:validate` để kiểm tra trạng thái/checksum migration sau khi apply.

Fail khi migration SQL lỗi, sai thứ tự/version, thiếu dependency, hoặc Flyway validate không pass.

Artifact: `db-migration-log` (chỉ upload khi fail).

### 4.13 `web_user_check` — Web user format, lint, test and build

Chỉ khi `web_user=true`.

Các bước:

1. Setup Node.js 22 với cache npm theo `src/recreate_the_world_user_web/package-lock.json`.
2. `npm ci` trong `src/recreate_the_world_user_web`.
3. `npm run check:format` (Prettier check).
4. `npm run lint` (ESLint).
5. `npm run build` (Next.js build, gồm typecheck).

Fail khi có lỗi format, lint hoặc build/typecheck. Job này không phụ thuộc root `npm ci`; dùng dependency của chính project web.

Artifact: `web-user-check-log` (chỉ upload khi fail).

### 4.14 `web_admin_check` — Web admin format, lint, test and build

Chỉ khi `web_admin=true`.

Các bước:

1. Setup Node.js 22 với cache npm theo `src/recreate_the_world_admin_web/package-lock.json`.
2. `npm ci` trong `src/recreate_the_world_admin_web`.
3. `npm run check:format` (Prettier check).
4. `npm run lint` (ESLint).
5. `npm run build` (Next.js build, gồm typecheck).

Fail khi có lỗi format, lint hoặc build/typecheck. Job này không phụ thuộc root `npm ci`; dùng dependency của chính project web.

Artifact: `web-admin-check-log` (chỉ upload khi fail).

### 4.15 `unity_compile` — Unity compile and EditMode test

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

### 4.16 `ci_result` — Gate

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
| `api_format` | `success` hoặc `skipped` |
| `api_contract` | `success` hoặc `skipped` |
| `api_build_and_test` | `success` hoặc `skipped` |
| `api_tests_check` | `success` hoặc `skipped` |
| `db_migration` | `success` hoặc `skipped` |
| `web_user_check` | `success` hoặc `skipped` |
| `web_admin_check` | `success` hoặc `skipped` |
| `unity_compile` | `success` hoặc `skipped` |

Quy tắc bổ sung:

- Nếu `changes.outputs.unity == 'true'`: `unity_project`, `csharp_format`, `unity_compile` bắt buộc `success`.
- Nếu `changes.outputs.ci == 'true'`: `ci_checks` bắt buộc `success`.
- Nếu `changes.outputs.api == 'true'`: `api_format`, `api_contract`, `api_build_and_test` bắt buộc `success`.
- Nếu `changes.outputs.contract == 'true'` và `changes.outputs.api != 'true'`: `api_contract` bắt buộc `success`.
- Nếu `changes.outputs.api_tests == 'true'` và `changes.outputs.api != 'true'`: `api_tests_check` bắt buộc `success`.
- Nếu `changes.outputs.db == 'true'`: `db_migration` bắt buộc `success`.
- Nếu `changes.outputs.web_user == 'true'`: `web_user_check` bắt buộc `success`.
- Nếu `changes.outputs.web_admin == 'true'`: `web_admin_check` bắt buộc `success`.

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
    gate -->|ci=true| ci_checks
    gate -->|contract=true hoặc api=true| api_contract
    gate -->|api=true| api_format
    gate -->|api=true| api_build_and_test
    gate -->|api_tests=true và api!=true| api_tests_check
    format_check -->|db=true| db_migration
    gate -->|web_user=true| web_user_check
    gate -->|web_admin=true| web_admin_check
    gate -->|không có thay đổi liên quan| skip[Không chạy job theo nhóm]
    unity_project --> unity_compile
    csharp_format --> unity_compile
    api_format --> api_build_and_test
    api_contract --> api_build_and_test
    format_check --> ci_result
    unity_project --> ci_result
    csharp_format --> ci_result
    unity_compile --> ci_result
    ci_checks --> ci_result
    api_format --> ci_result
    api_contract --> ci_result
    api_build_and_test --> ci_result
    api_tests_check --> ci_result
    db_migration --> ci_result
    web_user_check --> ci_result
    web_admin_check --> ci_result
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

# unity_project, csharp_format
always()
&& needs.changes.outputs.unity == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# unity_compile
always()
&& needs.changes.outputs.unity == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')
&& needs.unity_project.result == 'success'
&& needs.csharp_format.result == 'success'

# ci_checks
always()
&& needs.changes.outputs.ci == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# api_format
always()
&& needs.changes.outputs.api == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# api_contract
always()
&& (needs.changes.outputs.contract == 'true' || needs.changes.outputs.api == 'true')
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# api_build_and_test
always()
&& needs.changes.outputs.api == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')
&& needs.api_format.result == 'success'
&& needs.api_contract.result == 'success'

# api_tests_check
always()
&& needs.changes.outputs.api_tests == 'true'
&& needs.changes.outputs.api != 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# db_migration
always()
&& needs.changes.outputs.db == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')
&& needs.format_check.result == 'success'

# web_user_check
always()
&& needs.changes.outputs.web_user == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')

# web_admin_check
always()
&& needs.changes.outputs.web_admin == 'true'
&& needs.commitlint.result == 'success'
&& (needs.branch_name.result == 'success' || needs.branch_name.result == 'skipped')
```

## 6. Chạy kiểm tra ở local

| Lệnh | Tương ứng job / mục đích |
|---|---|
| `npm run check:branch` | `branch_name` |
| `npm run check:format` | `format_check` (format/cú pháp text chung) |
| `npm run check:unity` | `unity_project` |
| `npm run check:format:unity` | `csharp_format` (C# Unity, CSharpier) |
| `npm run check:format:api` | Check format C# API (`dotnet format`) |
| `npm run check:format:api-tests` | Check format C# API tests (`dotnet format`) |
| `npm run check:format:web` | Check format web bằng Prettier (phần format của job web) |
| `npm run check:format:all` | Check format toàn bộ (text chung + C# + web) |
| `npm run check:web:lint` | Lint 2 web project (phần lint của job web) |
| `npm run check:web:test` | Chạy test 2 web project (phần test của job web) |
| `npm run check:web:build` | Build 2 web project (phần build/typecheck của job web) |
| `npm run check:web` | Lint + test + build 2 web project |
| `npm run check:ci` | `ci_checks` |
| `npm run check:api` | `api_contract` |
| `npm run format:unity` | Sửa format C# Unity |
| `npm run format:api` | Sửa format C# API |
| `npm run format:api-tests` | Sửa format C# API tests |
| `npm run format:web` | Sửa format web bằng Prettier |
| `npm run format:all` | Sửa format toàn bộ (C# + web) |
| `echo "feat(x): mo ta" \| npx commitlint` | `commitlint` (một message) |

Các script kiểm tra là Node.js nên chạy được trên Windows/macOS/Linux, không cần Git Bash. `check:ci` cần `node`; `bash`, `shellcheck` và Ruby là tùy chọn (thiếu thì chỉ cảnh báo). `check:format:unity` cần .NET SDK 8. `check:format:api` / `check:format:api-tests` cần .NET SDK 8. `check:api` cần .NET SDK 8 và `dotnet tool restore` (Swashbuckle CLI). Job web dùng dependency trong từng project web (`npm ci` tại `src/recreate_the_world_user_web` hoặc `src/recreate_the_world_admin_web`).

Alias tương thích: `npm run check:csharp` = `npm run check:format:unity`.

Compile + EditMode test cần Unity Editor hoặc Docker, không chạy được chỉ bằng lệnh Node. Trên máy có Unity, mở project `src/Recreate_The_World` và chạy Test Runner (EditMode).

## 7. Phạm vi hiện tại

CI hiện **chưa** làm những việc sau:

- Chưa chạy PlayMode test (chỉ EditMode).
- CI chưa build thử game; việc build WebGL nằm ở `cd.yml`, chỉ chạy sau khi merge vào `main` (xem `cd.md`).
- Đã cache `Library/` theo `ProjectVersion.txt` + `manifest.json` + `packages-lock.json`; lần đầu hoặc khi đổi package vẫn phải import lại một lần.
- Chưa kiểm tra scene/prefab có `Missing` reference.
- Chưa gate coverage (report chỉ nằm trong artifact).
- `ci_checks` chưa dùng `actionlint`, chưa kiểm tra tính đúng đắn của expression/logic workflow.
- `api_contract` mới là lint tĩnh OpenAPI, chưa có contract test động (so response thật của backend với spec).
- Chưa có file test nào trong `Assets/Tests/EditMode` và `Assets/Tests/PlayMode`, nên phần "test" hiện chủ yếu là compile.

Kế hoạch mở rộng có thể bổ sung thêm `unity-build-playmode.yml` khi cần.
