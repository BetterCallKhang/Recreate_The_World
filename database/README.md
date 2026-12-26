# Database

Thư mục này chứa tài liệu và migration SQL cho database của dự án (DB-first với Flyway).

## Cấu trúc

```text
database/
├── README.md
├── database.md          # Tài liệu mô tả schema/bảng hiện tại
├── flyway.toml          # Cấu hình Flyway (đọc biến môi trường)
└── migrations/          # SQL migration theo version V1__, V2__, ...
```

## Nguyên tắc

- Database được quản lý theo hướng **DB-first** bằng **Flyway**.
- Mỗi thay đổi schema tạo file migration mới: `V<n>__mo_ta.sql`.
- Không sửa migration đã chạy trên môi trường dùng chung.
- Không dùng EF Core Migrations (`dotnet ef migrations add`).
- Sau khi migrate, nếu schema ảnh hưởng entity C# thì chạy scaffold lại.

## Cấu hình môi trường

Flyway và các script DB đọc biến từ `.env.local` (ưu tiên) hoặc `.env` (fallback). Biến môi trường shell sẽ override giá trị trong file.

Các biến chính:

- `POSTGRES_HOST`
- `POSTGRES_PORT`
- `POSTGRES_DB`
- `POSTGRES_USER`
- `POSTGRES_PASSWORD`
- `POSTGRES_SSLMODE` (`disable` cho local, `require` cho Neon)

Mẫu env:

- Local: copy `.env.local.example` -> `.env.local`
- Deploy/prod: dùng `.env.example` làm mẫu (Neon)

## Lệnh thường dùng

Chạy từ root repo:

```bash
npm run db:info       # Xem trạng thái migration
npm run db:migrate    # Áp dụng migration còn thiếu
npm run db:validate   # Kiểm tra checksum/trạng thái migration
npm run db:repair     # Sửa metadata Flyway khi cần
npm run db:reset      # Xóa DB dev rồi tạo lại và migrate (mất dữ liệu dev)
npm run db:scaffold   # Scaffold entity/DbContext từ DB hiện tại
```

## Quy trình khi đổi schema

1. Tạo migration mới trong `database/migrations/`.
2. Chạy `npm run db:migrate`.
3. Kiểm tra kết quả (`npm run db:info` hoặc query DB).
4. Nếu cần cập nhật entity C#, chạy `npm run db:scaffold` và review diff.
5. Cập nhật `database/database.md` (và tài liệu liên quan) khi schema thay đổi.

## Lưu ý

- `npm run db:reset` chỉ dùng cho DB dev/local.
- Nếu file migration cũ bị sửa làm lệch checksum, cần xử lý bằng `db:repair` hoặc reset DB dev tùy tình huống.
- Khi kết nối Neon, dùng SSL (`POSTGRES_SSLMODE=require`).
