# CI Format

Workflow: `.github/workflows/ci-format.yml`

## Khi chạy

- `pull_request`: `opened`, `edited`, `reopened`, `synchronize`
- `push`: `dev`, `test`, `main`
- `workflow_dispatch`

## Job

### Format and syntax (`format_check`)

- Chạy `node scripts/check-format.mjs`.
- Kiểm tra format text theo `.editorconfig`.
- Kiểm tra cú pháp JSON/YAML/asmdef và các file text được script hỗ trợ.

Fail khi có lỗi format hoặc cú pháp.
