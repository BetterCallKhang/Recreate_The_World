# API Contract

Thư mục này giữ **quy ước API** và **business rule** cho frontend (Unity client, web) và backend (PostgreSQL + API).

Mô hình đang dùng: **code-first**. Code trong `src/RecreateTheWorld.Api/Features/` là nguồn sự thật; Swashbuckle sinh OpenAPI và export thành [`openapi.json`](openapi.json) để CI kiểm tra và generate client.

## 1. Chuẩn áp dụng

| Hạng mục | Lựa chọn |
|---|---|
| Nguồn sự thật | Code C# (controller, DTO, attribute) |
| Sinh đặc tả | Swashbuckle, export `api-contract/openapi.json` |
| Phiên bản OpenAPI | `3.0.x` do Swashbuckle sinh |
| Tài liệu cho người đọc | Swagger UI ở Development + Markdown nghiệp vụ |
| Định dạng lỗi | RFC 9457 Problem Details |
| Kiểu API | REST trên HTTPS, JSON |
| Version | Semver trong `info.version`; không đặt trong URL |
| Lint | Redocly CLI (`redocly.yaml`) |

`openapi.json` là file sinh tự động, không sửa tay.

## 2. Cấu trúc thư mục

```text
api-contract/
├── README.md              # quy ước và quy trình
├── openapi.json           # snapshot sinh từ Swashbuckle, commit để CI diff
├── redocly.yaml           # cấu hình lint
├── template.md            # khung design note nghiệp vụ
└── <domain>/
    └── <feature>.md        # business rule, side effect, cách FE xử lý lỗi
```

- Business rule đặt trong `api-contract/<domain>/<feature>.md`.
- Không tạo file YAML spec, `paths/`, `components/`; schema nằm trong code.
- `api-contract/dist/` và `api-contract/docs/` là output sinh tự động, không commit.

Đặt tên file: chữ thường, dùng `-`, không dấu tiếng Việt, không khoảng trắng.

## 3. Vai trò từng file

| File | Chứa gì |
|---|---|
| `openapi.json` | Snapshot OpenAPI sinh từ code; dùng cho CI và client generation |
| `redocly.yaml` | Cấu hình lint |
| `template.md` | Khung design note |
| `<domain>/<feature>.md` | Nghiệp vụ, side effect, cách FE xử lý lỗi, câu hỏi mở |

Design note **không** chép lại schema. Khi code và note lệch nhau, sửa code (và note) trong cùng thay đổi.

## 4. Quy ước URL

- Base URL: `https://<host>/api`.
- Không đặt version trong URL: dùng `GET /api/players`, không dùng `/api/v1/players`.
- Danh từ số nhiều, chữ thường, dùng `-`: `/players`, `/inventory-items`.
- Không dùng động từ trong path; hành động đặc biệt dùng sub-resource: `POST /api/players/{id}/level-up`.
- Mỗi operation có `operationId` duy nhất, dạng `verbResource` (ví dụ `login`, `getPlayer`, `listInventoryItems`).

## 5. Quy ước dữ liệu

| Loại | Quy ước | Ví dụ |
|---|---|---|
| Tên field JSON | `camelCase` | `displayName`, `createdAt` |
| Enum | `UPPER_SNAKE_CASE` | `"IN_PROGRESS"` |
| Boolean | Tiền tố `is`/`has`/`can` | `isActive`, `hasPassword` |
| ID | Chuỗi (UUID), không trả số thứ tự nội bộ | `"0193a1b2-..."` |
| Thời gian | ISO 8601 UTC, hậu tố `Z` | `"2026-12-05T10:00:00Z"` |
| Ngày | `YYYY-MM-DD` | `"2026-12-05"` |
| Tiền tệ | Số nguyên đơn vị nhỏ nhất + `currency` | `{ "amount": 150000, "currency": "VND" }` |
| Số thực | Dùng `number`, ghi rõ đơn vị trong mô tả | `1.5` (giây) |
| Field tùy chọn | Bỏ hẳn field khi không có | — |
| `null` | Chỉ dùng khi muốn xóa giá trị (PATCH) | — |

Không dùng `snake_case`, không viết tắt khó hiểu, không đổi tên field giữa các endpoint cùng ý nghĩa.

## 6. Response thành công (RFC 9110)

Chuẩn nền: **RFC 9110 — HTTP Semantics** (thay RFC 7231). Status code và ngữ nghĩa response tuân theo mục `15.3 Successful Responses`; không tự đặt status ngoài chuẩn.

Nguyên tắc:

- Trả body trực tiếp, **không bọc envelope** `{ code, message, data }`. Đây là quy ước dự án; RFC 9110 không bắt buộc cấu trúc body.
- Body JSON theo **RFC 8259**, gửi với `Content-Type: application/json; charset=utf-8` (RFC 9110 §8.3).
- Chỉ trả body khi có representation. `204` không có body.
- Dùng đúng ngữ nghĩa method: `GET` an toàn, `PUT`/`DELETE` idempotent (RFC 9110 §9.2).

| Status | RFC 9110 | Dùng khi | Body / header |
|---|---|---|---|
| `200 OK` | §15.3.1 | GET, PUT, PATCH thành công và có representation | Body là resource/kết quả; có thể kèm `ETag` |
| `201 Created` | §15.3.2 | POST tạo resource mới | Body là resource vừa tạo + `Location` (§10.2.2) |
| `202 Accepted` | §15.3.3 | Đã nhận request, xử lý bất đồng bộ, chưa hoàn tất | Body mô tả trạng thái và nơi theo dõi |
| `204 No Content` | §15.3.5 | Thành công, không cần trả representation (DELETE, PUT/PATCH không body) | Không body, kết thúc sau header |
| `206 Partial Content` | §15.3.7 | Trả một phần resource theo `Range` | Body là phần được yêu cầu + `Content-Range` (§14.4) |

Lưu ý theo RFC 9110:

- `201`: `Location` trỏ tới resource mới; nếu thiếu, target URI được coi là resource mới (§15.3.2).
- `202`: chỉ xác nhận đã nhận, không phải kết quả cuối; response nên chỉ ra cách theo dõi tiến trình.
- `204`: không được có content; không dùng nếu cần trả metadata hay representation.
- `200` cho GET danh sách dùng object phân trang bên dưới.
- Có thể dùng `ETag`/`If-None-Match` cho GET và `If-Match` cho PUT/PATCH (§8.8, §13.1) để kiểm soát phiên bản.

Danh sách và phân trang:

RFC 9110 không quy định cấu trúc phân trang trong body. Dự án dùng quy ước nội bộ, tham khảo AIP-158:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "total": 0
}
```

Nếu client cần điều hướng trang, có thể bổ sung header `Link` theo RFC 8288 thay vì thêm field vào body.

### 6.1 Ví dụ cụ thể

`200 OK` cho một resource:

```http
GET /api/players/me HTTP/1.1
Host: localhost:5000
Authorization: Bearer <jwt>
Accept: application/json
```

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
ETag: "9f2c1a"
```

```json
{
  "id": "0193a1b2-7c4d-7e3f-9a10-2b3c4d5e6f70",
  "displayName": "Khang",
  "level": 12,
  "isActive": true,
  "createdAt": "2026-12-07T10:00:00Z"
}
```

`200 OK` cho danh sách có phân trang:

```http
GET /api/players?page=1&pageSize=20 HTTP/1.1
Host: localhost:5000
Accept: application/json
```

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
```

```json
{
  "items": [
    {
      "id": "0193a1b2-7c4d-7e3f-9a10-2b3c4d5e6f70",
      "displayName": "Khang",
      "level": 12
    },
    {
      "id": "0193a1b2-8d5e-7f40-ab21-3c4d5e6f7081",
      "displayName": "Lan",
      "level": 7
    }
  ],
  "page": 1,
  "pageSize": 20,
  "total": 2
}
```

`201 Created` khi POST tạo resource:

```http
POST /api/players HTTP/1.1
Host: localhost:5000
Content-Type: application/json
```

```json
{
  "displayName": "Khang"
}
```

```http
HTTP/1.1 201 Created
Location: /api/players/0193a1b2-7c4d-7e3f-9a10-2b3c4d5e6f70
Content-Type: application/json; charset=utf-8
```

```json
{
  "id": "0193a1b2-7c4d-7e3f-9a10-2b3c4d5e6f70",
  "displayName": "Khang",
  "level": 1,
  "isActive": true,
  "createdAt": "2026-12-07T10:00:00Z"
}
```

`202 Accepted` khi xử lý bất đồng bộ:

```http
POST /api/matches HTTP/1.1
Host: localhost:5000
Content-Type: application/json
```

```json
{
  "opponentId": "0193a1b2-8d5e-7f40-ab21-3c4d5e6f7081"
}
```

```http
HTTP/1.1 202 Accepted
Content-Type: application/json; charset=utf-8
Location: /api/jobs/0193a1b2-9e6f-7041-bc32-4d5e6f708192
```

```json
{
  "jobId": "0193a1b2-9e6f-7041-bc32-4d5e6f708192",
  "status": "PENDING"
}
```

`204 No Content` khi DELETE thành công:

```http
DELETE /api/players/0193a1b2-7c4d-7e3f-9a10-2b3c4d5e6f70 HTTP/1.1
Host: localhost:5000
Authorization: Bearer <jwt>
```

```http
HTTP/1.1 204 No Content
```

Không có body, không gửi `Content-Type`, không gửi JSON rỗng.

`206 Partial Content` khi trả một phần file:

```http
GET /api/files/0193a1b2-7c4d-7e3f-9a10-2b3c4d5e6f70 HTTP/1.1
Host: localhost:5000
Range: bytes=0-1023
```

```http
HTTP/1.1 206 Partial Content
Content-Type: application/octet-stream
Content-Range: bytes 0-1023/5000
```

Body là 1024 byte đầu của file.

### 6.2 Cách làm sai

Không bọc envelope:

```json
{
  "code": 200,
  "message": "Success",
  "data": { "id": "..." }
}
```

Không trả lỗi bằng `200 OK`:

```http
HTTP/1.1 200 OK
```

```json
{
  "success": false,
  "error": "Email hoặc mật khẩu không đúng"
}
```

Lỗi phải dùng status đúng và `application/problem+json` theo mục 7.

## 7. Response lỗi theo RFC 9457

Mọi lỗi trả `Content-Type: application/problem+json`.

- Lỗi thường (`401`, `403`, `404`, `409`, `422`, `429`, `500`, `503`...) dùng schema `ProblemDetails`.
- Riêng lỗi `400` dùng `ValidationProblemDetails` (kế thừa `ProblemDetails`, thêm mảng `errors[]` bắt buộc).

Ví dụ `401` dùng `ProblemDetails` (không có `errors`):

```json
{
  "type": "https://api.recreate-the-world.local/errors/auth-invalid-credentials",
  "title": "Invalid credentials",
  "status": 401,
  "code": "AUTH_INVALID_CREDENTIALS",
  "detail": "Email hoặc mật khẩu không đúng.",
  "instance": "/api/auth/login",
  "traceId": "0af7651916cd43dd8448eb211c80319c"
}
```

Ví dụ `400` dùng `ValidationProblemDetails` (có `errors[]`):

```json
{
  "type": "https://api.recreate-the-world.local/errors/validation-invalid-request",
  "title": "Invalid request",
  "status": 400,
  "code": "VALIDATION_INVALID_REQUEST",
  "detail": "Dữ liệu gửi lên không hợp lệ.",
  "instance": "/api/auth/login",
  "traceId": "0af7651916cd43dd8448eb211c80319c",
  "errors": [
    {
      "field": "email",
      "code": "INVALID_FORMAT",
      "message": "Email không hợp lệ"
    }
  ]
}
```

Quy tắc mã lỗi: `DOMAIN_REASON`, chữ in hoa, `_` phân tách. Domain theo module (`AUTH`, `PLAYER`, `INVENTORY`...). Không đổi mã đã phát hành; thêm mã mới thì khai báo thêm `[ProducesResponseType]` tương ứng.

### 7.1 Bảng mã lỗi nền

| HTTP | `code` | Khi nào | FE xử lý |
|---|---|---|---|
| 400 | `VALIDATION_INVALID_REQUEST` | Body/query sai định dạng, thiếu field | Hiện lỗi theo `errors[]` |
| 401 | `AUTH_UNAUTHENTICATED` | Thiếu, sai hoặc hết hạn token | Xóa token, về màn đăng nhập |
| 401 | `AUTH_INVALID_CREDENTIALS` | Sai email/mật khẩu khi login | Hiện thông báo tại form |
| 401 | `AUTH_INVALID_REFRESH_TOKEN` | Refresh token sai, hết hạn, sai loại hoặc không dùng được | Xóa phiên, về màn đăng nhập |
| 403 | `AUTH_FORBIDDEN` | Không đủ quyền | Hiện thông báo, không retry |
| 403 | `AUTH_ACCOUNT_DISABLED` | Tài khoản bị khóa/vô hiệu hóa | Hiện thông báo, hướng dẫn hỗ trợ |
| 404 | `RESOURCE_NOT_FOUND` | Không tìm thấy tài nguyên | Hiện thông báo hoặc về danh sách |
| 409 | `RESOURCE_CONFLICT` | Trùng dữ liệu, xung đột trạng thái | Hiện thông báo, cho người dùng sửa |
| 422 | `BUSINESS_RULE_VIOLATION` | Vi phạm nghiệp vụ | Hiện lỗi cụ thể |
| 429 | `RATE_LIMITED` | Vượt giới hạn request | Backoff theo `Retry-After` |
| 500 | `INTERNAL_ERROR` | Lỗi server | Hiện lỗi chung, ghi lại `traceId` |
| 503 | `SERVICE_UNAVAILABLE` | Bảo trì, quá tải | Thử lại sau, hiện thông báo |

## 8. Phân trang, lọc, sắp xếp

- Phân trang: `?page=1&pageSize=20` (mặc định `page=1`, `pageSize=20`, tối đa `100`).
- Sắp xếp: `?sort=-createdAt` (`-` là giảm dần, nhiều field: `sort=status,-createdAt`).
- Lọc: tên field trực tiếp `?status=ACTIVE`; khoảng giá trị `?createdFrom=&createdTo=`.
- Response danh sách: `{ items, page, pageSize, total }`.

Nếu danh sách lớn hoặc cần ổn định khi có dữ liệu mới, ghi rõ trong design note để chuyển sang cursor pagination.

## 9. Auth và header

| Header | Chiều | Ghi chú |
|---|---|---|
| `Authorization` | Request | `Bearer <jwt>` cho endpoint cần đăng nhập |
| `Content-Type` | Request | `application/json; charset=utf-8` |
| `Accept` | Request | `application/json` hoặc `application/problem+json` |
| `X-Request-Id` | Request | Client sinh UUID, dùng để trace |
| `X-Api-Version` | Request | Chỉ gửi khi có từ hai major chạy song song; mặc định bỏ trống |
| `Idempotency-Key` | Request | Cho POST cần chống retry trùng (tùy endpoint) |
| `Location` | Response | Trả cùng `201 Created` |
| `Retry-After` | Response | Trả cùng `429`/`503` |
| `ETag` / `If-Match` | Cả hai | Cập nhật có kiểm soát phiên bản (tùy endpoint) |
| `Deprecation` / `Sunset` | Response | Đánh dấu endpoint sắp bỏ |

## 10. Idempotency và retry

- `GET`, `PUT`, `DELETE` phải idempotent.
- `POST` tạo tài nguyên nhạy cảm (thanh toán, tạo trận, nhận thưởng) nên nhận `Idempotency-Key`; cùng key trả lại cùng kết quả trong thời gian lưu key.
- Client chỉ retry khi lỗi mạng, `429`, `500`, `503`; tôn trọng `Retry-After`; dùng exponential backoff.

## 11. Version và deprecation

Version gắn với toàn bộ API, không gắn với từng endpoint. Endpoint giữ nguyên path.

- Dùng semver `MAJOR.MINOR.PATCH`, ghi ở `info.version` trong cấu hình Swashbuckle:
  - `MAJOR`: breaking change (xóa field, đổi kiểu, đổi ý nghĩa, đổi status code).
  - `MINOR`: thêm field tùy chọn, thêm endpoint, thêm mã lỗi.
  - `PATCH`: sửa mô tả, ví dụ, lỗi chính tả, không đổi hành vi.
- Mặc định server chạy một major hiện hành, chỉ thay đổi tương thích ngược nên client không cần gửi version.
- Khi buộc phải breaking và cần chạy song song hai major, client pin major qua header `X-Api-Version: <major>`.
- Deprecation: trả header `Deprecation` và `Sunset`, ghi timeline trong design note.

## 12. Quy trình code-first

Hướng dẫn thực hành từng bước: [`docs/api-workflow.md`](../docs/api-workflow.md).

1. Viết/cập nhật business rule Markdown nếu feature phức tạp.
2. Triển khai DTO, service, repository, controller trong `Features/<Feature>/`.
3. Khai báo XML comments, `[ProducesResponseType]`, `[SwaggerOperation]`, security.
4. Build, export `api-contract/openapi.json`, lint bằng Redocly.
5. Chạy Swagger UI để manual test.
6. Viết test cho hành vi mới.
7. Commit code + snapshot JSON (nếu dùng CI diff) + design note trong cùng thay đổi.

## 13. Export, lint và preview

```bash
npm run api:export   # build API + export api-contract/openapi.json
npm run check:api    # export + lint JSON
npm run api:preview  # preview tài liệu từ JSON
npm run api:docs     # build HTML từ JSON
```

Lệnh gốc bên dưới nếu cần chạy tay:

```bash
dotnet build src/RecreateTheWorld.Api

dotnet swagger tofile \
  --output api-contract/openapi.json \
  src/RecreateTheWorld.Api/bin/Debug/net8.0/RecreateTheWorld.Api.dll \
  v1

npx redocly lint --config api-contract/redocly.yaml api-contract/openapi.json
```

CI build API, export JSON, lint và (nếu snapshot được commit) kiểm tra diff.

Swagger UI chỉ bật ở Development tại `/swagger`.

## 14. Sinh client

Chỉ generate client từ JSON, không generate server:

```bash
# C# cho Unity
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

## 15. Checklist review

- [ ] Endpoint nằm đúng feature, controller mỏng
- [ ] DTO trong feature, không trả entity
- [ ] Có XML comments, `[ProducesResponseType]` cho status thực tế
- [ ] Method, path, status code đúng ngữ nghĩa HTTP
- [ ] Mỗi operation có `operationId`, `summary`, `tags`
- [ ] Schema có `required`, ràng buộc và mô tả
- [ ] Tên field `camelCase`, enum `UPPER_SNAKE_CASE`
- [ ] ID là chuỗi, thời gian là ISO 8601 UTC
- [ ] Có response lỗi theo RFC 9457, dùng đúng `DOMAIN_REASON`
- [ ] Có phân trang/lọc/sort nếu là danh sách
- [ ] Auth và quyền được khai báo trong Swagger
- [ ] Design note (nếu có) không chép schema
- [ ] Export + lint `api-contract/openapi.json` pass
- [ ] Có test cho hành vi mới

## 16. Tài liệu tham khảo

- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [Swashbuckle.AspNetCore](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [RFC 9457 — Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457.html)
- [RFC 9110 — HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110.html)
- [RFC 8259 — The JavaScript Object Notation (JSON) Data Interchange Format](https://www.rfc-editor.org/rfc/rfc8259.html)
- [RFC 8288 — Web Linking](https://www.rfc-editor.org/rfc/rfc8288.html)
- [RFC 3339 — Date and Time](https://www.rfc-editor.org/rfc/rfc3339.html)
- [Google AIP-158 — Pagination](https://google.aip.dev/158)
- [Microsoft REST API Guidelines](https://github.com/microsoft/api-guidelines/blob/vNext/azure/Guidelines.md)
- [Google AIP](https://google.aip.dev/)
- [Zalando RESTful API Guidelines](https://opensource.zalando.com/restful-api-guidelines/)
- [Redocly CLI](https://redocly.com/docs/cli)
- [ASP.NET Core — Problem Details](https://learn.microsoft.com/aspnet/core/web-api/advanced/problem-details)
