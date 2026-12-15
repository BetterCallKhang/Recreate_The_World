# Contributing

Quy trình đóng góp cho dự án Unity `Recreate_The_World`. Tài liệu chi tiết về quy ước code, kiến trúc và tech stack xem các file trong `docs/`.

## 1. Luồng làm việc và Nhánh (Branch Flow)

Dự án tuân theo quy trình **single-directional thông qua rebase**, không dùng merge commit.

### 1.1 Tạo nhánh mới

```bash
# Cập nhật dev về trạng thái mới nhất
git switch dev && git pull

# Tạo nhánh làm việc từ dev (chữ thường, dùng dấu gạch ngang)
git switch -c <type>/<ten-ngan>
```

Tên nhánh hợp lệ:

| Mẫu | Dùng khi |
|---|---|
| `main` | Nhánh production |
| `dev` | Nhánh tích hợp |
| `test` | Nhánh kiểm thử, nhận PR từ `dev` |
| `release/<major>.<minor>.<patch>` | Nhánh ổn định phát hành (ví dụ: `release/1.2.0`) |
| `<type>/<ten-ngan>` | Nhánh làm việc từ `dev` |
| `dependabot/*` | Nhánh bot Dependabot |
| `renovate/*` | Nhánh bot Renovate |

`<type>` hợp lệ (giống Conventional Commits): `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `chore`, `build`, `ci`, `revert`.

Quy tắc cho `<ten-ngan>`:

- Bắt đầu bằng chữ thường hoặc số (`a-z`, `0-9`)
- Chỉ dùng chữ thường, số, `.`, `_`, `-`
- Không dùng khoảng trắng, chữ hoa, hoặc ký tự đặc biệt khác

Ví dụ hợp lệ:

```text
feat/player-double-jump
fix/slime-collision
refactor/enemy-spawner
perf/pathfinding-cache
test/player-health
docs/update-readme
chore/update-deps
build/unity-6000
ci/api-test-split
revert/player-dash
```

### 1.2 Đồng bộ và Push

```bash
# Fetch thay đổi từ origin/dev
git fetch origin

# Rebase nhánh tính năng lên dev mới nhất (không merge)
git rebase origin/dev

# Push an toàn với force-with-lease (chỉ trên nhánh cá nhân)
git push --force-with-lease
```

### 1.3 Luồng merge vào các nhánh mục tiêu

```text
feat/*  fix/*  ──PR──► dev ──────────► test ──────────► main
```

**Quy tắc merge:**

| Merge từ → Vào | Cần Review | Cần CI pass | Ghi chú |
|---|---|---|---|
| `feat/*` → `dev` | ✅ **Bắt buộc** (tránh spam rác code) | ✅ Bắt buộc | Review kiểm tra quy tắc cơ bản, CI chặn vi phạm serious |
| `dev` → `test` | ✅ **Cần review kỹ lưỡng** | ✅ CI green | Review kiểm tra architecture, dependency, test pass |
| `test` → `main` | ✅ Cần review release | ✅ CI green | Chỉ dùng cho release |

---

## 2. Commit Message Convention

Tuân theo **Conventional Commits** theo quy ước repo:

```text
<type>(<scope>): <mô tả ngắn>
```

- **Type hợp lệ:** `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `chore`, `build`, `ci`, `revert`
- **Scope tùy chọn:** lowercase (`player`, `enemy`, `ui`, `assets`, `docs`, `ci`...)
- **Header ≤ 100 ký tự**
- **Không dùng emoji** trong commit message (theo quy ước repo)

Kiểm tra commit message:

```bash
echo "feat(x): mo ta" | npx commitlint
```

---

## 3. Pull Request Process

### 3.1 Trước khi mở PR (Checklist bắt buộc)

Mở PR chỉ được phép khi đủ các điều kiện sau:

- [ ] **Commit message đúng format**: `<type>(<scope>): <mô tả>` và pass `npx commitlint`
- [ ] **Tên nhánh đúng quy ước**: `main`, `dev`, `test`, `release/x.y.z`, hoặc `<type>/<ten-ngan>` (`feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `chore`, `build`, `ci`, `revert`); kiểm tra bằng `npm run check:branch`
- [ ] **Rebase lên dev mới nhất**: `git rebase origin/dev` đã thực hiện
- [ ] **Push an toàn**: `git push --force-with-lease` đã thực hiện
- [ ] **CI local pass**: Chạy `npm run check:csharp`, `npm run check:unity`, `npm run check:format` tất cả green
- [ ] **Không có file rác**: Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, `*.csproj`, `*.sln`

### 3.2 Quy trình merge

#### 3.2.1 Merge `feat` → `dev`

**Quy trình:** Khi push branch `feat/x` lên repo, CI sẽ chạy tự động và Review team sẽ review code:

- **Nếu CI green và Review pass:** Reviewer kiểm tra code, merge vào `dev` bằng `rebase and merge`
- **Nếu CI red:** Không merge, sửa lỗi và push lại (CI sẽ tự chạy lại)
- **Nếu Review red:** Không merge, sửa lỗi theo comment review trước khi push lại

**Tóm tắt:** `feat` → `dev` **Yêu cầu Review con người** để tránh code rác, kèm CI pass. Không merge khi CI red hoặc Review red.
#### 3.2.2 Merge `dev` → `test`

**Quy trình:** Sau khi `dev` có thay đổi, cần **review kỹ lưỡng** và kiểm tra test:

- [ ] **Review con người** kiểm tra chất lượng cao: review code, kiểm tra kiến trúc SOLID, kiểm tra dependency rule (`Game.Core` không ref module, module không ref UI/World/Prod, không hardcode gameplay), kiểm tra code style và naming convention
- [ ] **CI green**: Tất cả job CI pass (check:csharp, check:unity, check:format)
- [ ] **Chạy Test Runner EditMode** local pass (đất bắt buộc nếu có test liên quan module)
- [ ] **Kiểm tra bug edge case**: test manual các luồng quan trọng, không phụ thuộc thứ tự test

**Tóm tắt:** `dev` → `test` **Yêu cầu review con người+c-test** kỹ lưỡng trước khi merge. CI green là điều kiện cơ bản nhưng review là quan trọng để đảm bảo quality architecture và không vi phạm quy tắc phụ thuộc.


#### 3.2.3 Merge `test` → `main`

**Quy trình:** Chỉ dùng cho release:

- [ ] **Review release** từ Product/Owner
- [ ] **CI green**: Tất cả job CI pass
- [ ] **Kiểm tra build** WebGL/local build test
- [ ] **Title PR**: `chore(release): promote test to main`

**Tóm tắt:** `test` → `main` **Cần review release** và CI green.

---

## 4. Kiểm tra CI Local (Bắt buộc trước PR)

Chạy các lệnh này **trước khi mở PR** và **trước khi merge**:

```bash
# Format C# (theo CSharpier)
npm run format:csharp      # Tự sửa file
npm run check:csharp       # Chỉ kiểm tra, báo lỗi nếu vi phạm

# Kiểm tra Unity project
npm run check:unity        # Kiểm tra .meta, asmdef, Game.Core thuần C# (CI chặn vi phạm)
npm run check:format       # Kiểm tra format text + JSON/YAML/.editorconfig

# Kiểm tra CI/script (nếu sửa workflow/scripts/)
npm run check:ci           # ShellCheck, node --check, parse YAML

# Kiểm tra API contract (nếu sửa api-contract/)
npm run check:api          # build API + lint openapi.json
```

**Mục đích:** Đảm bảo PR không chứa lỗi format, không vi phạm asmdef/namespace rule Unity, và CI chạy green khi được review.

---

## 5. Stack PR (chia nhỏ thay đổi thành chuỗi PR)

Stack PR dùng khi một task lớn nhưng cần review/CI dễ hơn. Mỗi PR nên nhỏ, độc lập càng tốt, và vẫn tuân thủ flow của repo.

### 5.1. Nguyên tắc

- Mỗi PR chỉ giải quyết một phần rõ ràng (ví dụ: refactor nền -> thêm logic -> thêm test).
- PR vẫn theo nhánh `<type>/<ten-ngan>` và nhắm vào `dev` theo flow chuẩn.
- Nếu PR sau phụ thuộc PR trước, ghi rõ phụ thuộc trong mô tả PR (`Depends on #...`).
- Không chồng quá nhiều PR cùng lúc; ưu tiên merge PR gốc trước, rồi rebase các PR phía sau.

### 5.2. Cách làm gợi ý

```bash
# PR 1 (nền tảng)
git switch dev && git pull
git switch -c feat/player-input-base

# Làm xong PR 1, mở PR vào dev

# PR 2 (phụ thuộc PR 1)
git switch feat/player-input-base
git switch -c feat/player-input-skill

# Sau khi PR 1 được merge vào dev
git fetch origin
git rebase origin/dev
git push --force-with-lease
```

Lưu ý:

- Nếu team chưa merge PR 1, PR 2 có thể tạm thời chứa cả commit của PR 1 khi diff với `dev`; cần ghi rõ trong PR.
- Khi PR 1 đã merge, rebase PR 2 lên `origin/dev` để còn đúng phần thay đổi của PR 2.
- Không dùng merge commit để đồng bộ nhánh.

## 6. Git stash (lưu tạm thay đổi local)

`git stash` dùng khi cần chuyển nhánh/đồng bộ code nhưng chưa muốn commit phần đang làm dở.

### 6.1. Lệnh cơ bản

```bash
# Lưu tạm thay đổi đang có (tracked files)
git stash push -m "wip: mô tả ngắn"

# Lưu tạm cả file untracked (file mới chưa git add)
git stash push -u -m "wip: mô tả ngắn"

# Xem danh sách stash
git stash list

# Xem nội dung stash gần nhất
git stash show -p stash@{0}
```

### 6.2. Lấy lại stash

```bash
# Áp lại stash nhưng vẫn giữ stash trong list
git stash apply stash@{0}

# Áp lại rồi xóa stash đó khỏi list
git stash pop stash@{0}

# Xóa một stash cụ thể
git stash drop stash@{0}
```

### 6.3. Lưu ý

- Stash là lưu tạm local, không thay thế commit.
- Trước khi `pop/apply`, kiểm tra `git status` để tránh lẫn thay đổi.
- Nếu có conflict khi apply/pop, xử lý conflict như bình thường rồi tiếp tục công việc; stash có thể vẫn còn nếu dùng `apply`.
- Không stash để giấu file secret/rác lâu dài; nên dọn `.env`, file sinh ra, hoặc đưa vào `.gitignore` đúng chỗ.

---
