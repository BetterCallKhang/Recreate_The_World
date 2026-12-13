# Workflow - Next.js Web

Quy trình làm việc cho 2 web frontend:

- `src/recreate_the_world_user_web/` (user portal)
- `src/recreate_the_world_admin_web/` (admin portal)

## 1. Yêu cầu môi trường

| Thành phần | Yêu cầu |
|---|---|
| Node.js | `>= 20.19.0` (theo repo) |
| npm | Đi kèm Node.js |
| Backend API | .NET 8 API chạy local khi cần tích hợp |
| PostgreSQL | Chạy qua Docker/backend stack (web không kết nối trực tiếp) |

## 2. Cài dependency

Chạy trong từng project:

```bash
cd src/recreate_the_world_user_web
npm install
```

```bash
cd src/recreate_the_world_admin_web
npm install
```

Khi setup toàn repo từ root, `npm run setup` cũng cài dependency cho cả 2 web project.

## 3. Chạy dev/build/lint

Trong thư mục project tương ứng:

```bash
npm run dev
npm run build
npm run start
npm run lint
npm run test
```

Hoặc chạy nhanh từ root repo:

```bash
npm run web:user    # port 5002
npm run web:admin   # port 5003
npm run check:web:lint
npm run check:web:build
npm run check:web
```

Ghi chú:

- `web:user` / `web:admin` chạy dev server của từng project với port mặc định đã cấu hình (`5002` cho user, `5003` cho admin).
- `check:web:build` chạy `next build` nên có cả typecheck.
- Tránh dùng `3000` (DbGate dev mặc định) và `5000/5001` (API/Test API).

## 4. Thêm feature mới (package by feature)

Ví dụ thêm feature `auth`:

```text
features/auth/
├── components/
├── hooks/
├── services/
├── types/
├── utils/
└── index.ts        # tùy chọn
```

Quy trình gợi ý:

1. Tạo thư mục `features/<ten-feature>/`.
2. Đặt type/request/response riêng trong `types/`.
3. Đặt hàm gọi API riêng trong `services/`.
4. Đặt UI trong `components/`, hook trong `hooks/`.
5. Đưa phần hạ tầng/dùng chung cấp dự án vào `core/`; logic riêng feature giữ trong `features/<ten-feature>/`.
6. Tạo route trong `app/` (có thể nhiều page cho cùng một feature) và chỉ import/composition từ feature.

Ví dụ một feature có nhiều page:

```text
features/users/services/users-service.ts
features/users/components/UserTable.tsx

app/(dashboard)/users/page.tsx
app/(dashboard)/users/create/page.tsx
app/(dashboard)/users/[id]/page.tsx
app/(dashboard)/users/[id]/edit/page.tsx
```

## 5. Tích hợp backend

- Backend chạy local: `npm run dotnet:run` ở root repo (hoặc lệnh dotnet tương ứng).
- Contract tham chiếu: `api-contract/openapi.json`.
- Base URL API đặt qua biến môi trường (không hard-code).
- Không commit `.env`.

Ví dụ cấu hình cần thống nhất giữa team:

```text
NEXT_PUBLIC_API_BASE_URL=http://localhost:5000
```

Tên biến cuối cùng có thể điều chỉnh theo nhu cầu, nhưng phải có `.env.example` và không chứa secret.

## 6. Khi nào đặt vào core

Đặt vào `core/` khi:

- Là phần hạ tầng/dùng chung cấp dự án (API client, parse lỗi, config, kiểu chung, helper/validate chung, component dùng chung).

Không đặt vào `core/` khi:

- Là logic nghiệp vụ chỉ thuộc một feature.
- Đang "phòng hờ" nhưng chưa có nhu cầu dùng lại.

## 7. Kiểm tra trước khi bàn giao

Tối thiểu cho thay đổi web:

- `npm run lint` tại project có thay đổi (hoặc `npm run check:web:lint` từ root).
- `npm run test` tại project có thay đổi.
- `npm run check:format` tại project có thay đổi, hoặc `npm run check:format:web` từ root (dùng `npm run format` / `npm run format:web` để tự sửa).
- `npm run build` nếu thay đổi ảnh hưởng route/build/runtime (hoặc `npm run check:web:build` từ root).
- Kiểm tra thủ công luồng đã sửa trên trình duyệt (ghi rõ đã kiểm tra gì).

Nếu không chạy được (thiếu dependency/môi trường), phải nêu rõ lý do và lệnh cần chạy.

## 8. Cấu trúc test

- Thư mục `tests/` đã được tạo sẵn: `tests/features/<feature>/{unit,integration}`, `tests/core/<area>/unit`, `tests/system/`, `tests/support/`.
- Đã có Vitest + React Testing Library (`npm run test`, `npm run test:watch`).
- Khi thêm E2E/system test (Playwright/Cypress), cập nhật script và tài liệu liên quan.
- Chi tiết xem `testing.md`.
