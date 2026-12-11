# Testing - Next.js Web

Tài liệu kiểm thử cho 2 web frontend:

- `src/recreate_the_world_user_web/`
- `src/recreate_the_world_admin_web/`

## 1. Trạng thái hiện tại

- 2 project dùng Next.js (App Router) + TypeScript.
- Đã có test runner cho unit/integration: Vitest + React Testing Library + `jsdom`.
- Đã có script `npm run test` (Vitest run) và `npm run test:watch` trong mỗi project web.
- Đã có cấu hình `vitest.config.mts` và setup `tests/support/setup.ts` (`@testing-library/jest-dom/vitest`).
- Đã có test smoke mẫu: `tests/core/unit/utils.test.ts`.
- CI web (`web_user_check`, `web_admin_check`) chạy format + lint + test + build khi có thay đổi web tương ứng.
- Chưa có E2E/system test (Playwright/Cypress) và chưa có test nghiệp vụ.

## 2. Chạy test

Chạy trong project có thay đổi:

```bash
npm run test
npm run test:watch
```

Hoặc từ root repo:

```bash
npm --prefix src/recreate_the_world_user_web run test
npm --prefix src/recreate_the_world_admin_web run test
```

## 3. Kiểm tra tối thiểu

Chạy trong project có thay đổi:

```bash
npm run lint
npm run test
npm run build
```

Ngoài ra cần kiểm tra thủ công trên trình duyệt cho luồng bị ảnh hưởng và ghi rõ:

- Đã chạy lệnh nào.
- Đã kiểm tra màn hình/luồng nào.
- Trường hợp nào chưa kiểm tra được.

## 4. Cấu trúc thư mục test

Test đặt ở `tests/` ngang cấp với `features/` và `core/`, mirror theo feature/core.

```text
tests/
├── features/
│   └── <feature>/
│       ├── unit/                 # hàm/schema/service/hook thuần của feature
│       └── integration/          # ghép component + hook + service trong feature
├── core/
│   └── <area>/
│       └── unit/                 # test cho phần dùng chung cấp dự án
├── system/                       # E2E/system: luồng xuyên page/feature (Playwright/Cypress)
└── support/                      # mock, fixture, setup dùng chung
```

Quy ước:

- `unit`: test nhỏ, cô lập (validate, helper, mapping, service có mock).
- `integration` (trong feature): ghép nhiều phần trong cùng feature, mock API ở boundary.
- `system`: luồng người dùng xuyên nhiều trang/feature trên app chạy thật (E2E).
- `support`: chứa setup/mock/fixture dùng chung, không chứa test case.

Không chia test theo kiểu kỹ thuật toàn cục (`tests/components`, `tests/hooks`, ...).

## 5. Công cụ

| Mức | Mục tiêu | Công cụ |
|---|---|---|
| Unit | Hàm helper, validate, mapping dữ liệu | Vitest |
| Integration | Component/form/hook ghép trong feature | React Testing Library + Vitest (`jsdom`) |
| System/E2E | Luồng chính xuyên trang/feature | Playwright (chưa cài, thêm khi cần) |

Ghi chú:

- Vitest đang chạy với môi trường `jsdom` và alias `@` trỏ tới root project web.
- Ưu tiên test hành vi (input/output, UI hiển thị, tương tác) thay vì chi tiết implementation.
- Với Next.js App Router, ưu tiên unit/integration cho logic client component, hook, utils, service. Luồng server-side/E2E cân nhắc thêm Playwright khi cần.

## 6. Quy tắc đặt test

- Test theo hành vi/đầu ra, không bám chi tiết implementation.
- Tên file: `*.test.ts` hoặc `*.test.tsx`.
- Test thuộc feature nào đặt trong `tests/features/<feature>/...`.
- Test cho `core/` đặt trong `tests/core/<area>/...`.
- Mock ở boundary (API/network), không rải mock khắp nơi.
- Test phải độc lập, không phụ thuộc thứ tự chạy.
