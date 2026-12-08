# Quy trình làm một API (code-first)

Hướng dẫn thực hành khi thêm hoặc sửa endpoint. Quy ước chi tiết xem [`api-contract/README.md`](../api-contract/README.md).

## 0. Nguyên tắc

- **Code là nguồn sự thật**: controller, DTO, attribute trong `Features/<Feature>/`.
- Swashbuckle sinh OpenAPI từ code; export `api-contract/openapi.json` làm snapshot cho CI và client.
- Markdown chỉ ghi nghiệp vụ, không chép schema.
- Không dùng OpenAPI Generator cho server; không sinh DTO/controller từ spec.
- Lỗi theo RFC 9457, media type `application/problem+json`.
- Version ghi ở `info.version` theo semver; không đặt version trong URL.

## 1. Chuẩn bị

Xác định rõ trước khi viết:

- Domain và feature: `Auth`, `Player`, `Inventory`...
- Path và method, ví dụ `GET /api/players/me`.
- `operationId` dạng `verbResource`, ví dụ `getCurrentPlayer`.
- Status code thành công/lỗi.
- Ai review, ticket nào.

Nếu feature nhiều nghiệp vụ, tạo design note từ `api-contract/template.md` trong `api-contract/<domain>/`.

## 2. Viết business rule bằng Markdown

Chỉ làm khi feature phức tạp hoặc ảnh hưởng nhiều module:

```bash
cp api-contract/template.md api-contract/<domain>/<feature>.md
```

Design note ghi:

- Mục tiêu nghiệp vụ, luồng xử lý.
- Side effect, transaction, idempotency.
- Cách FE xử lý lỗi.
- Câu hỏi mở, quyết định đã chốt.

Không chép lại schema hay JSON request/response; schema nằm trong code.

## 3. Triển khai feature

```text
Features/<Feature>/
├── Controllers/<Feature>Controller.cs
├── DTOs/
├── Repositories/
├── Services/
├── Validators/
└── <Feature>ServiceCollectionExtensions.cs
```

Quy tắc:

- DTO nằm trong feature, ưu tiên `record`.
- Request/response là DTO riêng, không dùng entity.
- Validation cơ bản dùng DataAnnotations.
- Controller mỏng, gọi service; không inject `AppDbContext`.
- Truyền `CancellationToken` xuống service/repository.
- Đăng ký DI bằng `*ServiceCollectionExtensions`, gọi trong `Program.cs`.

## 4. Mô tả API bằng attribute và XML comments

Swashbuckle đọc code để sinh doc, nên thông tin phải nằm trong code:

```csharp
/// <summary>Lấy hồ sơ người chơi hiện tại.</summary>
/// <response code="200">Hồ sơ người chơi.</response>
/// <response code="401">Chưa đăng nhập hoặc token hết hạn.</response>
[HttpGet("me")]
[ProducesResponseType(typeof(CurrentPlayerResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
[Produces("application/json")]
public async Task<ActionResult<CurrentPlayerResponse>> GetMe(
    CancellationToken cancellationToken)
{
}
```

Quy tắc:

- Mỗi operation có `summary`, `tags`, `operationId` (Swashbuckle lấy từ tên method/route).
- Khai báo `[ProducesResponseType]` cho mọi status code thực tế.
- Dùng XML comments cho field/DTO cần mô tả.
- Lỗi dùng `ProblemDetails` theo RFC 9457.
- Không bật Swagger ở production.

## 5. Cấu hình Swashbuckle

Trong `Program.cs`:

- `SwaggerDoc` có title, version, description.
- `IncludeXmlComments` khi có file XML.
- Security scheme Bearer JWT nếu API cần auth.
- `servers` cho dev/test/production (dùng filter hoặc document filter).

Version trong `SwaggerDoc` là `info.version` của contract; tăng theo semver khi API đổi.

## 6. Export và lint contract

```bash
npm run api:export   # build API + export api-contract/openapi.json
npm run check:api    # export + lint JSON
```

Lệnh gốc nếu cần chạy tay:

```bash
dotnet build src/RecreateTheWorld.Api

dotnet swagger tofile \
  --output api-contract/openapi.json \
  src/RecreateTheWorld.Api/bin/Debug/net8.0/RecreateTheWorld.Api.dll \
  v1

npx redocly lint --config api-contract/redocly.yaml api-contract/openapi.json
```

Quy tắc:

- `api-contract/openapi.json` là file sinh tự động, không sửa tay.
- Commit snapshot JSON để CI diff và client generation ổn định.
- Nếu lint lỗi, sửa code/attribute hoặc rule trong `redocly.yaml`, không sửa JSON.
- API dùng minimal hosting (top-level `Program.cs`), nên `SwaggerHostFactory` trong project API dựng service container cho Swashbuckle CLI. Khi đổi cấu hình service trong `Program.ConfigureServices`, CLI export vẫn dùng chung cấu hình đó; không tạo `Startup` song song.

## 7. Xem và manual test

```bash
npm run dotnet:run   # dotnet watch
# hoặc: dotnet run --project src/RecreateTheWorld.Api
```

- Swagger UI: `http://localhost:5000/swagger`
- Test API: `http://localhost:5001/swagger`
- Dùng nút Try it out để gọi thử endpoint.
- Có thể dùng file `.http` hoặc Postman/Bruno cho request có auth.

## 8. Test hành vi

- Unit test cho service.
- Integration test cho controller/DI/HTTP pipeline bằng `WebApplicationFactory`.
- Repository/EF test bằng PostgreSQL thật hoặc container.
- Assert response khớp status code và schema đã khai báo.
- Logic mới hoặc thay đổi hành vi phải có test.

## 9. Tăng version khi API đổi

Sửa version trong `SwaggerDoc` (và `info.version` của snapshot sau khi export):

| Thay đổi | Loại | Tăng |
|---|---|---|
| Thêm endpoint, thêm field tùy chọn, thêm mã lỗi | Tương thích ngược | `MINOR` |
| Xóa/đổi kiểu field, đổi status code, đổi ý nghĩa | Breaking | `MAJOR` |
| Sửa mô tả, ví dụ, lỗi chính tả | Không đổi hành vi | `PATCH` |

Breaking change phải có kế hoạch deprecation (`Deprecation`, `Sunset`) trước khi tắt.

## 10. Sinh client (chỉ khi cần)

Chỉ generate client, không generate server DTO/controller:

```bash
# C# cho Unity (netstandard2.1)
npx --yes @openapitools/openapi-generator-cli generate \
  -i api-contract/openapi.json \
  -g csharp \
  -o src/RecreateTheWorld.ApiClient \
  --additional-properties=packageName=RecreateTheWorld.ApiClient,library=httpclient,targetFramework=netstandard2.1

# TypeScript cho web
npx --yes openapi-typescript api-contract/openapi.json \
  -o src/download-web/src/api/schema.d.ts
```

Không sửa file sinh tự động bằng tay; export lại JSON rồi generate lại.

## 11. Checklist nhanh

- [ ] DTO/controller nằm đúng `Features/<Feature>/`
- [ ] Controller mỏng, không có business logic
- [ ] Có XML comments và `[ProducesResponseType]` cho status thực tế
- [ ] Response lỗi dùng `ProblemDetails` theo RFC 9457
- [ ] Danh sách có phân trang `{ items, page, pageSize, total }` nếu cần
- [ ] Tên field `camelCase`, enum `UPPER_SNAKE_CASE`, thời gian ISO 8601 UTC
- [ ] Version semver đã tăng đúng
- [ ] Export + lint `api-contract/openapi.json` pass
- [ ] Swagger UI hiển thị đúng endpoint và schema
- [ ] Có test cho logic mới
- [ ] Design note (nếu có) đã cập nhật, không chép schema
