# Architecture - Next.js Web

Tài liệu kiến trúc cho 2 web frontend trong repo:

- `src/recreate_the_world_user_web/` (portal người dùng, public)
- `src/recreate_the_world_admin_web/` (portal quản trị, nội bộ/local theo nhu cầu triển khai)

Tài liệu này mô tả cấu trúc package-by-feature, ranh giới module và cách web tích hợp với backend.

## 1. Mục tiêu

- Tách 2 portal theo đối tượng sử dụng và bề mặt triển khai.
- Dùng chung 1 backend .NET và 1 PostgreSQL; không tách backend/DB theo frontend.
- Tổ chức code theo feature để dễ mở rộng, dễ tìm code, giảm phụ thuộc chéo.
- Giữ `app/` mỏng (routing/composition), đưa nghiệp vụ UI vào `features/`.

## 2. Bối cảnh hệ thống

```text
Unity Client  ─┐
User Web      ─┼──► RecreateTheWorld.Api (.NET 8, monolith) ──► PostgreSQL
Admin Web     ─┘
```

Quy tắc:

- Frontend không truy cập trực tiếp database.
- Mọi dữ liệu nghiệp vụ đi qua API backend.
- Quyền truy cập (đặc biệt admin) phải được backend kiểm tra; frontend chỉ điều hướng/ẩn hiện theo trạng thái đăng nhập.

## 3. Phạm vi 2 project

| Project | Đối tượng | Triển khai | Ghi chú |
|---|---|---|---|
| `recreate_the_world_user_web` | Người dùng | Public | Chỉ chức năng dành cho user |
| `recreate_the_world_admin_web` | Quản trị viên | Nội bộ/local (hoặc mạng hạn chế) | Chỉ chức năng quản trị |

Hai project tách riêng để:

- Giảm rủi ro lộ bề mặt admin khi user web public.
- Cho phép auth/UX/deploy độc lập.
- Giữ code portal rõ ràng.

## 4. Cấu trúc thư mục (package by feature)

Mỗi project dùng Next.js App Router và cấu trúc:

```text
<project>/
├── app/                  # Route, layout, metadata, composition
│   ├── layout.tsx
│   ├── page.tsx
│   └── globals.css
├── features/             # Package theo feature
│   └── <feature>/
│       ├── components/
│       ├── hooks/
│       ├── services/
│       ├── types/
│       ├── utils/
│       └── index.ts      # (tùy chọn) export công khai của feature
├── core/                 # Dùng chung cấp dự án (feature nào cũng có thể dùng)
│   ├── api/              # API client, xử lý lỗi/response chung
│   ├── components/       # UI dùng chung
│   ├── config/           # config/env dùng chung
│   ├── hooks/            # hook dùng chung
│   ├── lib/              # tiện ích/validate dùng chung
│   └── types/            # type dùng chung
├── tests/                # Test theo feature/mức độ
│   ├── features/<feature>/{unit,integration}/
│   ├── core/<area>/unit/
│   ├── system/           # E2E/system test xuyên luồng
│   └── support/          # mock, fixture, setup dùng chung
├── public/
├── package.json
└── tsconfig.json
```

`app/` chỉ nên lắp ghép route và gọi feature. Logic nghiệp vụ đặt trong `features/`.

### 4.1. Routing trong `app/` (một feature có thể có nhiều page)

`app/` dùng file-system routing của Next.js App Router. Một feature có thể có nhiều route/page.

- Thư mục/file quyết định URL (`page.tsx`, `layout.tsx`, `loading.tsx`, `error.tsx`, ...).
- Route group `(ten-nhom)` dùng để gom route/layout, không xuất hiện trên URL.
- `page.tsx` nên mỏng: import component/hook từ `features/<feature>/...`.

Ví dụ:

```text
app/
├── layout.tsx
├── (public)/
│   └── page.tsx                         # /
├── (auth)/
│   ├── login/page.tsx                   # /login
│   ├── register/page.tsx                # /register
│   └── forgot-password/page.tsx         # /forgot-password
└── (dashboard)/
    ├── layout.tsx
    ├── page.tsx                         # /dashboard (hoặc / tùy cấu trúc)
    └── users/
        ├── page.tsx                     # /users
        ├── create/page.tsx              # /users/create
        └── [id]/
            ├── page.tsx                 # /users/:id
            └── edit/page.tsx            # /users/:id/edit
```

Ví dụ trên: feature `auth` có nhiều page (`login`, `register`, `forgot-password`), feature `users` cũng có nhiều page (`list`, `create`, `detail`, `edit`).

## 5. Quy tắc phụ thuộc

```text
app ──► features ──► core
app ──► core
```

Khuyến nghị:

- `core` không phụ thuộc `features` hoặc `app`.
- Feature không phụ thuộc ngược vào `app`.
- Hạn chế feature import sâu vào feature khác; nếu cần dùng chung, đưa phần chung vào `core` hoặc tạo điểm export rõ ràng.
- Type/validate chỉ dùng trong 1 feature thì giữ trong feature đó.

## 6. Xử lý API, request/response, validate

Phân loại mặc định:

| Thành phần | Vị trí |
|---|---|
| API client/fetch wrapper chung | `core/api/` |
| Chuẩn hóa lỗi response chung (ví dụ ProblemDetails) | `core/api/` |
| Kiểu response/request dùng chung (pagination, lỗi) | `core/api/types.ts` hoặc `core/types/` |
| Config/env dùng chung | `core/config/` |
| Validate helper dùng chung | `core/lib/validation/` |
| Request/response type riêng feature | `features/<feature>/types/` |
| Validate nghiệp vụ riêng feature | `features/<feature>/utils/` hoặc `features/<feature>/schemas/` |
| Gọi API theo nghiệp vụ feature | `features/<feature>/services/` |

Lưu ý: backend đã dùng ProblemDetails (`application/problem+json`) và pagination dạng `{ items, page, pageSize, total }` cho danh sách; web nên có kiểu/type chung tương ứng khi tích hợp.

## 7. Tích hợp contract và backend

- Nguồn tham chiếu API: `api-contract/openapi.json` (snapshot sinh từ backend).
- Business rule API: `api-contract/**/*.md`.
- Khi backend đổi contract, web cần cập nhật type/client tương ứng.
- Không hard-code secret; dùng biến môi trường và file `.env.example` khi cần (không commit `.env`).
