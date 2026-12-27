# Database

Tài liệu mô tả database hiện tại của backend `src/RecreateTheWorld.Api`.

Mục tiêu: giúp người đọc biết database đang có những bảng nào, mỗi bảng dùng để làm gì, các cột và ràng buộc quan trọng mà không cần đọc trực tiếp SQL migration hoặc entity scaffold.

## 1. Tổng quan

- DBMS: PostgreSQL 16 (dev chạy bằng Docker Compose).
- Database dev mặc định: `recreate_the_world`.
- Backend kết nối qua EF Core/Npgsql với connection string key `ConnectionStrings:DBConnection`.
- Schema được quản lý theo hướng DB-first bằng Flyway.

## 2. Quản lý schema (Flyway)

- Thư mục migration: `database/migrations/`
- File config Flyway: `database/flyway.toml`
- Quy tắc:
  - Mỗi thay đổi schema tạo file migration mới `V<n>__mo_ta.sql`.
  - Không sửa migration đã chạy trên môi trường dùng chung.
  - Không dùng EF Core Migrations (`dotnet ef migrations add`).
  - Sau khi migrate, nếu schema ảnh hưởng entity thì chạy scaffold lại.

Migration hiện có:

- `V1__init_schema.sql`: schema chính (toàn bộ bảng nghiệp vụ hiện tại).
- `V2__seed_default_characters.sql`: seed 3 nhân vật mẫu (Raito/Warrior, Zakor/Archer, Yuui/Mage).
- `V3__add_world_progress_and_refinements.sql`: bổ sung world progress và tinh chỉnh schema.
- `V4__set_mana_gen_for_seed_characters.sql`: cập nhật `mana_gen` cho nhân vật seed.
- `V5__seed_items_materials.sql`: seed vật phẩm/material.
- `V6__seed_items_consumables.sql`: seed vật phẩm consumable.
- `V7__seed_items_weapons.sql`: seed vũ khí.
- `V8__seed_items_armors.sql`: seed giáp.
- `V9__add_is_active_to_master_tables.sql`: thêm `is_active` cho các bảng master cấp trên.
- `V10__add_code_to_gameplay_master_tables.sql`: thêm `code` cho các bảng master gameplay.
- `V11__drop_image_url_from_item_child_tables.sql`: bỏ `image_url` khỏi `weapons/armors/consumables` (dùng `items.image_url`).
- `V12__add_equipped_slot_to_player_consumables.sql`: thêm `equipped_slot` cho `player_consumables`.
- `V13__add_class_name_to_weapons_and_armors.sql`: thêm `class_name` cho `weapons/armors`.
- `V14__seed_maps_scenes_npcs_quests.sql`: seed maps/scenes/NPCs/quests và mở rộng `quests.quest_type` cho `HIDDEN`.
- `V15__seed_crafting_recipes.sql`: seed công thức luyện kim và rèn vũ khí trấn phái.
- `V16__seed_armor_crafting_recipes.sql`: seed công thức rèn giáp.

Lệnh thường dùng:

```bash
npm run db:info
npm run db:migrate
npm run db:validate
npm run db:reset      # xóa DB dev rồi migrate lại
npm run db:scaffold
```

Lưu ý: nếu DB dev đã chạy các Version cũ và file migration local đã thay đổi checksum, cần `npm run db:reset` trước khi migrate.

## 3. Danh sách bảng

### 3.1. `flyway_schema_history` (bảng hệ thống Flyway; V1)

**Mục đích:** Flyway tự tạo và quản lý để theo dõi migration nào đã chạy.

| Cột | Ý nghĩa |
|---|---|
| `installed_rank` | Thứ tự migration được áp dụng (khóa chính) |
| `version` | Version migration (ví dụ `1`, `2`) |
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

### 3.2. `users` (V1)

**Mục đích:** lưu tài khoản người dùng cho đăng ký/đăng nhập và phân quyền portal.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính của user |
| `username` | `VARCHAR(32)` | Có | Không | Tên hiển thị/tên tài khoản |
| `email` | `VARCHAR(255)` | Có | Không | Email đăng nhập |
| `password_hash` | `TEXT` | Có | Không | Mật khẩu đã băm (không lưu mật khẩu gốc) |
| `role` | `VARCHAR(20)` | Có | `'PLAYER'` | Vai trò tài khoản (`PLAYER`, `ADMIN`) |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động của tài khoản |
| `last_login_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm đăng nhập gần nhất |
| `best_clear_time_seconds` | `INTEGER` | Không | `NULL` | Thời gian clear tốt nhất (giây), dùng cho portal/progress |
| `highest_ng_plus_cycle` | `SMALLINT` | Có | `0` | Chu kỳ New Game+ cao nhất đã đạt (0-3) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo tài khoản |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật tài khoản |

**Ràng buộc / index:**
- Primary key: `id`
- Check: `chk_users_role` (`role IN ('PLAYER', 'ADMIN')`)
- Check: `chk_users_username_len` (`char_length(username) >= 3`)
- Check: `chk_users_best_clear_time` (`best_clear_time_seconds IS NULL OR best_clear_time_seconds >= 0`)
- Check: `chk_users_highest_ng_plus_cycle` (`highest_ng_plus_cycle BETWEEN 0 AND 3`)
- Unique index: `idx_users_email_lower_unique` trên `LOWER(email)` để chặn trùng email không phân biệt hoa thường
- Partial index: `idx_users_active_id` trên `id` với điều kiện `is_active = TRUE`

### 3.3. `characters` (V1, V3, V9, V10)

**Mục đích:** lưu danh sách nhân vật mẫu trong game (template/base stat).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính của nhân vật |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định (dùng cho config/seed/game logic) |
| `name` | `VARCHAR(50)` | Có | Không | Tên nhân vật |
| `class_name` | `VARCHAR(30)` | Có | Không | Lớp/nhóm nhân vật |
| `description` | `TEXT` | Không | `NULL` | Mô tả nhân vật |
| `image_url` | `TEXT` | Không | `NULL` | Ảnh nhân vật |
| `hp` | `INTEGER` | Có | Không | HP cơ bản |
| `mana` | `INTEGER` | Có | Không | Mana cơ bản |
| `mana_gen` | `INTEGER` | Có | `0` | Hồi mana/tốc độ hồi mana |
| `attack` | `INTEGER` | Có | Không | Tấn công cơ bản |
| `attack_speed` | `NUMERIC(5,2)` | Có | Không | Tốc độ đánh cơ bản |
| `defense` | `INTEGER` | Có | Không | Phòng thủ cơ bản |
| `speed` | `INTEGER` | Có | Không | Tốc độ di chuyển cơ bản |
| `critical_rate` | `NUMERIC(5,2)` | Có | Không | Tỉ lệ chí mạng (%) |
| `critical_damage` | `NUMERIC(6,2)` | Có | Không | Sát thương chí mạng |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- Primary key: `id`
- Unique: `code`, `name` (`uq_characters_name`)
- Check: `name` không rỗng, `hp > 0`, `mana >= 0`, `mana_gen >= 0`, `attack > 0`, `attack_speed > 0`, `defense >= 0`, `speed > 0`, `critical_rate` 0..100, `critical_damage > 0`

### 3.4. `save_slots` (legacy, API hiện tại; V1)

**Mục đích:** bảng save cũ đang được API SaveSlots hiện tại sử dụng. Giữ lại để tương thích; schema mới dùng `save_slot` + `player_saves` + `player_characters`.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `user_id` | `UUID` | Có | Không | User sở hữu slot |
| `character_id` | `UUID` | Có | Không | Nhân vật mẫu được chọn |
| `slot_index` | `SMALLINT` | Có | Không | Số slot của user (1-5) |
| `save_name` | `VARCHAR(100)` | Không | `NULL` | Tên hiển thị slot |
| `level` | `INTEGER` | Có | `1` | Level hiện tại |
| `current_hp` | `INTEGER` | Có | Không | HP hiện tại |
| `current_mana` | `INTEGER` | Có | Không | Mana hiện tại |
| `current_attack` | `INTEGER` | Có | Không | Attack hiện tại |
| `current_defense` | `INTEGER` | Có | Không | Defense hiện tại |
| `coins` | `INTEGER` | Có | `0` | Vàng/coin |
| `play_time_seconds` | `INTEGER` | Có | `0` | Tổng thời gian chơi (giây) |
| `payload` | `JSONB` | Có | `'{}'::jsonb` | Dữ liệu mở rộng (vị trí, inventory, quest state...) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- Primary key: `id`
- FK: `user_id -> users(id) ON DELETE CASCADE`, `character_id -> characters(id)`
- Unique: `(user_id, slot_index)`
- Check: `slot_index` 1..5, `level >= 1`, các stat/coins/play_time >= 0

### 3.5. `save_slot` (schema mới; V1)

**Mục đích:** metadata slot save theo schema mới (tối đa 3 slot/user). Trạng thái chơi chi tiết nằm ở `player_saves` / `player_characters`.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `user_id` | `UUID` | Có | Không | User sở hữu slot |
| `slot_index` | `SMALLINT` | Có | Không | Số slot (1-3) |
| `save_name` | `VARCHAR(100)` | Không | `NULL` | Tên hiển thị slot |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `user_id -> users(id) ON DELETE CASCADE`
- Unique: `(user_id, slot_index)`
- Check: `slot_index` 1..3, `save_name` null hoặc không rỗng

### 3.6. `player_saves` (V1, V3)

**Mục đích:** bản lưu thuộc một `save_slot`. Mỗi slot có thể có nhiều bản lưu (hỗ trợ mở rộng co-op); mỗi người chơi trong slot có một `player_save` riêng.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `save_slot_id` | `UUID` | Có | Không | Slot sở hữu bản lưu |
| `user_id` | `UUID` | Có | Không | User sở hữu bản lưu này |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `save_slot_id -> save_slot(id) ON DELETE CASCADE`, `user_id -> users(id) ON DELETE CASCADE`
- Unique: `(save_slot_id, user_id)` (mỗi user chỉ có 1 player_save trong 1 slot)
- Index: `idx_player_saves_save_slot_id`, `idx_player_saves_user_id`

### 3.7. `player_characters` (V1)

**Mục đích:** trạng thái nhân vật đang chơi cho một `player_save` (quan hệ 1-1).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_save_id` | `UUID` | Có | Không | Bản lưu sở hữu |
| `character_id` | `UUID` | Có | Không | Nhân vật mẫu đang chơi |
| `level` | `INTEGER` | Có | `1` | Level hiện tại (1-60) |
| `current_exp` | `INTEGER` | Có | `0` | EXP hiện tại |
| `current_hp` | `INTEGER` | Có | Không | HP hiện tại |
| `current_mana` | `INTEGER` | Có | Không | Mana hiện tại |
| `gold` | `INTEGER` | Có | `0` | Vàng hiện có |
| `lives_remaining` | `SMALLINT` | Có | `3` | Số mạng còn lại (0-3) |
| `ng_plus_cycle` | `SMALLINT` | Có | `0` | Chu kỳ New Game+ (0-3) |
| `is_bad_end_locked` | `BOOLEAN` | Có | `FALSE` | Đánh dấu trạng thái bad end |
| `current_scene_name` | `VARCHAR(100)` | Không | `NULL` | Scene hiện tại |
| `spawn_point_id` | `VARCHAR(100)` | Không | `NULL` | Điểm spawn |
| `position_x` | `REAL` | Có | `0` | Vị trí X |
| `position_y` | `REAL` | Có | `0` | Vị trí Y |
| `play_time_seconds` | `INTEGER` | Có | `0` | Tổng thời gian chơi (giây) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_save_id -> player_saves(id) ON DELETE CASCADE`, `character_id -> characters(id)`
- Unique: `player_save_id` (1-1 với `player_saves`)
- Index: `character_id`
- Check: level 1..60, exp/hp/mana/gold/play_time >= 0, lives/ng_plus trong khoảng cho phép

### 3.8. `skills` (V1, V9, V10)

**Mục đích:** danh sách kỹ năng của nhân vật/class.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `character_id` | `UUID` | Có | Không | Nhân vật sở hữu skill |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên skill |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `element` | `VARCHAR(20)` | Có | `'PHYSICAL'` | Nguyên tố (`PHYSICAL/FIRE/WATER/ICE`) |
| `mana_cost` | `INTEGER` | Có | `0` | Mana tiêu hao |
| `cooldown_seconds` | `NUMERIC(5,2)` | Có | `0` | Thời gian hồi |
| `damage_multiplier` | `NUMERIC(5,2)` | Có | `1.00` | Hệ số sát thương |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `character_id -> characters(id) ON DELETE CASCADE`
- Unique: `code`, `(character_id, name)`
- Check: name không rỗng, element hợp lệ, mana_cost/cooldown/damage_multiplier >= 0

### 3.9. `player_skills` (V1)

**Mục đích:** kỹ năng đã mở khóa của `player_characters`; `equipped_slot` NULL nghĩa là chưa gắn slot.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_character_id` | `UUID` | Có | Không | Nhân vật đang chơi |
| `skill_id` | `UUID` | Có | Không | Skill đã mở khóa |
| `equipped_slot` | `SMALLINT` | Không | `NULL` | Khe gắn skill (1-3), NULL nếu chưa gắn |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_character_id -> player_characters(id) ON DELETE CASCADE`, `skill_id -> skills(id) ON DELETE CASCADE`
- Unique: `(player_character_id, skill_id)`
- Check: `equipped_slot` null hoặc 1..3
- Partial unique index: `(player_character_id, equipped_slot)` khi `equipped_slot IS NOT NULL`
- Index: `skill_id`

### 3.10. `maps` (V1, V3, V9, V10)

**Mục đích:** lưu các khu vực lớn (map/chapter).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên map |
| `chapter_no` | `SMALLINT` | Không | `NULL` | Số chapter (null nếu không thuộc chapter) |
| `sort_order` | `INTEGER` | Có | `0` | Thứ tự hiển thị |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- Primary key: `id`
- Unique: `code`, `name`
- Check: `name` không rỗng, `chapter_no IS NULL OR chapter_no >= 0`, `sort_order >= 0`

### 3.11. `scenes` (V1, V3, V9, V10)

**Mục đích:** lưu các scene/màn thuộc một map.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `map_id` | `UUID` | Có | Không | Map chứa scene |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên scene |
| `scene_type` | `VARCHAR(30)` | Không | `NULL` | Loại scene (town/field/dungeon/boss/...) |
| `sort_order` | `INTEGER` | Có | `0` | Thứ tự hiển thị trong map |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `map_id -> maps(id) ON DELETE CASCADE`
- Unique: `code`, `(map_id, name)`
- Check: `name` không rỗng, `sort_order >= 0`

### 3.12. `npcs` (V1, V9, V10)

**Mục đích:** lưu NPC thuộc scene.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `scene_id` | `UUID` | Có | Không | Scene chứa NPC |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên NPC |
| `role` | `VARCHAR(100)` | Có | Không | Vai trò/chức năng NPC |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `default_dialogue` | `TEXT` | Không | `NULL` | Hội thoại mặc định |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `scene_id -> scenes(id) ON DELETE CASCADE`
- Unique: `code`, `(scene_id, name)`
- Check: `name` và `role` không rỗng

### 3.13. `enemies` (V1, V9, V10)

**Mục đích:** lưu quái thường/tinh anh/boss dùng chung một bảng, phân loại bằng `enemy_type`.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `map_id` | `UUID` | Có | Không | Map chứa enemy |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên enemy |
| `enemy_type` | `VARCHAR(20)` | Có | `'MOB'` | Loại (`MOB`, `ELITE`, `BOSS`) |
| `hp` | `INTEGER` | Có | Không | HP |
| `attack` | `INTEGER` | Có | Không | Attack |
| `attack_speed` | `NUMERIC(5,2)` | Có | `1.00` | Tốc độ đánh |
| `defense` | `INTEGER` | Có | Không | Phòng thủ |
| `movement_speed` | `INTEGER` | Có | Không | Tốc độ di chuyển |
| `element` | `VARCHAR(20)` | Có | `'PHYSICAL'` | Nguyên tố (`PHYSICAL/FIRE/WATER/ICE`) |
| `element_resistance` | `SMALLINT` | Có | `0` | Kháng nguyên tố (%) |
| `behavior` | `TEXT` | Không | `NULL` | Mô tả hành vi |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `map_id -> maps(id) ON DELETE CASCADE`
- Unique: `code`, `(map_id, name)`
- Partial unique index: `uq_enemies_map_id_boss` trên `(map_id)` khi `enemy_type = 'BOSS'` (mỗi map tối đa 1 boss)
- Check: `enemy_type` hợp lệ, stat >= 0, `element_resistance` 0..100, `element` hợp lệ

### 3.14. `items` (V1, V3, V9, V10)

**Mục đích:** catalog vật phẩm gốc; phân loại bằng `category`. `WEAPON/ARMOR/CONSUMABLE` có bảng con 1-1; `MATERIAL/QUEST_ITEM` lưu trực tiếp ở bảng này.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên item |
| `category` | `VARCHAR(20)` | Có | Không | Loại (`WEAPON/ARMOR/CONSUMABLE/MATERIAL/QUEST_ITEM`) |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `image_url` | `TEXT` | Không | `NULL` | Ảnh/icon item |
| `buy_price` | `INTEGER` | Có | `0` | Giá mua |
| `sell_price` | `INTEGER` | Có | `0` | Giá bán |
| `is_sellable` | `BOOLEAN` | Có | `TRUE` | Có thể bán hay không |
| `sold_by_npc_id` | `UUID` | Không | `NULL` | NPC bán item (nếu có) |
| `is_npc_sellable` | `BOOLEAN` | Có | `FALSE` | Có được NPC bán hay không |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- Unique: `code`, `name`
- FK: `sold_by_npc_id -> npcs(id)`
- Check: `name` không rỗng, `category` hợp lệ, `buy_price >= 0`, `sell_price >= 0`

### 3.15. `weapons` (V1, V9, V11, V13)

**Mục đích:** thuộc tính riêng của item loại `WEAPON` (quan hệ 1-1 với `items`).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `item_id` | `UUID` | Có | Không | Item gốc |
| `class_name` | `VARCHAR(20)` | Có | Không | Class được phép dùng (`Warrior/Archer/Mage`) |
| `rarity` | `VARCHAR(20)` | Có | Không | Độ hiếm (`COMMON/UNCOMMON/RARE/EPIC/LEGENDARY/MYTHIC`) |
| `required_level` | `SMALLINT` | Có | `1` | Cấp yêu cầu (1-60) |
| `attack_bonus` | `INTEGER` | Có | `0` | Cộng attack cơ bản |
| `attack_speed_bonus` | `NUMERIC(5,2)` | Có | `0` | Cộng tốc đánh |
| `attack_range` | `NUMERIC(5,2)` | Có | `0` | Tầm đánh |
| `critical_rate_bonus` | `NUMERIC(5,2)` | Có | `0` | Cộng tỉ lệ chí mạng |
| `critical_damage_bonus` | `NUMERIC(6,2)` | Có | `0` | Cộng sát thương chí mạng |
| `mana_bonus` | `INTEGER` | Có | `0` | Cộng mana |
| `mana_regen_bonus` | `NUMERIC(5,2)` | Có | `0` | Cộng hồi mana |
| `passive_effect` | `TEXT` | Không | `NULL` | Mô tả nội tại/hiệu ứng |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `item_id -> items(id) ON DELETE CASCADE`
- Unique: `item_id`
- Check: `class_name` hợp lệ, rarity hợp lệ, required_level 1..60, các chỉ số bonus >= 0

**Ghi chú:** ảnh dùng chung `items.image_url` (đã bỏ `weapons.image_url` ở V11).

### 3.16. `armors` (V1, V9, V11, V13)

**Mục đích:** thuộc tính riêng của item loại `ARMOR` (quan hệ 1-1 với `items`).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `item_id` | `UUID` | Có | Không | Item gốc |
| `class_name` | `VARCHAR(20)` | Có | Không | Class được phép dùng (`Warrior/Archer/Mage`) |
| `rarity` | `VARCHAR(20)` | Có | Không | Độ hiếm |
| `required_level` | `SMALLINT` | Có | `1` | Cấp yêu cầu (1-60) |
| `hp_bonus` | `INTEGER` | Có | `0` | Cộng HP |
| `mana_bonus` | `INTEGER` | Có | `0` | Cộng mana |
| `defense_bonus` | `INTEGER` | Có | `0` | Cộng phòng thủ |
| `critical_rate_bonus` | `NUMERIC(5,2)` | Có | `0` | Cộng tỉ lệ chí mạng |
| `critical_damage_bonus` | `NUMERIC(6,2)` | Có | `0` | Cộng sát thương chí mạng |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `item_id -> items(id) ON DELETE CASCADE`
- Unique: `item_id`
- Check: `class_name` hợp lệ, rarity hợp lệ, required_level 1..60, các chỉ số bonus >= 0

**Ghi chú:** ảnh dùng chung `items.image_url` (đã bỏ `armors.image_url` ở V11).

### 3.17. `consumables` (V1, V9, V11)

**Mục đích:** thuộc tính riêng của item loại `CONSUMABLE` (quan hệ 1-1 với `items`).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `item_id` | `UUID` | Có | Không | Item gốc |
| `hp_restore` | `INTEGER` | Có | `0` | Hồi HP cố định |
| `mana_restore` | `INTEGER` | Có | `0` | Hồi mana cố định |
| `hp_restore_percent` | `NUMERIC(5,2)` | Có | `0` | Hồi HP theo % (0-100) |
| `mana_restore_percent` | `NUMERIC(5,2)` | Có | `0` | Hồi mana theo % (0-100) |
| `hp_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff HP % |
| `mana_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff mana % |
| `attack_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff attack % |
| `attack_speed_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff tốc đánh % |
| `defense_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff phòng thủ % |
| `speed_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff tốc chạy % |
| `critical_rate_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff tỉ lệ chí mạng % |
| `critical_damage_buff_percent` | `NUMERIC(5,2)` | Có | `0` | Buff sát thương chí mạng % |
| `duration_seconds` | `INTEGER` | Có | `0` | Thời gian hiệu lực (giây) |
| `effect_description` | `TEXT` | Không | `NULL` | Mô tả hiệu ứng đặc biệt |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `item_id -> items(id) ON DELETE CASCADE`
- Unique: `item_id`
- Check: các giá trị hồi/buff >= 0, `% restore` 0..100, `duration_seconds >= 0`

**Ghi chú:** ảnh dùng chung `items.image_url` (đã bỏ `consumables.image_url` ở V11).

### 3.18. `player_items` (V1)

**Mục đích:** vật phẩm trong túi của nhân vật đang chơi.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_character_id` | `UUID` | Có | Không | Nhân vật sở hữu |
| `item_id` | `UUID` | Có | Không | Item |
| `quantity` | `INTEGER` | Có | `1` | Số lượng |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_character_id -> player_characters(id) ON DELETE CASCADE`, `item_id -> items(id)`
- Unique: `(player_character_id, item_id)`
- Check: `quantity > 0`
- Index: `item_id`

### 3.19. `player_weapons` (V1)

**Mục đích:** phân nhánh 1-1 của `player_items` cho vũ khí trong túi.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_item_id` | `UUID` | Có | Không | Dòng player item gốc |
| `is_equipped` | `BOOLEAN` | Có | `FALSE` | Đang trang bị hay không |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_item_id -> player_items(id) ON DELETE CASCADE`
- Unique: `player_item_id`

**Ghi chú:** "mỗi nhân vật chỉ mặc tối đa 1 vũ khí" hiện do tầng app kiểm soát.

### 3.20. `player_armors` (V1)

**Mục đích:** phân nhánh 1-1 của `player_items` cho giáp trong túi.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_item_id` | `UUID` | Có | Không | Dòng player item gốc |
| `is_equipped` | `BOOLEAN` | Có | `FALSE` | Đang trang bị hay không |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_item_id -> player_items(id) ON DELETE CASCADE`
- Unique: `player_item_id`

### 3.21. `player_consumables` (V1, V12)

**Mục đích:** phân nhánh 1-1 của `player_items` cho consumable trong túi.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_item_id` | `UUID` | Có | Không | Dòng player item gốc |
| `equipped_slot` | `SMALLINT` | Không | `NULL` | Slot tiêu thụ đã trang bị (`1`/`2`), `NULL` nếu chưa trang bị |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_item_id -> player_items(id) ON DELETE CASCADE`
- Unique: `player_item_id`
- Check: `equipped_slot IS NULL OR equipped_slot IN (1, 2)`

**Ghi chú:** số lượng dùng chung từ `player_items.quantity`. "Mỗi nhân vật chỉ có 1 item cho mỗi slot" cần validate ở tầng app/transaction.

### 3.22. `crafting_recipes` (V1, V3, V9, V10)

**Mục đích:** công thức chế tạo.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(100)` | Có | Không | Tên công thức |
| `craft_type` | `VARCHAR(20)` | Có | Không | Loại chế tạo (`FORGE`, `ALCHEMY`) |
| `result_item_id` | `UUID` | Có | Không | Item kết quả |
| `result_quantity` | `INTEGER` | Có | `1` | Số lượng kết quả |
| `gold_cost` | `INTEGER` | Có | `0` | Phí vàng |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `result_item_id -> items(id)`
- Unique: `code`, `name`
- Check: `name` không rỗng, `craft_type` hợp lệ (`FORGE`,`ALCHEMY`), `result_quantity > 0`, `gold_cost >= 0`
- Index: `result_item_id`

### 3.23. `recipe_items` (V1)

**Mục đích:** nguyên liệu của công thức chế tạo.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `crafting_recipe_id` | `UUID` | Có | Không | Công thức |
| `item_id` | `UUID` | Có | Không | Nguyên liệu |
| `quantity` | `INTEGER` | Có | Không | Số lượng cần |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `crafting_recipe_id -> crafting_recipes(id) ON DELETE CASCADE`, `item_id -> items(id)`
- Unique: `(crafting_recipe_id, item_id)`
- Check: `quantity > 0`
- Index: `item_id`

### 3.24. `enemy_drops` (V1)

**Mục đích:** cấu hình thưởng cố định khi giết enemy (vàng và EXP). Mỗi enemy có tối đa 1 dòng.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `enemy_id` | `UUID` | Có | Không | Enemy rơi thưởng |
| `gold_amount` | `INTEGER` | Có | `0` | Vàng nhận được |
| `exp_amount` | `INTEGER` | Có | `0` | EXP nhận được |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `enemy_id -> enemies(id) ON DELETE CASCADE`
- Unique: `enemy_id`
- Check: `gold_amount >= 0`, `exp_amount >= 0`

### 3.25. `enemy_drop_items` (V1)

**Mục đích:** danh sách item có thể rơi của một `enemy_drops` (drop xác suất).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `enemy_drop_id` | `UUID` | Có | Không | Cấu hình drop cha |
| `item_id` | `UUID` | Có | Không | Item có thể rơi |
| `drop_chance` | `NUMERIC(5,2)` | Có | `100` | Tỉ lệ rơi (%) 0..100 |
| `quantity` | `INTEGER` | Có | `1` | Số lượng rơi |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `enemy_drop_id -> enemy_drops(id) ON DELETE CASCADE`, `item_id -> items(id)`
- Unique: `(enemy_drop_id, item_id)` (tránh trùng item trong cùng 1 enemy)
- Check: `drop_chance` 0..100, `quantity > 0`
- Index: `item_id`

**Ghi chú:** một item có thể rơi từ nhiều enemy khác nhau (mỗi enemy là một `enemy_drops` riêng).

### 3.26. `quests` (V1, V3, V9, V10, V14)

**Mục đích:** catalog nhiệm vụ.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `code` | `VARCHAR(100)` | Có | Không | Mã nghiệp vụ ổn định |
| `name` | `VARCHAR(150)` | Có | Không | Tên quest |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `quest_type` | `VARCHAR(20)` | Có | Không | Loại (`MAIN`, `SIDE`, `HIDDEN`, `COOP`) |
| `npc_giver_id` | `UUID` | Không | `NULL` | NPC giao quest |
| `exp_reward` | `INTEGER` | Có | `0` | Thưởng EXP |
| `gold_reward` | `INTEGER` | Có | `0` | Thưởng vàng |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `npc_giver_id -> npcs(id)`
- Unique: `code`, `name`
- Check: `name` không rỗng, `quest_type` hợp lệ, `exp_reward/gold_reward >= 0`

### 3.27. `quest_objectives` (V1)

**Mục đích:** mục tiêu của quest. Một quest có thể có nhiều mục tiêu.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `quest_id` | `UUID` | Có | Không | Quest sở hữu mục tiêu |
| `description` | `TEXT` | Không | `NULL` | Mô tả mục tiêu |
| `target_quantity` | `INTEGER` | Có | `1` | Số lượng cần đạt |
| `target_item_id` | `UUID` | Không | `NULL` | Item mục tiêu (nếu có) |
| `target_enemy_id` | `UUID` | Không | `NULL` | Enemy mục tiêu (nếu có) |
| `target_npc_id` | `UUID` | Không | `NULL` | NPC mục tiêu (nếu có) |
| `target_scene_id` | `UUID` | Không | `NULL` | Scene mục tiêu (nếu có) |
| `sort_order` | `SMALLINT` | Có | `1` | Thứ tự mục tiêu trong quest |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `quest_id -> quests(id) ON DELETE CASCADE`; target FK nullable tới `items/enemies/npcs/scenes`
- Check: `target_quantity > 0`, `sort_order >= 1`
- Index: `quest_id`

**Ghi chú:** nếu quest yêu cầu nhiều loại quái/item khác nhau thì tạo nhiều dòng objective.

### 3.28. `quest_rewards` (V1)

**Mục đích:** phần thưởng item của quest (EXP/Vàng lưu ở `quests`).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `quest_id` | `UUID` | Có | Không | Quest |
| `item_id` | `UUID` | Có | Không | Item thưởng |
| `quantity` | `INTEGER` | Có | `1` | Số lượng |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `quest_id -> quests(id) ON DELETE CASCADE`, `item_id -> items(id)`
- Unique: `(quest_id, item_id)`
- Check: `quantity > 0`
- Index: `item_id`

### 3.29. `player_quests` (V1)

**Mục đích:** quest đã nhận của người chơi theo `save_slot` (schema mới).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `save_slot_id` | `UUID` | Có | Không | Slot save sở hữu |
| `quest_id` | `UUID` | Có | Không | Quest |
| `status` | `VARCHAR(20)` | Có | `'IN_PROGRESS'` | Trạng thái (`LOCKED`, `IN_PROGRESS`, `COMPLETED`) |
| `is_pinned` | `BOOLEAN` | Có | `FALSE` | Có ghim lên HUD không |
| `completed_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm hoàn thành |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `save_slot_id -> save_slot(id) ON DELETE CASCADE`, `quest_id -> quests(id) ON DELETE CASCADE`
- Unique: `(save_slot_id, quest_id)`
- Check: `status` hợp lệ
- Index: `quest_id`

### 3.30. `player_quest_objectives` (V1)

**Mục đích:** tiến trình từng mục tiêu của một `player_quest`.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `player_quest_id` | `UUID` | Có | Không | Dòng player quest |
| `quest_objective_id` | `UUID` | Có | Không | Objective gốc |
| `current_quantity` | `INTEGER` | Có | `0` | Tiến độ hiện tại |
| `is_completed` | `BOOLEAN` | Có | `FALSE` | Đã hoàn thành mục tiêu |
| `completed_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm hoàn thành |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `player_quest_id -> player_quests(id) ON DELETE CASCADE`, `quest_objective_id -> quest_objectives(id) ON DELETE CASCADE`
- Unique: `(player_quest_id, quest_objective_id)`
- Check: `current_quantity >= 0`
- Index: `quest_objective_id`

### 3.31. `portal` (V3)

**Mục đích:** bảng master cấu hình portal (admin config), dùng để game/backend biết portal nối scene nào.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `code` | `VARCHAR(100)` | Có | Không | Mã portal ổn định (dùng cho logic game) |
| `name` | `VARCHAR(100)` | Có | Không | Tên portal |
| `from_scene_id` | `UUID` | Có | Không | Scene đi từ |
| `to_scene_id` | `UUID` | Có | Không | Scene đi đến |
| `to_position_x` | `REAL` | Không | `NULL` | Tọa độ X đích (fallback khi không dùng spawn point) |
| `to_position_y` | `REAL` | Không | `NULL` | Tọa độ Y đích (fallback khi không dùng spawn point) |
| `description` | `TEXT` | Không | `NULL` | Mô tả |
| `sort_order` | `INTEGER` | Có | `0` | Thứ tự hiển thị |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Bật/tắt portal |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- Unique: `code`
- FK: `from_scene_id -> scenes(id)`, `to_scene_id -> scenes(id)`
- Check: `code` không rỗng, `name` không rỗng, `sort_order >= 0`
- Index: `from_scene_id`, `to_scene_id`

### 3.32. `world_chapter_progress` (V3)

**Mục đích:** lưu tiến trình chapter/map theo `save_slot` (boss đã đánh bại, rune đã thu thập).

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `save_slot_id` | `UUID` | Có | Không | Slot world sở hữu tiến trình |
| `map_id` | `UUID` | Có | Không | Map/chapter của tiến trình |
| `boss_enemy_id` | `UUID` | Không | `NULL` | Boss của map/chapter (tham chiếu `enemies`) |
| `boss_defeated_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm đánh bại boss |
| `rune_item_id` | `UUID` | Không | `NULL` | Rune stone của map/chapter (tham chiếu `items`) |
| `rune_collected_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm thu thập rune |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `save_slot_id -> save_slot(id) ON DELETE CASCADE`, `map_id -> maps(id)`, `boss_enemy_id -> enemies(id)`, `rune_item_id -> items(id)`
- Unique: `(save_slot_id, map_id)`
- Index: `map_id`, `boss_enemy_id`, `rune_item_id`

### 3.33. `world_portal_unlock` (V3)

**Mục đích:** lưu portal đã mở trong world của `save_slot`.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `save_slot_id` | `UUID` | Có | Không | Slot world sở hữu tiến trình |
| `portal_id` | `UUID` | Có | Không | Portal đã mở |
| `unlocked_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm mở |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `save_slot_id -> save_slot(id) ON DELETE CASCADE`, `portal_id -> portal(id)`
- Unique: `(save_slot_id, portal_id)`
- Index: `portal_id`

### 3.34. `game_versions` (V1, V9)

**Mục đích:** phiên bản game phát hành cho web portal/download.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `version` | `VARCHAR(50)` | Có | Không | Mã phiên bản |
| `release_notes` | `TEXT` | Không | `NULL` | Ghi chú phát hành |
| `download_url` | `TEXT` | Không | `NULL` | Link tải |
| `is_latest` | `BOOLEAN` | Có | `FALSE` | Có phải bản mới nhất |
| `released_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm phát hành |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- Unique: `version`
- Check: `version` không rỗng

### 3.35. `news` (V1, V9)

**Mục đích:** bài viết/thông báo trên web portal.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `game_version_id` | `UUID` | Không | `NULL` | Phiên bản liên quan (nếu có) |
| `author_id` | `UUID` | Không | `NULL` | Tác giả/admin tạo bài |
| `title` | `VARCHAR(200)` | Có | Không | Tiêu đề |
| `content` | `TEXT` | Có | Không | Nội dung |
| `is_published` | `BOOLEAN` | Có | `FALSE` | Đã xuất bản |
| `published_at` | `TIMESTAMPTZ` | Không | `NULL` | Thời điểm xuất bản |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `game_version_id -> game_versions(id)`, `author_id -> users(id)`
- Check: `title` không rỗng
- Index: `game_version_id`, `author_id`

### 3.36. `guides` (V1, V9)

**Mục đích:** bài hướng dẫn trên web portal.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `author_id` | `UUID` | Không | `NULL` | Tác giả/admin |
| `title` | `VARCHAR(200)` | Có | Không | Tiêu đề |
| `content` | `TEXT` | Có | Không | Nội dung |
| `is_active` | `BOOLEAN` | Có | `TRUE` | Trạng thái hoạt động (soft delete) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm tạo |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật |

**Ràng buộc / index:**
- FK: `author_id -> users(id)`
- Check: `title` không rỗng
- Index: `author_id`

### 3.37. `activity_logs` (V1)

**Mục đích:** nhật ký hành động admin/portal để audit/tra soát.

| Cột | Kiểu | Bắt buộc | Mặc định | Ý nghĩa |
|---|---|---|---|---|
| `id` | `UUID` | Có | Không | Khóa chính |
| `user_id` | `UUID` | Không | `NULL` | Người thực hiện |
| `action` | `VARCHAR(100)` | Có | Không | Mã hành động (vd `CREATE_NEWS`) |
| `entity_type` | `VARCHAR(100)` | Không | `NULL` | Loại đối tượng bị tác động |
| `entity_id` | `UUID` | Không | `NULL` | ID đối tượng bị tác động |
| `description` | `TEXT` | Không | `NULL` | Mô tả ngắn |
| `metadata` | `JSONB` | Có | `'{}'::jsonb` | Dữ liệu bổ sung (trước/sau, context...) |
| `created_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm xảy ra |
| `updated_at` | `TIMESTAMPTZ` | Có | `NOW()` | Thời điểm cập nhật bản ghi |

**Ràng buộc / index:**
- FK: `user_id -> users(id) ON DELETE SET NULL`
- Check: `action` không rỗng
- Index: `user_id`, `created_at`

**Ghi chú:**
- Bảng dùng để ghi/tra soát; không phải nguồn dữ liệu vận hành gameplay.
- `action` và `entity_type` đang để linh hoạt (chưa CHECK enum) vì chưa chốt hết danh sách hành động.

## 4. Ghi chú thiết kế

- `save_slots` là bảng legacy cho API SaveSlots hiện tại; hướng schema mới là `save_slot` -> `player_saves` -> `player_characters`.
- `save_slot` là slot world của user; `player_saves` là bản lưu của từng user tham gia slot đó (co-op tạo thêm record và tham chiếu `user_id` + `save_slot_id`), `player_characters` là trạng thái nhân vật riêng của từng `player_save`.
- `portal` là bảng master (admin config); world progress chung của slot lưu normalized theo `save_slot`: `world_chapter_progress` (boss/rune theo chapter) và `world_portal_unlock`. Chest xử lý ở runtime, không lưu DB.
- Quest catalog hỗ trợ `MAIN/SIDE/HIDDEN/COOP`; tiến trình quest lưu normalized (`player_quests` + `player_quest_objectives`) và gắn theo `save_slot`.
- `enemies` gộp MOB/ELITE/BOSS bằng `enemy_type`; mỗi map tối đa 1 boss (partial unique index).
- `enemy_drops` lưu vàng/EXP cố định; `enemy_drop_items` lưu item rơi xác suất.
- Không lưu dữ liệu trùng lặp giữa cột và JSON; chỉ dùng JSONB khi cần linh hoạt (`save_slots.payload`, `activity_logs.metadata`).
- Cột ảnh dùng `TEXT` (`image_url`) để linh hoạt URL/path.
- `code` là khóa nghiệp vụ ổn định cho bảng master gameplay (dùng cho game logic/client/seed/config, không phụ thuộc UUID hay tên hiển thị). Chuẩn chung: `UPPER_SNAKE_CASE` ASCII (`A-Z`, `0-9`, `_`), không dấu/khoảng trắng/ký tự đặc biệt, giá trị ngắn và có nghĩa nghiệp vụ; nên có prefix theo domain/category (vd `CHAR_*`, `MAP_*`, `SCENE_*`, `NPC_*`, `ENEMY_*`, `SKILL_*`, `QUEST_*`, `RECIPE_*`, `MAT_*`, `CONS_*`, `WPN_*`, `ARM_*`, `QI_*`). `code` phải `NOT NULL` + unique trong bảng (trừ khi có rule scope riêng được chốt rõ). `portal` đã dùng `code`; các bảng gameplay master chính (`characters`, `maps`, `scenes`, `npcs`, `enemies`, `items`, `skills`, `crafting_recipes`, `quests`) cũng đã có `code` (V10).
