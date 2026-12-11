# Testing - Next.js Web

Tài liệu kiểm thử cho 2 web frontend:

- `src/recreate_the_world_user_web/`
- `src/recreate_the_world_admin_web/`

## 1. Trạng thái hiện tại

- 2 project mới khởi tạo Next.js (App Router).
- Chưa có test framework, chưa có script `test`, chưa có test case.
- Chưa có cấu hình CI riêng cho lint/build/test web.
- Đã có sẵn khung thư mục `tests/` để phân loại test theo feature/mức độ.

Hiện tại kiểm tra tối thiểu là lint/build và kiểm tra thủ công luồng đã sửa.

## 2. Kiểm tra tối thiểu

Chạy trong project có thay đổi:

```bash
npm run lint
npm run build
```

Ngoài ra cần kiểm tra thủ công trên trình duyệt cho luồng bị ảnh hưởng và ghi rõ:

- Đã chạy lệnh nào.
- Đã kiểm tra màn hình/luồng nào.
- Trường hợp nào chưa kiểm tra được.

## 3. Cấu trúc thư mục test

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

## 4. Hướng dẫn khi bổ sung test

Khi project bắt đầu có logic cần bảo vệ, ưu tiên thêm test theo mức độ:

| Mức | Mục tiêu | Gợi ý công cụ |
|---|---|---|
| Unit | Hàm helper, validate, mapping dữ liệu | Vitest (hoặc Jest) |
| Integration | Component/form/hook ghép trong feature | React Testing Library + Vitest/Jest |
| System/E2E | Luồng chính xuyên trang/feature | Playwright |

Chỉ chọn công cụ khi thực sự bắt đầu viết test; cập nhật `package.json` và tài liệu trong cùng thay đổi.

## 5. Quy tắc đặt test

- Test theo hành vi/đầu ra, không bám chi tiết implementation.
- Tên file: `*.test.ts` hoặc `*.test.tsx`.
- Test thuộc feature nào đặt trong `tests/features/<feature>/...`.
- Test cho `core/` đặt trong `tests/core/<area>/...`.
- Mock ở boundary (API/network), không rải mock khắp nơi.
- Test phải độc lập, không phụ thuộc thứ tự chạy.
