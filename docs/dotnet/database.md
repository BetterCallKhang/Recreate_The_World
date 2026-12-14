# Database

Tài liệu mô tả database hiện tại của backend `src/RecreateTheWorld.Api`.

Mục tiêu: giúp người đọc biết database đang có những bảng nào, mỗi bảng dùng để làm gì, các cột và ràng buộc quan trọng mà không cần đọc trực tiếp SQL migration hoặc entity scaffold.

## 1. Tổng quan

- DBMS: PostgreSQL 16 (dev chạy bằng Docker Compose).
- Database dev mặc định: `recreate_the_world`.
- Backend kết nối qua EF Core/Npgsql với connection string key `ConnectionStrings:DBConnection`.
- Schema được quản lý theo hướng DB-first bằng Flyway.

## 2. Quản lý schema (Flyway)

- Thư mục migration: `src/RecreateTheWorld.Api/Core/Persistence/Database/migrations/`
- File config Flyway: `src/RecreateTheWorld.Api/Core/Persistence/Database/flyway.toml`
- Quy tắc:
  - Mỗi thay đổi schema tạo file migration mới `V<n>__mo_ta.sql`.
  - Không sửa migration đã chạy trên môi trường dùng chung.
  - Không dùng EF Core Migrations (`dotnet ef migrations add`).
  - Sau khi migrate, nếu schema ảnh hưởng entity thì chạy scaffold lại.

Lệnh thường dùng:

```bash
npm run db:info
npm run db:migrate
npm run db:validate
npm run db:scaffold
```

## 3. Danh sách bảng

### 3.1. `flyway_schema_history` (bảng hệ thống Flyway)

**Mục đích:** Flyway tự tạo và quản lý để theo dõi migration nào đã chạy.

| Cột | Ý nghĩa |
|---|---|
| `installed_rank` | Thứ tự migration được áp dụng (khóa chính) |
| `version` | Version migration (ví dụ `1`, `2`, `3`) |
| `description` | Mô tả migration |
| `type` | Loại bản ghi (SQL, BASELINE, ...) |
| `script` | Tên file script migration |
| `checksum` | Checksum nội dung migration |
| `installed_by` | User DB thực thi migration |
| `installed_on` | Thời điểm áp dụng |
| `execution_time` | Thời gian chạy (ms) |
| `success` | Trạng thái thành công/thất bại |

**Ghi chú:**
- Không chỉnh sửa tay bảng này.
- Bảng này có thể xuất hiện trong entity scaffold (`FlywaySchemaHistory`) vì được scaffold từ DB, nhưng không phải bảng nghiệp vụ.

### 3.2. `users`

**Mục đích:** lưu tài khoản người chơi dùng cho đăng ký/đăng nhập.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính của user |
| `username` | `VARCHAR(32)` | Có | Không | Tên hiển thị/tên tài khoản |
| `email` | `VARCHAR(255)` | Có | Không | Email đăng nhập |
| `password_hash` | `TEXT` | Có | Không | Mật khẩu đã băm (không lưu mật khẩu gốc) |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động của tài khoản |
| `last_login_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm đăng nhập gần nhất |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo tài khoản |

**Ràng buộc / index:**
- Primary key: `id`
- Check: `chk_users_username_len` (`char_length(username) >= 3`)
- Unique index: `idx_users_email_lower_unique` trên `LOWER(email)` để chặn trùng email không phân biệt hoa thường
- Partial index: `idx_users_active_id` trên `id` với điều kiện `is_active = TRUE` để lọc nhanh user đang active

### 3.3. `characters`

**Mục đích:** lưu danh sách nhân vật mẫu trong game (template/base stat). Bảng này không gắn trực tiếp với user; khi người chơi chọn nhân vật để chơi, slot save sẽ tham chiếu tới bảng này.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính của nhân vật |
| `name` | `VARCHAR(50)` | Có | Không | Tên nhân vật |
| `class_name` | `VARCHAR(30)` | Có | Không | Lớp/nhóm nhân vật |
| `hp` | `INTEGER` | Có | Không | Chỉ số HP cơ bản |
| `mana` | `INTEGER` | Có | Không | Chỉ số mana cơ bản |
| `attack` | `INTEGER` | Có | Không | Chỉ số tấn công cơ bản |
| `attack_speed` | `NUMERIC(5,2)` | Có | Không | Tốc độ đánh cơ bản |
| `defense` | `INTEGER` | Có | Không | Chỉ số phòng thủ cơ bản |
| `speed` | `INTEGER` | Có | Không | Chỉ số tốc độ di chuyển cơ bản |
| `critical_rate` | `NUMERIC(5,2)` | Có | Không | Tỉ lệ chí mạng (%) |
| `critical_damage` | `NUMERIC(6,2)` | Có | Không | Sát thương chí mạng |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo dữ liệu nhân vật |

**Ràng buộc / index:**
- Primary key: `id`
- Unique: `uq_characters_name` (`name` không trùng)
- Check:
  - `chk_characters_name_len` (`char_length(name) >= 1`)
  - `chk_characters_class_name_len` (`char_length(class_name) >= 1`)
  - `chk_characters_hp` (`hp >= 0`)
  - `chk_characters_mana` (`mana >= 0`)
  - `chk_characters_attack` (`attack >= 0`)
  - `chk_characters_attack_speed` (`attack_speed > 0`)
  - `chk_characters_defense` (`defense >= 0`)
  - `chk_characters_speed` (`speed >= 0`)
  - `chk_characters_critical_rate` (`critical_rate >= 0 AND critical_rate <= 100`)
  - `chk_characters_critical_damage` (`critical_damage >= 0`)

### 3.4. `save_slots`

**Mục đích:** lưu dữ liệu save game của người chơi theo slot. Mỗi user có tối đa 5 slot; mỗi slot đi kèm 1 character mẫu (tham chiếu `characters`) và lưu trạng thái chơi hiện tại để lần sau đăng nhập tiếp tục.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính của slot save |
| `user_id` | `UUID` | Có | Không | User sở hữu slot save |
| `character_id` | `UUID` | Có | Không | Nhân vật mẫu được chọn cho slot này |
| `slot_index` | `SMALLINT` | Có | Không | Số thứ tự slot của user (1 đến 5) |
| `save_name` | `VARCHAR(100)` | Không | `NULL` | Tên hiển thị của slot (nếu có) |
| `level` | `INTEGER` | Có | `1` | Level hiện tại trong lần chơi |
| `current_hp` | `INTEGER` | Có | Không | HP hiện tại khi lưu |
| `current_mana` | `INTEGER` | Có | Không | Mana hiện tại khi lưu |
| `current_attack` | `INTEGER` | Có | Không | Chỉ số tấn công hiện tại khi lưu |
| `current_defense` | `INTEGER` | Có | Không | Chỉ số phòng thủ hiện tại khi lưu |
| `coins` | `INTEGER` | Có | `0` | Số tiền/coin hiện có trong slot save |
| `play_time_seconds` | `INTEGER` | Có | `0` | Tổng thời gian đã chơi (giây) |
| `payload` | `JSONB` | Có | `'{}'::jsonb` | Dữ liệu mở rộng của save (vị trí, inventory, trạng thái quest, ...) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo slot save |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật slot save gần nhất |

**Ràng buộc / index:**
- Primary key: `id`
- Foreign key:
  - `fk_save_slots_user_id`: `user_id` -> `users(id)` (`ON DELETE CASCADE`)
  - `fk_save_slots_character_id`: `character_id` -> `characters(id)`
- Unique: `uq_save_slots_user_id_slot_index` (`user_id`, `slot_index`) để mỗi user chỉ có 1 bản ghi cho mỗi slot
- Check:
  - `chk_save_slots_slot_index` (`slot_index BETWEEN 1 AND 5`)
  - `chk_save_slots_level` (`level >= 1`)
  - `chk_save_slots_current_hp` (`current_hp >= 0`)
  - `chk_save_slots_current_mana` (`current_mana >= 0`)
  - `chk_save_slots_current_attack` (`current_attack >= 0`)
  - `chk_save_slots_current_defense` (`current_defense >= 0`)
  - `chk_save_slots_coins` (`coins >= 0`)
  - `chk_save_slots_play_time_seconds` (`play_time_seconds >= 0`)

**Ghi chú thiết kế:**
- Nếu người dùng không đặt `save_name`, ứng dụng có thể hiển thị tên mặc định theo `created_at` (ví dụ kèm ngày giờ tạo slot).
- Các stat runtime cốt lõi (`level`, `current_hp/mana/attack/defense`) để cột riêng để dễ đọc/validate khi load game.
- `payload` dùng cho dữ liệu linh hoạt, lồng nhau hoặc hay thay đổi (vị trí, inventory, quest state...).
- Không nên lưu trùng cùng một dữ liệu ở cả cột riêng và `payload`.
