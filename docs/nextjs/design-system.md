# Design System - Next.js Web

Tài liệu này quy định token và rule UI cho 2 project web:

- `src/recreate_the_world_user_web/`
- `src/recreate_the_world_admin_web/`

Mục tiêu: giao diện thống nhất, dùng lại component, giảm style tùy tiện.

## 1. Nguồn sự thật

- Token màu và radius đặt trong `app/globals.css` của từng project.
- Component UI dùng chung đặt trong `core/components/ui/` và `core/components/`.
- Màn hình trong `app/` và `features/` dùng component chung, không tự tạo biến thể style mới khi đã có component chuẩn.

## 2. Token màu

Chỉ dùng token semantic sau (qua class Tailwind/shadcn):

| Token | Class dùng cho nền/chữ/viền | Mục đích |
|---|---|---|
| `background` / `foreground` | `bg-background`, `text-foreground` | Nền và chữ mặc định |
| `primary` / `primary-foreground` | `bg-primary`, `text-primary-foreground` | Hành động chính |
| `secondary` / `secondary-foreground` | `bg-secondary`, `text-secondary-foreground` | Hành động phụ |
| `muted` / `muted-foreground` | `bg-muted`, `text-muted-foreground` | Nền phụ, chữ phụ |
| `accent` / `accent-foreground` | `bg-accent`, `text-accent-foreground` | Trạng thái nhấn/hover nhẹ |
| `destructive` | `bg-destructive`, `text-destructive` | Xóa, lỗi nguy hiểm |
| `border` / `input` / `ring` | `border-border`, `border-input`, `ring-ring` | Viền, input, focus ring |

Không dùng mã màu hex/rgb trực tiếp trong component feature khi đã có token tương ứng.

## 3. Radius

- Dùng radius theo hệ token của shadcn (`--radius` trong `globals.css`).
- Component dùng class radius của component chuẩn (`rounded-md`, `rounded-lg` theo hệ đã cấu hình).
- Không tự đặt radius mới cho cùng loại component.

## 4. Typography

| Mục | Class chuẩn |
|---|---|
| Tiêu đề trang | `text-2xl font-semibold tracking-tight` |
| Tiêu đề section | `text-xl font-semibold` |
| Nội dung chính | `text-sm text-foreground` |
| Nội dung phụ | `text-sm text-muted-foreground` |
| Label form | `text-sm font-medium` |
| Lỗi form | `text-sm text-destructive` |

Không dùng cỡ chữ nhỏ hơn `text-xs` cho nội dung cần đọc.

## 5. Spacing

Chỉ dùng thang spacing Tailwind sau cho layout:

| Mức | Giá trị |
|---|---|
| `1` | 4px |
| `2` | 8px |
| `3` | 12px |
| `4` | 16px |
| `6` | 24px |
| `8` | 32px |

Quy tắc:

- Khoảng cách trong nhóm field: `gap-2`.
- Khoảng cách giữa các field trong form: `gap-4`.
- Khoảng cách giữa các section trong cùng trang: `gap-6`.
- Khoảng cách giữa các khối lớn của trang: `gap-8`.
- Padding trang: `p-4` trên màn hình nhỏ, `p-6` trên màn hình lớn.

## 6. Rule cho component

### 6.1 Button

Dùng `core/components/ui/button.tsx`.

| Tình huống | Variant |
|---|---|
| Hành động chính của màn hình/form | `default` |
| Hành động phụ nền đặc | `secondary` |
| Hành động phụ dạng viền | `outline` |
| Hành động xóa/nguy hiểm | `destructive` |
| Hành động dạng link | `link` |
| Hành động icon | `icon` / `icon-sm` / `icon-lg` |

Rule:

- Một khu vực chỉ có 1 nút `default` cho hành động chính.
- Nút submit khi đang gọi API phải ở trạng thái disabled và hiển thị trạng thái đang xử lý.

### 6.2 Form

- Mỗi field có label rõ ràng.
- Lỗi hiển thị ngay dưới field bằng `text-sm text-destructive`.
- Field lỗi dùng trạng thái invalid của component (`aria-invalid`/border destructive theo component chuẩn).
- Không dùng `alert()` cho lỗi form.

### 6.3 Bảng/list (admin)

- Có 4 trạng thái: loading, dữ liệu, rỗng, lỗi.
- Trạng thái rỗng có thông báo ngắn.
- Trạng thái lỗi có thông báo và nút thử lại.
- Phân trang dùng kiểu dữ liệu backend `{ items, page, pageSize, total }`.

### 6.4 Feedback

- Thành công/thất bại của hành động dùng thông báo UI thống nhất (toast/inline message theo component chuẩn của dự án).
- Hành động xóa cần xác nhận trước khi gọi API.

## 7. Quy tắc áp dụng

- Dùng component từ `core/components/ui/` trước khi tạo component mới.
- Khi cần component mới dùng chung, đặt ở `core/components/` và dùng token ở mục 2-5.
- Không hard-code màu hex/rgb, radius, spacing lẻ trong feature khi đã có token/class chuẩn.
- Khi thêm component shadcn mới, chạy trong đúng project web: `npx shadcn@latest add <ten-component>`.

## 8. Breakpoint màn hình

Chỉ dùng 2 chế độ màn hình.

| Chế độ | Điều kiện | Layout |
|---|---|---|
| Mobile | Chiều rộng viewport `< 768px` | Dùng layout mobile |
| PC | Chiều rộng viewport `>= 768px` | Dùng layout PC |

Quy tắc:

- Màn hình nhỏ hơn `768px`: hiển thị giao diện mobile.
- Màn hình từ `768px` trở lên: hiển thị giao diện PC.
- Layout mobile thiết kế theo chiều rộng `325px`, dùng `w-full max-w-[325px] mx-auto px-4`.
- Layout PC thiết kế theo chiều rộng `1440px`, dùng `w-full max-w-[1440px] mx-auto px-6`.
- Màn hình rộng hơn `1440px`: giữ nguyên layout PC `1440px`, căn giữa.
- Màn hình nhỏ hơn `325px`: giữ nguyên layout mobile `325px`.
- Trong Tailwind, dùng mốc `md:` (`768px`) cho kiểu PC; không dùng thêm `sm/lg/xl/2xl` để tạo chế độ mới.
