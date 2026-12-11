# Test Docs

Thư mục này chứa tài liệu test case/plan theo từng feature và chức năng.

## Tham chiếu

- Chiến lược test web Nextjs: `docs/nextjs/testing.md`
- Chiến lược test backend .NET: `docs/dotnet/testing.md`

## Cấu trúc

```text
test-docs/
  api/
    <feature>/
      <function>/
        unit-test.md
        integration-test.md
        system-test.md
        acceptance-test.md
  web_user/
    <feature>/
      <function>/...
  web_admin/
    <feature>/
      <function>/...
  unity/
    <feature>/
      <function>/...
```

Trong đó:

- `api`, `web_user`, `web_admin`, `unity`: phạm vi hệ thống.
- `feature`: nhóm nghiệp vụ lớn (ví dụ: `auth`).
- `function`: chức năng nhỏ trong feature (ví dụ: `register`, `login`, `refresh-token`).

## Quy ước

- Mỗi file chỉ mô tả case cho đúng 1 chức năng và đúng 1 cấp test.
- Không chép lại chiến lược chung; chỉ ghi case, điều kiện, kết quả mong đợi, bằng chứng.
- Mỗi case có ID ổn định, không đổi khi đổi tên file.
- Kết quả mong đợi phải quan sát được (HTTP status/body, DB state, log, UI/output, side effect).
- Một case một mục tiêu; nếu tiêu đề cần chữ "và" thì tách case.
- Case không áp dụng phải ghi `N/A` và nêu rõ lý do.

## Template

- `template-unit-test.md`
- `template-integration-test.md`
- `template-system-test.md`
- `template-acceptance-test.md`

## Trạng thái case

- `Planned`: đã xác định, chưa viết/chạy.
- `Automated`: đã có test tự động.
- `Passed`: đã chạy và đạt.
- `Failed`: đã chạy và không đạt.
- `Blocked`: bị chặn bởi dependency/môi trường.
- `N/A`: không áp dụng cho chức năng này.
