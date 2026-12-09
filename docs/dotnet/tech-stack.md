# Tech Stack - .NET Backend

Tài liệu riêng cho backend .NET. Phạm vi áp dụng: `src/RecreateTheWorld.Api`.

Quy ước chung của repo vẫn áp dụng: nhánh, commit, format text, OpenAPI contract. Khi có mâu thuẫn:

- Quy ước repo và `AGENTS.md` thắng cho quy trình Git, bảo mật, format chung.
- Tài liệu này thắng cho chi tiết công nghệ và cách tổ chức code backend.

## 1. Runtime và framework

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| .NET SDK | `8.0.x` (hiện `8.0.133`) | `TargetFramework` là `net8.0` |
| ASP.NET Core Web API | `8.0` | Dùng `Microsoft.NET.Sdk.Web` |
| Ngôn ngữ | C# 12 | Theo .NET 8; backend dùng file-scoped namespace |
| Nullable | Bật | `<Nullable>enable</Nullable>` |
| Implicit usings | Bật | `<ImplicitUsings>enable</ImplicitUsings>` |
| PostgreSQL (Docker) | `postgres:16-alpine` | Khai báo trong `docker-compose.yml` và `docker-compose.dev.yml` |
| Mailpit (dev SMTP giả lập) | `axllent/mailpit:latest` | Chạy trong `docker-compose.dev.yml` (SMTP `1025`, UI `8025`) |

## 2. Database và migration

| Thành phần | Phiên bản / lựa chọn | Ghi chú |
|---|---|---|
| Mô hình dữ liệu | DB-first | Schema là nguồn sự thật |
| Công cụ migration | Flyway `13.13.0` | Pin trong `scripts/db-flyway.mjs` |
| Flyway image | `redgate/flyway:13.13.0` | Chạy qua Docker, không cần cài Java local |
| Lịch sử migration | `flyway_schema_history` | Do Flyway tạo trong database |
| Script | `Core/Persistence/Database/migrations/V<n>__*.sql` | Mỗi thay đổi schema là một file mới |
| Sinh entity | `dotnet ef dbcontext scaffold` | Chỉ đọc schema, không quản lý version |
| EF Core Migrations | **Không dùng** | Không chạy `dotnet ef migrations add` |
| Client kiểm tra DB | `psql` trong container `postgres` | Không bắt buộc cài local |

Provider và design-time tooling của EF Core nằm trong mục [Package hiện có](#3-package-hiện-có-trong-project).

## 3. Package hiện có trong project

| Package | Version | Mục đích |
|---|---|---|
| `BCrypt.Net-Next` | `4.0.3` | Băm và xác minh mật khẩu |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `8.0.34` | Auth JWT cho login/register (AddAuthentication/AddJwtBearer) |
| `Microsoft.EntityFrameworkCore.Design` | `8.0.11` | Design-time tooling cho `dotnet ef` |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `8.0.11` | Provider PostgreSQL |
| `Swashbuckle.AspNetCore` | `6.6.2` | Sinh OpenAPI runtime và Swagger UI ở môi trường Development |
| `Swashbuckle.AspNetCore.Annotations` | `6.6.2` | Bổ sung annotation cho tài liệu OpenAPI/Swagger |

Quy ước:

- Swashbuckle là nguồn sinh OpenAPI runtime từ code C#.
- `api-contract/openapi.json` là snapshot sinh tự động từ code; commit để CI diff và generate client.
- `api-contract/*.md` giữ business rule; không chứa schema.
- Dùng XML comments, `[ProducesResponseType]`, `[SwaggerOperation]`, `.WithSummary()` để doc sinh đầy đủ.
- Không thêm generator OpenAPI thứ hai (`Microsoft.AspNetCore.OpenApi`, NSwag) khi Swashbuckle đang được dùng.
- Không thêm package chỉ để dùng một hàm nhỏ; ưu tiên BCL và code hiện có.

## 4. Testing

Test project nằm tách khỏi API project:

```text
src/RecreateTheWorld.Api.Tests/
├── Core/
├── Features/
├── Integration/
├── TestSupport/
└── RecreateTheWorld.Api.Tests.csproj
```

Không đặt test trong `src/RecreateTheWorld.Api/` vì test sẽ bị compile vào assembly production.

| Thành phần | Lựa chọn |
|---|---|
| Unit test | xUnit |
| Integration test | `Microsoft.AspNetCore.Mvc.Testing` + `WebApplicationFactory` |
| Test database | PostgreSQL thật qua `Testcontainers.PostgreSql` |
| Assertion | Assert có sẵn của xUnit; thêm FluentAssertions nếu cần |

Package hiện có trong test project:

| Package | Version |
|---|---|
| `Microsoft.AspNetCore.Mvc.Testing` | `8.0.34` |
| `Microsoft.EntityFrameworkCore` | `8.0.11` |
| `Microsoft.EntityFrameworkCore.Relational` | `8.0.11` |
| `Microsoft.NET.Test.Sdk` | `17.14.1` |
| `Testcontainers.PostgreSql` | `3.10.0` |
| `xunit` | `2.9.3` |
| `xunit.runner.visualstudio` | `2.8.2` |
| `coverlet.collector` | `6.0.4` |

Quy tắc:

- Logic service/repository mới phải có test.
- Integration test chỉ dùng khi cần kiểm tra HTTP pipeline, DI, EF mapping hoặc SQL thật.
- Không mock `DbContext` nếu có thể test bằng database thật.
- Test phải kiểm tra hành vi, không phải implementation detail.

## 5. Công cụ phát triển

| Công cụ | Phiên bản | Vai trò |
|---|---|---|
| .NET SDK | `8.0.x` | Build, chạy, scaffold |
| CSharpier | `0.30.6` | Format C# (khai báo `.config/dotnet-tools.json`) |
| Swashbuckle CLI | `6.6.2` | Export OpenAPI từ assembly (khai báo `.config/dotnet-tools.json`) |
| Node.js | `>= 20.19.0` | Chạy `scripts/db-flyway.mjs`, export OpenAPI và tooling repo |
| Docker Engine + Compose | Compose v2 | `docker-compose.yml` (PostgreSQL + API), `docker-compose.dev.yml` (PostgreSQL + DbGate + Mailpit), Flyway qua Docker |
| Flyway CLI local | Không bắt buộc | Có thể dùng Docker thay thế |
| `psql` | Theo image `postgres` | Kiểm tra database trong container |
| Redocly CLI | `2.87.0` | Lint OpenAPI JSON sinh từ code |
| Git | `>= 2.30` | Theo quy ước repo |

Công cụ local trong `.config/dotnet-tools.json` (chạy `dotnet tool restore` sau khi clone):

| Công cụ | Phiên bản | Vai trò |
|---|---|---|
| `csharpier` | `0.30.6` | Format C# theo config repo |
| `swashbuckle.aspnetcore.cli` | `6.6.2` | Export OpenAPI từ assembly |
| `dotnet-ef` | `8.0.34` | Scaffold DbContext/entity từ database qua `npm run db:scaffold` |
| `dotnet-reportgenerator-globaltool` | `5.6.3` | Tạo báo cáo coverage HTML từ kết quả test |

## 6. Lệnh thường dùng

```bash
# Build và chạy
dotnet restore src/RecreateTheWorld.Api
dotnet build src/RecreateTheWorld.Api
npm run dotnet:run          # dotnet watch: tự rebuild + restart
dotnet run --project src/RecreateTheWorld.Api
dotnet run --project src/RecreateTheWorld.Api --launch-profile https
dotnet run --project src/RecreateTheWorld.Api --launch-profile test
dotnet run --project src/RecreateTheWorld.Api --launch-profile test-https

# Test
dotnet test src/RecreateTheWorld.Api.Tests

# Format C#
dotnet csharpier src/RecreateTheWorld.Api
dotnet csharpier src/RecreateTheWorld.Api --check

# Database
npm run db:info
npm run db:migrate
npm run db:validate
npm run db:repair
npm run db:scaffold        # scaffold entity/DbContext từ database

# API contract (code-first)
npm run api:export   # build API + export api-contract/openapi.json
npm run check:api    # export + lint JSON
npm run api:preview  # preview docs tu JSON
npm run api:docs     # build HTML tu JSON
```
