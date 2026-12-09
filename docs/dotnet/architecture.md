# Architecture - .NET Backend

Tài liệu kiến trúc cho backend `src/RecreateTheWorld.Api`.

Mô hình đang dùng: **modular monolith theo feature**, dùng chung `Core` và database PostgreSQL, quản lý schema theo **DB-first + Flyway**.

## 1. Thông tin dự án

| Hạng mục | Giá trị |
|---|---|
| Project | `src/RecreateTheWorld.Api` |
| Test project | `src/RecreateTheWorld.Api.Tests` |
| Target framework | `net8.0` |
| Ngôn ngữ | C# 12, file-scoped namespace |
| Môi trường dev | `ASPNETCORE_ENVIRONMENT=Development` |
| HTTP dev (profile `http`) | `http://localhost:5000` |
| HTTPS dev (profile `https`) | `https://localhost:5000` |
| Test API HTTP (profile `test`) | `http://localhost:5001` |
| Test API HTTPS (profile `test-https`) | `https://localhost:5001` |
| Swagger UI | `http://localhost:5000/swagger` hoặc `https://localhost:5000/swagger` (chỉ bật ở Development) |
| API contract dev server | `http://localhost:5000/api` và `https://localhost:5000/api` |
| API contract test server | `http://localhost:5001/api` và `https://localhost:5001/api` |
| PostgreSQL (Docker) | `127.0.0.1:5432`, database `recreate_the_world` (đổi qua `.env`) |
| Container database (main/dev) | `recreate-the-world-postgres` / `recreate-the-world-postgres-dev` |
| API container (Docker main) | Service `api` trong `docker-compose.yml`, map `${API_BIND_HOST}:${API_PORT}:8080` (đọc từ `.env`) |
| DB UI (Docker dev) | Service `dbgate` trong `docker-compose.dev.yml`, map `${DBGATE_PORT}:3000` (đọc từ `.env`) |
| Mailpit (Docker dev) | Service `mailpit` trong `docker-compose.dev.yml`, SMTP `${MAILPIT_SMTP_PORT}:1025`, UI `${MAILPIT_UI_PORT}:8025` (đọc từ `.env`) |
| Migration | Flyway qua Docker, chạy bằng `npm run db:*` |

Lưu ý về port:

- API luôn chạy trên port `5000` (cả HTTP và HTTPS, tách profile vì không thể bind hai scheme cùng lúc trên một port).
- Test API luôn chạy trên port `5001` (cả HTTP và HTTPS).
- Port `5000` và `5001` được khai báo làm `servers` trong Swashbuckle (`Program.cs`), nên OpenAPI sinh ra cũng phản ánh đúng port dev/test.
- Database dev chỉ bind `127.0.0.1` theo mặc định; service khác trong cùng compose network kết nối qua `postgres:5432`.
- `docker-compose.yml` (chính) có `postgres` + `api` (container API listen `8080`, host map theo `API_BIND_HOST`/`API_PORT` trong `.env`).
- `docker-compose.dev.yml` (dev) có `postgres` + `dbgate` + `mailpit` (UI xem DB + SMTP giả lập local; host map theo `.env`).
- Chưa có cấu hình triển khai production trong repo; URL production trong contract chỉ là placeholder.

## 2. Mục tiêu

- Tách nghiệp vụ theo feature để dễ tìm code, review và mở rộng.
- Giữ `Core` ổn định, chỉ chứa thứ dùng chung.
- Không để feature phụ thuộc chéo nhau.
- Schema do Flyway quản lý; entity do scaffold sinh từ database.
- API được mô tả bằng Swashbuckle; `api-contract` giữ vai trò tài liệu tham khảo.

## 3. Sơ đồ tổng quan

```text
┌─────────────────────────────┐
│     Unity client / Web      │
└──────────────┬──────────────┘
               │ HTTP + JSON
               ▼
┌─────────────────────────────┐
│   RecreateTheWorld.Api      │
│  Controller → Service       │
│       ↓                     │
│   Repository → DbContext    │
└──────────────┬──────────────┘
               │
               ▼
┌─────────────────────────────┐
│        PostgreSQL           │
│  schema do Flyway quản lý   │
└─────────────────────────────┘
```

## 4. Cấu trúc thư mục

```text
src/RecreateTheWorld.Api/
├── Core/
│   ├── Abstractions/              # interface/contract dùng chung
│   ├── Common/
│   │   ├── Configuration/         # options cấu hình dùng chung
│   │   ├── Constants/
│   │   ├── Exceptions/
│   │   └── Responses/             # response dùng chung nếu contract cho phép
│   ├── Domain/
│   │   ├── Entities/              # entity scaffold từ database
│   │   └── Enums/
│   ├── Persistence/
│   │   ├── Configurations/        # IEntityTypeConfiguration
│   │   └── Database/
│   │       ├── flyway.toml
│   │       └── migrations/        # V<n>__*.sql
│   ├── Extensions/
│   └── Middleware/
├── Features/
│   ├── Auth/
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   ├── Repositories/
│   │   ├── Services/
│   │   └── Validators/
│   └── Health/
│       ├── Controllers/
│       ├── DTOs/
│       ├── Repositories/
│       ├── Services/
│       └── Validators/
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── RecreateTheWorld.Api.csproj
```

Không bắt buộc feature nào cũng có đủ 5 thư mục. Feature không có dữ liệu database như `Health` có thể bỏ `Repositories`. Chỉ tạo tầng cần thiết.

Test nằm trong project riêng, cấu trúc mirror theo feature:

```text
src/RecreateTheWorld.Api.Tests/
├── Core/
│   ├── Common/
│   └── Persistence/
├── Features/
│   ├── Auth/
│   │   ├── Controllers/
│   │   ├── Repositories/
│   │   ├── Services/
│   │   └── Validators/
│   └── Health/
├── Integration/              # WebApplicationFactory, test HTTP/DI
├── TestSupport/              # fixture, helper dùng chung
└── RecreateTheWorld.Api.Tests.csproj
```

Không đặt test trong `src/RecreateTheWorld.Api/` để tránh compile test vào assembly production.

## 5. Quy tắc phụ thuộc

```text
Features ──► Core
Api (Program.cs) ──► Features + Core
```

Cấm:

```text
Core ──► Features
Feature A ──► Feature B
```

Giải thích:

- `Core` là shared kernel: không được biết feature nào.
- Feature được dùng `Core`.
- Feature không được `using` namespace của feature khác.
- Nếu feature cần dữ liệu feature khác: gọi endpoint đã có, hoặc dùng contract đặt trong `Core`.
- Không tạo vòng gọi A → B → A.

Lưu ý: project hiện là **một project duy nhất**, nên compiler không chặn vi phạm. Quy tắc được giữ bằng review; có thể bổ sung architecture test sau.

## 6. Luồng xử lý request

```text
HTTP request
    ↓
Controller          nhận request, validate cơ bản, gọi service
    ↓
Service             xử lý nghiệp vụ
    ↓
IRepository         interface của feature
    ↓
Repository          truy vấn dữ liệu
    ↓
AppDbContext        EF Core
    ↓
PostgreSQL
    ↓
Repository → Service → Controller map sang DTO → response
```

Quy tắc:

- Controller không inject `AppDbContext`.
- Service không trả `IActionResult`.
- Repository không trả entity ra ngoài API; controller/service map sang DTO.
- DTO nằm trong feature, không đặt trong `Core` trừ khi dùng chung thật.

## 7. Luồng DB-first

```text
1. Viết migration SQL
   Core/Persistence/Database/migrations/V5__add_inventory.sql
        ↓
2. Flyway chạy script
   npm run db:migrate
        ↓
3. PostgreSQL cập nhật schema
        ↓
4. Scaffold sinh entity/DbContext
   dotnet ef dbcontext scaffold ...
        ↓
5. Repository/service dùng entity mới
```

Vai trò:

| Thành phần | Vai trò |
|---|---|
| `migrations/*.sql` | Nguồn sự thật của schema |
| `flyway_schema_history` | Biết script nào đã chạy |
| `AppDbContext` | Cấu hình EF Core, đọc schema hiện tại |
| Entity scaffold | Đại diện C# của bảng/view |
| Repository | Truy vấn dữ liệu theo feature |

Không dùng EF Core Migrations. Không chạy `dotnet ef migrations add` khi Flyway đang quản lý schema.

## 8. Repository pattern

- Interface và implementation nằm trong feature:

```text
Features/Player/Repositories/
├── IPlayerRepository.cs
└── PlayerRepository.cs
```

- `PlayerRepository` nhận `AppDbContext` từ DI.
- Mỗi repository chỉ truy cập DbSet của feature mình.
- `PlayerRepository` không query bảng `Inventory`.
- Nếu cần dữ liệu feature khác, gọi endpoint hoặc contract trong `Core`.
- Không dùng generic repository nếu không có nhu cầu thật; ưu tiên repository theo aggregate/feature.

## 9. Giao tiếp giữa các feature

Thứ tự ưu tiên:

1. **Contract trong `Core`**: interface/DTO dùng chung, gọi in-process.
2. **Endpoint nội bộ**: gọi HTTP API của feature khác.
3. **Event** (nếu sau này cần): domain/integration event.

Gọi endpoint là phương án cuối vì tạo thêm network boundary, timeout, retry, auth và khó test. Chỉ dùng khi:

- Muốn giữ boundary rất chặt.
- Feature đó sẽ tách service riêng.
- Đã có endpoint và contract rõ trong Swagger hoặc `api-contract`.

Nếu gọi endpoint:

- Contract phải được mô tả trong Swagger hoặc `api-contract`.
- Không tạo vòng gọi.
- Có xử lý timeout/lỗi.
- Không gọi endpoint của chính feature mình.

## 10. API docs và response

- Swashbuckle sinh OpenAPI runtime từ code C# (nguồn doc chính).
- Swagger UI bật ở Development tại `/swagger`; production không expose.
- `npm run api:export` sinh `api-contract/openapi.json` từ code; file này commit làm snapshot cho CI và client generation.
- `api-contract/*.md` giữ business rule; không chép schema.
- Backend vẫn phải giữ response khớp tài liệu đã thống nhất.
- Thành công trả body trực tiếp.
- Danh sách dùng `{ items, page, pageSize, total }`.
- Lỗi dùng RFC 9457 `application/problem+json`.
- Không đặt version trong URL; version ở `info.version`.
- Không thêm envelope chung `{ success, message, data }` nếu doc chưa quy định.

Luồng làm API (code-first):

```text
Viết/sửa controller + DTO + attribute → build → export api-contract/openapi.json → lint → cập nhật business rule Markdown nếu nghiệp vụ đổi
```

## 11. Cấu hình và môi trường

| Nguồn | Dùng cho |
|---|---|
| `appsettings.json` | Cấu hình chung, không chứa secret |
| `appsettings.Development.json` | Cấu hình riêng môi trường Development |
| Biến môi trường | `ASPNETCORE_ENVIRONMENT`, connection string khi deploy |
| `dotnet user-secrets` | Secret khi chạy local |
| `.env` (root) | Biến cho Docker Compose và Flyway, không commit |

Quy tắc:

- Không hard-code connection string hoặc secret trong code/appsettings.
- Connection string production đọc từ biến môi trường hoặc secret manager.
- Swagger chỉ bật ở Development; production không expose Swagger UI.
- `UseHttpsRedirection` đang bật trong pipeline.

## 12. Quyết định kiến trúc

| Quyết định | Lý do |
|---|---|
| Modular monolith theo feature | Phù hợp quy mô đồ án, dễ tìm code, dễ tách sau này |
| `Core` dùng chung | Entity, DbContext, response, middleware dùng chung |
| Một database, một `AppDbContext` | Đơn giản, một migration history, dễ vận hành |
| Flyway quản lý schema | DB-first, SQL rõ ràng, quản lý view/procedure tốt hơn |
| Scaffold sinh entity | Giữ C# khớp schema, không viết tay entity |
| Repository trong feature | Giữ data access gần nghiệp vụ |
| Không feature gọi feature | Giảm coupling, tránh vòng phụ thuộc |
| DTO trong feature | Không lộ entity, API ổn định khi schema đổi |
