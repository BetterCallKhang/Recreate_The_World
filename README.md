# Recreate The World

Game **2D** phát triển bằng **Unity 6.3 (URP 2D Renderer)** — đồ án tốt nghiệp (capstone).

Repo chứa project Unity, tài liệu kiến trúc, tooling Git (commit/branch check) và CI. Web giới thiệu & tải game sẽ nằm ở `src/download-web/` (chưa triển khai).

| | |
|---|---|
| Unity Editor | `6000.3.29f1` (Unity 6.3) |
| Render Pipeline | Universal RP `17.3.0` — 2D Renderer |
| Input | Input System `1.20.1` |
| Ngôn ngữ | C# (game), TypeScript (web, dự kiến) |
| Test | Unity Test Framework `1.6.0` (NUnit, EditMode + PlayMode) |
| CI/CD | GitHub Actions |
| Database (dev) | SQL Server 2022 qua Docker Compose |
| Repo | <https://github.com/BetterCallKhang/Recreate_The_World> |

---

## 1. Cấu trúc repo

Chỉ mô tả các cấp gần nhất. Mỗi thư mục lớn có README riêng đi sâu hơn.

```text
Recreate_The_World/
├── src/
│   └── Recreate_The_World/      # Project Unity → đọc README trong thư mục này
├── api-contract/                # Contract API FE/BE (OpenAPI 3.1 + design note)
│   ├── openapi.yaml             # Root spec, trỏ $ref tới paths/ và components/
│   ├── paths/                   # Mỗi endpoint một file, nhóm theo domain
│   └── components/              # Schema, response, header, parameter tái sử dụng
├── docs/                        # Tài liệu dự án
│   ├── tech-stack.md            # Phiên bản Unity, package, công cụ
│   ├── architecture.md          # Kiến trúc asmdef, luồng dữ liệu, web
│   ├── coding-conventions.md    # Quy ước code, asset, nhánh, commit, PR
│   ├── api-workflow.md          # Quy trình làm một API từ spec tới client
│   ├── ci.md                    # CI kiểm tra gì, chạy khi nào, artifact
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
├── .env.example                 # Cấu hình mẫu cho SQL Server dev
├── docker-compose.dev.yml        # SQL Server dev tại root
├── package.json                 # husky + commitlint + OpenAPI lint (Node tooling)
└── README.md
```

Chi tiết bên trong project Unity (thư mục `Assets/`, asmdef, scene, cách build): xem [`src/Recreate_The_World/README.md`](src/Recreate_The_World/README.md).

---

## 2. Yêu cầu môi trường

| Thành phần | Yêu cầu | Ghi chú |
|---|---|---|
| Git | `>= 2.30` | |
| Git LFS | Bắt buộc | Asset `.png`, `.psd`, `.wav`, `.ttf`... lưu qua LFS |
| Unity Hub | Bản mới nhất | |
| Unity Editor | `6000.3.29f1` | **Đúng version**, không tự nâng |
| Node.js | `>= 20.19.0` | Chạy husky, commitlint và Redocly CLI |
| npm | Đi kèm Node.js | Cài devDependencies ở root |
| Docker Engine + Compose | Compose v2 | Chạy SQL Server dev ở root |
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

### 3.2. Cài Node tooling (git hook + commitlint)

```bash
npm ci        # cài đúng version trong package-lock.json
```

`npm ci` chạy `prepare` → husky cài hook vào `.husky/`. Không có bước này, commit sai format sẽ **không bị chặn ở local** (CI vẫn bắt).

Các script kiểm tra trong `scripts/` viết bằng Node.js nên chạy được trên Windows/macOS/Linux, không cần Git Bash.

Kiểm tra:

```bash
npm run check:branch        # tên nhánh hiện tại
npm run check:api           # lint OpenAPI contract
echo "feat: test" | npx commitlint
```

### 3.3. Mở project Unity

1. Mở **Unity Hub** → **Installs** → cài editor `6000.3.29f1`
2. **Add project from disk** → chọn `src/Recreate_The_World`
3. Mở project, chờ import package lần đầu (có thể vài phút)
4. Mở `Assets/_Project/Scenes/SampleScene.unity` → bấm **Play**

### 3.4. Chạy test

**Window ▸ General ▸ Test Runner**

- **EditMode**: test logic `Game.Core`, chạy nhanh
- **PlayMode**: test va chạm, scene, luồng gameplay

Hiện chưa có test case — chỉ mới có asmdef và khung thư mục.

### 3.5. Chạy database dev (SQL Server)

Database dev nằm ở root, dùng Compose v2.

```bash
cp .env.example .env
# đổi MSSQL_SA_PASSWORD nếu cần
docker compose -f docker-compose.dev.yml up -d
```

`MSSQL_SA_PASSWORD` phải có tối thiểu 8 ký tự và đạt 3/4 loại: chữ hoa, chữ thường, số, ký tự đặc biệt. File `.env` đã được gitignore, không commit file này.

Kiểm tra:

```bash
docker compose -f docker-compose.dev.yml ps          # STATUS phải là healthy
docker compose -f docker-compose.dev.yml logs -f sqlserver
```

Kết nối tại `localhost:1433` (hoặc `MSSQL_PORT` trong `.env`) bằng user `sa` và password trong `.env`. Dữ liệu nằm trong volume `sqlserver-data`, giữ lại giữa các lần restart. Compose mặc định chỉ publish DB về `127.0.0.1`; service khác trong cùng compose network kết nối qua `sqlserver:1433`.

Dừng và xóa:

```bash
docker compose -f docker-compose.dev.yml down      # giữ volume
docker compose -f docker-compose.dev.yml down -v   # xóa cả volume, mất dữ liệu dev
```

Nếu port 1433 đang bị chiếm, đổi `MSSQL_PORT` trong `.env` sang port khác (ví dụ `1434`) rồi chạy lại.

Về tài khoản `sa`: image SQL Server container luôn khởi tạo bằng `sa` vì đây là cách bootstrap mặc định, không có biến môi trường để tạo sẵn admin khác. Dùng `sa` để tạo database/login, không dùng cho connection string của ứng dụng. Khi có app, tạo login riêng với quyền tối thiểu (`db_datareader`, `db_datawriter`, `EXECUTE`; chỉ cấp `db_ddladmin` nếu app chạy migration) và lưu password trong secret manager. Ở production nên tạo sysadmin khác rồi disable `sa`; với dev container này giữ nguyên là đủ, nhưng không publish DB ra mạng công cộng.

### 3.6. Kiểm tra setup thành công

- [ ] Unity mở project không lỗi compile trong **Console**
- [ ] Scene `SampleScene` chạy được
- [ ] `npm run check:branch` chạy được
- [ ] Commit thử sai format bị hook chặn
- [ ] `docker compose -f docker-compose.dev.yml ps` báo `healthy`
- [ ] Kết nối được tới `localhost:1433` bằng `sa`
- [ ] `.env` không xuất hiện trong `git status`
- [ ] `git status` không thấy `Library/`, `Temp/`, `Logs/`, `UserSettings/`

---

## 4. Tài liệu

| File | Nội dung |
|---|---|
| [`CONTRIBUTING.md`](CONTRIBUTING.md) | Quy trình đóng góp, kiểm tra biên dịch để pass CI |
| [`docs/tech-stack.md`](docs/tech-stack.md) | Phiên bản Unity/package, công cụ, CI |
| [`docs/architecture.md`](docs/architecture.md) | Kiến trúc asmdef, luồng dữ liệu, kế hoạch web |
| [`docs/coding-conventions.md`](docs/coding-conventions.md) | Code C#, asset, nhánh, commit, PR |
| [`docs/ci.md`](docs/ci.md) | CI kiểm tra gì, chạy khi nào, artifact và cách chạy local |
| [`docs/cd.md`](docs/cd.md) | CD build WebGL sau khi merge `main`, secrets và cách chạy lại |
| [`docs/review.md`](docs/review.md) | Checklist review code: SOLID, YAGNI, KISS, không magic value/variable |
| [`docs/performance-benchmarks/baseline-report.md`](docs/performance-benchmarks/baseline-report.md) | Baseline FPS, frame time, GC Alloc, RAM |
| [`src/Recreate_The_World/README.md`](src/Recreate_The_World/README.md) | Mở project, cấu trúc `Assets/`, asmdef, build |

---

## 5. Dành cho AI agent

Đọc [`AGENTS.md`](AGENTS.md) trước khi làm bất cứ thay đổi nào. Cấu hình hành vi nằm ở [`.ai/config.json`](.ai/config.json):

| Key | Mặc định | Ý nghĩa |
|---|---|---|
| `autoCommit` | `false` | `false`: agent không tự commit; `true`: agent được tự commit sau khi pass kiểm tra |
| `writeTests` | `true` | `true`: logic mới phải kèm test; `false`: không bắt buộc viết test mới |

`CLAUDE.md`, `.github/copilot-instructions.md`, `.cursor/rules/project.mdc` chỉ là con trỏ tới `AGENTS.md`.
