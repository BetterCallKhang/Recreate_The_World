# Testing - .NET Backend

Tài liệu kiểm thử riêng cho backend `src/RecreateTheWorld.Api` và test project `src/RecreateTheWorld.Api.Tests`.

Chiến lược chung của repo (phân loại cấp độ/loại test cho mọi stack) xem [`docs/testing.md`](../testing.md). Tài liệu này chỉ đi vào chi tiết backend .NET: cấu trúc test, package, cách viết unit/integration test, lọc test và gate CI.

Quy ước code backend xem [`coding-conventions.md`](coding-conventions.md); lệnh chạy xem [`workflow.md`](workflow.md) và [`docs/command.md`](../command.md).

## 1. Trạng thái hiện tại

- Test project đã tách khỏi API project, target `net8.0`, dùng xUnit.
- Đã có unit test cho `AuthService`, `JwtTokenService`, `BcryptPasswordHasher`, `LoginRequest` và integration test HTTP pipeline cho `POST /api/auth/login` bằng `WebApplicationFactory`.
- Đã có `Microsoft.AspNetCore.Mvc.Testing` và `Testcontainers.PostgreSql`; integration test repository dùng PostgreSQL thật qua Testcontainers.
- CI hiện chưa có job chạy `dotnet test`; job `api_contract` chỉ build API và lint OpenAPI. Vì vậy test backend phải chạy local trước khi mở PR cho tới khi bổ sung job.
- `Program.cs` dùng top-level statements, nên đã có `public partial class Program { }` ở cuối file để `WebApplicationFactory` truy cập entry point.

Package hiện có trong test project:

| Package | Version | Dùng cho |
|---|---|---|
| `Microsoft.AspNetCore.Mvc.Testing` | `8.0.34` | Integration test HTTP pipeline |
| `Microsoft.EntityFrameworkCore` | `8.0.11` | API EF Core dùng trong test/fixture DB |
| `Microsoft.EntityFrameworkCore.Relational` | `8.0.11` | Đồng bộ line EF Core |
| `Microsoft.NET.Test.Sdk` | `17.14.1` | Chạy test |
| `Testcontainers.PostgreSql` | `3.10.0` | PostgreSQL container cho integration test |
| `xunit` | `2.9.3` | Framework test |
| `xunit.runner.visualstudio` | `2.8.2` | Chạy test trong IDE/CLI |
| `coverlet.collector` | `6.0.4` | Thu coverage |

## 2. Cấp độ test áp dụng cho backend

| Cấp độ | Phạm vi backend | Công cụ | Chạy khi |
|---|---|---|---|
| Unit | Service, validator, helper thuần; không HTTP, không database thật | xUnit | Mỗi PR |
| Integration | Controller + DI + middleware + validation; repository + EF + PostgreSQL | `WebApplicationFactory`, Testcontainers PostgreSQL | Mỗi PR (phần nhẹ), nightly (phần nặng) |
| System | Gọi HTTP black-box vào API đã deploy ở staging | `HttpClient` + xUnit, hoặc k6 cho performance | Nightly, trước release |
| Acceptance (UAT) | Không tự động hóa; stakeholder kiểm tra nghiệp vụ | Checklist Markdown | Trước release |

Loại test (Functional, Security, Regression, Performance...) áp dụng theo [`docs/testing.md`](../testing.md) mục 1. Với backend, mỗi thay đổi hành vi mới tối thiểu phải có unit test; thay đổi chạm HTTP/DI/DB phải có integration test.

## 3. Công cụ và package

### 3.1 Đang dùng

Chỉ dùng xUnit assertion có sẵn. Chỉ thêm FluentAssertions nếu team thống nhất; không trộn nhiều style assertion trong cùng suite.

### 3.2 Thêm khi cần

| Nhu cầu | Package/tool | Ghi chú |
|---|---|---|
| Integration HTTP/DI | `Microsoft.AspNetCore.Mvc.Testing` `8.0.x` | `WebApplicationFactory<Program>`, dùng `TestServer` in-memory pipeline |
| PostgreSQL thật trong test | `Testcontainers.PostgreSql` | Cần Docker; container dùng image `postgres:16-alpine` |
| Reset dữ liệu giữa test | `Respawn` | Tùy chọn khi không rollback transaction |
| Mock dependency | `NSubstitute` | Chỉ khi không thể dùng fake/implementation thật |
| System test HTTP | `HttpClient` + xUnit | Có thể tách project riêng khi suite lớn |
| Performance | k6 | Script JS, chạy ngoài xUnit |
| Security scan | `dotnet list package --vulnerable` | Chạy nightly cùng secret scan |
| BDD/acceptance | Reqnroll | Chỉ khi stakeholder cần đọc kịch bản |

Không dùng:

- `Microsoft.EntityFrameworkCore.InMemory` để test repository PostgreSQL, vì hành vi SQL, constraint, kiểu dữ liệu và transaction khác thật.
- Mock `DbContext` hoặc `DbSet`; dùng PostgreSQL thật (container) hoặc test fixture có database riêng.
- Package chỉ để dùng một hàm nhỏ; ưu tiên BCL và code hiện có.

## 4. Cấu trúc thư mục test

Test nằm trong `src/RecreateTheWorld.Api.Tests`, mirror theo feature và tầng của code production:

```text
src/RecreateTheWorld.Api.Tests/
├── Core/
│   ├── Common/                     # test response/middleware dùng chung
│   └── Persistence/                # test EF configuration nếu cần
├── Features/
│   ├── Auth/
│   │   ├── Controllers/            # integration test controller/HTTP
│   │   ├── Repositories/           # integration test repository + PostgreSQL
│   │   ├── Services/               # unit test nghiệp vụ
│   │   └── Validators/             # unit test validation
│   └── Health/
├── Integration/                    # WebApplicationFactory, fixture HTTP dùng chung
├── TestSupport/                    # fixture, seed, fake, helper dùng chung
└── RecreateTheWorld.Api.Tests.csproj
```

Quy tắc vị trí:

| Code cần test | Test đặt tại |
|---|---|
| `Features/<Feature>/Services/<X>Service.cs` | `Features/<Feature>/Services/<X>ServiceTests.cs` |
| `Features/<Feature>/Validators/<X>Validator.cs` | `Features/<Feature>/Validators/<X>ValidatorTests.cs` |
| `Features/<Feature>/Repositories/<X>Repository.cs` | `Features/<Feature>/Repositories/<X>RepositoryTests.cs` |
| Controller/endpoint của feature | `Features/<Feature>/Controllers/<X>ControllerTests.cs` hoặc `Integration/Api/` nếu dùng chung factory |

Không đặt test trong `src/RecreateTheWorld.Api` vì test sẽ bị compile vào assembly production. Không tạo project test mới khi suite hiện tại còn chạy nhanh; chỉ tách khi cần chạy môi trường khác hoặc suite quá chậm.

Đặt tên file và method:

- File: `<TypeUnderTest>Tests.cs`.
- Method: `Method_Scenario_ExpectedResult`, ví dụ `Login_WrongPassword_ReturnsUnauthorized`.
- Một test một hành vi; không phụ thuộc thứ tự chạy hoặc dữ liệu còn lại từ test khác.

## 5. Trait và lọc test

Gắn `[Trait]` ở cấp class hoặc method để CI lọc theo cấp độ và loại:

```csharp
[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class AuthServiceTests
{
}
```

Giá trị dùng thống nhất:

| Trait | Giá trị |
|---|---|
| `Level` | `Unit`, `Integration`, `System` |
| `Type` | `Functional`, `Security`, `Regression`, `Performance` |

Lệnh lọc:

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit"
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration"
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&Type=Functional"
```

Test chậm hoặc cần Docker phải gắn `Level=Integration` để không chặn PR nhẹ. Không để test flaky; nếu flaky phải sửa hoặc tắt tạm kèm ticket.

## 6. Unit test

### 6.1 Phạm vi

- Service: logic nghiệp vụ, nhánh lỗi, biên dữ liệu.
- Validator: rule hợp lệ/không hợp lệ.
- Helper/mapping thuần: chỉ test khi có logic rẽ nhánh đáng kể.
- Không unit test controller chỉ để tăng coverage; controller được phủ bằng integration test.

### 6.2 Quy tắc

- Không gọi database, HTTP, filesystem, mạng ngoài.
- Inject dependency qua constructor; dùng fake/stub viết tay hoặc `NSubstitute` khi cần.
- Không dùng `DateTime.Now`/`DateTime.UtcNow`; inject `TimeProvider` hoặc clock để test deterministic.
- Không mock `DbContext`; nếu service cần repository, thay repository bằng fake ở tầng interface.
- Không test private method; test qua public API của type.
- Không assert implementation detail (số lần gọi nội bộ) trừ khi đó là hợp đồng quan trọng.
- Bug fix phải kèm regression test tái hiện lỗi cũ.

### 6.3 Ví dụ

```csharp
[Trait("Level", "Unit")]
[Trait("Type", "Functional")]
public sealed class AuthServiceTests
{
    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        var repository = new FakeAuthRepository();
        var service = new AuthService(repository);

        // Act
        var result = await service.LoginAsync("player@example.com", "wrong-password");

        // Assert
        Assert.False(result.Succeeded);
    }
}
```

Với nhiều bộ dữ liệu, dùng `[Theory]` + `[InlineData]` thay vì copy test:

```csharp
[Theory]
[InlineData("", false)]
[InlineData("not-an-email", false)]
[InlineData("player@example.com", true)]
public void Validate_Email_ReturnsExpected(string email, bool expected)
{
    var validator = new LoginRequestValidator();
    var request = new LoginRequest { Email = email, Password = "secret" };

    var result = validator.Validate(request);

    Assert.Equal(expected, result.IsValid);
}
```

## 7. Integration test

### 7.1 HTTP pipeline với `WebApplicationFactory`

Dùng để kiểm tra controller, routing, DI, middleware, validation, status code và schema response. `WebApplicationFactory` chạy pipeline thật trong bộ nhớ, không cần mở port.

Điều kiện cần:

- `Microsoft.AspNetCore.Mvc.Testing` bản `8.0.x` (đã cài).
- `public partial class Program { }` ở cuối `src/RecreateTheWorld.Api/Program.cs` để test project truy cập được entry point.

Ví dụ tối thiểu:

```csharp
[Trait("Level", "Integration")]
[Trait("Type", "Functional")]
public sealed class HealthEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Get_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
```

Khi cần thay cấu hình hoặc database, dùng `factory.WithWebHostBuilder(...)`. Nếu thay `AppDbContext`, phải remove registration cũ trước khi add lại; không để test vô tình trỏ vào database dev.

Phải kiểm tra cho endpoint mới:

- Response thành công (200/201) và schema body.
- Validation lỗi trả 400 kèm `ProblemDetails`.
- Auth thiếu/sai trả 401; không đủ quyền trả 403.
- Không lộ stack trace hoặc thông tin nội bộ.

### 7.2 Repository + EF + PostgreSQL

Dùng PostgreSQL thật qua Testcontainers, không dùng InMemory:

```csharp
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
```

Quy tắc database test:

- Mỗi test run dùng database/container riêng; không trỏ vào database dev dùng chung.
- Áp schema bằng chính file `Core/Persistence/Database/migrations/V*.sql` theo thứ tự, hoặc chạy Flyway nếu muốn giống production. Không dùng `EnsureCreated()`.
- Seed dữ liệu tối thiểu ngay trong test/fixture; không dùng dữ liệu production.
- Cô lập test bằng transaction rollback hoặc `Respawn`; tránh test phụ thuộc dữ liệu còn lại.
- Test cả constraint, kiểu dữ liệu và transaction quan trọng, vì đây là phần InMemory không mô phỏng được.
- Không mock `DbContext`; nếu cần kiểm tra query, dùng database thật.

### 7.3 Test data

- Tạo entity qua builder/helper trong `TestSupport`, không copy chuỗi setup dài giữa các test.
- Dùng email/tên/ID cố định, dễ đọc; tránh `Guid.NewGuid()` nếu test cần assert giá trị.
- Không dùng `Random` không seed hoặc phụ thuộc giờ hệ thống.

## 8. System test

Chỉ thêm khi có môi trường staging và luồng nghiệp vụ quan trọng cần kiểm tra end-to-end. Đặc điểm:

- Gọi HTTP thật bằng `HttpClient`, không dùng `TestServer`.
- Có base URL, credential và dữ liệu seed riêng cho staging.
- Không chạy mỗi PR nếu phụ thuộc môi trường; chạy nightly hoặc trước release.
- Có thể tách project riêng khi cần cấu hình khác test project hiện tại.

Performance và security không chạy trong xUnit mặc định; dùng k6, OWASP ZAP baseline và `dotnet list package --vulnerable` theo lịch nightly.

## 9. Coverage và lệnh chạy

```bash
# Toàn bộ test backend
dotnet test src/RecreateTheWorld.Api.Tests

# Chỉ unit hoặc integration
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit"
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Integration"

# Coverage dạng Cobertura
dotnet test src/RecreateTheWorld.Api.Tests \
  --collect:"XPlat Code Coverage" \
  --results-directory TestResults
```

Quy ước coverage:

- Chưa đặt ngưỡng coverage cứng; ưu tiên test hành vi quan trọng và nhánh lỗi.
- Coverage dùng để tìm vùng chưa test, không phải mục tiêu để viết test hình thức.
- Không commit `TestResults/`, `bin/`, `obj/`.

## 10. CI/CD

Mục tiêu gate:

| Giai đoạn | Test chạy | Ghi chú |
|---|---|---|
| Mỗi PR | Unit + integration nhẹ, build API, lint OpenAPI | Chặn lỗi nhanh |
| Nightly | Integration đầy đủ với Testcontainers, system test, performance/security scan | Bắt lỗi môi trường và hồi quy |
| Trước release | Regression đầy đủ, coverage report, UAT | Quyết định phát hành |

Hiện trạng: workflow CI chưa có job `dotnet test`; chỉ có job `api_contract` build API và lint OpenAPI. Khi bổ sung job backend test:

- Setup .NET SDK 8 và `dotnet tool restore`.
- Chạy `dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit"` ở bước PR.
- Chạy integration test với PostgreSQL service hoặc Testcontainers ở nightly.
- Lưu kết quả test và coverage làm artifact.
- Test fail thuộc gate phải chặn merge.

Chi tiết workflow xem [`docs/ci.md`](../ci.md).

## 11. Checklist cho feature backend

- [ ] Logic nghiệp vụ mới có unit test
- [ ] Có test cho nhánh lỗi và dữ liệu biên
- [ ] Endpoint mới có integration test thành công, validation 400, auth 401/403
- [ ] Thay đổi repository/EF có test với PostgreSQL thật
- [ ] Sửa hành vi cũ có regression test
- [ ] Test deterministic, không phụ thuộc giờ hệ thống/random/mạng ngoài
- [ ] Test có `[Trait]` đúng `Level` và `Type`
- [ ] `dotnet test src/RecreateTheWorld.Api.Tests` pass local
- [ ] `dotnet csharpier src/RecreateTheWorld.Api --check` pass
- [ ] Không commit `TestResults/`, `bin/`, `obj/`, secret hoặc dữ liệu production

## 12. Liên kết

- Phân loại test toàn repo: [`docs/testing.md`](../testing.md)
- Quy ước code backend: [`coding-conventions.md`](coding-conventions.md)
- Workflow backend: [`workflow.md`](workflow.md)
- Kiến trúc backend: [`architecture.md`](architecture.md)
- Tech stack backend: [`tech-stack.md`](tech-stack.md)
- Lệnh trong dự án: [`docs/command.md`](../command.md)
- CI: [`docs/ci.md`](../ci.md)
