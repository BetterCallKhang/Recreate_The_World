# Tech Stack - Next.js Web

Tài liệu tech stack cho 2 web frontend:

- `src/recreate_the_world_user_web/`
- `src/recreate_the_world_admin_web/`

Khi có mâu thuẫn, quy ước chung của repo thắng cho Git, bảo mật và format chung; tài liệu này thắng cho chi tiết web frontend.

## 1. Runtime và framework

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| Next.js | `16.5.1` | App Router (`app/`) |
| React | `19.3.1` | Dùng cùng version `react-dom` |
| React DOM | `19.3.1` | Khớp React |
| TypeScript | `^5` | `strict: true` |
| Node.js | `>= 20.19.0` (theo repo) | Dùng để chạy Next.js/ESLint/tooling |
| npm | Đi kèm Node.js | Lockfile: `package-lock.json` |

## 2. Styling và UI

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| Tailwind CSS | `4.3.3` | Đã cấu hình trong template |
| `@tailwindcss/turbopack` | `4.3.3` | Dev dependency theo template hiện tại |
| PostCSS config | Có (`postcss.config.mjs`) | Theo cấu hình project |
| shadcn/ui | CLI `shadcn@latest` (init) | Base component system (free/open source), code component nằm trong repo |

Thư viện liên quan do shadcn/ui sử dụng (đã có trong mỗi project web):

| Package | Version | Mục đích |
|---|---|---|
| `@base-ui/react` | `^1.9.0` | Primitive/hành vi accessibility cho component |
| `class-variance-authority` | `^0.7.1` | Khai báo biến thể style (`variant`, `size`) |
| `cn` | `^0.5.2` | Gộp className |
| `lucide-react` | `^1.90.0` | Icon React |
| `tw-animate-css` | `^1.4.0` | Animation CSS cho Tailwind |
| `shadcn` | `^4.24.1` | CLI/tooling để init/add component |

Ghi chú:

- Dùng Tailwind + shadcn/ui làm base UI.
- `components.json` đã cấu hình alias về `core/` (`@/core/components/ui`, `@/core/lib/utils`, ...).
- Component dùng chung đặt trong `core/components/ui/` (component shadcn) hoặc `core/components/` (component chung của dự án).
- Khi cần thêm component: chạy `npx shadcn@latest add <ten-component>` trong đúng thư mục project web.
- Quy tắc token/UI chi tiết xem `design-system.md`.

## 3. Lint, format và test

| Thành phần | Phiên bản | Ghi chú |
|---|---|---|
| ESLint | `^10` | Script `npm run lint` (`eslint`) |
| `eslint-config-next` | `16.5.1` | Bộ rule cho Next.js 16 |
| Prettier | `3.6.2` | Format/check format cho code web |
| Vitest | `^4` | Test runner cho unit/integration (`npm run test`) |
| React Testing Library | `^16` (`@testing-library/react`) | Test component/hook theo hành vi |
| `@testing-library/jest-dom` | `^6` | Matcher DOM cho Vitest |
| `@testing-library/user-event` | `^14` | Mô phỏng tương tác người dùng |
| `jsdom` | `^29` | Môi trường DOM cho test component |

Prettier được dùng để format/check format cho 2 project web (`check:format:web`, `format:web`).

## 4. Cấu hình TypeScript

Hai project có cấu hình tương tự (`tsconfig.json`):

- `strict: true`
- `noEmit: true`
- `moduleResolution: bundler`
- `jsx: react-jsx`
- Alias import: `@/*` -> `./*`

Alias này cho phép import theo cấu trúc feature, ví dụ:

```ts
import { LoginForm } from "@/features/auth/components/LoginForm";
import { apiClient } from "@/core/api/client";
```

## 5. Scripts hiện có

Mỗi project có các script:

```bash
npm run dev          # chạy dev server
npm run build        # build production (gồm typecheck)
npm run start        # chạy production server
npm run lint         # chạy eslint
npm run format       # format code bằng Prettier
npm run check:format # kiểm tra format bằng Prettier
npm run test         # chạy Vitest một lần
npm run test:watch   # chạy Vitest ở chế độ watch
```

Script chạy nhanh từ root repo:

```bash
npm run web:user
npm run web:admin
npm run web:user:lint
npm run web:admin:lint
npm run web:user:test
npm run web:admin:test
npm run web:user:build
npm run web:admin:build
npm run check:web:lint
npm run check:web:test
npm run check:web:build
npm run check:web
```

Ghi chú kiểm tra hiện tại:

- `check:format` ở root kiểm tra cơ bản file `.ts/.tsx` (newline/LF/UTF-8/trailing space/tab).
- `check:format:web` / `format:web` dùng Prettier cho 2 project web.
- `npm run test` trong mỗi project web chạy Vitest (unit/integration).

## 6. Tích hợp với backend

| Hạng mục | Giá trị |
|---|---|
| Backend | 1 .NET 8 Web API (`src/RecreateTheWorld.Api`) |
| Database | 1 PostgreSQL (dùng chung qua backend) |
| Contract | `api-contract/openapi.json` |
| Kiểu lỗi API | ProblemDetails (`application/problem+json`) |
| Kiểu phân trang | `{ items, page, pageSize, total }` |

Quy ước:

- Web gọi backend qua HTTP API; không truy cập DB trực tiếp.
- Base URL/API endpoint đặt qua biến môi trường, không hard-code theo máy cá nhân.
- Không commit `.env`.

## 7. Cấu trúc code

- Tổ chức theo package-by-feature: `features/<feature>/...`
- Phần dùng chung: `core/...`
- Routing App Router nằm ở `app/`

Chi tiết xem `architecture.md` và `coding-conventions.md`.
