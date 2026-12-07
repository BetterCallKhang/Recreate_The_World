# Đăng nhập

Design note cho operation `login`. Endpoint, schema và ví dụ nằm trong [`openapi.yaml`](../openapi.yaml); file này chỉ ghi nghiệp vụ và cách FE xử lý.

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

Use case:

1. Người chơi mở màn đăng nhập, nhập email và mật khẩu, bấm đăng nhập.
2. Client gọi `login`.
3. Client lưu token và dùng access token cho các request sau.
4. Khi access token hết hạn, client dùng refresh token để lấy token mới (API riêng).

Ngoài phạm vi: đăng ký, quên mật khẩu, đăng nhập bên thứ ba, làm mới token.

## 3. Operation liên quan

| `operationId` | Vai trò |
|---|---|
| `login` | Xác thực và trả cặp token |

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Email không tồn tại | Trả `401 AUTH_INVALID_CREDENTIALS`, không tiết lộ email có tồn tại |
| 2 | Mật khẩu sai | Tăng bộ đếm thất bại, trả `401 AUTH_INVALID_CREDENTIALS` |
| 3 | Sai quá 5 lần trong 15 phút | Khóa tạm 15 phút, trả `429 RATE_LIMITED` kèm `Retry-After` |
| 4 | Tài khoản bị vô hiệu hóa | Trả `403 AUTH_ACCOUNT_DISABLED` |
| 5 | Đăng nhập thành công | Reset bộ đếm thất bại, cập nhật `lastLoginAt`, tạo refresh token, ghi audit log |
| 6 | So sánh mật khẩu | Dùng hash (Argon2/bcrypt) và so sánh timing-safe |
| 7 | Request đồng thời | Mỗi lần thành công tạo refresh token riêng; không ghi đè token cũ nếu chưa hết hạn |

Transaction boundary: cập nhật `lastLoginAt` và tạo refresh token trong cùng transaction; audit log có thể ghi sau.

## 5. Validation nghiệp vụ

Ràng buộc định dạng (`email`, `password`) nằm trong schema `LoginRequest` của `openapi.yaml`. Phần nghiệp vụ bổ sung:

| Điều kiện | Quy tắc | Mã lỗi |
|---|---|---|
| Email | Chuẩn hóa trim, chữ thường trước khi tìm | — |
| Tài khoản | Phải đang `isActive = true` | `AUTH_ACCOUNT_DISABLED` |
| Bộ đếm đăng nhập sai | Không vượt 5 lần trong 15 phút | `RATE_LIMITED` |

## 6. Cách FE xử lý lỗi

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `VALIDATION_INVALID_REQUEST` | Thiếu field, sai định dạng | Hiện lỗi theo `errors[]` tại đúng field |
| `401` | `AUTH_INVALID_CREDENTIALS` | Sai email/mật khẩu | Hiện thông báo chung, không nói rõ field nào |
| `403` | `AUTH_ACCOUNT_DISABLED` | Tài khoản bị khóa/vô hiệu hóa | Hiện thông báo, hướng dẫn liên hệ hỗ trợ |
| `429` | `RATE_LIMITED` | Thử quá nhiều lần | Chờ theo `Retry-After` rồi mới cho thử lại |
| `500` | `INTERNAL_ERROR` | Lỗi server | Hiện lỗi chung, ghi lại `traceId` |

## 7. Ví dụ luồng

```text
Client → POST /api/auth/login
       ← 200 AuthToken
       → GET /api/players/me (Bearer)
       ← 200 PlayerProfile
```

Khi access token hết hạn, client gọi API refresh (chưa có contract) rồi thử lại request một lần.

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Không` |
| `Idempotency-Key` | `Không dùng` |
| Retry an toàn | Chỉ retry khi lỗi mạng, `429`, `500`; không tự retry khi `401` |
| Rate limit | `Không` |

## 9. Version và migration

Đây là version đầu tiên, chưa có thay đổi breaking.

| Thay đổi dự kiến | Loại | Xử lý |
|---|---|---|
| Thêm field tùy chọn vào response | Tương thích ngược | Tăng `MINOR` |
| Đổi `expiresIn` từ giây sang phút | Breaking | Tăng `MAJOR`, deprecation trước |
| Bỏ `tokenType` | Breaking | Tăng `MAJOR`, deprecation trước |

## 10. Câu hỏi mở và changelog

Câu hỏi mở:

| # | Câu hỏi | Người trả lời | Trạng thái |
|---|---|---|---|
| 1 | Response login có cần trả thông tin player, hay client gọi `GET /api/players/me`? | FE + BE | `open` |
| 2 | Refresh token sống bao lâu và lưu ở đâu trên Unity? | FE + BE | `open` |
| 3 | Có hỗ trợ đăng nhập bằng username ngoài email không? | BE | `open` |

Changelog:

| Ngày | Thay đổi | Người |
|---|---|---|
| `2026-12-05` | Tạo design note đăng nhập | `TBD` |
