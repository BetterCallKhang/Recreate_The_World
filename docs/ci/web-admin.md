# CI Web Admin

Workflow: `.github/workflows/ci-web-admin.yml`

## Khi chạy

Chạy khi có thay đổi:

- `src/recreate_the_world_admin_web/**`
- `.github/workflows/ci-web-admin.yml`

Có thể chạy tay bằng `workflow_dispatch`.

## Job

### Web admin format, lint, test and build (`web_admin_check`)

- `npm ci`
- `npm run check:format`
- `npm run lint`
- `npm run test`
- `npm run build`

Fail khi bất kỳ bước nào fail.
