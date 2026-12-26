# Lệnh trong dự án

Tổng hợp các lệnh thường dùng, chia theo mục. Chạy từ thư mục gốc repo trừ khi ghi chú khác.

- Tooling repo: Node.js `>=20.19.0`, khai báo trong `package.json`.
- Backend: .NET SDK `8.0.x`, local tool khai báo trong `.config/dotnet-tools.json`.
- Docker Compose chính: `docker-compose.yml` (PostgreSQL + API + user-web + admin-web).
- Docker Compose dev: `docker-compose.dev.yml` (PostgreSQL + DbGate + Mailpit).

## 1. Cài đặt ban đầu

| Lệnh | Việc |
|---|---|
| `npm ci` | Cài dependency Node đúng theo `package-lock.json` |
| `dotnet tool restore` | Cài local tool: CSharpier, Swashbuckle CLI, `dotnet-ef` |
| `cp .env.local.example .env.local` | Tạo file môi trường local dev, sửa giá trị nếu cần |
| `cp .env.example .env` | Tạo file môi trường deploy/prod (khi cần chạy stack chính) |
| `npm run docker:dev:up` | Chạy stack dev (PostgreSQL + DbGate + Mailpit) với `.env.local` |
| `npm run docker:dev:down` | Dừng stack dev, giữ volume |
| `npm run docker:dev:down:clean` | Dừng stack dev và xóa volume/data |
| `npm run docker:dev:logs` | Xem log stack dev |
| `npm run docker:prod:up` | Chạy stack chính (PostgreSQL + API + web), build/up rồi tự chạy migration |
| `npm run docker:prod:down` | Dừng stack chính, giữ volume |
| `npm run docker:prod:down:clean` | Dừng stack chính và xóa volume/data |
| `npm run docker:prod:logs` | Xem log stack chính |
| `docker compose --env-file .env.local -f docker-compose.dev.yml up -d` | Chạy stack dev (PostgreSQL + DbGate + Mailpit) |
| `docker compose -f docker-compose.yml up -d` | Chạy stack chính (PostgreSQL + API + web), đọc `.env` |
| `docker compose --env-file .env.local -f docker-compose.dev.yml ps` | Xem trạng thái stack dev |
| `docker compose -f docker-compose.yml ps` | Xem trạng thái stack chính |
| `dotnet restore src/RecreateTheWorld.Api` | Restore package .NET |

Kiểm tra database đã lên (dùng tên container theo compose đang chạy):

```bash
# stack chính (docker-compose.yml)
docker exec recreate-the-world-postgres \
  psql -U postgres -d recreate_the_world -c "SELECT 1;"

# stack dev (docker-compose.dev.yml)
docker exec recreate-the-world-postgres-dev \
  psql -U postgres -d recreate_the_world -c "SELECT 1;"
```

Mailpit (dev, chạy trong `docker-compose.dev.yml`):

- UI: `http://127.0.0.1:8025` (hoặc `MAILPIT_BIND_HOST`/`MAILPIT_UI_PORT`)
- SMTP: `127.0.0.1:1025` (hoặc `MAILPIT_SMTP_PORT`) — dùng để cấu hình SMTP cho API local khi có tính năng gửi mail

## 2. Database (Flyway, DB-first)

Các lệnh `db:*` chạy Flyway qua Docker và đọc `.env.local` (ưu tiên) hoặc `.env`.

| Lệnh | Việc |
|---|---|
| `npm run db:info` | Xem trạng thái migration |
| `npm run db:migrate` | Chạy migration còn thiếu |
| `npm run db:validate` | Kiểm tra checksum/trạng thái migration |
| `npm run db:repair` | Sửa lịch sử migration khi cần |
| `npm run db:reset` | Drop, tạo lại database dev rồi chạy migrate (xóa toàn bộ dữ liệu dev) |
| `npm run db:scaffold` | Scaffold entity/DbContext từ database dev (chạy sau migrate) |

Lệnh gốc của `db:scaffold`:

```bash
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=recreate_the_world;Username=postgres;Password=..." \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  -o Core/Domain/Entities \
  --context-dir Core/Persistence \
  -c AppDbContext \
  --no-onconfiguring \
  --force
```

Dừng stack:

```bash
docker compose -f docker-compose.yml down                          # stack chính, giữ volume
docker compose -f docker-compose.yml down -v                       # stack chính, xóa volume
docker compose --env-file .env.local -f docker-compose.dev.yml down      # stack dev, giữ volume
docker compose --env-file .env.local -f docker-compose.dev.yml down -v   # stack dev, xóa volume
```

Tạo lại database rỗng:

```bash
npm run db:reset
```

Hoặc chạy tay (dùng tên container theo stack đang chạy):

```bash
docker exec recreate-the-world-postgres \
  psql -U postgres -d postgres -c "DROP DATABASE IF EXISTS recreate_the_world WITH (FORCE);"
docker exec recreate-the-world-postgres \
  psql -U postgres -d postgres -c "CREATE DATABASE recreate_the_world;"
npm run db:migrate
```

Không dùng EF Core Migrations, không chạy `dotnet ef migrations add`.

## 3. Backend .NET

| Lệnh | Việc |
|---|---|
| `dotnet build src/RecreateTheWorld.Api` | Build API |
| `npm run dotnet:run` | Chạy API ở chế độ watch (`dotnet watch`), tự rebuild khi sửa code |
| `dotnet run --project src/RecreateTheWorld.Api` | Chạy API không watch, profile mặc định |
| `dotnet run --project src/RecreateTheWorld.Api --launch-profile https` | Dev HTTPS, port `5000` |
| `dotnet run --project src/RecreateTheWorld.Api --launch-profile test` | Test API HTTP, port `5001` |
| `dotnet run --project src/RecreateTheWorld.Api --launch-profile test-https` | Test API HTTPS, port `5001` |
| `dotnet test src/RecreateTheWorld.Api.Tests` | Chạy test |

Địa chỉ dev:

- API HTTP: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`
- Test API: `http://localhost:5001` / `https://localhost:5001`

## 4. Web Next.js

| Lệnh | Việc |
|---|---|
| `npm run web:user` | Chạy web user (`src/recreate_the_world_user_web`) ở chế độ dev, port `5002` |
| `npm run web:admin` | Chạy web admin (`src/recreate_the_world_admin_web`) ở chế độ dev, port `5003` |
| `npm run web:user:lint` | Lint web user |
| `npm run web:admin:lint` | Lint web admin |
| `npm run web:user:test` | Chạy test web user (Vitest) |
| `npm run web:admin:test` | Chạy test web admin (Vitest) |
| `npm run web:user:build` | Build web user (gồm typecheck) |
| `npm run web:admin:build` | Build web admin (gồm typecheck) |
| `npm run check:web:lint` | Lint cả 2 web |
| `npm run check:web:test` | Chạy test cả 2 web |
| `npm run check:web:build` | Build cả 2 web (gồm typecheck) |
| `npm run check:web` | Chạy lint + test + build cho cả 2 web |

Địa chỉ dev:

- User web: `http://localhost:5002`
- Admin web: `http://localhost:5003`

## 5. API contract (code-first)

| Lệnh | Việc |
|---|---|
| `npm run api:export` | Build API và export `api-contract/openapi.json` |
| `npm run check:api` | Export + lint JSON bằng Redocly |
| `npm run api:preview` | Preview tài liệu API từ JSON |
| `npm run api:docs` | Build HTML vào `artifacts/api-docs/` |

Lưu ý:

- `api-contract/openapi.json` là file sinh tự động, không sửa tay.
- Commit snapshot sau khi đổi API; CI kiểm tra snapshot có lỗi thời không.
- Không generate server DTO/controller từ spec; chỉ generate client nếu cần.

## 6. Kiểm tra chất lượng

| Lệnh | Việc |
|---|---|
| `npm run check:format` | Kiểm tra format text + cú pháp JSON/YAML/asmdef (chung) |
| `npm run check:format:unity` | Kiểm tra format C# Unity (`src/Recreate_The_World/Assets`, CSharpier) |
| `npm run check:format:api` | Kiểm tra format C# API (`src/RecreateTheWorld.Api`, dotnet format) |
| `npm run check:format:api-tests` | Kiểm tra format C# API tests (`src/RecreateTheWorld.Api.Tests`, dotnet format) |
| `npm run check:format:web` | Kiểm tra format web (`src/recreate_the_world_user_web`, `src/recreate_the_world_admin_web`, Prettier) |
| `npm run check:format:all` | Kiểm tra format toàn bộ (text chung + C# + web) |
| `npm run check:unity` | Kiểm tra `.meta`, asmdef, `Game.Core` thuần C# |
| `npm run check:ci` | Kiểm tra cú pháp shell hook/JS và YAML workflow |
| `npm run check:api` | Export + lint OpenAPI JSON |
| `npm run check:branch` | Kiểm tra tên nhánh hiện tại |
| `npm run check:branch -- <ten-nhanh>` | Kiểm tra một tên nhánh bất kỳ |

Alias tương thích: `npm run check:csharp` = `npm run check:format:unity`.

## 7. Format

| Lệnh | Việc |
|---|---|
| `npm run format:text` | Tự sửa lỗi format text cơ bản (newline cuối file, CRLF, trailing space) cho file text tracked |
| `npm run format:unity` | Format C# Unity (`src/Recreate_The_World/Assets`, CSharpier) |
| `npm run format:api` | Format C# API (`src/RecreateTheWorld.Api`, dotnet format) |
| `npm run format:api-tests` | Format C# API tests (`src/RecreateTheWorld.Api.Tests`, dotnet format) |
| `npm run format:web` | Format web (`src/recreate_the_world_user_web`, `src/recreate_the_world_admin_web`, Prettier) |
| `npm run format:all` | Format toàn bộ (text + C# + web) |

Chạy trước khi mở PR:

```bash
dotnet build src/RecreateTheWorld.Api
dotnet test src/RecreateTheWorld.Api.Tests
dotnet csharpier src/RecreateTheWorld.Api --check
npm run check:format
npm run check:ci
npm run check:api
```

## 8. Git và commit

| Lệnh | Việc |
|---|---|
| `git fetch origin` | Lấy thay đổi mới từ remote |
| `git rebase origin/dev` | Đồng bộ nhánh cá nhân với `dev` (không merge) |
| `git switch -c feat/<ten-ngan>` | Tạo nhánh mới đúng quy ước |
| `git add <file>` | Stage file |
| `git commit -m "feat(scope): mo ta"` | Commit theo Conventional Commits |
| `git push --force-with-lease` | Push sau rebase, chỉ nhánh cá nhân |
| `npm run commitlint -- --last` | Kiểm tra commit gần nhất |
| `echo "feat(x): mo ta" \| npx commitlint` | Kiểm tra một message |
| `git lfs ls-files` | Xem file đang quản lý bởi LFS |

Quy tắc nhánh và luồng PR xem quy ước Git của repo.

## 9. Unity

Project Unity nằm ở `src/Recreate_The_World`.

| Lệnh / thao tác | Việc |
|---|---|
| `npm run check:unity` | Kiểm tra quy tắc project Unity từ CLI |
| `npm run format:csharp` | Format C# trong `Assets` |
| Mở project bằng Unity Hub | Chạy scene, chỉnh asset |
| Unity Test Runner (EditMode/PlayMode) | Chạy test Unity |

Compile và test Unity cần Unity Editor hoặc Docker (GameCI), không chạy được chỉ bằng lệnh Node.

## 10. CI/CD

| Lệnh | Việc |
|---|---|
| `npm run check:*` | Chạy lại các kiểm tra tương ứng job CI local |
| `npm run check:ci` | Kiểm tra workflow/script trước khi push |

Chi tiết job và điều kiện chạy xem `docs/ci/README.md`, build WebGL sau merge xem `docs/cd.md`.

## 11. Test API

Chiến lược theo cấp độ và loại test xem tài liệu testing trong `docs/`.

| Lệnh | Việc |
|---|---|
| `npm run dotnet:testapi` | Chạy toàn bộ test backend |
| `npm run dotnet:testapi:unit` | Chỉ chạy unit test |
| `npm run dotnet:testapi:integration` | Chỉ chạy integration test |
| `npm run dotnet:testapi:coverage` | Chạy test + coverage + xuất HTML report (`artifacts/test-results/dotnet/coverage-report/`) |
| Unity Test Runner (EditMode) | Unit test logic Unity |
| Unity Test Runner (PlayMode) | Integration/UI test trong scene |

Test nặng (system, performance, security, regression) chạy nightly hoặc trước release, không chạy mỗi PR.
