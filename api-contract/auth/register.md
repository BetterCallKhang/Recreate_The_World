# Đăng ký

Design note cho operation `register`. Endpoint, schema và ví dụ nằm trong code (Swagger UI tại `/swagger`); file này chỉ ghi nghiệp vụ và cách FE xử lý.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Đăng ký |
| Operation ID | `register` |
| Endpoint | `POST /api/auth/register` |
| Module / domain | `AUTH` |
| Owner FE | `VMK` |
| Owner BE | `VMK` |
| Ticket / issue | `` |
| Người review | `` |
| Ngày chốt | `` |
| Liên quan | `POST /api/auth/login` |

## 2. Mục đích và use case

Người chơi tạo tài khoản mới bằng username, email, password, confirmPassword rồi nhận token ngay sau khi đăng ký, không cần bước đăng nhập lại.

Yêu cầu nghiệp vụ cho feature này:

1. Username, email, password, confirmPassword là bắt buộc.
2. Email là định danh duy nhất của tài khoản (unique, so sánh không phân biệt hoa thường).
3. Username không bắt buộc phải duy nhất nên không tạo unique constraint cho username.
4. Password được hash bằng bcrypt; confirmPassword phải trùng password trước khi lưu.
5. Password phải đáp ứng chính sách: tối thiểu 8 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt.

Use case:

1. Người chơi điền form đăng ký (username, email, password, confirmPassword), bấm đăng ký.
2. Client gọi `register`.
3. Nếu thành công, client nhận token (access token JWT 15 phút + refresh token JWT 7 ngày) và đi thẳng vào hệ sinh thái, không cần đăng nhập lại.

Ngoài phạm vi: đăng nhập, quên mật khẩu, social login, admin tạo user.

## 3. Operation liên quan

| `operationId` | Vai trò |
|---|---|
| `register` | Tạo tài khoản và trả token |
| `login` | Xác thực sau khi tạo tài khoản (dùng khi cần) |

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Username, email, password, confirmPassword thiếu hoặc sai định dạng | Trả `400 VALIDATION_INVALID_REQUEST` |
| 2 | Email đã tồn tại | Trả `409 RESOURCE_CONFLICT`, tài khoản không được tạo |
| 3 | ConfirmPassword không khớp password | Trả `400 VALIDATION_INVALID_REQUEST` |
| 4 | Đăng ký thành công | Hash password bằng bcrypt, tạo user, cấp access token (JWT, 15 phút) + refresh token (JWT, 7 ngày), trả token luôn; không cần bước đăng nhập lại |

Transaction boundary: tạo user và cấp token trong cùng luồng/transaction; audit log có thể ghi sau.

## 5. Validation nghiệp vụ

Chỉ ghi phần schema không diễn đạt được. Ràng buộc định dạng (`username`, `email`, `password`, `confirmPassword`) nằm trong DTO `RegisterRequest` và Swagger doc; phần nghiệp vụ bổ sung:

| Điều kiện | Quy tắc | Mã lỗi |
|---|---|---|
| Username | Bắt buộc; chỉ chữ cái thường/hoa, không số, không ký tự đặc biệt, không khoảng trắng, độ dài tối thiểu 3 | `VALIDATION_INVALID_REQUEST` |
| Email | Bắt buộc; chuẩn hóa trim + lowercase trước khi lưu; duy nhất | `VALIDATION_INVALID_REQUEST` / `RESOURCE_CONFLICT` |
| Password | Bắt buộc; tối thiểu 8 ký tự, phải có chữ hoa, chữ thường, số, ký tự đặc biệt; hash bằng bcrypt, không lộ plaintext | `VALIDATION_INVALID_REQUEST` |
| ConfirmPassword | Phải trùng password trước khi lưu | `VALIDATION_INVALID_REQUEST` |

## 6. Cách FE xử lý lỗi

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `VALIDATION_INVALID_REQUEST` | Thiếu field, sai định dạng, confirmPassword không khớp | Hiện lỗi theo `errors[]` tại đúng field |
| `409` | `RESOURCE_CONFLICT` | Email đã tồn tại | Thông báo "Email đã được dùng", đưa về form đăng nhập |

## 7. Ví dụ luồng

```text
Client → POST /api/auth/register
       ← 201 Created (AuthToken: accessToken + refreshToken)
        → GET /api/players/me (Bearer)
        ← 200 PlayerProfile
```

Token sau khi đăng ký dùng chung quy tắc với login (access token 15 phút, refresh token 7 ngày).

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Không` |
| `Idempotency-Key` | `Không dùng` |
| Retry an toàn | Chỉ retry khi lỗi mạng, `500`; không tự retry khi lỗi validation/409 |
| Rate limit | Chưa áp dụng; dự kiến để gateway sau |

## 9. Version và migration

| Thay đổi dự kiến | Loại | Xử lý |
|---|---|---|
| Thêm operation `register` | Tương thích ngược | Tăng `MINOR` |
| Sửa logic hash password / phạm vi lỗi | Không nên | Tăng `PATCH` |
