# CI Web User

Workflow: `.github/workflows/ci-web-user.yml`

## Khi chạy

Chạy khi có thay đổi:

- `src/recreate_the_world_user_web/**`
- `.github/workflows/ci-web-user.yml`

Có thể chạy tay bằng `workflow_dispatch`.

## Job

### Web user format, lint, test and build (`web_user_check`)

- `npm ci`
- `npm run check:format`
- `npm run lint`
- `npm run test`
- `npm run build`

Fail khi bất kỳ bước nào fail.
