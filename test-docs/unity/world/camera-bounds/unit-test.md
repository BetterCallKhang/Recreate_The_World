# Unit Test - Unity World / Camera Bounds

## Thông tin

- Feature: `world`
- Function: `camera-bounds`
- Cấp độ: Unit (EditMode)
- Loại: Functional / Boundary
- Đối tượng kiểm thử: `CameraBoundsMath.ClampPosition`
- Tài liệu liên quan: `docs/unity/testing.md`, `test-docs/template-unit-test.md`

## Phạm vi

- Kiểm thử công thức toán học thuần C# tính vị trí camera hợp lệ trong `MapBounds`: ở giữa bản đồ, 4 cạnh, 4 góc và bản đồ nhỏ hơn khung nhìn camera.

## Môi trường và giả lập

- Test framework: Unity Test Framework (NUnit - EditMode)
- Assembly: `Game.Tests.Core` (`Assets/Tests/Core/CameraBoundsMathTests.cs`)

## Dữ liệu mẫu

- `OrthoSize = 7`, `Aspect = 16/9`, `Bounds: X in [-20, 20], Y in [-12, 12]`.

## Danh sách case

| ID | Mục tiêu | Điều kiện tiên quyết / Giả lập | Input cụ thể | Kỳ vọng cụ thể | Loại | Ưu tiên | Trạng thái | Tự động hóa |
|---|---|---|---|---|---|---|---|---|
| UT-UNI-CAM-001 | Mục tiêu ở giữa map giữ nguyên tọa độ | Map lớn hơn viewport | `target=(2, -3)` | Trả về `(2, -3)` | Functional | P1 | Automated | `CameraBoundsMathTests.ClampPosition_InsideCenter_ReturnsTargetUnchanged` |
| UT-UNI-CAM-002 | Mục tiêu sát 4 cạnh map bị khóa đúng biên | Map lớn hơn viewport | `(-19,0)`, `(19,0)`, `(0,11)`, `(0,-11)` | Chặn đúng `MinX + halfW`, `MaxX - halfW`, `MaxY - halfH`, `MinY + halfH` | Boundary | P1 | Automated | `CameraBoundsMathTests.ClampPosition_AtFourEdges_StopsAtBoundary` |
| UT-UNI-CAM-003 | Mục tiêu ở 4 góc map khóa đồng thời cả trục X và Y | Map lớn hơn viewport | 4 góc `(-19,11)`, `(19,11)`, `(-19,-11)`, `(19,-11)` | Cả X và Y đều nằm trong khoảng cho phép | Boundary | P1 | Automated | `CameraBoundsMathTests.ClampPosition_AtAllFourCorners_ClampsBothAxesSimultaneously` |
| UT-UNI-CAM-004 | Map nhỏ hơn viewport luôn căn giữa bản đồ | Map nhỏ hơn kích thước khung nhìn | Mục tiêu lệch tâm trong map nhỏ | Camera khóa về đúng tâm bản đồ | Boundary | P1 | Automated | `CameraBoundsMathTests.ClampPosition_WhenMapSmallerThanViewport_CentersCamera` |

## Chi tiết case

### UT-UNI-CAM-001..004 - Toán học khóa biên camera

- Steps:
  1. Mở Unity Test Runner -> tab `EditMode`.
  2. Chạy `CameraBoundsMathTests`.
- Expected:
  - 4/4 test pass.

## Lệnh chạy

```text
Unity Editor -> Window -> General -> Test Runner -> EditMode -> Run Selected (CameraBoundsMathTests)
```

## Ghi chú

- Kết quả trực quan trên màn hình (không hở viền đen) được kiểm thử ở `system-test.md`.
