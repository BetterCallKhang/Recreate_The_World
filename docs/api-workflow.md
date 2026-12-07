# Quy trình làm một API

Hướng dẫn thực hành từng bước khi thêm hoặc sửa một endpoint. Quy ước chi tiết xem [`api-contract/README.md`](../api-contract/README.md); file này chỉ là trình tự làm việc và lệnh cần chạy.

## 0. Nguyên tắc

- Spec trước, code sau. Không có endpoint trong `openapi.yaml` thì không viết code.
- Nguồn sự thật là `openapi.yaml` (root) + `paths/` + `components/`. Markdown chỉ ghi nghiệp vụ, không chép schema.
- Mỗi endpoint một file trong `paths/<domain>/` để giảm conflict.
- Lỗi theo RFC 9457, media type `application/problem+json`.
- Version ghi ở `info.version` theo semver; không đặt version trong URL.

## 1. Chuẩn bị

1. Đồng bộ nhánh:

   ```bash
   git fetch origin
   git rebase origin/dev
   ```

2. Tạo nhánh mới, đúng quy ước:

   ```bash
   git switch -c feat/<ten-ngan>
   ```

3. Xác định rõ trước khi viết:
   - Domain: `auth`, `player`, `inventory`...
   - Path và method, ví dụ `GET /api/players/me`.
   - `operationId` dạng `verbResource`, ví dụ `getCurrentPlayer`.
   - Ai review FE/BE, ticket nào.

## 2. Design note cho feature phức tạp (tùy chọn)

Chỉ làm khi feature nhiều nghiệp vụ hoặc ảnh hưởng nhiều module.

1. Copy template:

   ```bash
   cp api-contract/template.md api-contract/<domain>/<feature>.md
   ```

2. Điền Metadata, trong đó:
   - `Operation ID` = operationId trong spec.
   - `Endpoint` chỉ là tham chiếu (ví dụ `POST /api/auth/login`), không chép schema.

## 3. Viết operation trong `paths/`

Tạo file mới, ví dụ `api-contract/paths/auth/login.yaml`:

```yaml
post:
  operationId: login
  tags:
    - Auth
  summary: Đăng nhập bằng email và mật khẩu
  security: []
  parameters:
    - $ref: ../../components/parameters/XRequestId.yaml
  requestBody:
    required: true
    content:
      application/json:
        schema:
          $ref: ../../components/schemas/LoginRequest.yaml
        examples:
          valid:
            value:
              email: player@example.com
              password: "P@ssw0rd123"
  responses:
    "200":
      description: Đăng nhập thành công
      content:
        application/json:
          schema:
            $ref: ../../components/schemas/AuthToken.yaml
    "400":
      $ref: ../../components/responses/BadRequest.yaml
    "401":
      $ref: ../../components/responses/InvalidCredentials.yaml
```

Quy tắc:

- Cùng một path nhiều method (ví dụ `GET` và `PATCH /players/{id}`) có thể để chung một file, nhưng khuyến khích mỗi operation một file.
- `$ref` dùng đường dẫn tương đối tính từ file hiện tại.
- Luôn khai báo `operationId`, `tags`, `summary`.
- Response lỗi dùng component tái sử dụng trong `components/responses/`.
- Endpoint cần đăng nhập: bỏ `security: []` để dùng `bearerAuth` toàn cục.

## 4. Tạo component dùng chung

Tạo file mới trong đúng thư mục:

```text
components/schemas/<Name>.yaml
components/responses/<Name>.yaml
components/headers/<Name>.yaml
components/parameters/<Name>.yaml
```

Ví dụ `components/schemas/CurrentPlayer.yaml`:

```yaml
type: object
required:
  - id
  - displayName
properties:
  id:
    type: string
    format: uuid
  displayName:
    type: string
```

Quy ước dữ liệu: field `camelCase`, enum `UPPER_SNAKE_CASE`, boolean tiền tố `is/has/can`, tiền tệ là số nguyên đơn vị nhỏ nhất + `currency`, thời gian ISO 8601 UTC.

## 5. Đăng ký path vào root `openapi.yaml`

Chỉ khi path chưa tồn tại, thêm một dòng `$ref`:

```yaml
paths:
  /health:
    $ref: paths/health.yaml
  /auth/login:
    $ref: paths/auth/login.yaml
  /players/me:
    $ref: paths/players/me.yaml
```

Component không cần đăng ký ở root vì path file trỏ trực tiếp tới file component.

## 6. Kiểm tra trước khi mở PR

```bash
npm run check:api      # lint toàn bộ spec, resolve $ref
npm run api:preview    # xem docs local
npm run check:format   # format text, JSON/YAML
npm run check:branch   # tên nhánh hợp lệ
```

Sửa hết lỗi lint trước khi review. Nếu feature phức tạp, cập nhật design note trong cùng PR.

## 7. Review và merge

- Một PR nên gói gọn một endpoint hoặc một feature nhỏ.
- Rebase thường xuyên, không merge `dev` vào nhánh feature:

  ```bash
  git fetch origin
  git rebase origin/dev
  ```

- FE và BE review cùng lúc spec và design note.
- Commit theo Conventional Commits, ví dụ:

  ```text
  feat(api): thêm contract GET /players/me
  ```

- Không push trực tiếp `main`/`dev`; mở PR vào `dev`.

## 8. Sau khi merge: bundle và sinh client

Spec nhiều file nên phải bundle trước khi sinh code:

```bash
npm run api:bundle   # tạo api-contract/dist/openapi.yaml

# C# cho Unity
npx --yes nswag openapi2csclient \
  /input:api-contract/dist/openapi.yaml \
  /classname:ApiClient \
  /namespace:Game.Core.Api \
  /output:src/Recreate_The_World/Assets/_Project/Core/Api/ApiClient.g.cs

# TypeScript cho web
npx --yes openapi-typescript api-contract/dist/openapi.yaml \
  -o src/download-web/src/api/schema.d.ts
```

Không sửa file sinh tự động bằng tay; sửa spec rồi sinh lại. `api-contract/dist/` và `api-contract/docs/` là output sinh tự động, không commit.

## 9. Code và test

1. Viết code client/server dựa trên spec đã chốt.
2. Thêm test cho hành vi mới (`writeTests = true`): unit test cho `Game.Core`, integration test cho runtime khi cần.
3. Đối chiếu response thật của backend với spec. Sai khác phải sửa spec (và regenerate client) trong cùng PR.
4. Chạy lại test hiện có, không làm hỏng test đang pass.

## 10. Tăng version khi thay đổi contract

Sửa `info.version` trong `api-contract/openapi.yaml`:

| Thay đổi | Loại | Tăng |
|---|---|---|
| Thêm endpoint, thêm field tùy chọn, thêm mã lỗi | Tương thích ngược | `MINOR` |
| Xóa/đổi kiểu field, đổi status code, đổi ý nghĩa | Breaking | `MAJOR` |
| Sửa mô tả, ví dụ, lỗi chính tả | Không đổi hành vi | `PATCH` |

Breaking change phải có kế hoạch deprecation (`Deprecation`, `Sunset`) trước khi tắt.

## 11. Checklist nhanh

Chép vào mô tả PR:

- [ ] Endpoint nằm trong `paths/<domain>/...` và đã `$ref` ở root (nếu path mới)
- [ ] Có `operationId`, `tags`, `summary`, `security` đúng
- [ ] Schema có `required`, kiểu, ràng buộc, `example`
- [ ] Response lỗi dùng `components/responses/` theo RFC 9457
- [ ] Danh sách có phân trang `{ items, page, pageSize, total }` nếu cần
- [ ] Tên field `camelCase`, enum `UPPER_SNAKE_CASE`, thời gian ISO 8601 UTC
- [ ] `info.version` tăng đúng semver
- [ ] `npm run check:api` và `npm run check:format` pass
- [ ] Design note (nếu có) không chép schema, đã cập nhật
- [ ] FE và BE đã thống nhất trước khi code

## Phụ lục: ví dụ thêm `GET /api/players/me`

1. Tạo `api-contract/components/schemas/CurrentPlayer.yaml`.
2. Tạo `api-contract/paths/players/me.yaml`:

   ```yaml
   get:
     operationId: getCurrentPlayer
     tags:
       - Player
     summary: Lấy hồ sơ người chơi hiện tại
     responses:
       "200":
         description: Hồ sơ người chơi
         content:
           application/json:
             schema:
               $ref: ../../components/schemas/CurrentPlayer.yaml
       "401":
         $ref: ../../components/responses/Unauthorized.yaml
   ```

3. Thêm vào `openapi.yaml`:

   ```yaml
   /players/me:
     $ref: paths/players/me.yaml
   ```

4. Thêm tag `Player` vào `tags` của `openapi.yaml`.
5. Chạy `npm run check:api`, `npm run api:preview`.
