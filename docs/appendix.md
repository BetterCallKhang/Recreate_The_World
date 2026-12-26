# Phụ lục tài liệu

File này là điểm tham chiếu duy nhất trong `docs/` đến các tài liệu khác. Các file trong `docs/` không tham chiếu chéo lẫn nhau.

## Tài liệu gốc dự án

| File | Tóm tắt |
|---|---|
| [../README.md](../README.md) | Tổng quan repo, cấu trúc dự án, hướng dẫn setup/chạy local và liên kết tài liệu chính. |
| [../AGENTS.md](../AGENTS.md) | Luật bắt buộc cho AI agent: quy trình làm việc, bất biến kỹ thuật, Git/commit, biến điều khiển `.ai/config.json`, kiểm tra và Definition of Done. |
| [../CONTRIBUTING.md](../CONTRIBUTING.md) | Quy ước đóng góp: nhánh, commit, PR, review và checklist trước khi gửi thay đổi. |
| [../CLAUDE.md](../CLAUDE.md) | Chỉ dẫn cho Claude Code; trỏ về `AGENTS.md` và các tài liệu trong `docs/`. |

## Tài liệu gốc (`docs/`)

| File | Tóm tắt |
|---|---|
| [api-workflow.md](api-workflow.md) | Quy trình làm API theo hướng code-first: code là nguồn sự thật, Swashbuckle export OpenAPI snapshot, lint contract, test hành vi, tăng version. |
| [cd.md](cd.md) | Mô tả workflow CD build WebGL: trigger, điều kiện license, cache, build artifact, cách chạy lại và giới hạn hiện tại. |
| [command.md](command.md) | Tổng hợp lệnh thường dùng cho setup, database, backend, API contract, kiểm tra chất lượng, format, Git và Unity. |
| [review.md](review.md) | Checklist review code: điều kiện CI, quy trình review, kiểm tra kiến trúc/SOLID, quy tắc thiết kế và chất lượng. |

## Tài liệu CI (`docs/ci/`)

| File | Tóm tắt |
|---|---|
| [ci/README.md](ci/README.md) | Tổng quan cấu trúc CI tách theo workflow và nguyên tắc vận hành chung. |
| [ci/policy.md](ci/policy.md) | Kiểm tra commit message, PR title, tên nhánh và luồng PR. |
| [ci/format.md](ci/format.md) | Kiểm tra format và cú pháp text (editorconfig/JSON/YAML/asmdef). |
| [ci/scripts.md](ci/scripts.md) | Kiểm tra script/workflow/tooling (shell, JS, YAML workflow). |
| [ci/unity.md](ci/unity.md) | Kiểm tra Unity project rules, C# format, compile và EditMode test. |
| [ci/api.md](ci/api.md) | Kiểm tra API format, OpenAPI contract, build/test API và DB migration. |
| [ci/web-user.md](ci/web-user.md) | Kiểm tra format/lint/test/build cho web user. |
| [ci/web-admin.md](ci/web-admin.md) | Kiểm tra format/lint/test/build cho web admin. |

## Tài liệu Unity (`docs/unity/`)

| File | Tóm tắt |
|---|---|
| [unity/architecture.md](unity/architecture.md) | Kiến trúc Unity: assembly, cấu trúc asset, luồng runtime, scene và dữ liệu cấu hình. |
| [unity/coding-conventions.md](unity/coding-conventions.md) | Quy ước code Unity: naming, namespace/asmdef, pattern sử dụng, quy tắc tránh trong runtime. |
| [unity/tech-stack.md](unity/tech-stack.md) | Tech stack Unity: phiên bản Editor/package, công cụ build/test và ràng buộc kỹ thuật. |
| [unity/testing.md](unity/testing.md) | Chiến lược test Unity: EditMode/PlayMode, cấu trúc test, cách viết test deterministic và giới hạn CI. |
| [unity/workflow.md](unity/workflow.md) | Workflow Unity: làm việc trong Editor, asset/scene/prefab, build local và liên hệ CI/CD. |

## Tài liệu .NET (`docs/dotnet/`)

| File | Tóm tắt |
|---|---|
| [dotnet/architecture.md](dotnet/architecture.md) | Kiến trúc backend .NET: cấu trúc feature, layer, DI, persistence và luồng xử lý. |
| [dotnet/coding-conventions.md](dotnet/coding-conventions.md) | Quy ước code backend: naming, DTO/validation, controller/service/repository, lỗi và style. |
| [dotnet/tech-stack.md](dotnet/tech-stack.md) | Tech stack backend: .NET 8, EF Core/Npgsql, Swashbuckle, package và công cụ liên quan. |
| [dotnet/testing.md](dotnet/testing.md) | Chiến lược test backend: unit/integration, cấu trúc project test, package và cách chạy. |
| [dotnet/workflow.md](dotnet/workflow.md) | Workflow backend: setup, chạy API, migrate/scaffold DB, test và checklist trước PR. |

## Tài liệu Next.js (`docs/nextjs/`)

| File | Tóm tắt |
|---|---|
| [nextjs/architecture.md](nextjs/architecture.md) | Kiến trúc 2 web portal (user/admin): package-by-feature, ranh giới `app/features/shared`, tích hợp backend. |
| [nextjs/coding-conventions.md](nextjs/coding-conventions.md) | Quy ước code Next.js: đặt tên, import, cấu trúc feature, xử lý API/type/validate. |
| [nextjs/tech-stack.md](nextjs/tech-stack.md) | Tech stack web: Next.js 16, React 19, TypeScript, Tailwind, ESLint và tích hợp API. |
| [nextjs/design-system.md](nextjs/design-system.md) | Token và rule UI cho web: màu, typography, spacing, quy tắc component. |
| [nextjs/testing.md](nextjs/testing.md) | Trạng thái test web hiện tại và hướng dẫn khi bổ sung unit/component/E2E. |
| [nextjs/workflow.md](nextjs/workflow.md) | Workflow web: cài đặt, chạy dev/build/lint, thêm feature, tích hợp backend. |

## Hiệu năng

| File | Tóm tắt |
|---|---|
| [performance-benchmarks/baseline-report.md](performance-benchmarks/baseline-report.md) | Báo cáo baseline hiệu năng theo mốc đo. |

## Database (`database/`)

| File | Tóm tắt |
|---|---|
| [../database/README.md](../database/README.md) | Hướng dẫn thư mục database: cấu trúc migration/Flyway, cách chạy migrate/reset/scaffold. |
| [../database/database.md](../database/database.md) | Tài liệu mô tả schema database hiện tại (bảng, cột, ràng buộc, quan hệ). |

## API Contract (`api-contract/`)

| File | Tóm tắt |
|---|---|
| [../api-contract/README.md](../api-contract/README.md) | Điểm vào của thư mục API contract (quy ước, cấu trúc, quy trình); các file con đã được README này liệt kê. |
| [../api-contract/api-list.md](../api-contract/api-list.md) | Danh sách endpoint API đề xuất/theo dõi theo nhóm chức năng và phân quyền. |

## Test Docs (`test-docs/`)

| File | Tóm tắt |
|---|---|
| [../test-docs/README.md](../test-docs/README.md) | Điểm vào của thư mục test docs (cấu trúc, quy ước, template); các file con đã được README này liệt kê. |
