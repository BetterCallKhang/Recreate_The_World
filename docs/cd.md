# CD của repo này làm gì

Tài liệu mô tả chi tiết `.github/workflows/cd.yml`: khi nào build, build ra gì, cần cấu hình gì và cách chạy lại. Phần kiểm tra trên PR/push nằm ở [`ci.md`](ci.md).

Nguồn luật của dự án vẫn là `AGENTS.md`; bảng tóm tắt pipeline nằm ở [`tech-stack.md`](tech-stack.md) mục 4. File này chỉ giải thích cơ chế của workflow.

## 1. Khi nào CD chạy

| Sự kiện | Điều kiện |
|---|---|
| `workflow_run` của workflow **CI** | `types: [completed]`, `branches: [main]`, và chỉ build khi `conclusion == 'success'`, `event == 'push'`, `head_branch == 'main'` |
| `workflow_dispatch` | Chạy tay từ tab Actions, nhập `ref` (branch/tag/SHA, mặc định `main`) |

Hệ quả:

- CD **không chạy trên pull_request**: PR chưa merge, không có secrets và chưa phải bản phát hành.
- CI đỏ, bị hủy hoặc chạy cho nhánh khác `main` thì job build bị **skip**, không có artifact.
- CD không chạy lại test: CI đã kiểm tra đúng commit `workflow_run.head_sha` của lần chạy vừa xong.
- Workflow chỉ được kích hoạt khi file `cd.yml` tồn tại trên nhánh mặc định của repo. Nếu vừa thêm/sửa `cd.yml` trên nhánh khác, phải merge vào `main` trước thì `workflow_run` mới dùng phiên bản mới.
- Chạy tay (`workflow_dispatch`) bỏ qua điều kiện CI xanh; người chạy chịu trách nhiệm chọn `ref` đã pass CI.

Cấu hình chung:

- `permissions`: `contents: read` — chỉ checkout code, không ghi release/tag.
- `concurrency`: nhóm `cd-<branch hoặc ref>`, `cancel-in-progress: false` — build mới **xếp hàng**, không hủy build đang chạy, tránh làm hỏng bản phát hành giữa chừng.
- Không bật CD làm required check: CD là bước phát hành, không phải điều kiện merge.

## 2. Tổng quan job

Chỉ có một job `build` (tên hiển thị **Build WebGL**), chạy trên `ubuntu-latest`, timeout 60 phút.

| Bước | Việc làm |
|---|---|
| Checkout | Lấy đúng commit cần build, có Git LFS và đầy đủ lịch sử/tag |
| Resolve build metadata | Tính `short_sha`, `full_sha`, tên artifact |
| Check Unity license | Thiếu license thì **fail**, không xanh giả |
| Cache Unity Library | Tái sử dụng `Library/` giữa các lần build WebGL |
| Build WebGL | `game-ci/unity-builder@v4`, versioning Semantic |
| Upload artifact | Đẩy thư mục build lên artifact, giữ 30 ngày |
| Write summary | Ghi version, commit, trigger, tên artifact vào Step Summary |

## 3. Chi tiết từng bước

### 3.1 Checkout

- `ref`: `workflow_run.head_sha` khi chạy tự động, `inputs.ref` khi chạy tay, fallback `github.sha`.
- `lfs: true` — asset nhị phân nằm trong Git LFS, thiếu LFS thì build lỗi hoặc mất asset.
- `fetch-depth: 0` — cần đầy đủ lịch sử và tag cho `versioning: Semantic`.

### 3.2 Resolve build metadata

Tạo các output:

| Output | Giá trị |
|---|---|
| `short_sha` | 7 ký tự đầu của commit |
| `full_sha` | SHA đầy đủ |
| `artifact` | `webgl-<short_sha>` |

### 3.3 Check Unity license

Bước này **fail ngay** nếu không có license, kèm hướng dẫn thêm secrets trong Step Summary.

License hợp lệ khi có một trong:

- `UNITY_LICENSE`, hoặc
- `UNITY_SERIAL`, hoặc
- đồng thời `UNITY_EMAIL` + `UNITY_PASSWORD`.

Khác với CI: job compile/test của CI **skip nhưng vẫn xanh** khi thiếu license; CD thì **fail** vì không có license nghĩa là không có file build.

Lưu ý: bước check chỉ xác nhận secret **có mặt**. GameCI vẫn cần bộ secret đủ để activate license, nên dùng đúng bộ đầy đủ ở mục 5; `UNITY_SERIAL` một mình có thể qua bước check nhưng fail ở bước build.

### 3.4 Cache Unity Library

Dùng `actions/cache@v4`:

- `path`: `src/Recreate_The_World/Library`
- `key`: `Library-<os>-WebGL-<hash ProjectVersion.txt>-<hash manifest.json + packages-lock.json>`
- `restore-keys`:
  - `Library-<os>-WebGL-<hash ProjectVersion.txt>-` — dùng lại cache gần nhất khi vừa đổi package.
  - `Library-<os>-` — fallback khi chưa có cache WebGL.

Cache hit: bỏ qua phần lớn import asset và tải package. Cache miss: Unity import lại; cuối job tự lưu cache mới nếu build thành công.

### 3.5 Build WebGL

`game-ci/unity-builder@v4` với cấu hình:

| Tham số | Giá trị |
|---|---|
| `projectPath` | `src/Recreate_The_World` |
| `unityVersion` | `6000.3.29f1` |
| `targetPlatform` | `WebGL` |
| `buildsPath` | `src/Recreate_The_World/Builds` |
| `versioning` | `Semantic` |
| `containerRegistryImageVersion` | `4` |

`versioning: Semantic` lấy phiên bản từ tag Git, nên cần `fetch-depth: 0` và tag đúng quy ước nếu muốn số phiên bản chính xác. Output build nằm ở `src/Recreate_The_World/Builds/WebGL`.

### 3.6 Upload artifact

- Tên: `webgl-<short_sha>`.
- Nguồn: `src/Recreate_The_World/Builds/WebGL`.
- `if-no-files-found: error` — build "thành công" nhưng không có file thì job vẫn fail.
- Giữ 30 ngày.

### 3.7 Write summary

Step Summary ghi bảng: phiên bản build, commit đầy đủ, trigger (`push` hoặc `workflow_dispatch`), tên artifact và hạn lưu.

## 4. Lấy bản build

1. Vào tab **Actions** của repo.
2. Chọn workflow **CD** ▸ lần chạy tương ứng.
3. Tải file trong mục **Artifacts** (tên `webgl-<short_sha>`).

Lưu ý:

- `Builds/` đã nằm trong `.gitignore` gốc — **không commit** thư mục build.
- Artifact hết hạn sau 30 ngày; muốn giữ lâu phải tải về hoặc bổ sung bước tạo GitHub Release.

## 5. Cấu hình một lần

Thêm secrets trong **Settings ▸ Secrets and variables ▸ Actions**, chọn một trong hai bộ:

| Bộ | Secrets |
|---|---|
| Personal license | `UNITY_LICENSE` + `UNITY_EMAIL` + `UNITY_PASSWORD` |
| Serial | `UNITY_SERIAL` + `UNITY_EMAIL` + `UNITY_PASSWORD` |

Không cần thêm quyền hay environment đặc biệt. Người chạy `workflow_dispatch` cần quyền write trên repo.

## 6. Chạy và theo dõi

```bash
# Chạy tay một ref cụ thể
gh workflow run cd.yml -f ref=main

# Xem các lần chạy gần nhất
gh run list --workflow=cd.yml

# Theo dõi lần chạy đang diễn ra
gh run watch

# Xem log của một lần chạy
gh run view <run-id> --log

# Tải artifact về máy
gh run download <run-id> -n webgl-<short_sha>
```

Build local (không giống 100% môi trường GameCI): mở `src/Recreate_The_World` bằng Unity `6000.3.29f1`, chọn build target **WebGL**, build vào `Builds/WebGL`. Cách này cần Unity Editor và license trên máy, không thay thế được bước CI xác nhận commit.

## 7. Lỗi thường gặp

| Hiện tượng | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| Job fail ở **Check Unity license** | Chưa có secret hoặc secret rỗng | Thêm bộ secrets ở mục 5, chạy lại bằng `workflow_dispatch` |
| CD không chạy sau khi merge | CI của commit đó fail/bị hủy, hoặc CI chạy cho nhánh không phải `main` | Sửa CI trên `main` rồi chạy lại; hoặc build tay bằng `workflow_dispatch` |
| Không tải được asset/LFS | Checkout thiếu LFS hoặc LFS quota | Kiểm tra `git lfs` và quota LFS của repo |
| **Upload build artifact** báo không có file | Build đổi output path hoặc Unity build fail nhưng không chặn job | Xem log bước **Build WebGL**, kiểm tra `Builds/WebGL` |
| Phiên bản build sai/không như mong đợi | Thiếu tag hoặc tag không đúng quy ước | Kiểm tra tag trên commit, xem lại `versioning` |
| Build lâu hoặc hết timeout | Cache miss lần đầu, đổi package, máy chậm | Chạy lại để dùng cache; cân nhắc tăng `timeout-minutes` nếu project lớn lên |

## 8. Phạm vi hiện tại

CD hiện **chưa** làm những việc sau:

- Chưa tạo GitHub Release/tag tự động; artifact chỉ nằm ở tab Actions.
- Chưa deploy web (`web-cd.yml` vẫn là dự kiến trong [`tech-stack.md`](tech-stack.md) mục 4).
- Chỉ build **WebGL**; chưa build Windows/Linux (có thể mở rộng bằng matrix `targetPlatform`).
- Chưa chạy PlayMode test trong CD; việc test thuộc CI.
- Chưa ký hoặc nén file build; chưa kiểm tra dung lượng build.
