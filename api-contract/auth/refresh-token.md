# Làm mới access token

> Design note nghiệp vụ cho operation `refreshToken`, **không phải API reference**.
> Schema, field, status code và ví dụ nằm trong code (Swagger UI tại `/swagger`).
> File này chỉ ghi nghiệp vụ, quyết định thiết kế và cách FE xử lý.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` |
| Tên feature | Làm mới access token |
| Operation ID | `refreshToken` |
| Endpoint | `POST /api/auth/refresh` |
| Module / domain | `AUTH` |
| Owner FE | `VMK` |
| Owner BE | `VMK` |
| Ticket / issue | `` |
| Người review | `` |
| Ngày chốt | `` |
| Liên quan | `POST /api/auth/login`, `GET /api/players/me` (dự kiến) |

## 2. Mục đích và use case

Access token chỉ sống 15 phút. Khi access token hết hạn, client dùng refresh token còn hiệu lực (tối đa 7 ngày) để lấy access token mới mà không bắt người chơi đăng nhập lại.

Feature này chỉ làm mới access token. Nó không đăng nhập lại, không đổi mật khẩu và không thu hồi phiên.

Use case:

1. Client nhận `401 AUTH_UNAUTHENTICATED` khi gọi API bằng access token hết hạn.
2. Client gọi `refreshToken` với refresh token đã lưu.
3. Backend xác thực refresh token, kiểm tra tài khoản còn active.
4. Client nhận access token mới, thay token cũ và thử lại request vừa lỗi **một lần**. Nếu refresh token sắp hết hạn, response kèm refresh token mới và client thay luôn refresh token đang lưu.
5. Nếu refresh token hết hạn hoặc không hợp lệ, client xóa phiên và đưa người chơi về màn đăng nhập.

Token:

- Access token: JWT, thời hạn 15 phút.
- Refresh token: JWT, thời hạn 7 ngày.
- Refresh token được cấp mới khi token hiện tại còn **≤ 6 ngày**; nếu còn nhiều hơn 6 ngày thì giữ nguyên token cũ.

Ngoài phạm vi:

- Thu hồi ngay refresh token cũ sau khi cấp token mới.
- Rotation mỗi lần refresh dù refresh token còn xa hạn.
- Refresh token lưu DB hoặc danh sách đen.

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| `refreshToken` | Đổi refresh token còn hiệu lực lấy access token mới |
| `login` | Cấp cặp token ban đầu |

Không chép schema ở đây. Chi tiết field xem Swagger UI (`/swagger`).

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | Thiếu `refreshToken` hoặc body sai định dạng | Trả `400 VALIDATION_INVALID_REQUEST` |
| 2 | Refresh token sai chữ ký, sai issuer/audience, hết hạn hoặc không parse được | Trả `401 AUTH_INVALID_REFRESH_TOKEN` |
| 3 | Truyền access token vào endpoint này | Trả `401 AUTH_INVALID_REFRESH_TOKEN`; chỉ chấp nhận token có `token_type = refresh` |
| 4 | Refresh token hợp lệ nhưng không tìm thấy user | Trả `401 AUTH_INVALID_REFRESH_TOKEN`, không tiết lộ tài khoản có tồn tại |
| 5 | User tồn tại nhưng `isActive = false` | Trả `403 AUTH_ACCOUNT_DISABLED` |
| 6 | Refresh thành công, refresh token còn **> 6 ngày** | Cấp access token JWT mới 15 phút; giữ nguyên refresh token cũ |
| 7 | Refresh thành công, refresh token còn **≤ 6 ngày** | Cấp access token JWT mới 15 phút **và** refresh token mới hạn 7 ngày; client thay cả hai token |
| 8 | Request đồng thời | Mỗi request đều nhận access token riêng. Nếu refresh token gần hạn, mỗi request có thể sinh refresh token mới; các token cũ vẫn hợp lệ đến hết hạn vì không lưu DB |
| 9 | Refresh token hết hạn | Trả `401 AUTH_INVALID_REFRESH_TOKEN`; người chơi phải đăng nhập lại |

Quyết định thiết kế:

- **Rotation có điều kiện**: chỉ cấp refresh token mới khi token hiện tại còn ≤ 6 ngày. Ngưỡng này nên cấu hình được (ví dụ `Jwt:RefreshTokenRotationThresholdDays = 6`), không hard-code trong service.
- Refresh token cũ **không bị thu hồi ngay** sau khi rotate vì đang là JWT stateless. Token cũ vẫn dùng được đến hết hạn tự nhiên (tối đa 6 ngày kể từ lúc rotate). Muốn thu hồi ngay phải lưu token/`jti` trong DB hoặc danh sách đen.
- **Không có transaction DB**: endpoint không ghi database. Chỉ cập nhật audit log bằng structured log.
- Không kiểm tra lại mật khẩu; chỉ dựa vào refresh token hợp lệ và trạng thái tài khoản.
- Endpoint không trả thông tin cá nhân, không trả danh sách quyền; chỉ trả token mới.

## 5. Validation nghiệp vụ

Chỉ ghi phần schema không diễn đạt được. Ràng buộc định dạng của `refreshToken` nằm trong DTO và Swagger doc.

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| `refreshToken` | Bắt buộc, không rỗng, độ dài hợp lý theo JWT | `VALIDATION_INVALID_REQUEST` |
| Chữ ký JWT | Phải verify bằng đúng key, issuer và audience của hệ thống | `AUTH_INVALID_REFRESH_TOKEN` |
| `exp` | Refresh token phải còn hạn | `AUTH_INVALID_REFRESH_TOKEN` |
| `token_type` | Phải bằng `refresh`; token `access` bị từ chối | `AUTH_INVALID_REFRESH_TOKEN` |
| Tài khoản | User lấy từ claim `sub` phải tồn tại | `AUTH_INVALID_REFRESH_TOKEN` |
| Trạng thái tài khoản | Phải đang `isActive = true` | `AUTH_ACCOUNT_DISABLED` |

Thứ tự kiểm tra:

1. Validate request body.
2. Verify chữ ký, issuer, audience và thời hạn JWT.
3. Kiểm tra `token_type = refresh`.
4. Tìm user theo `sub`.
5. Kiểm tra `isActive`.
6. Cấp access token mới.
7. Nếu refresh token còn ≤ 6 ngày, cấp thêm refresh token mới.

## 6. Cách FE xử lý lỗi

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `VALIDATION_INVALID_REQUEST` | Thiếu `refreshToken`, body sai định dạng | Sửa lỗi code, không hiển thị cho người chơi; coi như phiên lỗi |
| `401` | `AUTH_INVALID_REFRESH_TOKEN` | Token sai, hết hạn, sai loại hoặc user không tồn tại | Xóa access token + refresh token, về màn đăng nhập |
| `403` | `AUTH_ACCOUNT_DISABLED` | Tài khoản bị khóa/vô hiệu hóa | Xóa phiên, hiện thông báo liên hệ hỗ trợ |
| `500` | `INTERNAL_ERROR` | Lỗi server | Có thể retry theo chính sách; ghi lại `traceId` |

Lưu ý cho FE:

- Chỉ tự động gọi refresh **một lần** cho mỗi request gặp `401`; nếu refresh cũng lỗi thì dừng và về đăng nhập, tránh vòng lặp vô hạn.
- Nếu response có `refreshToken`, thay ngay refresh token đang lưu; nếu không có, giữ nguyên refresh token cũ. Nên cập nhật cả `refreshExpiresIn` nếu có.
- Không gọi refresh song song nhiều lần cho cùng một access token hết hạn nếu client có thể gộp request; nếu vẫn xảy ra, nhiều access token mới đều hợp lệ. Khi token gần hạn, nhiều refresh token mới cũng có thể được cấp; client nên dùng token của response thành công cuối cùng.
- Không gửi refresh token trong query string hoặc log; chỉ gửi trong body qua HTTPS.
- Không dùng refresh token làm `Authorization: Bearer` cho API nghiệp vụ.

## 7. Ví dụ luồng

```text
Client → GET /api/players/me (Bearer access token hết hạn)
       ← 401 AUTH_UNAUTHENTICATED
       → POST /api/auth/refresh { refreshToken }
       ← 200 AccessToken (access token mới, hạn 15 phút)
       → GET /api/players/me (Bearer access token mới)
       ← 200 PlayerProfile
```

Nếu refresh token còn ≤ 6 ngày, response kèm thêm refresh token mới:

```text
Client → POST /api/auth/refresh { refreshToken sắp hết hạn }
       ← 200 { accessToken mới, refreshToken mới, expiresIn, refreshExpiresIn }
       → client thay cả hai token rồi gọi lại API
```

Nếu refresh thất bại:

```text
Client → POST /api/auth/refresh { refreshToken hết hạn }
       ← 401 AUTH_INVALID_REFRESH_TOKEN
       → xóa token, chuyển về màn đăng nhập
```

## 8. Idempotency, retry, rate limit

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Có` về nghiệp vụ: gọi nhiều lần chỉ cấp token mới, không tạo side effect DB. Khi token gần hạn, mỗi lần gọi có thể cấp refresh token mới |
| `Idempotency-Key` | `Không dùng` |
| Retry an toàn | Retry khi lỗi mạng, `500`, `503`; không retry khi `400`, `401`, `403` |
| Rate limit | Chưa áp dụng ở auth server; dự kiến để gateway sau |

## 9. Version và migration

Đây là operation mới, không thay đổi response của `login`. Khi triển khai:

| Thay đổi | Loại | Xử lý |
|---|---|---|
| Thêm operation `refreshToken` | Tương thích ngược | Tăng `MINOR` |
| Thêm field `refreshToken` tùy chọn khi token gần hạn | Tương thích ngược | Tăng `MINOR` |
| Bỏ rotation gần hạn hoặc đổi ngưỡng 6 ngày | Thay đổi hành vi | Cần design note mới, không tự đổi trong version này |
