# CI Unity

Workflow: `.github/workflows/ci-unity.yml`

## Khi chạy

Chạy khi có thay đổi:

- `src/Recreate_The_World/Assets/**`
- `src/Recreate_The_World/ProjectSettings/**`
- `src/Recreate_The_World/Packages/**`
- `.github/workflows/ci-unity.yml`
- `scripts/check-unity-project.mjs`
- `scripts/check-csharp-format.mjs`
- `.csharpierrc.json`
- `.csharpierignore`
- `.config/dotnet-tools.json`

Có thể chạy tay bằng `workflow_dispatch`.

## Jobs

### Unity project rules (`unity_project`)

- Chạy `node scripts/check-unity-project.mjs`.
- Kiểm tra `.meta`, asmdef và rule thuần C# cho `Game.Core`.

### C# format (`csharp_format`)

- Restore dotnet tools.
- Chạy `node scripts/check-csharp-format.mjs`.

### Unity compile and test (EditMode) (`unity_compile`)

- Chạy sau `unity_project` và `csharp_format`.
- Cần Unity license secrets để chạy thật.
- Nếu thiếu license: bỏ qua compile/test với cảnh báo (các check rule/format vẫn có giá trị riêng).

### Unity CI Result (`unity_ci_result`)

- Gate của workflow.
- Fail nếu bất kỳ job Unity nào không `success`.
