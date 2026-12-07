# API Contract

Thư mục này là contract giữa frontend (Unity client, web) và backend (SQL Server + API). Nguồn sự thật là **OpenAPI 3.1** trong [`openapi.yaml`](openapi.yaml); Markdown chỉ dùng cho design note nghiệp vụ.

Quy tắc cốt lõi: **sửa spec trước, code sau**. Không có endpoint trong spec thì không viết code.

## 1. Chuẩn áp dụng

| Hạng mục | Lựa chọn |
|---|---|
| Đặc tả máy đọc | **OpenAPI 3.1** (`openapi.yaml`) |
| Tài liệu cho người đọc | Sinh từ spec (Redoc/Scalar) + design note Markdown |
| Định dạng lỗi | **RFC 9457 Problem Details** |
| Kiểu API | REST trên HTTPS, JSON |
| Version | Semver trong `info.version`; không đặt trong URL |
| Lint | Redocly CLI (`redocly.yaml`) |

## 2. Cấu trúc thư mục

```text
api-contract/
├── README.md              # guide: quy ước và quy trình
├── openapi.yaml           # root spec: info, servers, tags, security, $ref tới paths
├── redocly.yaml           # cấu hình lint
├── template.md            # khung design note nghiệp vụ
├── paths/                 # mỗi endpoint một file, nhóm theo domain
│   ├── health.yaml
│   └── auth/
│       └── login.yaml
├── components/            # schema/response/header/parameter tái sử dụng
│   ├── schemas/
│   ├── responses/
│   ├── headers/
│   └── parameters/
└── <domain>/
    └── <feature>.md        # design note cho feature phức tạp
```

- Thêm endpoint mới: tạo một file trong `paths/<domain>/<endpoint>.yaml`, rồi thêm một dòng `$ref` vào `paths` của `openapi.yaml` (chỉ khi path chưa tồn tại).
- Component dùng chung đặt trong `components/`, nhóm theo loại và domain.
- `api-contract/dist/` (bundle) và `api-contract/docs/` (docs build) là output sinh tự động, không commit.

Đặt tên file: chữ thường, dùng `-`, không dấu tiếng Việt, không khoảng trắng.

## 3. Vai trò từng file

| File | Chứa gì | Nguồn sự thật |
|---|---|---|
| `openapi.yaml` | Root spec: `info`, `servers`, `tags`, `security`, `$ref` tới path/component | Có |
| `paths/<domain>/<endpoint>.yaml` | Operation của một endpoint: method, parameter, request, response | Có |
| `components/**` | Schema, response lỗi, header, parameter tái sử dụng | Có |
| `template.md` | Khung design note | Không |
| `<domain>/<feature>.md` | Nghiệp vụ, side effect, cách FE xử lý lỗi, câu hỏi mở | Không |
| `redocly.yaml` | Cấu hình lint | Không |

Design note **không** chép lại schema. Khi spec và note lệch nhau, sửa spec trước, rồi cập nhật note trong cùng PR.

## 4. Quy ước URL

- Base URL: `https://<host>/api`.
- Không đặt version trong URL: dùng `GET /api/players`, không dùng `/api/v1/players`.
- Danh từ số nhiều, chữ thường, dùng `-`: `/players`, `/inventory-items`.
- Không dùng động từ trong path; hành động đặc biệt dùng sub-resource: `POST /api/players/{id}/level-up`.
- Mỗi operation phải có `operationId` duy nhất, dạng `verbResource` (ví dụ `login`, `getPlayer`, `listInventoryItems`).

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

## 6. Response thành công

Trả body trực tiếp, **không bọc envelope** `{ code, message, data }`.

| Status | Dùng khi | Body |
|---|---|---|
| `200 OK` | GET, PUT, PATCH thành công | Resource hoặc kết quả |
| `201 Created` | POST tạo mới | Resource vừa tạo + header `Location` |
| `202 Accepted` | Xử lý bất đồng bộ | `{ "jobId": "...", "status": "PENDING" }` |
| `204 No Content` | Xóa hoặc cập nhật không cần trả dữ liệu | Không body |

Danh sách trả object phân trang:

```json
{
  "items": [],
  "page": 1,
  "pageSize": 20,
  "total": 0
}
```

## 7. Response lỗi theo RFC 9457

Mọi lỗi trả `Content-Type: application/problem+json`.

- Lỗi thường (`401`, `403`, `404`, `409`, `422`, `429`, `500`, `503`...) dùng schema `ProblemDetails` trong `openapi.yaml`.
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

Quy tắc mã lỗi: `DOMAIN_REASON`, chữ in hoa, `_` phân tách. Domain theo module (`AUTH`, `PLAYER`, `INVENTORY`...). Không đổi mã đã phát hành; thêm mã mới thì bổ sung response tương ứng trong spec.

### 7.1 Bảng mã lỗi nền

| HTTP | `code` | Khi nào | FE xử lý |
|---|---|---|---|
| 400 | `VALIDATION_INVALID_REQUEST` | Body/query sai định dạng, thiếu field | Hiện lỗi theo `errors[]` |
| 401 | `AUTH_UNAUTHENTICATED` | Thiếu, sai hoặc hết hạn token | Xóa token, về màn đăng nhập |
| 401 | `AUTH_INVALID_CREDENTIALS` | Sai email/mật khẩu khi login | Hiện thông báo tại form |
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

Nếu danh sách lớn hoặc cần ổn định khi có dữ liệu mới, ghi rõ trong spec để chuyển sang cursor pagination.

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

## 11. Version của contract và deprecation

Version gắn với **toàn bộ contract**, không gắn với từng endpoint. Endpoint giữ nguyên path.

- Contract dùng **semver** `MAJOR.MINOR.PATCH`, ghi ở `info.version`:
  - `MAJOR`: breaking change (xóa field, đổi kiểu, đổi ý nghĩa, đổi status code).
  - `MINOR`: thêm field tùy chọn, thêm endpoint, thêm mã lỗi.
  - `PATCH`: sửa mô tả, ví dụ, lỗi chính tả, không đổi hành vi.
- Mặc định server chạy **một major hiện hành**, chỉ thay đổi tương thích ngược nên client không cần gửi version.
- Khi buộc phải breaking và cần chạy song song hai major, client pin major qua header `X-Api-Version: <major>`. Chỉ dùng khi thực sự có từ hai major trở lên.
- Deprecation: trả header `Deprecation` và `Sunset`, ghi timeline trong spec; giữ major cũ tối thiểu một khoảng thời gian đã thông báo trước khi tắt.

## 12. Quy trình OpenAPI-first

Hướng dẫn thực hành từng bước (tạo file, lệnh, checklist): [`docs/api-workflow.md`](../docs/api-workflow.md).

1. Sửa spec trước: thêm/sửa file operation trong `paths/<domain>/<endpoint>.yaml`, component trong `components/`; chỉ thêm một dòng `$ref` vào `paths` của `openapi.yaml` khi có path mới.
2. Nếu feature phức tạp, tạo design note từ `template.md` trong `api-contract/<domain>/`.
3. Chạy lint (mục 13) và sửa hết lỗi.
4. Mở PR; FE và BE review cùng lúc spec và design note.
5. Chốt spec trước khi code. Code xong, đối chiếu lại spec; sai khác phải sửa trong cùng PR.
6. Sinh client cho Unity và web từ spec (mục 14).

Khi backend có annotation, có thể sinh `openapi.yaml` từ code. Nếu chọn cách đó, commit file sinh ra và đảm bảo diff không ngoài dự kiến; spec vẫn là thứ FE/BE review.

## 13. Lint và preview

Redocly đã được pin trong `devDependencies`, chạy qua npm script:

```bash
npm run check:api      # lint spec (đọc trực tiếp các file $ref)
npm run api:preview    # xem docs local
npm run api:docs       # build docs tĩnh vào api-contract/docs
npm run api:bundle     # gộp spec nhiều file thành api-contract/dist/openapi.yaml
```

CI chạy `check:api` trong job `api_contract` khi diff có `api-contract/**`.

## 14. Sinh client

Spec nhiều file nên phải bundle trước khi sinh client:

```bash
npm run api:bundle   # tạo api-contract/dist/openapi.yaml

# C# cho Unity
npx --yes nswag openapi2csclient \
  /input:api-contract/dist/openapi.yaml \
  /classname:ApiClient \
  /namespace:Game.Core.Api \
  /output:src/Recreate_The_World/Assets/_Project/Core/Api/ApiClient.g.cs

# TypeScript cho web
npx --yes openapi-typescript api-contract/dist/openapi.yaml \
  -o src/download-web/src/api/schema.d.ts
```

Không sửa file sinh tự động bằng tay; sửa spec rồi sinh lại.

## 15. Checklist review

- [ ] `openapi.yaml` lint sạch, `info.version` tăng đúng semver
- [ ] Method, path, status code đúng ngữ nghĩa HTTP
- [ ] Mỗi operation có `operationId`, `summary`, `tags`
- [ ] Schema có `required`, `type`, ràng buộc và `example`
- [ ] Tên field `camelCase`, enum `UPPER_SNAKE_CASE`
- [ ] ID là chuỗi, thời gian là ISO 8601 UTC
- [ ] Có response lỗi theo RFC 9457, dùng đúng `DOMAIN_REASON`
- [ ] Có phân trang/lọc/sort nếu là danh sách
- [ ] Auth và quyền được ghi rõ (`security`)
- [ ] Design note (nếu có) không chép lại schema
- [ ] FE và BE đã thống nhất trước khi code

## 16. Tài liệu tham khảo

- [OpenAPI Specification 3.1](https://spec.openapis.org/oas/v3.1.0.html)
- [RFC 9457 — Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457.html)
- [RFC 9110 — HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110.html)
- [RFC 3339 — Date and Time](https://www.rfc-editor.org/rfc/rfc3339.html)
- [Microsoft REST API Guidelines](https://github.com/microsoft/api-guidelines/blob/vNext/azure/Guidelines.md)
- [Google AIP](https://google.aip.dev/)
- [Zalando RESTful API Guidelines](https://opensource.zalando.com/restful-api-guidelines/)
- [Redocly CLI](https://redocly.com/docs/cli)
- [ASP.NET Core — Problem Details](https://learn.microsoft.com/aspnet/core/web-api/advanced/problem-details)
