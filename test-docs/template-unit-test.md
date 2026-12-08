# Unit Test - <Feature / Function>

## Thông tin

- Feature: `<feature>`
- Function: `<function>`
- Cấp độ: Unit
- Loại: Functional / Security / Regression
- Đối tượng kiểm thử: `<Class/Method>`
- Tài liệu liên quan: `docs/dotnet/testing.md`

## Phạm vi

- Mô tả ngắn hành vi cần kiểm thử.
- Không gồm: DB thật, HTTP pipeline, filesystem, mạng ngoài.

## Môi trường và giả lập

- Test framework: xUnit
- Dependency giả lập/fake: `<IRepository/IService/...>`
- Dữ liệu cố định: `<TimeProvider/fixture/constants>`

## Dữ liệu mẫu (nếu có)

- Input hợp lệ mẫu:
  - `<Field>=<Value>`
- Kỳ vọng mẫu:
  - `<Field/State>=<Value>`

Ghi chú: case nào khác dữ liệu mẫu phải ghi rõ phần khác biệt.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-<FEAT>-<FUNC>-001 | <mô tả 1 hành vi> | <fake/state cụ thể> | `<field=value,...>` | `<kết quả/exception/code/side effect cụ thể>` | Functional | P1 | Planned | `ClassNameTests.Method_Scenario_ExpectedResult` |
| UT-<FEAT>-<FUNC>-002 | <nhóm case cùng quy tắc> | <precondition chung> | Xem subcase `.1` - `.n` | Mỗi subcase có kỳ vọng cụ thể (xem chi tiết) | Functional | P1 | Planned | `ClassNameTests.Method_Scenario_ExpectedResult` |

## Chi tiết case

### UT-<FEAT>-<FUNC>-001 - <Tên case>

- Precondition:
  - ...
- Input:
  - `<Field>: <Value>`
- Steps:
  1. Gọi `<Method>(...)`.
- Expected:
  - `<Kết quả cụ thể>`
- Ghi chú:
  - ...

### UT-<FEAT>-<FUNC>-002 - <Tên nhóm case>

- Precondition:
  - ...
- Steps:
  1. Thực hiện/validate cho từng subcase.
- Subcase:
  - `UT-<FEAT>-<FUNC>-002.1`
    - Input: `<Field>=<Value>`
    - Expected: `<kỳ vọng cụ thể>`
  - `UT-<FEAT>-<FUNC>-002.2`
    - Input: `<Field>=<Value>`
    - Expected: `<kỳ vọng cụ thể>`

## Lệnh chạy

```bash
dotnet test src/RecreateTheWorld.Api.Tests --filter "Level=Unit&FullyQualifiedName~<Function>"
```

## Ghi chú

- Tuân theo tên test: `Method_Scenario_ExpectedResult`.
- Không mock `DbContext`; chỉ fake interface.
- Không dùng mô tả mơ hồ như "request hợp lệ" nếu chưa nêu giá trị cụ thể.
- Kỳ vọng ghi cụ thể ở mức cần thiết: status/code/field/value/side effect/call count; không bắt buộc assert giá trị không ổn định (GUID ngẫu nhiên, timestamp tự sinh, message không cố định).
