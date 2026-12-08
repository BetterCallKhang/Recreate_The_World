# Đăng nhập

Design note cho operation `login`. Endpoint, schema và ví dụ nằm trong code (Swagger UI tại `/swagger`); file này chỉ ghi nghiệp vụ và cách FE xử lý.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Đăng nhập |
| Operation ID | `login` |
| Endpoint | `POST /api/auth/login` |
| Module / domain | `AUTH` |
| Owner FE | `VMK` |
| Owner BE | `VMK` |
| Ticket / issue | `` |
| Người review | `` |
| Ngày chốt | `` |
| Liên quan | `POST /api/auth/refresh`, `GET /api/players/me` (dự kiến) |

## 2. Mục đích và use case

Người chơi đăng nhập vào game hoặc web bằng email và mật khẩu để nhận access token dùng cho các API cần xác thực.

Yêu cầu nghiệp vụ cho feature này:

1. Đăng nhập bằng email và password.
2. Mật khẩu được hash bằng bcrypt trước khi lưu; lúc đăng nhập, backend so sánh mật khẩu người dùng với bcrypt hash đã lưu (so sánh timing-safe).
3. Email là định danh duy nhất của tài khoản (unique, so sánh không phân biệt hoa thường).
4. Username không bắt buộc phải duy nhất nên không được tạo unique constraint cho username.

Use case:

1. Người chơi mở màn đăng nhập, nhập email và mật khẩu, bấm đăng nhập.
2. Client gọi `login`.
3. Client lưu access token + refresh token và dùng access token cho các request sau.
4. Khi access token hết hạn (15 phút), client dùng refresh token (7 ngày) để lấy token mới (API riêng).

Token:
- Access token: JWT, thời hạn 15 phút.
- Refresh token: JWT, thời hạn 7 ngày.

Ngoài phạm vi: đăng ký, quên mật khẩu, đăng nhập bên thứ ba, làm mới token.

## 3. Operation liên quan

| `operationId` | Vai trò |
|---|---|
| `login` | Xác thực và trả cặp token |

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Email không tồn tại | Trả `401 AUTH_INVALID_CREDENTIALS`, không tiết lộ email có tồn tại |
| 2 | Mật khẩu sai | Trả `401 AUTH_INVALID_CREDENTIALS`; bỏ theo dõi số lần sai vì chưa có gateway quản lý |
| 3 | Tài khoản bị vô hiệu hóa | Trả `403 AUTH_ACCOUNT_DISABLED` |
| 4 | Đăng nhập thành công | Cấp access token (JWT, 15 phút) + refresh token (JWT, 7 ngày), cập nhật `lastLoginAt`, tạo refresh token, ghi audit log |
| 5 | So sánh mật khẩu | Dùng bcrypt hash (salt tự sinh trong hash) và so sánh timing-safe |
| 6 | Request đồng thời | Mỗi lần thành công tạo refresh token riêng; không ghi đè token cũ nếu chưa hết hạn |
| 7 | Định danh tài khoản | Email duy nhất (unique index, so sánh không phân biệt hoa thường); username không ràng buộc duy nhất |

Transaction boundary: cập nhật `lastLoginAt` và tạo refresh token trong cùng transaction; audit log có thể ghi sau.

## 5. Validation nghiệp vụ

Chỉ ghi phần schema không diễn đạt được. Ràng buộc định dạng (`email`, `password`) nằm trong DTO `LoginRequest` và Swagger doc; phần nghiệp vụ bổ sung:

| Điều kiện | Quy tắc | Mã lỗi |
|---|---|---|
| Email | Chuẩn hóa trim, chữ thường trước khi tìm | — |
| Tài khoản | Phải đang `isActive = true` | `AUTH_ACCOUNT_DISABLED` |
| Password | Được hash bằng bcrypt, không lộ plaintext | — |

## 6. Cách FE xử lý lỗi

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `VALIDATION_INVALID_REQUEST` | Thiếu field, sai định dạng | Hiện lỗi theo `errors[]` tại đúng field |
| `401` | `AUTH_INVALID_CREDENTIALS` | Sai email/mật khẩu | Hiện thông báo chung, không nói rõ field nào |
| `403` | `AUTH_ACCOUNT_DISABLED` | Tài khoản bị khóa/vô hiệu hóa | Hiện thông báo, hướng dẫn liên hệ hỗ trợ |
| `500` | `INTERNAL_ERROR` | Lỗi server | Hiện lỗi chung, ghi lại `traceId` |

## 7. Ví dụ luồng

```text
Client → POST /api/auth/login
       ← 200 AuthToken
        → GET /api/players/me (Bearer)
        ← 200 PlayerProfile
```

Khi access token hết hạn, client gọi `refreshToken` (xem [`refresh-token.md`](refresh-token.md)) rồi thử lại request một lần.

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Không` |
| `Idempotency-Key` | `Không dùng` |
| Retry an toàn | Chỉ retry khi lỗi mạng, `500`; không tự retry khi `401` |
| Rate limit | Chưa áp dụng ở auth server |

## 9. Version và migration

Đây là version đầu tiên, chưa có thay đổi breaking.

| Thay đổi dự kiến | Loại | Xử lý |
|---|---|---|
| Thêm operation `login` | Tương thích ngược | Tăng `MINOR` |
