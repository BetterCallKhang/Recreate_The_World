# `<Tên feature>`

> Design note nghiệp vụ, **không phải API reference**.
> Schema, field, status code và ví dụ nằm trong [`openapi.yaml`](openapi.yaml).
> Dòng `Endpoint` trong Metadata chỉ để tham chiếu; `openapi.yaml` là nguồn sự thật, không chép schema/response vào đây.
> Copy file này thành `api-contract/<domain>/<feature>.md` rồi điền; xóa các dòng `<...>`.

## 1. Metadata

| Trường | Giá trị |
|---|---|
| Trạng thái | `draft` / `approved` / `deprecated` |
| Tên feature | `<tên nghiệp vụ>` |
| Operation ID | `<operationId>` |
| Endpoint | `<METHOD> /api/<path>` |
| Module / domain | `<AUTH / PLAYER / INVENTORY / ...>` |
| Owner FE | `<tên>` |
| Owner BE | `<tên>` |
| Ticket / issue | `<link hoặc mã>` |
| Người review | `<tên FE>, <tên BE>` |
| Ngày chốt | `YYYY-MM-DD` |
| Liên quan | `<feature hoặc endpoint khác>` |

## 2. Mục đích và use case

`<Feature giải quyết việc gì, gọi từ màn hình/luồng nào, tiền điều kiện là gì.>`

Use case:

1. `<Người chơi bấm đăng nhập, client gọi operationId login...>`
2. `<...>`

Ngoài phạm vi: `<những gì feature này không làm.>`

## 3. Operation liên quan

| `operationId` | Vai trò trong feature |
|---|---|
| `<login>` | `<lấy token>` |
| `<...>` | `<...>` |

Không chép schema ở đây. Chi tiết field xem `openapi.yaml`.

## 4. Business rules và side effect

| # | Quy tắc | Kết quả / side effect |
|---|---|---|
| 1 | `<ví dụ: email chưa tồn tại>` | `<tạo user, gửi mail xác thực>` |
| 2 | `<...>` | `<...>` |

Ghi rõ:

- Thứ tự kiểm tra nghiệp vụ.
- Transaction boundary nếu ảnh hưởng nhiều bảng.
- Tác động lên module khác (inventory, quest, achievement...).
- Trường hợp biên: retry, request đồng thời, dữ liệu cũ.

## 5. Validation nghiệp vụ

Chỉ ghi phần schema trong spec không diễn đạt được. Ràng buộc định dạng (độ dài, regex, kiểu) đã nằm trong `openapi.yaml`.

| Field / điều kiện | Quy tắc nghiệp vụ | Mã lỗi |
|---|---|---|
| `<field>` | `<ví dụ: phải là email chưa đăng ký>` | `<AUTH_EMAIL_TAKEN>` |

## 6. Cách FE xử lý lỗi

Chỉ liệt kê mã lỗi riêng của feature; mã nền xem `README.md` mục 7.1.

| HTTP | `code` | Khi nào | FE hiển thị / hành động |
|---|---|---|---|
| `400` | `<DOMAIN_INVALID_INPUT>` | `<điều kiện>` | `<hiển thị ở đâu>` |
| `404` | `<DOMAIN_NOT_FOUND>` | `<điều kiện>` | `<hành động>` |
| `409` | `<DOMAIN_CONFLICT>` | `<điều kiện>` | `<hành động>` |
| `422` | `<DOMAIN_RULE_VIOLATION>` | `<điều kiện>` | `<hành động>` |

## 7. Ví dụ luồng

```text
Client → POST /api/<resource>
       ← 200 <schema>
       → GET /api/<resource>/me (Bearer)
       ← 200 <schema>
```

`<Ghi chú thêm về thứ tự gọi, dữ liệu cần cache, khi nào refresh token.>`

## 8. Idempotency, retry, rate limit

Chỉ điền khi feature có yêu cầu đặc biệt; mặc định theo `README.md` mục 10.

| Hạng mục | Giá trị |
|---|---|
| Idempotent | `Có` / `Không` |
| `Idempotency-Key` | `Bắt buộc` / `Tùy chọn` / `Không dùng` |
| Thời gian lưu key | `<ví dụ 24 giờ>` |
| Retry an toàn | `<điều kiện và số lần>` |
| Rate limit | `<ví dụ 60 request/phút/user>` |

## 9. Version và migration

Chỉ điền khi thay đổi có ảnh hưởng client cũ.

| Thay đổi | Loại | Xử lý |
|---|---|---|
| `<thêm field tùy chọn>` | Tương thích ngược | Tăng `MINOR` |
| `<xóa/đổi kiểu field>` | Breaking | Tăng `MAJOR`, deprecation theo `README.md` mục 11 |

## 10. Câu hỏi mở và changelog

Câu hỏi mở:

| # | Câu hỏi | Người trả lời | Trạng thái |
|---|---|---|---|
| 1 | `<câu hỏi>` | `<tên>` | `open` / `resolved` |

Changelog:

| Ngày | Thay đổi | Người |
|---|---|---|
| `YYYY-MM-DD` | `<tạo design note>` | `<tên>` |
