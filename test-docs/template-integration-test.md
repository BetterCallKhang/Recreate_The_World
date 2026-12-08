# Integration Test - <Feature / Function>

## Thông tin

- Feature: `<feature>`
- Function: `<function>`
- Cấp độ: Integration
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: `<Controller/Endpoint/Repository + DI/Middleware/DB>`
- Tài liệu liên quan: `docs/dotnet/testing.md`

## Phạm vi

- Mô tả luồng tích hợp cần kiểm thử.
- Phụ thuộc: `<WebApplicationFactory / PostgreSQL Testcontainers / Flyway / external service nếu có>`.

## Môi trường

- Cấu hình: `<appsettings test / env vars>`
- Dữ liệu seed: `<fixture/SQL/script>`
- Cách reset dữ liệu: `<transaction rollback / Respawn / recreate container>`

## Dữ liệu mẫu (nếu có)

- Request hợp lệ mẫu:
```json
{}
```
- Response mẫu:
```json
{}
```

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết | Input / Request cụ thể | Kỳ vọng cụ thể | Side effect cần kiểm tra | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| IT-<FEAT>-<FUNC>-001 | <mô tả luồng> | <seed/auth/config/fake> | `METHOD /api/...` + body cụ thể | `<status/content-type/body/code>` | <DB row/token/log không lộ secret> | P1 | Planned | `ClassNameTests.Method_Scenario_ExpectedResult` |
| IT-<FEAT>-<FUNC>-002 | <nhóm case cùng quy tắc> | <precondition chung> | Xem subcase `.1` - `.n` | Mỗi subcase có kỳ vọng cụ thể (xem chi tiết) | <side effect> | P1 | Planned | `ClassNameTests.Method_Scenario_ExpectedResult` |

## Chi tiết case

### IT-<FEAT>-<FUNC>-001 - <Tên case>

- Precondition:
  - ...
- Request/Input:
  - Method/URL: `METHOD /api/...`
  - Headers:
  - Body:
```json
{}
```
- Steps:
  1. Gửi request.
  2. Đọc response.
- Expected:
  - HTTP status: `<...>`
  - Content-Type: `<...>`
  - Body:
    - `<field> = <value>`
- Side effects:
  - DB:
  - Log/Audit:
- Cleanup:
  - ...

### IT-<FEAT>-<FUNC>-002 - <Tên nhóm case>

- Precondition:
  - ...
- Request/Input chung:
  - Method/URL: `METHOD /api/...`
  - Headers:
- Steps:
  1. Gửi request cho từng subcase.
  2. Đọc response.
- Expected chung:
  - HTTP status: `<...>`
  - Content-Type: `<...>`
- Subcase:
  - `IT-<FEAT>-<FUNC>-002.1`
    - Input body:
```json
{}
```
    - Expected: `<kỳ vọng cụ thể>`
  - `IT-<FEAT>-<FUNC>-002.2`
    - Input body:
```json
{}
```
    - Expected: `<kỳ vọng cụ thể>`

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration&FullyQualifiedName~<Function>"
```

## Ghi chú

- Ghi rõ request/response cụ thể (status, content-type, code, field lỗi, field dữ liệu).
- Không ghi mơ hồ kiểu "request hợp lệ" nếu chưa có body mẫu.
