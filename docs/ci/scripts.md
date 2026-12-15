# CI Scripts

Workflow: `.github/workflows/ci-scripts.yml`

## Khi chạy

Chạy khi có thay đổi (PR/push vào `dev`, `test`, `main`):

- `.github/workflows/**`
- `scripts/**`
- `.husky/**`
- `.config/**`
- `package.json`
- `package-lock.json`
- `.commitlintrc.cjs`
- `.csharpierrc.json`
- `.csharpierignore`
- `.editorconfig`

Có thể chạy tay bằng `workflow_dispatch`.

## Job

### CI and scripts (`ci_scripts`)

- Chạy `node scripts/check-ci-scripts.mjs`.
- Kiểm tra cú pháp shell, ShellCheck (nếu có), cú pháp JS, parse YAML workflow.

Fail khi script/workflow/tooling có lỗi cú pháp hoặc lỗi kiểm tra.
