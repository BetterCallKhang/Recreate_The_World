# CI của dự án

Tài liệu mô tả các workflow CI trong `.github/workflows/`. Mỗi workflow được tách riêng để không phụ thuộc chéo; chỉ phần có thay đổi liên quan mới chạy (trừ các check policy/format luôn chạy).

## Danh sách workflow

| Workflow | File | Khi chạy | Tài liệu |
|---|---|---|---|
| CI Policy | `.github/workflows/ci-policy.yml` | Mọi PR và push vào `dev`, `test`, `main` | [policy.md](./policy.md) |
| CI Format | `.github/workflows/ci-format.yml` | Mọi PR và push vào `dev`, `test`, `main` | [format.md](./format.md) |
| CI Scripts | `.github/workflows/ci-scripts.yml` | Khi đổi workflow/scripts/tooling | [scripts.md](./scripts.md) |
| CI Unity | `.github/workflows/ci-unity.yml` | Khi đổi Unity hoặc file liên quan | [unity.md](./unity.md) |
| CI API | `.github/workflows/ci-api.yml` | Khi đổi API/contract/API tests/DB | [api.md](./api.md) |
| CI Web User | `.github/workflows/ci-web-user.yml` | Khi đổi `src/recreate_the_world_user_web/**` | [web-user.md](./web-user.md) |
| CI Web Admin | `.github/workflows/ci-web-admin.yml` | Khi đổi `src/recreate_the_world_admin_web/**` | [web-admin.md](./web-admin.md) |

## Nguyên tắc chung

- CI Policy và CI Format luôn chạy để giữ quy trình và format cơ bản.
- CI Scripts/Unity/API/Web chỉ chạy khi có thay đổi đúng phạm vi.
- Các workflow code không phụ thuộc CI Policy; ruleset/branch protection nên required cả check policy và các check code cần thiết.
- CD nằm riêng ở `.github/workflows/cd.yml` (xem `../cd.md`).
