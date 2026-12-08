# Coding Conventions - .NET Backend

Quy ước code cho `src/RecreateTheWorld.Api`. Mục tiêu: code nhất quán, review nhanh, diff sạch, dễ test.

Quy ước chung về Git, commit, format text vẫn theo [`AGENTS.md`](../../AGENTS.md) và `docs/coding-conventions.md`.

## 1. Format

- CSharpier theo `.csharpierrc.json`: print width 100, 4 space, LF.
- `.editorconfig` root: UTF-8, LF, 4 space, có newline cuối file, không trailing whitespace.
- Chạy tay cho backend:

```bash
dotnet csharpier src/RecreateTheWorld.Api
dotnet csharpier src/RecreateTheWorld.Api --check
```

- Hiện `npm run check:csharp` chỉ quét Unity. Khi CI backend được bổ sung, lệnh này phải quét cả `src/RecreateTheWorld.Api`.
- Không tự đổi style hoặc reformat file ngoài phạm vi thay đổi.

## 2. Namespace và file

- Root namespace: `RecreateTheWorld.Api`.
- Namespace khớp đường dẫn thư mục.
- Backend dùng **file-scoped namespace** vì .NET 8/C# 12:

```csharp
namespace RecreateTheWorld.Api.Features.Auth;

public sealed class AuthService
{
}
```

- Mỗi file một type public chính; file trùng tên type.
- Không dùng namespace global.
- Không dùng `#region`.

| Thư mục | Namespace |
|---|---|
| `Core/Domain/Entities` | `RecreateTheWorld.Api.Core.Domain.Entities` |
| `Core/Common/Configuration` | `RecreateTheWorld.Api.Core.Common.Configuration` |
| `Core/Common/Responses` | `RecreateTheWorld.Api.Core.Common.Responses` |
| `Core/Persistence` | `RecreateTheWorld.Api.Core.Persistence` |
| `Features/Auth/Controllers` | `RecreateTheWorld.Api.Features.Auth.Controllers` |
| `Features/Auth/Services` | `RecreateTheWorld.Api.Features.Auth.Services` |
| `Features/Auth/Repositories` | `RecreateTheWorld.Api.Features.Auth.Repositories` |
| `Features/Auth/DTOs` | `RecreateTheWorld.Api.Features.Auth.DTOs` |
| `Features/Auth/Validators` | `RecreateTheWorld.Api.Features.Auth.Validators` |

## 3. Cấu trúc thư mục và file

### Thư mục feature

- Feature đặt theo nghiệp vụ, `PascalCase`, số ít: `Features/Player`, `Features/Auth`.
- Tầng trong feature đặt `PascalCase`, số nhiều: `Controllers`, `Services`, `Repositories`, `DTOs`, `Validators`.
- Không tạo feature theo tầng kỹ thuật chung (`Features/Controllers`) hoặc gộp nhiều nghiệp vụ vào một feature.
- Chỉ tạo tầng cần thiết; feature không có database có thể bỏ `Repositories`.

### File trong feature

| Loại file | Vị trí | Ví dụ |
|---|---|---|
| Controller | `Features/<Feature>/Controllers/` | `PlayerController.cs` |
| Service interface + implementation | `Features/<Feature>/Services/` | `IPlayerService.cs`, `PlayerService.cs` |
| Repository interface + implementation | `Features/<Feature>/Repositories/` | `IPlayerRepository.cs`, `PlayerRepository.cs` |
| DTO request | `Features/<Feature>/DTOs/` | `CreatePlayerRequest.cs` |
| DTO response | `Features/<Feature>/DTOs/` | `PlayerResponse.cs` |
| Validator | `Features/<Feature>/Validators/` | `CreatePlayerRequestValidator.cs` |
| Đăng ký DI | gốc feature | `PlayerServiceCollectionExtensions.cs` |
| Test | `src/RecreateTheWorld.Api.Tests/Features/<Feature>/<Tầng>/` | `PlayerServiceTests.cs` |

### File dùng chung và database

| Loại file | Vị trí | Ví dụ |
|---|---|---|
| Entity | `Core/Domain/Entities/` | `Player.cs` |
| Enum | `Core/Domain/Enums/` | `PlayerState.cs` |
| DbContext | `Core/Persistence/` | `AppDbContext.cs` |
| EF configuration | `Core/Persistence/Configurations/` | `PlayerConfiguration.cs` |
| Migration | `Core/Persistence/Database/migrations/` | `V5__add_inventory.sql` |
| Response dùng chung | `Core/Common/Responses/` | `PagedResponse.cs` |
| Options dùng chung | `Core/Common/Configuration/` | `JwtOptions.cs` |
| Middleware | `Core/Middleware/` | `ExceptionHandlingMiddleware.cs` |
| Extension | `Core/Extensions/` | `ServiceCollectionExtensions.cs` |

### Quy ước file đặc biệt

- Migration: `V<number>__<mo_ta_ngan>.sql`, số tăng dần, mô tả `snake_case`.
- Test: `<TypeUnderTest>Tests.cs`, tên method `Method_Scenario_ExpectedResult`.
- Không đặt file rời ở gốc `Features/` hoặc `Core/` nếu đã có thư mục con phù hợp.
- Không để file rỗng không dùng; nếu cần giữ thư mục, dùng `.gitkeep` theo quy ước repo.

## 4. Đặt tên

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Class / record / enum | `PascalCase` | `PlayerService`, `PlayerState` |
| Interface | `I` + `PascalCase` | `IPlayerRepository` |
| Method | `PascalCase` | `GetByIdAsync()` |
| Method async | Hậu tố `Async` | `CreateAsync()`, `GetAllAsync()` |
| Property | `PascalCase` | `DisplayName` |
| Private field | `_camelCase` | `_dbContext`, `_logger` |
| Hằng số | `PascalCase` | `MaxPageSize` |
| Controller | `<Feature>Controller` | `AuthController` |
| Service | `I<Feature>Service`, `<Feature>Service` | `IAuthService`, `AuthService` |
| Repository | `I<Entity>Repository`, `<Entity>Repository` | `IPlayerRepository` |
| DTO request | `<Action><Resource>Request` | `LoginRequest`, `CreatePlayerRequest` |
| DTO response | `<Resource>Response` | `AuthTokenResponse` |
| Validator | `<Dto>Validator` | `LoginRequestValidator` |
| Extension DI | `<Feature>ServiceCollectionExtensions` | `AuthServiceCollectionExtensions` |
| Entity | Số ít, `PascalCase` | `Player`, `InventoryItem` |
| DbSet | Số nhiều | `Players`, `InventoryItems` |

Không đặt tên type trùng segment namespace.

## 5. Pattern đang dùng

- **Controller → Service → Repository**: controller mỏng, service chứa nghiệp vụ, repository là nơi duy nhất giao tiếp `AppDbContext`.
- **Repository theo feature**: interface + implementation trong feature; không generic repository nếu chưa có nhu cầu.
- **DTO + mapping tay**: request/response riêng; map entity ↔ DTO trong feature; không dùng AutoMapper khi chưa cần.
- **DI theo feature**: mỗi feature có `*ServiceCollectionExtensions`; `Program.cs` chỉ gọi extension.
- **Options pattern**: nhóm cấu hình bằng `IOptions<T>`, không đọc `IConfiguration` rải rác.
- **ProblemDetails**: lỗi theo RFC 9457, xử lý tập trung bằng middleware.
- **Swashbuckle**: sinh OpenAPI runtime + Swagger UI từ code; dùng attribute/XML comments để mô tả.
- **DB-first**: schema do Flyway quản lý, entity scaffold sinh, không dùng EF Core Migrations.

## 6. C# style

- Bật nullable; không dùng `!` để che warning nếu có thể xử lý bằng kiểm tra rõ ràng.
- Class service/repository nên `sealed` nếu không có ý định kế thừa.
- Constructor injection; không service locator, không `IServiceProvider` rải trong code nghiệp vụ.
- Ưu tiên `var` khi type đã rõ; dùng type tường minh cho public API và chỗ dễ nhầm.
- Không dùng public field; dùng property.
- Không dùng `DateTime.Now`; dùng `DateTimeOffset.UtcNow` hoặc `TimeProvider` khi cần test.
- ID dùng `Guid` nếu schema dùng kiểu UUID.
- Không hard-code connection string, secret, đường dẫn tuyệt đối.
- Method dài quá khoảng 50 dòng nên tách.
- Comment giải thích **vì sao**, không kể lại code; chi tiết theo mục 7.

## 7. Comment và XML documentation

### 7.1 Nguyên tắc chung

- Comment giải thích **vì sao**, không kể lại **code làm gì**.
- Chỉ comment khi code không tự nói rõ: business rule, workaround, trade-off, side effect, ràng buộc ẩn.
- Viết tiếng Việt có dấu, UTF-8; thuật ngữ kỹ thuật giữ tiếng Anh. Không emoji/icon trong comment.
- Không để code comment-out; xóa và dựa vào git history.
- Không dùng comment thay cho tên biến/hàm rõ ràng; đổi tên trước.
- Không ghi changelog, tác giả, ngày trong file; dùng commit/PR.
- Không dùng `#region` (đã cấm ở mục 2).

### 7.2 Comment thường

- Dùng `//`, có một space sau dấu.
- Đặt trên dòng code liên quan, cùng indentation.
- Câu ngắn, viết hoa đầu câu, kết thúc bằng dấu chấm nếu là câu.
- Tránh comment cuối dòng nếu dài; dùng dòng riêng phía trên.
- Không dùng `/* ... */` để comment code; chỉ dùng khi thật cần block ngắn.

Nên:

```csharp
// Giữ transaction vì trừ item và tạo order phải cùng commit.
await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
```

```csharp
// API bên thứ ba giới hạn 5 request/giây nên chờ trước khi retry.
await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
```

Không nên:

```csharp
// Khởi tạo biến i bằng 0.
var i = 0;

// Gọi service.
await _service.DoAsync(cancellationToken);
```

### 7.3 TODO/FIXME

- Mỗi TODO/FIXME phải có lý do và mã ticket/issue: `// TODO(#123): ...`.
- Không dùng TODO chung chung không ai xử lý.
- Không commit TODO cho việc bắt buộc phải xong trong PR hiện tại.

```csharp
// TODO(#142): thay bằng cache khi có Redis.
```

### 7.4 XML documentation cho API

- Bật `GenerateDocumentationFile`; Swashbuckle đọc file XML để sinh doc.
- Dùng `///` cho public API: controller action, DTO/field cần mô tả, interface service public.
- Controller action bắt buộc có:
  - `<summary>`: một câu mô tả hành vi nghiệp vụ.
  - `<param>` cho tham số không hiển nhiên.
  - `<response code="...">` khớp với `[ProducesResponseType]`.
- Summary bắt đầu bằng động từ, không mở đầu "Hàm này", "Method này".
- Không viết XML doc lặp lại tên method/field.
- Không cần XML doc cho private/internal nếu không có mục đích.

Ví dụ controller:

```csharp
/// <summary>Đăng nhập và trả JWT cho người chơi.</summary>
/// <param name="request">Email và mật khẩu.</param>
/// <response code="200">Đăng nhập thành công.</response>
/// <response code="401">Sai email hoặc mật khẩu.</response>
[HttpPost("login")]
[ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
public async Task<ActionResult<AuthTokenResponse>> Login(
    [FromBody] LoginRequest request,
    CancellationToken cancellationToken)
{
}
```

Ví dụ DTO field:

```csharp
public sealed record CreateOrderRequest
{
    /// <summary>Số tiền, đơn vị nhỏ nhất của currency (VND không có phần lẻ).</summary>
    public required long Amount { get; init; }

    /// <summary>Mã tiền tệ ISO 4217, ví dụ VND.</summary>
    public required string Currency { get; init; }
}
```

### 7.5 Comment trong test

- Tên test rõ ràng là chính; không cần comment lặp lại.
- Chỉ comment khi setup phức tạp, dữ liệu biên hoặc lý do chọn case.
- Có thể dùng `// Arrange`, `// Act`, `// Assert` nếu test dài; không bắt buộc.

### 7.6 Comment trong migration SQL

- Đầu file một comment ngắn nêu mục đích thay đổi.
- Không sửa file migration đã chạy; thay đổi mới tạo file mới.
- Không để comment-out câu SQL trong migration đã chạy.

## 8. Controller

- Controller mỏng: nhận request, gọi service, trả response.
- Không đặt business logic trong controller.
- Không inject `AppDbContext` vào controller.
- Route khớp doc Swagger/contract đã thống nhất; không tự đặt route khác.
- Dùng XML comments, `[ProducesResponseType]`, `[SwaggerOperation]` để Swashbuckle sinh doc đúng.
- Dùng attribute rõ ràng:

```csharp
[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthTokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthTokenResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
    }
}
```

- Truyền `CancellationToken` xuống service/repository.
- Trả `ActionResult<T>` hoặc `IActionResult`; không trả entity.
- Không bọc response trong envelope chung nếu business rule chưa quy định.
- Lỗi dùng `ProblemDetails` theo RFC 9457, media type `application/problem+json`.
- Không dùng version trong URL; version nằm trong `info.version` của Swagger doc.

## 9. DTO, validation, mapping

- DTO nằm trong feature, không nằm trong `Core`.
- Request/response là DTO riêng; không dùng entity làm DTO.
- DTO ưu tiên `record` nếu immutable.
- Validation cơ bản dùng DataAnnotations.
- Chỉ thêm FluentValidation khi rule phức tạp hoặc cần tái sử dụng nhiều nơi.
- Mapping entity ↔ DTO viết tay trong feature; không thêm AutoMapper nếu chưa có nhu cầu rõ.
- Không để DTO rò rỉ sang feature khác; nếu dùng chung thật, đưa contract lên `Core`.

## 10. Service

- Service chứa nghiệp vụ của feature.
- Service không biết HTTP, không nhận `HttpContext`, không trả `IActionResult`.
- Service gọi repository interface hoặc contract trong `Core`.
- Service không gọi thẳng repository của feature khác.
- Kết quả lỗi nghiệp vụ nên biểu diễn bằng exception có kiểm soát hoặc result type rõ ràng; không trả `null` mơ hồ.

## 11. Repository và EF Core

- Repository interface và implementation đặt trong feature.
- Repository là nơi duy nhất giao tiếp với `AppDbContext`.
- `AppDbContext` đặt trong `Core/Persistence`.
- Mỗi repository chỉ truy cập entity/DbSet của feature mình.
- Không query chéo DbSet của feature khác.
- Không trả `IQueryable` ra khỏi repository; materialize trước khi trả.
- Đọc dữ liệu dùng `AsNoTracking()` khi không cần update.
- Dùng async API của EF Core; không `.Result`, `.Wait()`.
- Không bật lazy loading; dùng `Include` tường minh khi cần.
- Tránh N+1 query; kiểm tra query khi thêm vòng lặp.
- Không dùng `EnsureCreated()` cho môi trường thật.
- Không dùng EF Core Migrations; schema do Flyway quản lý.
- Entity/DbContext do scaffold sinh thì không sửa tay; custom bằng partial class hoặc `IEntityTypeConfiguration` trong `Core/Persistence/Configurations`.

## 12. Logging, lỗi và cấu hình

- Dùng `ILogger<T>`, không `Console.WriteLine`.
- Log có cấu trúc, không nối chuỗi chứa secret/PII.
- Xử lý lỗi tập trung bằng middleware; không try/catch tràn lan trong controller.
- Không lộ stack trace hoặc thông tin nội bộ ra response production.
- Cấu hình qua `appsettings*.json`, biến môi trường hoặc user-secrets.
- Không commit `.env`, connection string thật, token, mật khẩu.
- Dùng `IOptions<T>` cho nhóm cấu hình; không đọc `IConfiguration` rải rác.

## 13. Async và hiệu năng

- Method I/O dùng async.
- Truyền `CancellationToken` xuyên suốt controller → service → repository.
- Không block thread bằng `.Result`, `.Wait()`, `Task.Run` cho I/O.
- Phân trang cho danh sách lớn; shape theo contract `{ items, page, pageSize, total }`.
- Không load toàn bộ bảng nếu chỉ cần một phần.

## 14. Test

Chiến lược đầy đủ theo cấp độ (unit, integration, system, UAT) và loại (functional, UI, API, performance, security, regression) xem [`docs/testing.md`](../testing.md).

- Test nằm trong project `src/RecreateTheWorld.Api.Tests`, không nằm trong project API.
- Cấu trúc test mirror theo feature: `Features/<Feature>/...`.
- Test service bằng unit test; test repository/EF bằng database thật hoặc PostgreSQL test container.
- Test controller/DI/HTTP pipeline bằng `WebApplicationFactory`.
- Tên test: `Method_Scenario_ExpectedResult`.
- Không mock `DbContext` nếu có thể dùng database thật.
- Không sửa test đang pass để che lỗi.
- Logic mới hoặc thay đổi hành vi phải có test.

## 15. Checklist trước khi commit và PR

### Trước khi commit

```text
[ ] Namespace khớp thư mục
[ ] File đúng vị trí, đúng tên theo quy ước
[ ] Controller mỏng, không có business logic
[ ] Không inject DbContext vào controller/service
[ ] DTO nằm trong feature, không trả entity
[ ] Repository chỉ dùng DbSet của feature mình
[ ] Có CancellationToken ở method async
[ ] Lỗi dùng ProblemDetails
[ ] Không hard-code secret/connection string
[ ] Swagger doc đúng route, request/response
[ ] Comment giải thích vì sao, không kể lại code
[ ] Controller action có XML doc summary và response khớp ProducesResponseType
[ ] Không còn code comment-out hoặc TODO thiếu mã issue
[ ] Migration mới, không sửa file migration đã chạy
[ ] Entity scaffold đã cập nhật nếu schema đổi
[ ] Có test cho logic mới hoặc thay đổi hành vi
[ ] Chạy dotnet build
[ ] Chạy dotnet test
[ ] Chạy dotnet csharpier src/RecreateTheWorld.Api --check
[ ] Chạy npm run check:format
[ ] Chạy npm run check:ci
[ ] Chạy npm run check:api nếu có đổi API (export + lint JSON)
[ ] Không đưa .env, bin/, obj/, secret vào thay đổi
[ ] Tài liệu liên quan đã cập nhật
```

### Trước khi tạo PR

```text
[ ] Commit message đúng Conventional Commits
[ ] Tên nhánh đúng quy ước repo
[ ] Đã rebase với nhánh đích, không tạo merge commit
[ ] Diff chỉ chứa thay đổi thuộc phạm vi task
[ ] Snapshot api-contract/openapi.json đã export lại và commit
[ ] CI local pass: build, test, format, check:api
[ ] Không có file build/sinh tự động hoặc file cá nhân trong diff
[ ] Mô tả PR nêu rõ thay đổi, cách test và phần chưa kiểm chứng
```

Quy ước nhánh, commit message và quy trình PR chi tiết theo [`AGENTS.md`](../../AGENTS.md).
