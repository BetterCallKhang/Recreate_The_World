# Coding Conventions - Next.js Web

Quy ước code cho:

- `src/recreate_the_world_user_web/`
- `src/recreate_the_world_admin_web/`

Mục tiêu: code nhất quán, dễ tìm theo feature, dễ review.

## 1. Nguyên tắc chung

- Tổ chức theo **package by feature**.
- `app/` chỉ làm routing, layout, metadata, loading/error boundary và composition.
- Logic nghiệp vụ UI, gọi API theo feature, type/validate riêng đặt trong `features/<ten-feature>/`.
- Đưa vào `core/` phần dùng chung cấp dự án (hạ tầng/lõi). Feature nào cần thì import; logic nghiệp vụ riêng của một feature thì giữ trong feature đó.
- Không commit secret (`.env`), không hard-code URL/token/đường dẫn máy cá nhân.
- Không thêm thư viện mới nếu chưa có nhu cầu thật; ưu tiên giải pháp có sẵn trong project.

## 2. Cấu trúc thư mục

```text
app/                      # Next.js App Router
features/
  <feature>/
    components/           # UI của feature
    hooks/                # Hook/state của feature
    services/             # Gọi API / nghiệp vụ của feature
    types/                # Type/interface của feature
    utils/                # Helper/validate riêng của feature
    constants/            # Hằng số riêng feature (nếu cần)
    index.ts              # Export công khai (tùy chọn)
core/
  api/                    # API client, chuẩn hóa lỗi, kiểu API chung
  components/             # Component UI dùng chung
  config/                 # Config/env dùng chung
  hooks/                  # Hook dùng chung
  lib/                    # Tiện ích/validate dùng chung
  types/                  # Type dùng chung
```

Quy tắc:

- Không tạo thư mục kỹ thuật toàn cục ở root kiểu `components/`, `hooks/`, `services/`, `utils/` nếu đã có `features/` và `core/`.
- Không để file nghiệp vụ lớn nằm trực tiếp trong `app/` khi có thể đặt vào feature.
- Chỉ tạo thư mục con khi có file thật; thư mục rỗng giữ bằng `.gitkeep`.
- Tên file/folder không dùng dấu tiếng Việt, không khoảng trắng.

## 3. Đặt tên

| Thành phần | Quy ước | Ví dụ |
|---|---|---|
| Feature folder | `kebab-case` | `auth`, `user-profile`, `admin-users` |
| Route segment (`app/`) | `kebab-case` | `app/(auth)/sign-in/page.tsx` |
| React component file | `PascalCase.tsx` | `LoginForm.tsx`, `UserTable.tsx` |
| Hook file | `use-*.ts` hoặc `useXxx.ts` (nhất quán trong project) | `use-login.ts`, `useLogin.ts` |
| Service file | `kebab-case.ts` | `auth-service.ts` |
| Type file | `kebab-case.ts` hoặc `types.ts` | `auth-types.ts`, `types.ts` |
| Util/validate file | `kebab-case.ts` | `format-date.ts`, `login-schema.ts` |
| Component/function | `PascalCase` / `camelCase` | `LoginForm`, `getProfile` |
| Type/interface | `PascalCase` | `LoginRequest`, `UserProfile` |
| Hằng số | `UPPER_SNAKE_CASE` | `DEFAULT_PAGE_SIZE` |
| Biến/hàm thường | `camelCase` | `isSubmitting`, `handleSubmit` |
| Boolean | prefix `is/has/can/should` | `isLoading`, `hasError` |

Không đặt tên chung chung như `data.ts`, `utils2.ts`, `common-new.ts`.

## 4. Import và ranh giới phụ thuộc

- Dùng alias `@/*` đã cấu hình trong `tsconfig.json`.
- Ưu tiên import gần nơi dùng; tránh import vòng.
- Không import sâu vào nội bộ feature khác nếu có thể tránh.

```ts
// Nên
import { apiClient } from "@/core/api/client";
import { LoginForm } from "@/features/auth/components/LoginForm";

// Không ưu tiên: phụ thuộc chéo sâu giữa 2 feature
import { UserAvatar } from "@/features/profile/components/UserAvatar";
```

Ranh giới:

- `core/` không import từ `features/` hoặc `app/`.
- `features/` không import từ `app/`.
- `app/` có thể import từ `features/` và `core/`.
- Feature không nên phụ thuộc chéo lung tung; phần dùng chung đưa vào `core/`.

## 5. App Router

- File route (`page.tsx`, `layout.tsx`, `loading.tsx`, `error.tsx`, `not-found.tsx`) giữ mỏng.
- Route chỉ lắp ghép component/hook/service của feature, không chứa logic nghiệp vụ dài.
- Dùng route group để phân vùng rõ (`(auth)`, `(dashboard)`, ...), không làm URL thay đổi ngoài ý muốn.
- Metadata đặt ở route/layout phù hợp.

Ví dụ:

```tsx
import { LoginForm } from "@/features/auth/components/LoginForm";

export default function SignInPage() {
  return <LoginForm />;
}
```

## 6. API, request/response, validate

### 6.1 Phân loại

| Thành phần | Vị trí |
|---|---|
| API client/fetch wrapper chung | `core/api/client.ts` |
| Chuẩn hóa lỗi response chung | `core/api/error.ts` |
| Kiểu API dùng chung (ProblemDetails, pagination) | `core/api/types.ts` |
| Config/env dùng chung | `core/config/` |
| Helper validate dùng chung | `core/lib/validation/` |
| Request/response type riêng feature | `features/<feature>/types/` |
| Gọi API theo nghiệp vụ feature | `features/<feature>/services/` |
| Validate/schema riêng feature | `features/<feature>/utils/` hoặc `features/<feature>/schemas/` |

### 6.2 Quy ước

- `core/api/client.ts` chỉ xử lý hạ tầng gọi API (base URL, header, parse JSON/lỗi).
- Service feature không trả JSX; chỉ trả dữ liệu hoặc lỗi đã chuẩn hóa.
- Kiểu dữ liệu nên bám contract backend (`api-contract/openapi.json`).

Ví dụ kiểu dùng chung:

```ts
export type PaginatedResponse<T> = {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
};

export type ProblemDetails = {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
};
```

## 7. TypeScript và React

- Giữ `strict: true`; không tắt strict để né lỗi.
- Tránh `any`. Nếu chưa rõ kiểu, dùng `unknown` rồi thu hẹp.
- Không dùng `as Type` để ép kiểu bừa; chỉ dùng khi có ràng buộc rõ và đã kiểm tra.
- Props/component public nên có type rõ ràng.
- Tách logic phức tạp ra hook/service thay vì nhồi vào component.
- Không để side effect không cần thiết trong render.

Ví dụ:

```ts
type LoginFormProps = {
  redirectTo?: string;
};

export function LoginForm({ redirectTo = "/" }: LoginFormProps) {
  // ...
}
```

## 8. Comment

### 8.1 Nguyên tắc chung

- Comment giải thích **vì sao**, không kể lại code làm gì.
- Chỉ comment khi code không tự nói rõ: business rule, workaround, trade-off, ràng buộc kỹ thuật.
- Viết tiếng Việt có dấu, UTF-8; thuật ngữ kỹ thuật giữ tiếng Anh.
- Không dùng emoji/icon trong comment.
- Không để code bị comment-out; xóa và dựa vào git history.
- Không dùng comment để thay cho tên biến/hàm rõ ràng; đổi tên trước.
- Không ghi changelog, tác giả, ngày sửa trong file; dùng git history/PR.

### 8.2 Comment thường

- Dùng `//` cho ghi chú ngắn, có một khoảng trắng sau dấu `//`.
- Đặt comment ngay trên dòng code liên quan, cùng mức thụt lề.
- Viết câu ngắn, rõ ý. Nếu là câu hoàn chỉnh thì kết thúc bằng dấu chấm.

Nên:

```ts
// Chặn submit lặp vì endpoint đăng nhập không idempotent.
if (isSubmitting) return;
```

```ts
// Backend trả ProblemDetails nên cần chuẩn hóa để UI hiển thị message nhất quán.
const error = normalizeApiError(responseBody);
```

Không nên:

```ts
// Set loading = true
setIsLoading(true);

// Gọi API
await login(request);
```

### 8.3 TODO/FIXME

- TODO/FIXME phải có lý do và mã issue/ticket.
- Không dùng TODO chung chung không có ngữ cảnh.
- Không commit TODO cho việc phải xong trong chính task hiện tại.

Ví dụ:

```ts
// TODO(#123): Thay bằng refresh token flow khi backend hỗ trợ.
```

```ts
// FIXME(#98): Bỏ fallback này khi API trả đủ mã lỗi chuẩn.
```

### 8.4 JSDoc/TSDoc

- Dùng JSDoc/TSDoc cho hàm/type public dùng chung khi tên và kiểu chưa đủ diễn tả ràng buộc.
- Không viết JSDoc lặp lại đúng tên hàm/tham số.
- Với API client hoặc helper dùng chung, ghi rõ input/output hoặc lỗi quan trọng nếu có.

Ví dụ:

```ts
/**
 * Gọi API JSON và ném lỗi đã chuẩn hóa khi response không thành công.
 * Dùng cho các service feature để tránh lặp logic parse lỗi.
 */
export async function requestJson<T>(input: RequestInfo, init?: RequestInit): Promise<T> {
  // ...
}
```

Ví dụ type:

```ts
export type LoginRequest = {
  /** Email đăng nhập do người dùng nhập từ form. */
  email: string;
  /** Mật khẩu plain text chỉ dùng cho request đăng nhập, không lưu local. */
  password: string;
};
```

### 8.5 Comment trong component/hook

- Không comment từng bước hiển nhiên của JSX.
- Chỉ comment khi có ràng buộc UI/UX hoặc kỹ thuật không rõ.

Ví dụ:

```tsx
{/* Ẩn nút admin action ở UI, nhưng quyền thật vẫn được backend kiểm tra. */}
{canViewAdminAction ? <AdminActionButton /> : null}
```

## 9. Styling

- Tailwind CSS đã có sẵn; ưu tiên class rõ ràng, dễ đọc.
- Tách component khi className quá dài và lặp lại.
- Component UI dùng chung đặt ở `core/components/` khi là thành phần dùng chung cấp dự án.

## 10. Config và môi trường

- Biến môi trường đọc qua `core/config/`.
- Không đọc `process.env` rải rác ở nhiều nơi nếu có thể gom vào config.
- Không commit `.env`; chỉ commit `.env.example` khi cần.

## 11. Kiểm tra trước khi bàn giao

- Chạy `npm run lint` tại project có thay đổi.
- Chạy `npm run build` nếu thay đổi ảnh hưởng route/build/runtime.
- Kiểm tra thủ công luồng đã sửa và nêu rõ phạm vi đã kiểm tra.
- Không commit nếu `autoCommit: false`.
