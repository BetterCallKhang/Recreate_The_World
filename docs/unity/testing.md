# Testing - Unity

Tài liệu kiểm thử riêng cho Unity client `src/Recreate_The_World`.

Chiến lược chung của repo (phân loại cấp độ/loại test cho mọi stack) xem [`docs/testing.md`](../testing.md). Tài liệu này chỉ đi vào chi tiết Unity: EditMode/PlayMode, cấu trúc test, cách viết test deterministic và giới hạn CI hiện tại.

## 1. Trạng thái hiện tại

- Unity Test Framework `1.6.0` (NUnit) đã có trong project.
- Đã có 2 assembly test:
  - `Assets/Tests/EditMode/Game.EditModeTests.asmdef`
  - `Assets/Tests/PlayMode/Game.PlayModeTests.asmdef`
- **Chưa có test case nào**; các thư mục module chỉ có `.gitkeep`.
- Các asmdef test hiện tham chiếu toàn bộ assembly production (`Game.Core`, 7 module, `Game.UI`, `Game.World`).
- Cấu trúc đích trong README tách test theo module (`Assets/Tests/<Module>/Tests/{EditMode,PlayMode}`); cấu trúc này chưa được tạo asmdef thật.
- CI chỉ chạy **EditMode** qua `game-ci/unity-test-runner`; chưa chạy PlayMode, chưa có build smoke test.
- Nếu thiếu Unity license, bước compile/EditMode test bị **skip** nhưng job có thể vẫn success; không được coi là đã test khi CI báo skip.

## 2. Cấp độ test áp dụng cho Unity

| Cấp độ | Phạm vi Unity | Công cụ | Chạy khi |
|---|---|---|---|
| Unit (EditMode) | Logic `Game.Core`, service/state machine thuần C#, validator, công thức | NUnit trong EditMode | Mỗi PR |
| Integration (PlayMode) | `MonoBehaviour`, prefab, scene, physics, coroutine, UI binding | Unity Test Framework PlayMode | Mỗi PR nếu nhanh; nightly nếu nặng |
| System/E2E | Build thật + chạy luồng quan trọng trên player | PlayMode E2E hoặc build smoke | Nightly, trước release |
| Acceptance (UAT) | Người chơi/stakeholder kiểm tra gameplay | Checklist thao tác | Trước release |

Loại test (Functional, Regression, Performance, Security) áp dụng theo [`docs/testing.md`](../testing.md). Với Unity:

- Logic mới trong `Game.Core` **phải** có EditMode test.
- Thay đổi hành vi `MonoBehaviour`, prefab hoặc scene quan trọng **phải** có PlayMode test hoặc test case thủ công ghi rõ.
- Bug fix phải kèm regression test nếu có thể tái hiện tự động.

## 3. Công cụ

Đang có:

| Thành phần | Dùng cho |
|---|---|
| Unity Test Framework `1.6.0` | EditMode + PlayMode |
| NUnit | `[Test]`, `[TestCase]`, `[UnityTest]`, assertion |
| `Game.EditModeTests` | Unit test |
| `Game.PlayModeTests` | Integration/PlayMode test |

Thêm khi cần:

| Nhu cầu | Package/tool | Ghi chú |
|---|---|---|
| Đo hiệu năng | `com.unity.test-framework.performance` | Chưa cài; thêm qua Package Manager và commit manifest + lock |
| Coverage | `com.unity.testtools.codecoverage` | Chưa cài; dùng khi cần báo cáo coverage |
| UI automation | AltTester Unity SDK hoặc PlayMode + query uGUI | Chỉ dùng khi test UI thủ công quá tốn thời gian |
| Build smoke trên CI | `game-ci/unity-builder` | CD hiện build WebGL nhưng chưa chạy smoke test |

Không thêm package test mới nếu chỉ dùng một lần; ưu tiên NUnit và Unity Test Framework có sẵn.

## 4. Cấu trúc test

### 4.1 Cấu trúc hiện tại

```text
Assets/Tests/
├── EditMode/
│   ├── Game.EditModeTests.asmdef
│   └── <TestFile>.cs
└── PlayMode/
    ├── Game.PlayModeTests.asmdef
    └── <TestFile>.cs
```

Namespace tương ứng:

- Test trực tiếp trong `EditMode/`: `Game.Tests.EditMode`.
- Test trong `EditMode/Player/`: `Game.Tests.EditMode.Player`.
- Test trực tiếp trong `PlayMode/`: `Game.Tests.PlayMode`.
- Test trong `PlayMode/Combat/`: `Game.Tests.PlayMode.Combat`.

Khi chưa tách asmdef theo module, đặt test trong `Assets/Tests/EditMode` hoặc `Assets/Tests/PlayMode` để test thuộc assembly hiện có. Không đặt test trong `Assets/Tests/<Module>/Tests/...` khi chưa có asmdef tương ứng, vì script ngoài asmdef sẽ bị CI báo lỗi.

### 4.2 Cấu trúc đích theo module

Khi tách test theo module:

```text
Assets/Tests/<Module>/
├── Runtime/
│   ├── <Module>.Runtime.asmdef
│   └── <Module>*.cs
└── Tests/
    ├── EditMode/
    │   ├── <Module>.Tests.EditMode.asmdef
    │   └── <Module>*Tests.cs
    └── PlayMode/
        ├── <Module>.Tests.PlayMode.asmdef
        └── <Module>*PlayTests.cs
```

Quy tắc:

- Mỗi asmdef test chỉ tham chiếu assembly cần test + `Game.Core` + TestRunner.
- EditMode asmdef đặt `includePlatforms: ["Editor"]` và `UNITY_INCLUDE_TESTS`.
- PlayMode asmdef không giới hạn Editor nếu cần chạy trên player.
- Chuyển cấu trúc là thay đổi kiến trúc: cập nhật namespace, reference, CI và tài liệu trong cùng PR.

### 4.3 Đặt tên

- File: `<TypeUnderTest>Tests.cs` hoặc `<Module><Feature>Tests.cs`.
- Method: `Method_Scenario_ExpectedResult`, ví dụ `Calculate_ZeroDefense_ReturnsFullDamage`.
- Một test một hành vi; không phụ thuộc thứ tự chạy hoặc state còn lại từ test khác.

## 5. Category và lọc test

Dùng NUnit `[Category]` để lọc:

```csharp
[TestFixture]
[Category("Unit")]
public sealed class DamageCalculatorTests
{
}
```

| Category | Dùng cho |
|---|---|
| `Unit` | EditMode, logic thuần, chạy nhanh |
| `Integration` | PlayMode, scene/prefab/physics |
| `Performance` | Test hiệu năng, chạy riêng |
| `Regression` | Test tái hiện bug đã sửa |

Test Runner cho phép lọc theo category. CLI/CI có thể dùng `-testCategory` nếu cần, nhưng cấu hình hiện tại chưa dùng.

## 6. EditMode test

### 6.1 Phạm vi

- `Game.Core`: state machine, công thức damage, inventory rule, quest condition, cooldown, event.
- Service/helper thuần C# trong module nếu không phụ thuộc scene.
- Validator dữ liệu cấu hình.
- Không test `MonoBehaviour`/scene trong EditMode nếu hành vi cần vòng đời Unity; chuyển sang PlayMode.

### 6.2 Quy tắc

- Không cần mở scene, không cần Play mode.
- Không dùng `UnityEngine` trong test của `Game.Core` nếu có thể; giữ test thuần và nhanh.
- Không phụ thuộc `Time.time`, `Random` không seed hoặc trạng thái Editor.
- Tạo dependency giả (fake/stub) thay vì gọi scene/prefab.
- Không test private method; test qua public API.
- Bug fix trong Core phải có regression test.

### 6.3 Ví dụ

```csharp
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    [TestFixture]
    [Category("Unit")]
    public sealed class DamageCalculatorTests
    {
        [Test]
        public void Calculate_ZeroDefense_ReturnsFullDamage()
        {
            var result = DamageCalculator.Calculate(attack: 10, defense: 0);

            Assert.That(result, Is.EqualTo(10));
        }

        [TestCase(10, 5, 5)]
        [TestCase(10, 10, 0)]
        [TestCase(5, 10, 0)]
        public void Calculate_WithDefense_ClampsAtZero(int attack, int defense, int expected)
        {
            var result = DamageCalculator.Calculate(attack, defense);

            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
```

## 7. PlayMode test

### 7.1 Phạm vi

- `MonoBehaviour` lifecycle (`Awake`, `OnEnable`, `Update`, `OnDisable`, `OnDestroy`).
- Prefab instantiate/destroy, collider/trigger, Rigidbody2D.
- Coroutine, animation event, UI binding.
- Scene load additive hoặc flow gameplay quan trọng.

### 7.2 Quy tắc

- Dùng `[UnityTest]` trả về `IEnumerator`; phải `yield return null` hoặc `yield return new WaitUntil(...)` để chờ frame/trạng thái.
- Không dùng `Thread.Sleep` hoặc chờ số frame cố định nếu có thể chờ điều kiện.
- Tạo object/prefab trong test thay vì sửa scene production.
- Dọn dẹp trong `[TearDown]`: destroy object, unsubscribe event, khôi phục `Time.timeScale`.
- Đặt `Time.timeScale = 1` trong setup nếu test trước có thể đã thay đổi.
- Dùng `LogAssert.Expect` cho log lỗi được mong đợi; không để log error bất ngờ làm fail test.
- Seed `UnityEngine.Random.InitState(...)` nếu logic dùng random.
- Không phụ thuộc thứ tự test hoặc scene đang mở.
- Test chậm/nặng gắn `[Category("Integration")]` và cân nhắc chạy nightly.

### 7.3 Ví dụ

```csharp
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    [TestFixture]
    [Category("Integration")]
    public sealed class PlayerHealthPlayTests
    {
        private GameObject _player;

        [SetUp]
        public void SetUp()
        {
            Time.timeScale = 1f;
            _player = new GameObject("Player");
            _player.AddComponent<PlayerHealth>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_player != null)
            {
                Object.Destroy(_player);
            }
        }

        [UnityTest]
        public IEnumerator TakeDamage_ReducesHealth()
        {
            var health = _player.GetComponent<PlayerHealth>();

            health.TakeDamage(10);

            yield return null;

            Assert.That(health.CurrentHealth, Is.EqualTo(90));
        }
    }
}
```

## 8. Test data và cô lập

- Tạo dữ liệu test ngay trong test hoặc helper trong `Assets/Tests/...`; không dùng asset production nếu test sẽ sửa.
- Nếu cần ScriptableObject test, tạo instance bằng `ScriptableObject.CreateInstance<T>()` và destroy trong `[TearDown]`.
- Không lưu state tĩnh giữa test; reset singleton/event bus trong setup/teardown nếu có.
- Không gọi network, database hoặc API backend từ test Unity.
- Không dùng `PlayerPrefs` production; nếu cần, dùng key riêng và xóa sau test.
- Không sửa scene trong `Assets/_Project/Scenes/` để chạy test; dùng object tạo trong test hoặc scene test riêng.

## 9. Cách chạy test

### Trong Unity Editor

1. Mở **Window ▸ General ▸ Test Runner**.
2. Chọn tab **EditMode** hoặc **PlayMode**.
3. Bấm **Run All** hoặc chọn test cụ thể.
4. Kiểm tra kết quả và Console; fail phải có log rõ ràng.

### Bằng CLI (khi có Unity Editor)

```bash
"<duong-dan-Unity>" \
  -batchmode \
  -nographics \
  -projectPath src/Recreate_The_World \
  -runTests \
  -testPlatform EditMode \
  -testResults TestResults/editmode.xml \
  -logFile - \
  -quit
```

Đổi `-testPlatform` thành `PlayMode` nếu cần. Lệnh này cần Unity Editor và license hợp lệ; không chạy được chỉ bằng Node/npm.

### Trên CI

- `unity_compile` chạy EditMode qua GameCI.
- Chưa có job PlayMode hoặc build smoke.
- Thiếu license thì bước test bị skip; job có thể vẫn success. Khi cần bằng chứng test, chạy local hoặc bổ sung license.
- Artifact test được upload khi có license.

## 10. Coverage và performance

- Coverage chưa bật. Nếu cần, thêm `com.unity.testtools.codecoverage`, chạy Test Runner với Code Coverage và lưu báo cáo.
- Không đặt ngưỡng coverage cứng khi suite còn nhỏ; ưu tiên test hành vi quan trọng và nhánh lỗi.
- Performance test dùng `com.unity.test-framework.performance` khi có SLO rõ ràng; không chạy mỗi PR nếu chậm.
- Không commit kết quả test, coverage hoặc build artifact.

## 11. Checklist cho feature Unity

- [ ] Logic `Game.Core` mới có EditMode test
- [ ] Có test cho nhánh lỗi và dữ liệu biên
- [ ] `MonoBehaviour`/prefab quan trọng có PlayMode test hoặc test case thủ công
- [ ] Test có `[Category]` đúng (`Unit`, `Integration`, `Regression`)
- [ ] Test deterministic, không phụ thuộc frame/time/random không seed
- [ ] Test dọn dẹp object, event, `Time.timeScale`
- [ ] Test không sửa scene/asset production
- [ ] Chạy Test Runner EditMode pass
- [ ] Chạy Test Runner PlayMode pass nếu có test PlayMode
- [ ] `npm run check:unity`, `npm run check:csharp`, `npm run check:format` pass
- [ ] Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Builds/`, kết quả test

## 12. Liên kết

- Chiến lược test toàn repo: [`docs/testing.md`](../testing.md)
- Tech stack Unity: [`tech-stack.md`](tech-stack.md)
- Kiến trúc Unity: [`architecture.md`](architecture.md)
- Quy ước code Unity: [`coding-conventions.md`](coding-conventions.md)
- Workflow Unity: [`workflow.md`](workflow.md)
- CI: [`docs/ci.md`](../ci.md)
- Docs Unity: [`docs/unity/`](../../docs/unity/)
  - Kiến trúc: `architecture.md`
  - Quy ước code: `coding-conventions.md`
  - Tech stack: `tech-stack.md`
  - Testing: `testing.md` (tài liệu này)
  - Workflow: `workflow.md`
