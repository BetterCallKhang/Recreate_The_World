# .ai/

Cấu hình cho AI agent làm việc trong repo.

## Files

| File/Thư mục | Commit? | Mục đích |
|---|---|---|
| `config.json` | Có | Cấu hình chung của dự án |
| `config.local.json` | Không (gitignore) | Override riêng cho máy cá nhân |
| `tasks/` | Không (gitignore) | Thư mục chứa file task theo ngày; agent xóa file task khi hoàn thành |

## config.json

```json
{
  "autoCommit": false,
  "writeTests": false,
  "test": true,
  "comment": false,
  "pullRequest": false,
  "taskTracking": false,
  "language": "vi",
  "commitConvention": "conventional-commits"
}
```

| Key | Giá trị | Ý nghĩa |
|---|---|---|
| `autoCommit` | `false` / `true` | `false`: agent không được commit, người dùng tự commit. `true`: agent được tự commit sau khi pass kiểm tra (xem `AGENTS.md` mục 5.1) |
| `writeTests` | `true` / `false` | `true`: logic mới/đổi hành vi phải kèm test. `false`: không bắt buộc viết test mới, nhưng vẫn phải chạy test hiện có (xem `AGENTS.md` mục 5.2) |
| `test` | `true` / `false` | `true`: agent phải tự chạy kiểm tra/test liên quan trước khi bàn giao. `false`: không bắt buộc tự chạy test, nhưng phải nêu rõ chưa kiểm tra (xem `AGENTS.md` mục 5.3) |
| `comment` | `true` / `false` | `true`: khi code có chỗ cần giải thích, agent phải bổ sung comment theo convention của project trong `docs/`. `false`: không bắt buộc thêm comment mới (xem `AGENTS.md` mục 5.4) |
| `pullRequest` | `false` / `true` | `false`: agent không tự tạo PR, người dùng tự tạo. `true`: khi hoàn thành toàn bộ task, agent tạo PR lên GitHub ở dạng draft |
| `taskTracking` | `false` / `true` | `false`: không dùng file theo dõi task hiện tại. `true`: agent phải hỏi kỹ các task sẽ làm hiện tại, xác nhận phạm vi, rồi tạo/cập nhật file trong `.ai/tasks/` (theo ngày) với checklist; khi xong task thì xóa file; nếu nhánh hiện tại khác nhánh trong task thì hỏi lại người dùng và tạo file task mới |
| `language` | `vi` | Ngôn ngữ trao đổi |
| `commitConvention` | `conventional-commits` | Chuẩn commit message |

## Đổi hành vi

Sửa `config.json` (áp dụng cho cả nhóm) hoặc tạo `config.local.json` (chỉ máy bạn):

```json
{ "autoCommit": true, "writeTests": false, "test": false, "comment": true, "pullRequest": false, "taskTracking": true }
```

`config.local.json` được áp đè lên `config.json`; nếu không có thì dùng `config.json`. Nếu thiếu key thì mặc định: `autoCommit = false`, `writeTests = true`, `test = true`, `comment = false`, `pullRequest = false`, `taskTracking = false`.

## Theo dõi task hiện tại (`taskTracking`)

Khi `taskTracking = true`, agent dùng thư mục `.ai/tasks/` để ghi nhanh bối cảnh công việc:

- Nhánh đang làm
- Mục tiêu / phạm vi task
- Checklist đã làm / chưa làm
- Ghi chú ràng buộc hoặc phần chưa kiểm tra

Quy ước:

- `.ai/tasks/` là thư mục local, đã được gitignore; không commit.
- Mỗi task là một file riêng theo ngày, ví dụ: `.ai/tasks/2026-12-10-feat-docs-ai-guide.md`.
- Khi bắt đầu, agent phải hỏi kỹ người dùng về task sẽ làm hiện tại (mục tiêu, phạm vi, đầu ra mong muốn, task con/ràng buộc); sau khi người dùng xác nhận, agent tổng hợp thành checklist trong file task mới.
- File task phải ghi nhánh hiện tại, mục tiêu, checklist và ghi chú cần nhớ.
- Nếu nhánh hiện tại khác nhánh ghi trong file task đang mở, agent phải hỏi lại người dùng và tạo file task mới; không ghi đè/ghi tiếp vào file task của nhánh khác.
- Trong quá trình làm, cập nhật checklist theo tiến độ thực tế.
- Khi hoàn thành toàn bộ task, agent tự xóa file task tương ứng.

## Skills cá nhân (không commit)

Nếu muốn thêm skill riêng cho agent, đặt trong thư mục **được agent nhận diện**, không phải thư mục tự đặt tên:

| Agent | Đường dẫn |
|---|---|
| OpenCode | `.opencode/skills/<skill-id>/SKILL.md` |
| Claude Code | `.claude/skills/<skill-id>/SKILL.md` |
| Dùng chung (OpenCode + Claude) | `.agents/skills/<skill-id>/SKILL.md` |

Git **không commit được thư mục rỗng**. Cách đúng để vừa có thư mục vừa ignore nội dung cá nhân:

```gitignore
.opencode/skills/*
!.opencode/skills/README.md
```

Sau đó commit một `.opencode/skills/README.md` ngắn mô tả quy ước. Người khác clone về vẫn thấy thư mục, nhưng skill cá nhân của bạn không bị commit.

> Không dùng `.skill/` hay tên tự đặt: OpenCode và Claude Code không quét thư mục đó, và file/thư mục bắt đầu bằng `.` bị bỏ qua khi discovery.

## Lưu ý

- `autoCommit = true` **không** cho phép push tự do; agent chỉ tự tạo PR khi `pullRequest = true` và task đã hoàn thành.
- `pullRequest = true` chỉ tạo PR dạng draft sau khi task hoàn thành; không tự merge PR.
- `writeTests = false` **không** cho phép làm hỏng test đang pass.
- `test = false` **không** cho phép báo "đã test" khi chưa chạy.
- `comment = false` **không** cấm comment; chỉ không bắt buộc thêm comment mới. Comment có sẵn vẫn phải giữ đúng ý nghĩa khi sửa code.
- `taskTracking = true` chỉ dùng để ghi bối cảnh công việc local; agent không commit `.ai/tasks/` và phải xóa file task khi hoàn thành.
- Dù flag là gì, agent vẫn phải tuân thủ `AGENTS.md`.
- Khi bật `autoCommit = true`, kiểm tra lại `git status` trước khi commit để chắc chắn không có file ngoài phạm vi.
