# AGENTS.md

Hướng dẫn bắt buộc cho mọi AI agent làm việc trong repo này (OpenCode, Codex, Claude Code, Copilot, Cursor...).

> **Đọc file này trước khi làm bất cứ thay đổi nào.** Nếu có mâu thuẫn, yêu cầu trực tiếp của người dùng được ưu tiên, nhưng các ràng buộc kỹ thuật bên dưới vẫn phải tuân thủ.

---

## 1. Bắt buộc đọc trước khi làm

Theo thứ tự:

1. `.ai/config.json` — cấu hình hành vi agent (đặc biệt `autoCommit`, `writeTests`)
2. `docs/unity/` và `docs/dotnet/` — tài liệu riêng của từng project (tech stack, kiến trúc, quy ước, testing, workflow)
3. `CONTRIBUTING.md` — quy ước Git, nhánh, commit, PR
4. Code/asset liên quan trực tiếp đến task, trước khi sửa

Không được tự suy đoán kiến trúc khi đã có tài liệu. Nếu tài liệu thiếu hoặc mâu thuẫn với code, **báo lại** thay vì tự chọn.

## 2. Bất biến của dự án (không được vi phạm)

- **Không xóa/tạo lại file `.meta`.** `.meta` giữ GUID; mất GUID là mất tham chiếu scene/prefab.
- **Không commit** file build/sinh tự động của Unity: `src/Recreate_The_World/Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Builds/`, cùng `*.csproj`, `*.sln`, `*.slnx` do Unity sinh trong `src/Recreate_The_World/`. Ngược lại, `*.csproj` và `*.sln` của backend (`src/RecreateTheWorld.Api/`, `src/RecreateTheWorld.Api.Tests/`) **phải commit** vì chứa dependency và cấu hình build. Không commit `bin/`, `obj/`, file build của backend.
- **`Game.Core` không được dùng `UnityEngine`** (kể cả `Vector2`, `Debug`, `Random`). Dùng C# thuần hoặc `System.*`.
- **Dependency một chiều:** `Game.Core` → `Game.Modules.*` → `Game.UI`/`Game.World` → test assemblies. Module không tham chiếu module khác; không tham chiếu ngược.
- **Asset đặt theo feat con**: `Assets/_Project/Modules/<Module>/<FeatCon>/<Loại>/`; asset dùng bởi từ hai module trở lên ở `Assets/_Project/Shared/`; file binary đi qua Git LFS.
- **Không sửa** `Assets/Settings/` (URP template) trừ khi task yêu cầu rõ.
- **Không commit secret**: `.env`, khóa, token, đường dẫn tuyệt đối của máy cá nhân.
- **Không đọc secret**: `.env`, không bao giờ đọc `.env` file môi trường của người dùng, đọc thì đọc qua `.env.example`. 
- **Format C# bằng CSharpier** (`.csharpierrc.json`); không tự đổi style hoặc reformat file ngoài phạm vi task.
- **Không push trực tiếp `main`, `test` hoặc `dev`.** Mọi thay đổi đi qua nhánh + PR; `main` chỉ nhận PR từ `test`.

## 3. Quy trình làm việc

1. **Đọc** mục 1 và code liên quan.
2. **Lập kế hoạch ngắn** cho task; nếu yêu cầu mơ hồ hoặc ảnh hưởng nhiều module, hỏi lại trước khi sửa.
3. **Sửa tối thiểu**, đúng phạm vi task. Không refactor lan man, không đổi định dạng file ngoài phạm vi.
4. **Kiểm tra** theo mục 6.
5. **Báo cáo**: đã làm gì, file nào thay đổi, cách test, phần nào chưa làm được và vì sao.

Quy tắc an toàn:

- Không xóa file untracked của người dùng nếu chưa xác nhận đó là file rác.
- Không `git reset --hard`, `git clean`, rewrite history trừ khi được yêu cầu rõ.
- Không sửa file ngoài repo hoặc chạy lệnh phá hủy dữ liệu.
- **Ngoại lệ duy nhất cho force push:** được `git push --force-with-lease` **nhánh cá nhân của chính mình** sau khi rebase. Không bao giờ force push `main`, `release/*` hay nhánh người khác, không dùng `--force`.

## 4. Git: nhánh và commit

**Nhánh** phải khớp:

```text
^(main|dev|test|release/\d+\.\d+\.\d+|(feat|fix|refactor|perf|test|docs|chore|build|ci|revert)/[a-z0-9][a-z0-9._-]*|(dependabot|renovate)/.*)$
```

Kiểm tra: `npm run check:branch`

**Luồng nhánh:**

- `<type>/*` → PR vào `dev`
- `dev` → PR vào `test`
- `test` → PR vào `main` (promotion/release)
- `release/x.y.z` (tùy chọn) → PR vào `dev`
- Không PR trực tiếp từ nhánh cá nhân vào `main`; không PR ngược `main` → `dev` hoặc `test` → `dev`.

**Commit** theo Conventional Commits, type lowercase:

```text
<type>(<scope>): <mô tả ngắn>
```

- Type hợp lệ: `feat`, `fix`, `refactor`, `perf`, `test`, `docs`, `chore`, `build`, `ci`, `revert`.
- Scope tùy chọn, lowercase (`player`, `enemy`, `ui`, `assets`, `docs`, `ci`...).
- Header ≤ 100 ký tự.
- Kiểm tra: `npm run commitlint -- --last` hoặc `echo "feat(x): mo ta" | npx commitlint`

**Rebase, không merge:**

- Dự án dùng **rebase** để đồng bộ nhánh và **"Rebase and merge"** trên GitHub. Không tạo merge commit, không squash.
- Đồng bộ: `git fetch origin && git rebase origin/dev`.
- Không `git merge dev` vào nhánh feature.
- Sau rebase: `git push --force-with-lease` (chỉ nhánh cá nhân).
- Conflict: sửa file → `git add <file>` → `git rebase --continue`; bỏ cuộc: `git rebase --abort`.

## 5. Biến điều khiển hành vi agent

Đọc `.ai/config.json`:

```json
{ "autoCommit": false, "writeTests": true }
```

### 5.1 `autoCommit`

| `autoCommit` | Hành vi của agent |
|---|---|
| `false` (mặc định) | **Không** chạy `git add` / `git commit` / `git push` / tạo PR. Chỉ sửa file và liệt kê thay đổi để người dùng tự commit. |
| `true` | Được phép **tự commit** sau khi hoàn thành task và pass kiểm tra ở mục 6. Vẫn **không tự push** hoặc tạo PR trừ khi được yêu cầu rõ. |

Quy tắc bổ sung:

- File `.ai/config.local.json` (nếu có) override `.ai/config.json` cho máy cá nhân; file này bị gitignore.
- Nếu không đọc được config hoặc thiếu key → mặc định coi là `false`.
- Khi `autoCommit = true`, mỗi commit phải:
  - Chỉ chứa thay đổi thuộc task hiện tại
  - Không chứa file rác, secret, `Library/`, build
  - Message đúng Conventional Commits và pass `npx commitlint`
  - Không commit lên `main`/`dev` nếu đang ở nhánh sai
- Người dùng yêu cầu trực tiếp ("commit giúp tôi") luôn được ưu tiên, kể cả khi flag là `false`, nhưng agent phải nêu rõ sẽ commit những gì.
- **Push/PR**: mặc định cần người dùng xác nhận. Chỉ tự tạo PR khi `pullRequest = true` và đã hoàn thành toàn bộ task (xem mục 5.5).

### 5.2 `writeTests`

| `writeTests` | Hành vi của agent |
|---|---|
| `true` (mặc định) | Logic mới hoặc thay đổi hành vi **phải kèm test**: unit test cho `Game.Core` (`Game.EditModeTests`), integration test cho scene/runtime khi cần (`Game.PlayModeTests`). Nếu chưa có test assembly, tạo đúng chỗ theo `docs/unity/architecture.md`. |
| `false` | Không bắt buộc viết test mới. Vẫn phải **chạy test hiện có** và không được làm hỏng test đang pass. |

Quy tắc áp dụng cho cả hai giá trị:

- Không được nói "đã test" khi chưa chạy. Nếu môi trường không có Unity Editor, nêu rõ và đưa lệnh để người dùng tự chạy.
- Test phải kiểm tra **hành vi**, không phải implementation detail; không viết test chỉ để tăng số lượng.
- Không sửa/xóa test đang pass để che lỗi, trừ khi test đó sai so với yêu cầu — khi đó phải giải thích trong báo cáo.
- Thiếu key `writeTests` → mặc định `true`.
- Người dùng yêu cầu rõ ("không cần test lần này") được ưu tiên cho task hiện tại.

### 5.3 `test`

| `test` | Hành vi của agent |
|---|---|
| `true` (mặc định) | Trước khi bàn giao, agent phải tự chạy các kiểm tra/test liên quan đến phần đã sửa (build, unit/integration test, script check phù hợp). Nếu không chạy được do môi trường, phải nêu rõ lý do và lệnh cần chạy. |
| `false` | Không bắt buộc tự chạy test. Vẫn phải báo rõ phần chưa kiểm tra và không được nói "đã test". |

Quy tắc áp dụng cho cả hai giá trị:

- Không được nói "đã test" khi chưa chạy.
- Khi `test = true` và `writeTests = true`, test mới thêm cũng phải được chạy.
- Thiếu key `test` → mặc định `true`.

### 5.4 `comment`

| `comment` | Hành vi của agent |
|---|---|
| `true` | Khi code có logic không hiển nhiên hoặc cần ngữ cảnh, agent phải bổ sung comment ngắn gọn. Comment phải theo convention của project trong `docs/` (nội dung, vị trí, ngôn ngữ/style quy định). Không comment lặp lại điều code đã nói rõ. |
| `false` (mặc định) | Không bắt buộc thêm comment mới. Vẫn phải giữ comment hiện có đúng ý nghĩa khi sửa code; không xóa comment có giá trị chỉ để làm gọn. |

Quy tắc áp dụng cho cả hai giá trị:

- Không dùng icon/emoji trong comment.
- Comment phải giải thích "vì sao" hoặc ràng buộc nghiệp vụ/kỹ thuật, không mô tả lại cú pháp.
- Thiếu key `comment` → mặc định `false`.

### 5.5 `pullRequest`

| `pullRequest` | Hành vi của agent |
|---|---|
| `false` (mặc định) | **Không** tự tạo Pull Request; người dùng tự tạo PR. |
| `true` | Khi hoàn thành toàn bộ task, agent tạo Pull Request lên GitHub ở dạng **draft**. |

Quy tắc bổ sung:

- Chỉ tạo PR khi task đã hoàn thành và đã chạy kiểm tra theo mục 6 (hoặc nêu rõ phần chưa kiểm tra được).
- PR phải tạo ở dạng **draft**.
- Phải nhắm đúng nhánh theo flow (`<type>/*` -> `dev`, `dev` -> `test`, `test` -> `main`) và không tạo PR trực tiếp vào `main` từ nhánh cá nhân.
- Không tự merge PR.
- Thiếu key `pullRequest` → mặc định `false`.

### 5.6 `taskTracking`

| `taskTracking` | Hành vi của agent |
|---|---|
| `false` (mặc định) | Không tạo/cập nhật file theo dõi task hiện tại. |
| `true` | Agent phải hỏi rõ các task sẽ làm hiện tại, xác nhận phạm vi rồi mới tạo/cập nhật file task trong `.ai/tasks/`. |

Quy tắc bổ sung:

- `.ai/tasks/` là thư mục local (gitignore), không commit.
- Mỗi task ghi thành một file theo ngày (ví dụ: `.ai/tasks/2026-12-10-feat-docs-ai-guide.md`).
- Khi bắt đầu, agent hỏi kỹ người dùng về mục tiêu, phạm vi, đầu ra mong muốn và các task con; sau khi người dùng xác nhận, agent tổng hợp thành checklist trong file task mới.
- File task phải ghi nhánh hiện tại, mục tiêu, checklist đã làm/chưa làm và ghi chú cần nhớ.
- Nếu nhánh hiện tại khác nhánh ghi trong file task đang mở, agent phải hỏi lại người dùng và tạo file task mới; không ghi đè/ghi tiếp vào file task của nhánh khác.
- Trong quá trình làm, cập nhật trạng thái checklist để phản ánh tiến độ thực tế.
- Khi hoàn thành toàn bộ task, agent tự xóa file task tương ứng.
- Thiếu key `taskTracking` → mặc định `false`.

## 6. Kiểm tra trước khi báo hoàn thành

Khi `test = true`, agent phải tự chạy kiểm tra liên quan trước khi bàn giao. Khi `test = false`, vẫn phải nêu rõ phần chưa kiểm tra.

Tùy phạm vi thay đổi:

| Thay đổi | Bắt buộc kiểm tra |
|---|---|
| Code C# | `npm run check:format:unity` + `npm run check:unity`; compile trong Unity Console không lỗi. `writeTests = true`: test mới pass. Luôn chạy lại test hiện có |
| ScriptableObject / prefab / scene | Mở scene chạy thử; không có `Missing` reference |
| Asset mới | Có `.meta`; đúng folder/prefix; file lớn nằm trong LFS |
| Workflow / script | `ruby -ryaml -e 'YAML.load_file(...)'` hoặc kiểm tra cú pháp; chạy thử script local |
| Tài liệu | Link đúng, nội dung khớp code hiện tại |
| Git | `git status` sạch ngoài phạm vi; không có file bị ignore lọt vào |

Nếu không thể chạy (ví dụ không có Unity Editor trong môi trường), **nói rõ chưa kiểm tra được** và đưa lệnh để người dùng tự chạy. Không được nói "đã test" khi chưa test.

## 7. Tài liệu

- Thay đổi kiến trúc, tech stack, quy ước → cập nhật `docs/` **trong cùng thay đổi**.
- Docs : `docs/` (chứa architecture, coding-conventions, tech-stack, testing, workflow của từng hệ thống nhỏ).
- Không tạo tài liệu trùng lặp; sửa file đã có thay vì thêm file mới.
- **Skill cá nhân** đặt trong `.opencode/skills/`, `.claude/skills/` hoặc `.agents/skills/` và **không commit** (xem `.ai/README.md`). Skill chung của dự án phải nằm trong thư mục được commit và được review như code.

## 8. Giao tiếp

- Trả lời bằng **tiếng Việt**, ngắn gọn, rõ ràng.
- Nêu file đã sửa, lệnh đã chạy, kết quả kiểm tra.
- Nêu rõ phần chưa làm / chưa kiểm chứng được.
- Không tự commit khi `autoCommit = false`.
- Không giả vờ đã chạy lệnh hoặc đã đọc file nếu chưa.

**Không lạm dụng icon/emoji:**

- Không dùng emoji trong câu trả lời, tài liệu, comment code, commit message, tên file/thư mục, heading — trừ khi người dùng yêu cầu rõ.
- Không trang trí bằng icon để thay cho nội dung; dùng chữ hoặc bảng.
- Ngoại lệ: `✅`/`❌` trong GitHub Actions step summary/annotation để đánh dấu pass/fail. Không dùng trong tài liệu dự án hay giao tiếp thường ngày.
- Không dùng icon trong code C# (kể cả comment) vì có thể lỗi encoding trên một số công cụ.

## 9. Definition of Done

- [ ] Đúng phạm vi yêu cầu, không sửa lan man
- [ ] Tuân thủ kiến trúc asmdef và quy ước đặt tên
- [ ] `.meta` đầy đủ, không commit file bị ignore
- [ ] `test = true` → đã chạy kiểm tra/test liên quan (hoặc nêu rõ chưa chạy được và lệnh cần chạy)
- [ ] Test: `writeTests = true` → có test cho logic mới/đổi hành vi; test hiện có vẫn pass
- [ ] `comment = true` → comment cần thiết đã được bổ sung theo convention trong `docs/`
- [ ] Tài liệu liên quan đã cập nhật
- [ ] Báo cáo đầy đủ: thay đổi, file, cách test
- [ ] Commit chỉ khi `autoCommit = true` hoặc người dùng yêu cầu trực tiếp
