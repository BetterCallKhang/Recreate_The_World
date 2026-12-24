# CI API

Workflow: `.github/workflows/ci-api.yml`

## Khi chạy

Chạy khi có thay đổi:

- `src/RecreateTheWorld.Api/**`
- `src/RecreateTheWorld.Api.Tests/**`
- `api-contract/**`
- `database/**`
- `scripts/db-flyway.mjs`
- `.github/workflows/ci-api.yml`
- `.config/dotnet-tools.json`

Có thể chạy tay bằng `workflow_dispatch`.

## Phân loại thay đổi bên trong

Workflow có job `changes` để xác định:

- `api`: `src/RecreateTheWorld.Api`
- `contract`: `api-contract`
- `api_tests`: `src/RecreateTheWorld.Api.Tests`
- `db`: `database/migrations`, `database/flyway.toml` hoặc `scripts/db-flyway.mjs`

## Jobs

### API format (`api_format`)
- Chạy khi `api=true`.
- `dotnet format src/RecreateTheWorld.Api --verify-no-changes`.

### OpenAPI contract (`api_contract`)
- Chạy khi `api=true` hoặc `contract=true`.
- Chạy `npm run check:api`.
- Fail nếu `api-contract/openapi.json` chưa được cập nhật.

### API build and test (`api_build_and_test`)
- Chạy khi `api=true`, sau `api_format` và `api_contract`.
- Build API và chạy `dotnet test` cho `RecreateTheWorld.Api.Tests`.

### API test project format and test (`api_tests_check`)
- Chạy khi chỉ `api_tests=true` và `api!=true`.
- Check format và chạy test cho project test.

### DB migration (`db_migration`)
- Chạy khi `db=true`.
- Chạy Flyway migration/validate trên PostgreSQL sạch.

### API CI Result (`api_ci_result`)
- Gate của workflow.
- Fail nếu job cần thiết bị fail/skip sai.
