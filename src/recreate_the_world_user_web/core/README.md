# Core

Phần dùng chung cấp dự án (lõi/hạ tầng dùng chung). Bất kỳ feature nào cũng có thể import khi cần.

- `api/`: client gọi API, chuẩn hóa lỗi/response, kiểu API dùng chung.
- `components/`: component UI dùng chung.
- `config/`: cấu hình/biến môi trường dùng chung.
- `hooks/`: hook dùng chung.
- `lib/`: tiện ích/validate dùng chung.
- `types/`: type dùng chung không thuộc một feature riêng.

Quy ước:

- Đưa vào `core/` khi phần đó là hạ tầng/dùng chung cho toàn dự án.
- Nếu logic/type chỉ thuộc nghiệp vụ của một feature, giữ trong `features/<ten-feature>/`.
