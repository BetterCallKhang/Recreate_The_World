# Contributing

Quy trình đóng góp cho repo `Recreate_The_World`.

Tóm tắt; chi tiết trong [`docs/coding-conventions.md`](docs/coding-conventions.md).

## Quy trình đóng góp

1. Cập nhật `dev`, tạo nhánh đúng quy ước:

   ```bash
   git switch dev && git pull
   git switch -c feat/<ten-ngan>
   ```

2. Commit theo **Conventional Commits**:

   ```text
   <type>(<scope>): <mô tả ngắn>
   ```

   Type hợp lệ: `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `chore`, `build`, `ci`, `revert`.

3. Rebase lên `dev` mới nhất trước khi mở PR:

   ```bash
   git fetch origin
   git rebase origin/dev
   git push --force-with-lease
   ```

   Không merge `dev` vào nhánh feature, không tạo merge commit.

4. Push nhánh, mở **Pull Request** vào `dev`

5. Chờ CI xanh (`.github/workflows/ci.yml`) và review

6. **Rebase and merge** vào `dev`, xóa nhánh sau khi merge

7. Khi `dev` ổn định: mở **promotion PR** `dev` → `main`, title `chore(release): promote dev to main`, rebase-merge để `main` fast-forward

```text
feat/*  fix/*  docs/* ... ──PR──► dev ──PR──► main
```

Quy tắc cứng:

- **Không push trực tiếp `main` hoặc `dev`** — mọi thay đổi qua PR
- **Nhánh cá nhân chỉ PR vào `dev`**; chỉ `dev` được PR vào `main`
- **Không dùng merge commit hay squash merge** — chỉ rebase
- Force push chỉ với `--force-with-lease`, chỉ trên nhánh cá nhân
- Tên nhánh: `main`, `dev`, `release/x.y.z`, hoặc `<type>/<ten-ngan>` (chữ thường, `-`/`.`/`_`)
- **Luôn commit `.meta`** đi cùng asset; không xóa/tạo lại `.meta`
- Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, `*.csproj`, `*.sln`

## Kiểm tra biên dịch để pass CI

Trước khi mở PR và trước khi merge, cần đảm bảo các job kiểm tra biên dịch/test pass để job `CI` xanh:

1. **Biên dịch Unity**: không lỗi compile trong Unity Editor (Console sạch). CI job `unity_compile` (GameCI) chạy tự động khi có thay đổi Unity + commit/branch pass.
2. **Local**: chạy các check hỗ trợ (danh sách đầy đủ ở mục [Lệnh thường dùng](#lệnh-thường-dùng)):

   ```bash
   npm run check:csharp      # format C# (CSharpier)
   npm run check:unity       # .meta, asmdef, Game.Core purity
   npm run check:format      # format text + JSON/YAML
   npm run check:ci          # CI/script (khi sửa workflow/script)
   npm run check:api         # OpenAPI contract (khi sửa api-contract/)
   ```

3. **Test**: chạy Test Runner (EditMode) — CI chạy qua GameCI.
4. **Checklist review**: xem [`docs/review.md`](docs/review.md); review phải yêu cầu compile/test pass trước khi approve.

`format_check` luôn chạy. Nếu PR có thay đổi trong `src/Recreate_The_World/{Assets,ProjectSettings,Packages}`, CI chạy thêm `unity_project`, `csharp_format`, `unity_compile`. Nếu PR sửa `.github/workflows`, `scripts/`, `.husky/`, `.config/`, `package*.json` hoặc config format/lint, CI chạy thêm `ci_checks`. PR chỉ được merge khi job **`CI`** (gate `ci_result`) pass.

## Lệnh thường dùng

| Lệnh | Việc |
|---|---|
| `npm ci` | Cài dependency đúng theo `package-lock.json` (chạy sau khi clone hoặc khi đổi `package*.json`) |
| `npm run check:branch` | Kiểm tra tên nhánh hiện tại; thêm `-- <ten-nhanh>` để kiểm tra một tên bất kỳ |
| `npm run check:format` | Kiểm tra format + cú pháp JSON/YAML toàn repo |
| `npm run check:unity` | Kiểm tra `.meta`, asmdef, `Game.Core` thuần C# |
| `npm run check:csharp` | Kiểm tra format C# bằng CSharpier |
| `npm run check:ci` | Kiểm tra cú pháp shell hook/JS và YAML workflow (`bash -n` nếu có, ShellCheck, `node --check`) |
| `npm run check:api` | Lint OpenAPI contract (`api-contract/openapi.yaml` + các file `$ref`) |
| `npm run api:preview` | Xem docs API local từ spec |
| `npm run api:docs` | Build docs API tĩnh vào `api-contract/docs/` |
| `npm run api:bundle` | Gộp spec nhiều file thành `api-contract/dist/openapi.yaml` (trước khi sinh client) |
| `npm run format:csharp` | Format C# (tự sửa file) |
| `echo "feat: mo ta" \| npx commitlint` | Kiểm tra commit message |
| `npx commitlint --last` | Kiểm tra commit gần nhất |
| `git lfs ls-files` | Xem file đang quản lý bởi LFS |

Chạy các lệnh trên trước khi mở PR. Các script kiểm tra là Node.js nên chạy được trên Windows/macOS/Linux, không cần Git Bash. `bash`, ShellCheck và Ruby là tùy chọn (thiếu thì chỉ cảnh báo).

## Ghi chú

- Merge strategy: **rebase and merge** (giữ lịch sử, không merge commit/squash).
- Chi tiết quy tắc: [`docs/coding-conventions.md`](docs/coding-conventions.md).
- Quy trình làm một API từ spec tới client: [`docs/api-workflow.md`](docs/api-workflow.md).
