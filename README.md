# Recreate The World

Game **2D** phát triển bằng **Unity 6.3 (URP 2D Renderer)** kết hợp backend **.NET 8 Web API** và **PostgreSQL 16** — đồ án tốt nghiệp (capstone).

Repo chứa project Unity (`src/Recreate_The_World/`), backend API (`src/RecreateTheWorld.Api/`), project test API (`src/RecreateTheWorld.Api.Tests/`), tooling Git (commit/branch check) và CI/CD.

| Thành phần | Công nghệ / Phiên bản |
|---|---|
| Game Client | Unity `6000.3.29f1` (Unity 6.3), URP `17.3.0` (2D Renderer), Input System `1.20.1` |
| Backend API | .NET 8 Web API, EF Core, OpenAPI (`api-contract/openapi.json`) |
| Database (dev) | PostgreSQL 16 qua Docker Compose |
| CI/CD | GitHub Actions |
| Repo | <https://github.com/BetterCallKhang/Recreate_The_World> |

## Tổng quan hệ thống

- **Unity Client** (`src/Recreate_The_World/`): xử lý gameplay, UI và giao tiếp với Backend qua REST API (tuân thủ contract tại `api-contract/openapi.json`). Chi tiết kiến trúc, quy ước và cách test xem tại [`docs/unity/`](docs/unity/architecture.md).
- **Backend API** (`src/RecreateTheWorld.Api/` & `src/RecreateTheWorld.Api.Tests/`): cung cấp REST API, xác thực, lưu trữ dữ liệu trên PostgreSQL. Chi tiết kiến trúc, quy ước và cách test xem tại [`docs/dotnet/`](docs/dotnet/architecture.md).
- **Quy trình Git & đóng góp**: xem [`CONTRIBUTING.md`](CONTRIBUTING.md).

---

## 1. Cấu trúc repo

Chỉ mô tả các cấp gần nhất. Mỗi thư mục lớn có thư mục riêng đi sâu hơn.

```text
Recreate_The_World/
├── src/
│   ├── Recreate_The_World/      # Project Unity → đọc README trong thư mục này
│   ├── RecreateTheWorld.Api/    # Backend .NET 8 Web API
│   ├── RecreateTheWorld.Api.Tests/ # Unit/Integration test cho Backend API
│   ├── recreate_the_world_user_web/  # Web portal người dùng (Next.js)
│   └── recreate_the_world_admin_web/ # Web portal quản trị (Next.js)
├── api-contract/                # Contract API FE/BE (code-first, design note)
│   ├── openapi.json             # Snapshot OpenAPI sinh từ code; commit để CI diff
│   ├── redocly.yaml             # Cấu hình lint snapshot
│   └── <domain>/                # Business rule Markdown, không chứa schema
├── database/                    # Flyway project: cấu hình + migration SQL
├── docs/                        # Tài liệu dự án
│   ├── unity/                   # Kiến trúc, quy ước, tech stack, testing, workflow cho Unity
│   ├── dotnet/                  # Kiến trúc, quy ước, tech stack, testing, workflow cho .NET API
│   ├── nextjs/                  # Kiến trúc, quy ước, tech stack, testing, workflow cho web Next.js
│   ├── api-workflow.md          # Quy trình làm một API (code-first)
│   ├── command.md               # Tổng hợp lệnh thường dùng theo mục
│   ├── ci/                      # CI tách theo workflow/job (policy, format, scripts, unity, api, web)
│   ├── cd.md                    # CD build WebGL sau khi merge main
│   ├── review.md                # Hướng dẫn review code (SOLID, YAGNI, ...)
│   └── performance-benchmarks/  # Báo cáo hiệu năng theo mốc
├── .github/
│   ├── workflows/               # CI (ci.yml) và CD build WebGL (cd.yml)
│   └── pull_request_template.md # Template PR
├── scripts/                     # Script dùng chung local + CI
├── .config/                     # Pin dotnet tool (CSharpier)
├── .csharpierrc.json            # Cấu hình format C#
├── .ai/                         # Cấu hình AI agent (đọc AGENTS.md)
├── .husky/                      # Git hook: commit-msg, pre-push
├── AGENTS.md                    # Luật bắt buộc cho AI agent
├── .editorconfig                # Format code (UTF-8, LF, 4 space)
├── .gitattributes               # Git LFS cho asset binary
├── .env.local.example           # Cấu hình mẫu cho local dev (DB/API/JWT/Mailpit)
├── .env.example                 # Cấu hình mẫu cho deploy/prod (Neon/secret manager)
├── docker-compose.yml           # Docker Compose chính (PostgreSQL + API)
├── docker-compose.dev.yml       # Docker Compose dev (PostgreSQL + DbGate + Mailpit)
├── package.json                 # husky + commitlint + OpenAPI lint (Node tooling)
└── README.md
```

---

## 2. Yêu cầu môi trường

| Thành phần | Yêu cầu | Ghi chú |
|---|---|---|
| Git | `>= 2.30` | |
| Git LFS | Bắt buộc | Asset `.png`, `.psd`, `.wav`, `.ttf`... lưu qua LFS |
| Unity Hub | Bản mới nhất | |
| Unity Editor | `6000.3.29f1` | **Đúng version**, không tự nâng |
| .NET SDK | `8.0.x` | Build, test Backend API và chạy `dotnet csharpier` / `dotnet format` |
| Node.js | `>= 20.19.0` | Chạy husky, commitlint và Redocly CLI |
| npm | Đi kèm Node.js | Cài devDependencies ở root |
| Docker Engine + Compose | Compose v2 | Chạy PostgreSQL dev ở root |
| IDE | Rider hoặc Visual Studio | Hỗ trợ qua package có sẵn |

---

## 3. Setup lần đầu

### 3.1. Clone repo (có Git LFS)

```bash
git lfs install          # 1 lần cho mỗi máy
git clone git@github.com:BetterCallKhang/Recreate_The_World.git
cd Recreate_The_World
git lfs pull             # nếu clone trước khi cài LFS
```

Kiểm tra LFS hoạt động:

```bash
git lfs ls-files | head
```

### 3.2. Cài tooling repo (Node + dotnet tool)

```bash
npm run setup
```

Lệnh này sẽ:
- `npm ci`: cài Node packages theo `package-lock.json` và chạy `prepare` để husky cài hook vào `.husky/`
- `dotnet tool restore`: cài dotnet tool local (`csharpier`, `dotnet-ef`, `swagger`, `reportgenerator`)
- `dotnet restore src/RecreateTheWorld.Api`: restore NuGet package cho API
- `dotnet restore src/RecreateTheWorld.Api.Tests`: restore NuGet package cho test API
- `npm --prefix src/recreate_the_world_user_web ci`: cài dependency web user
- `npm --prefix src/recreate_the_world_admin_web ci`: cài dependency web admin
- Tạo `.env.local` từ `.env.local.example` nếu chưa có (không ghi đè file `.env.local` đang có)
- Tạo `.ai/config.local.json` từ `.ai/config.json` nếu chưa có (file này đã được gitignore)

Không có bước này, commit sai format có thể không bị chặn ở local (CI vẫn bắt), và các lệnh format/EF/coverage có thể thiếu tool.

Các script kiểm tra trong `scripts/` viết bằng Node.js nên chạy được trên Windows/macOS/Linux, không cần Git Bash.

Kiểm tra:

```bash
npm run check:branch        # tên nhánh hiện tại
npm run check:api           # lint OpenAPI contract
echo "feat: test" | npx commitlint
dotnet tool list            # kiểm tra dotnet tool local
```

### 3.3. Chạy container (Docker Compose)

#### 3.3.1. Chạy local

Dùng `docker-compose.dev.yml` với `.env.local` (chạy `postgres` + `dbgate` + `mailpit`, không chạy API container). API chạy local bằng `dotnet run`/`dotnet watch` khi cần.

```bash
docker compose --env-file .env.local -f docker-compose.dev.yml up -d
```

Kiểm tra:

```bash
docker compose --env-file .env.local -f docker-compose.dev.yml ps
docker compose --env-file .env.local -f docker-compose.dev.yml logs -f postgres
docker compose --env-file .env.local -f docker-compose.dev.yml logs -f mailpit
```

DbGate mở tại `http://127.0.0.1:3000` (hoặc theo `DBGATE_BIND_HOST`/`DBGATE_PORT` trong `.env.local`).
Mailpit UI mở tại `http://127.0.0.1:8025` (hoặc theo `MAILPIT_BIND_HOST`/`MAILPIT_UI_PORT` trong `.env.local`), SMTP tại `127.0.0.1:1025` (`MAILPIT_SMTP_PORT`).

#### 3.3.2. Chạy production

Dùng `docker-compose.yml` với `.env` (chạy `postgres` + `api` + `user-web` + `admin-web`, không chạy DbGate/Mailpit).

```bash
docker compose --env-file .env -f docker-compose.yml up -d
```

Kiểm tra:

```bash
docker compose --env-file .env -f docker-compose.yml ps
docker compose --env-file .env -f docker-compose.yml logs -f postgres
docker compose --env-file .env -f docker-compose.yml logs -f api
docker compose --env-file .env -f docker-compose.yml logs -f user-web
docker compose --env-file .env -f docker-compose.yml logs -f admin-web
```

Lưu ý:
- Điền `.env` bằng giá trị phù hợp môi trường chạy (không dùng secret mẫu của dev).
- Compose chỉ publish theo host/port trong `.env`; không mở DB/API ra mạng công cộng nếu không cần.
- Không chạy đồng thời 2 stack trên cùng port.

Dừng và xóa (dùng đúng file compose đã chạy):

```bash
docker compose --env-file .env.local -f docker-compose.dev.yml down      # giữ volume
docker compose --env-file .env.local -f docker-compose.dev.yml down -v   # xóa cả volume, mất dữ liệu
```

### 3.4. Chạy migrate và test backend

Sau khi container database đã chạy (`healthy`), chạy migrate để tạo/cập nhật schema:

```bash
npm run db:info
npm run db:migrate
```

Chạy test backend để kiểm tra logic:

```bash
npm run dotnet:testapi
```

Ghi chú:
- `db:migrate` áp dụng migration Flyway vào database đang cấu hình trong `.env.local` (local) hoặc `.env` (deploy).
- Test integration backend dùng Testcontainers/PostgreSQL theo cấu hình test project; không dùng chung dữ liệu với DB dev.
- Nếu chỉ muốn chạy nhanh: `npm run dotnet:testapi:unit` hoặc `npm run dotnet:testapi:integration`.

### 3.5. Mở project Unity

1. Mở **Unity Hub** → **Installs** → cài editor `6000.3.29f1`
2. **Add project from disk** → chọn `src/Recreate_The_World`
3. Mở project, chờ import package lần đầu (có thể vài phút)
4. Mở `Assets/_Project/Scenes/SampleScene.unity` → bấm **Play**

### 3.6. Chạy test Unity

**Window ▸ General ▸ Test Runner**

- **EditMode**: test logic `Game.Core`, chạy nhanh
- **PlayMode**: test va chạm, scene, luồng gameplay

Hiện chưa có test case — chỉ mới có asmdef và khung thư mục.

### 3.7. Kiểm tra setup thành công

- [ ] `docker compose -f docker-compose.dev.yml ps` (hoặc `docker-compose.yml`) báo `healthy`
- [ ] `npm run db:migrate` chạy thành công
- [ ] `npm run dotnet:testapi` pass (hoặc ghi rõ lý do chưa chạy được)
- [ ] Unity mở project không lỗi compile trong **Console**
- [ ] Scene `SampleScene` chạy được
- [ ] `npm run check:branch` chạy được
- [ ] Commit thử sai format bị hook chặn
- [ ] `.env` / `.env.local` không xuất hiện trong `git status`
- [ ] `git status` không thấy `Library/`, `Temp/`, `Logs/`, `UserSettings/`

---

## 4. Tài liệu

| File | Nội dung |
|---|---|
| [`CONTRIBUTING.md`](CONTRIBUTING.md) | Quy trình đóng góp, nhánh, commit, PR, kiểm tra để pass CI |
| [`docs/appendix.md`](docs/appendix.md) | Phụ lục tóm tắt và điểm tham chiếu đến các tài liệu trong `docs/` và tài liệu liên quan |

---

## 5. Dành cho AI agent

Đọc [`AGENTS.md`](AGENTS.md) trước khi làm bất cứ thay đổi nào. Cấu hình hành vi nằm ở [`.ai/config.json`](.ai/config.json):

| Key | Mặc định | Ý nghĩa |
|---|---|---|
| `autoCommit` | `false` | `false`: agent không tự commit; `true`: agent được tự commit sau khi pass kiểm tra |
| `writeTests` | `true` | `true`: logic mới/đổi hành vi phải kèm test; `false`: không bắt buộc viết test mới |
| `test` | `true` | `true`: agent phải tự chạy kiểm tra/test liên quan trước khi bàn giao |
| `comment` | `false` | `true`: agent bổ sung comment khi cần theo convention; `false`: không bắt buộc thêm comment mới |
| `pullRequest` | `false` | `false`: người dùng tự tạo PR; `true`: khi hoàn thành toàn bộ task, agent tạo PR dạng draft |

Chi tiết đầy đủ: [`.ai/README.md`](.ai/README.md). `CLAUDE.md`, `.github/copilot-instructions.md`, `.cursor/rules/project.mdc` chỉ là con trỏ tới `AGENTS.md`.
