# CI Policy

Workflow: `.github/workflows/ci-policy.yml`

## Khi chạy

- `pull_request`: `opened`, `edited`, `reopened`, `synchronize`
- `push`: `dev`, `test`, `main`

## Jobs

### Commit message (`commitlint`)

- Checkout full history.
- Lint commit trong range PR/push theo Conventional Commits.
- Với PR promotion `dev -> test` hoặc `test -> main`: bỏ qua lint lịch sử commit (đã kiểm tra trước đó), vẫn lint PR title.
- Với `pull_request`: lint PR title.

Fail khi:
- Commit/PR title không đúng format `<type>(scope): mô tả`
- Type không hợp lệ
- Header dài hơn 100 ký tự

### Branch name and PR flow (`branch_name`)

Chỉ chạy trên `pull_request`.

- Kiểm tra tên nhánh bằng `node scripts/check-branch-name.mjs`.
- Kiểm tra luồng PR hợp lệ:
  - `<type>/*` -> `dev`
  - `release/x.y.z` -> `dev`
  - `dev` -> `test`
  - `test` -> `main`

Fail khi tên nhánh sai quy ước hoặc PR đi sai luồng.
