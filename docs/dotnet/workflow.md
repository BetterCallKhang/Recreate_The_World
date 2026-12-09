# Workflow - .NET Backend

Quy trình làm việc hằng ngày cho backend `src/RecreateTheWorld.Api`.

Tài liệu này mô tả workflow riêng của backend .NET: chuẩn bị môi trường, chạy, test, đổi schema và xử lý khi cấu trúc thư mục thay đổi. Quy ước chung của repo vẫn theo [`AGENTS.md`](../../AGENTS.md).

## 1. Yêu cầu môi trường

| Thành phần | Yêu cầu |
|---|---|
| .NET SDK | `8.0.x` |
| Node.js | `>= 20.19.0` |
| Docker Engine + Compose | Compose v2 |
| PostgreSQL dev | Container từ `docker-compose.dev.yml` |
| Mailpit (dev, tùy chọn) | Container từ `docker-compose.dev.yml` để giả lập SMTP local |
| CSharpier | Tool trong `.config/dotnet-tools.json` |

## 2. Chuẩn bị môi trường

```bash
cp .env.example .env
docker compose -f docker-compose.dev.yml up -d
```

Image `postgres` tự tạo database `POSTGRES_DB` (mặc định `recreate_the_world`) khi container khởi động lần đầu, không cần chạy lệnh tạo thủ công.

Mailpit (SMTP giả lập local) cũng chạy cùng stack dev:
- UI: `http://127.0.0.1:8025` (hoặc `MAILPIT_BIND_HOST`/`MAILPIT_UI_PORT`)
- SMTP: `127.0.0.1:1025` (hoặc `MAILPIT_SMTP_PORT`)

Kiểm tra kết nối:

```bash
docker exec recreate-the-world-postgres-dev \
  psql -U postgres -d recreate_the_world -c "SELECT 1;"
```

Chạy migration:

```bash
npm run db:info
npm run db:migrate
```

## 3. Chạy API và test

```bash
dotnet restore src/RecreateTheWorld.Api
npm run dotnet:run            # dotnet watch: tự rebuild + restart khi sửa code
```

`npm run dotnet:run` tương đương `dotnet watch --project src/RecreateTheWorld.Api run`.

- HTTP dev: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`
- HTTPS dev: `dotnet run --project src/RecreateTheWorld.Api --launch-profile https` → `https://localhost:5000`
- Test API HTTP: `dotnet run --project src/RecreateTheWorld.Api --launch-profile test` → `http://localhost:5001`
- Test API HTTPS: `dotnet run --project src/RecreateTheWorld.Api --launch-profile test-https` → `https://localhost:5001`

Chạy test:

```bash
dotnet test src/RecreateTheWorld.Api.Tests
```

Dừng database dev:

```bash
docker compose -f docker-compose.dev.yml down      # giữ volume
docker compose -f docker-compose.dev.yml down -v   # xóa cả volume, mất dữ liệu dev
```

## 4. Quy trình thêm hoặc sửa API

Swashbuckle sinh doc từ code, nên làm code-first rồi kiểm tra Swagger:

```text
1. Tạo hoặc sửa feature trong Features/<Feature>/
2. DTO request/response, thêm XML comments cho field cần mô tả
3. Validator nếu cần
4. Repository nếu có truy cập database
5. Service xử lý nghiệp vụ
6. Controller route + attribute mô tả response
7. Đăng ký DI
8. Build, chạy API và mở /swagger kiểm tra doc
9. Export `api-contract/openapi.json` và lint (`npm run check:api`), commit snapshot
```

Lưu ý:

- Doc runtime lấy từ chính code, không sửa tay `openapi.json`.
- Dùng XML comments, `[ProducesResponseType]`, `[SwaggerOperation]`, `.WithSummary()` để doc rõ ràng.
- `api-contract/*.md` chỉ giữ business rule; schema nằm trong code.

Feature có database:

```text
Features/Player/
├── Controllers/PlayerController.cs
├── DTOs/
├── Repositories/IPlayerRepository.cs
├── Repositories/PlayerRepository.cs
├── Services/IPlayerService.cs
├── Services/PlayerService.cs
└── Validators/
```

Feature không có database như `Health` có thể bỏ `Repositories`.

Test của feature đặt trong project riêng, mirror theo feature:

```text
src/RecreateTheWorld.Api.Tests/
├── Features/Auth/
│   ├── Controllers/
│   ├── Repositories/
│   ├── Services/
│   └── Validators/
├── Features/Health/
├── Integration/
└── TestSupport/
```

Đăng ký DI theo feature, không dồn hết vào `Program.cs`:

```csharp
// Features/Auth/AuthServiceCollectionExtensions.cs
public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddAuthFeature(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        return services;
    }
}
```

```csharp
// Program.cs
builder.Services.AddAuthFeature();
```

## 5. Quy trình đổi schema database

Mỗi thay đổi schema là một file migration mới:

```text
Core/Persistence/Database/migrations/V5__mo_ta_ngan.sql
```

Các bước:

```bash
npm run db:info
npm run db:migrate
npm run db:validate
```

Nếu schema ảnh hưởng entity, scaffold lại sau khi migrate. `dotnet-ef` đã pin trong `.config/dotnet-tools.json` nên chỉ cần `dotnet tool restore` (script tự chạy), không cần cài global:

```bash
npm run db:scaffold
```

Script đọc `.env` (`POSTGRES_PASSWORD`, `POSTGRES_PORT`, `POSTGRES_DB`, `POSTGRES_USER`, tùy chọn `POSTGRES_HOST`) và chạy:

```bash
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=recreate_the_world;Username=postgres;Password=..." \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  -o Core/Domain/Entities \
  --context-dir Core/Persistence \
  -c AppDbContext \
  --no-onconfiguring \
  --force
```

Sau khi scaffold, cập nhật repository/service/test liên quan và build lại.

`dotnet ef dbcontext scaffold` ghi file kèm UTF-8 BOM, trong khi `.editorconfig` đặt `charset = utf-8` (không BOM) nên `dotnet format` trên CI sẽ báo lỗi `CHARSET`. Script `db:scaffold` tự bỏ BOM ở `Core/Domain/Entities/*.cs` và `Core/Persistence/AppDbContext.cs` sau khi scaffold, không cần sửa tay.

Quy tắc:

- Không sửa file migration đã chạy.
- Không đổi tên file migration đã chạy trên database dùng chung.
- Không dùng EF Core Migrations.
- Không sửa tay entity/DbContext do scaffold sinh.
- Custom entity bằng partial class.
- Custom EF mapping bằng `IEntityTypeConfiguration` trong `Core/Persistence/Configurations`.
- Luôn migrate trước, scaffold sau.

### Thay đổi nào cần scaffold

Cần scaffold:

- thêm/bớt bảng
- thêm/bớt cột
- đổi kiểu dữ liệu
- đổi khóa chính/khóa ngoại
- đổi quan hệ

Không cần scaffold:

- thêm index
- seed data
- view không map vào entity
- stored procedure
- grant permission

## 6. Khi cấu trúc thư mục thay đổi

### Thêm feature hoặc thư mục mới

- Tạo đúng path: `Features/<Feature>/<Tầng>/`.
- Namespace khớp đường dẫn thư mục.
- Thêm `ServiceCollectionExtensions` cho feature và gọi trong `Program.cs`.
- Tạo test mirror trong `src/RecreateTheWorld.Api.Tests/Features/<Feature>/`.
- Không tạo thư mục rỗng không dùng; nếu cần giữ chỗ, thêm file `.gitkeep` theo quy ước repo.

### Thư mục mới xuất hiện sau khi đồng bộ code

Khi code mới được đồng bộ và xuất hiện feature/thư mục lạ:

1. Kiểm tra namespace và vị trí thư mục có đúng `Features/<Feature>/<Tầng>/` không.
2. Kiểm tra DI đã đăng ký trong `Program.cs` chưa.
3. Kiểm tra test tương ứng có trong `src/RecreateTheWorld.Api.Tests` không.
4. Chạy `dotnet build` để phát hiện type/namespace thiếu.
5. Chạy `dotnet test`.
6. Đọc code trước khi sửa hoặc xóa; không xóa thư mục lạ khi chưa rõ nguồn gốc.

### Thư mục bị mất sau khi chuyển sang phiên bản code khác

Khi chuyển sang trạng thái code khác mà một số thư mục không còn:

1. Chạy `dotnet build` để phát hiện reference/namespace gãy.
2. Rà `Program.cs` và các `*ServiceCollectionExtensions` cho đăng ký DI còn trỏ tới type đã mất.
3. Rà test project: xóa/sửa test trỏ tới code không còn tồn tại.
4. Rà `appsettings*.json` và migration nếu thay đổi liên quan database.
5. Chạy `dotnet test` và `dotnet csharpier src/RecreateTheWorld.Api --check`.
6. Nếu cần khôi phục thư mục đã mất, tạo lại đúng cấu trúc và namespace; không tự đổi kiến trúc.

### Đổi tên hoặc di chuyển file/thư mục

- Cập nhật namespace theo đường dẫn mới.
- Cập nhật `using`, DI registration và test.
- Không để lại file trùng type hoặc namespace cũ.
- Chạy lại build/test/format sau khi di chuyển.

## 7. Kiểm tra trước khi hoàn thành

```bash
dotnet build src/RecreateTheWorld.Api
dotnet test src/RecreateTheWorld.Api.Tests
dotnet csharpier src/RecreateTheWorld.Api --check

npm run check:format
npm run check:ci
npm run check:api                 # nếu có đổi API: export + lint JSON
```

Checklist chi tiết nằm trong [`coding-conventions.md`](coding-conventions.md).

## 8. Xử lý lỗi thường gặp

### Không kết nối được database

Kiểm tra:

```bash
docker compose -f docker-compose.dev.yml ps
ss -ltn | grep 5432
```

Kiểm tra `.env` có `POSTGRES_PASSWORD`, `POSTGRES_USER`, `POSTGRES_PORT`, `POSTGRES_DB`.

### Database chưa tồn tại

Image `postgres` tự tạo database `POSTGRES_DB` khi container khởi động lần đầu. Nếu đổi `POSTGRES_DB` sau khi volume đã tồn tại, tạo database mới thủ công:

```bash
docker exec recreate-the-world-postgres-dev \
  psql -U postgres -d postgres -c "CREATE DATABASE recreate_the_world;"
```

### Checksum mismatch

Không sửa file đã chạy. Tạo migration mới để sửa tiếp.

Chỉ dùng `db:repair` khi chắc chắn vừa sửa file đã chạy ở local:

```bash
npm run db:repair
```

Không dùng trên database dùng chung hoặc production.

### Schema local cao hơn phiên bản code hiện tại

Dùng database riêng cho từng feature, hoặc tạo lại database local:

```bash
docker exec recreate-the-world-postgres-dev \
  psql -U postgres -d postgres -c "DROP DATABASE IF EXISTS recreate_the_world WITH (FORCE);"
```

Sau đó tạo lại DB và chạy `npm run db:migrate`.

### Port bị chiếm

- API: đổi profile trong `Properties/launchSettings.json`.
- Database: đổi `POSTGRES_PORT` trong `.env` rồi chạy lại compose.

### Swagger không hiện

Swagger chỉ bật khi `ASPNETCORE_ENVIRONMENT=Development`. Kiểm tra biến môi trường và chạy đúng profile.

## 9. Không làm

- Không dùng EF Core Migrations song song với Flyway.
- Không chạy migration của feature lên database dùng chung.
- Không sửa file migration đã chạy.
- Không sửa entity generated bằng tay.
- Không inject `AppDbContext` vào controller.
- Không gọi repository của feature khác.
- Không trả entity ra API.
- Không thêm DTO dùng chung vào `Core` khi chỉ một feature dùng.
- Không hard-code connection string hoặc secret.

## 10. Lệnh nhanh

```bash
# Database
npm run db:info
npm run db:migrate
npm run db:validate
npm run db:repair

# API
dotnet build src/RecreateTheWorld.Api
dotnet run --project src/RecreateTheWorld.Api
dotnet test src/RecreateTheWorld.Api.Tests
dotnet csharpier src/RecreateTheWorld.Api

# Repo checks
npm run check:format
npm run check:ci
npm run check:api
```
