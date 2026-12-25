# API List

Danh sách API đề xuất theo thứ tự triển khai. Nguồn: `me/docs/gdd.md`, `me/docs/feat.md`, schema DB hiện tại.

## Quy ước

- Base path: `/api`
- Phân quyền:
  - `Public`: không cần đăng nhập
  - `Player`: tài khoản đăng nhập role `PLAYER` (hoặc `ADMIN` nếu cho phép)
  - `Admin`: tài khoản đăng nhập role `ADMIN`
- Master/config: dữ liệu game cấu hình bởi admin, client/web đọc để hiển thị hoặc game runtime dùng.
- Runtime/progress: dữ liệu theo tài khoản/save slot.

## Thứ tự triển khai

### 1. Auth và tài khoản

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 1.1 | Đăng ký | POST | `/api/auth/register` | Public | Tạo tài khoản player |
| 1.2 | Đăng nhập | POST | `/api/auth/login` | Public | Trả token/session theo cơ chế hiện có |
| 1.3 | Lấy thông tin tài khoản hiện tại | GET | `/api/auth/me` | Player | Profile cơ bản |
| 1.4 | Cập nhật profile cho phép | PATCH | `/api/users/me` | Player | Cập nhật username (email không đổi) |
| 1.5 | Đổi mật khẩu | POST | `/api/users/me/change-password` | Player | Đổi password |
| 1.6 | Đăng xuất | POST | `/api/auth/logout` | Player | Nếu dùng session/token revocation |

### 2. Master data: nhân vật và kỹ năng

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 2.1 | Danh sách nhân vật | GET | `/api/characters` | Public | F02 Character List |
| 2.2 | Chi tiết nhân vật | GET | `/api/characters/{characterId}` | Public | F02 Character Detail/Stats/Role |
| 2.3 | Tạo nhân vật | POST | `/api/characters` | Admin | F11.01 Character Management |
| 2.4 | Cập nhật nhân vật | PUT | `/api/characters/{characterId}` | Admin | Cập nhật stat/description/image/mana_gen |
| 2.5 | Xóa nhân vật | DELETE | `/api/characters/{characterId}` | Admin | Cân nhắc soft delete sau |
| 2.6 | Danh sách skill theo nhân vật | GET | `/api/characters/{characterId}/skills` | Public | F02.05 Skills |
| 2.7 | Tạo skill | POST | `/api/characters/{characterId}/skills` | Admin | F11.07 Skill Management |
| 2.8 | Cập nhật skill | PUT | `/api/skills/{skillId}` | Admin | Quản lý kỹ năng |
| 2.9 | Xóa skill | DELETE | `/api/skills/{skillId}` | Admin | Quản lý kỹ năng |

### 3. Master data: map, scene, portal

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 3.1 | Danh sách map | GET | `/api/maps` | Public | F03 Area List |
| 3.2 | Chi tiết map | GET | `/api/maps/{mapId}` | Public | F03 Area Detail/Chapter |
| 3.3 | Tạo map | POST | `/api/maps` | Admin | F11.09 Area Management |
| 3.4 | Cập nhật map | PUT | `/api/maps/{mapId}` | Admin | chapter_no/sort_order/description |
| 3.5 | Xóa map | DELETE | `/api/maps/{mapId}` | Admin | Cẩn thận cascade scene |
| 3.6 | Danh sách scene theo map | GET | `/api/maps/{mapId}/scenes` | Public | Dùng cho web/world detail |
| 3.7 | Chi tiết scene | GET | `/api/scenes/{sceneId}` | Public | Scene detail |
| 3.8 | Tạo scene | POST | `/api/maps/{mapId}/scenes` | Admin | Scene thuộc map |
| 3.9 | Cập nhật scene | PUT | `/api/scenes/{sceneId}` | Admin | scene_type/sort_order |
| 3.10 | Xóa scene | DELETE | `/api/scenes/{sceneId}` | Admin | Cẩn thận FK portal/npc |
| 3.11 | Danh sách portal theo scene | GET | `/api/scenes/{sceneId}/portals` | Admin | Admin config portal |
| 3.12 | Tạo portal | POST | `/api/portals` | Admin | Portal master (from/to scene, tọa độ đích) |
| 3.13 | Cập nhật portal | PUT | `/api/portals/{portalId}` | Admin | Cập nhật cấu hình portal |
| 3.14 | Xóa portal | DELETE | `/api/portals/{portalId}` | Admin | Xóa portal config |
| 3.15 | Danh sách portal public | GET | `/api/portals` | Public | Nếu web cần hiển thị portal; có thể bỏ nếu không cần |

### 4. Master data: NPC

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 4.1 | Danh sách NPC | GET | `/api/npcs` | Public | Tra cứu NPC |
| 4.2 | Chi tiết NPC | GET | `/api/npcs/{npcId}` | Public | NPC detail |
| 4.3 | Danh sách NPC theo scene | GET | `/api/scenes/{sceneId}/npcs` | Public | NPC thuộc scene |
| 4.4 | Tạo NPC | POST | `/api/npcs` | Admin | Admin quản lý NPC |
| 4.5 | Cập nhật NPC | PUT | `/api/npcs/{npcId}` | Admin | Cập nhật NPC |
| 4.6 | Xóa NPC | DELETE | `/api/npcs/{npcId}` | Admin | Cẩn thận FK quest/items |

### 5. Master data: enemy và drop

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 5.1 | Danh sách enemy | GET | `/api/enemies` | Public | F04 Enemy List |
| 5.2 | Chi tiết enemy | GET | `/api/enemies/{enemyId}` | Public | F04 Enemy Detail/Stats |
| 5.3 | Danh sách enemy theo map | GET | `/api/maps/{mapId}/enemies` | Public | F03.06 Area Enemies |
| 5.4 | Danh sách boss | GET | `/api/bosses` | Public | F04.06 Boss List (filter type=BOSS) |
| 5.5 | Tạo enemy | POST | `/api/enemies` | Admin | F11.02/F11.03 Enemy/Boss Management |
| 5.6 | Cập nhật enemy | PUT | `/api/enemies/{enemyId}` | Admin | Cập nhật stat/type/element |
| 5.7 | Xóa enemy | DELETE | `/api/enemies/{enemyId}` | Admin | Cẩn thận FK quest/drop/progress |
| 5.8 | Lấy drop của enemy | GET | `/api/enemies/{enemyId}/drops` | Public | F04.05 Enemy Drops |
| 5.9 | Cập nhật drop của enemy | PUT | `/api/enemies/{enemyId}/drops` | Admin | Cập nhật gold/exp/items drop |

### 6. Master data: item, weapon, armor, consumable

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 6.1 | Danh sách item | GET | `/api/items` | Public | F05 Item Catalog, có filter category/rarity |
| 6.2 | Chi tiết item | GET | `/api/items/{itemId}` | Public | F05 Item Detail |
| 6.3 | Tạo item | POST | `/api/items` | Admin | F11.04 Item Management |
| 6.4 | Cập nhật item | PUT | `/api/items/{itemId}` | Admin | Cập nhật item base |
| 6.5 | Xóa item | DELETE | `/api/items/{itemId}` | Admin | Cẩn thận FK rộng |
| 6.6 | Tạo/cập nhật weapon detail | PUT | `/api/items/{itemId}/weapon` | Admin | F11.05 Equipment Management |
| 6.7 | Tạo/cập nhật armor detail | PUT | `/api/items/{itemId}/armor` | Admin | F11.05 Equipment Management |
| 6.8 | Tạo/cập nhật consumable detail | PUT | `/api/items/{itemId}/consumable` | Admin | Item consumable config |
| 6.9 | Lấy weapon detail | GET | `/api/items/{itemId}/weapon` | Public | Chi tiết weapon |
| 6.10 | Lấy armor detail | GET | `/api/items/{itemId}/armor` | Public | Chi tiết armor |
| 6.11 | Lấy consumable detail | GET | `/api/items/{itemId}/consumable` | Public | Chi tiết consumable |

### 7. Master data: crafting recipe

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 7.1 | Danh sách công thức | GET | `/api/crafting-recipes` | Public | F05.06 Crafting Recipes |
| 7.2 | Chi tiết công thức | GET | `/api/crafting-recipes/{recipeId}` | Public | Xem nguyên liệu/kết quả |
| 7.3 | Tạo công thức | POST | `/api/crafting-recipes` | Admin | F11.06 Recipe Management |
| 7.4 | Cập nhật công thức | PUT | `/api/crafting-recipes/{recipeId}` | Admin | Cập nhật recipe |
| 7.5 | Xóa công thức | DELETE | `/api/crafting-recipes/{recipeId}` | Admin | Xóa recipe |
| 7.6 | Cập nhật nguyên liệu công thức | PUT | `/api/crafting-recipes/{recipeId}/items` | Admin | Replace danh sách recipe_items |

### 8. Master data: quest

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 8.1 | Danh sách quest | GET | `/api/quests` | Public/Admin | Public có thể chỉ trả quest public; admin xem đủ |
| 8.2 | Chi tiết quest | GET | `/api/quests/{questId}` | Public/Admin | Quest detail |
| 8.3 | Tạo quest | POST | `/api/quests` | Admin | F11.08 Quest Management |
| 8.4 | Cập nhật quest | PUT | `/api/quests/{questId}` | Admin | Cập nhật quest |
| 8.5 | Xóa quest | DELETE | `/api/quests/{questId}` | Admin | Cẩn thận FK progress |
| 8.6 | Cập nhật objectives | PUT | `/api/quests/{questId}/objectives` | Admin | Replace objectives |
| 8.7 | Cập nhật rewards | PUT | `/api/quests/{questId}/rewards` | Admin | Replace rewards |

### 9. Player save slot và runtime progress

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 9.1 | Danh sách save slot của tôi | GET | `/api/save-slots` | Player | F10.03 Save Slot List |
| 9.2 | Chi tiết save slot | GET | `/api/save-slots/{slotId}` | Player | F10.04 Slot Detail |
| 9.3 | Tạo save slot | POST | `/api/save-slots` | Player | Tạo slot mới |
| 9.4 | Cập nhật metadata save slot | PATCH | `/api/save-slots/{slotId}` | Player | Đổi save_name |
| 9.5 | Xóa save slot | DELETE | `/api/save-slots/{slotId}` | Player | Xóa slot của chính user |
| 9.6 | Tạo/cập nhật player save trong slot | POST | `/api/save-slots/{slotId}/player-saves` | Player | Tạo record player_save cho host/coop member |
| 9.7 | Lấy trạng thái nhân vật trong save | GET | `/api/player-saves/{playerSaveId}/character` | Player | F10.02/F10.05 |
| 9.8 | Cập nhật trạng thái nhân vật | PUT | `/api/player-saves/{playerSaveId}/character` | Player | Lưu level/hp/mana/position/scene... |
| 9.9 | Lấy inventory | GET | `/api/player-saves/{playerSaveId}/inventory` | Player | F10.07 Inventory Overview |
| 9.10 | Cập nhật inventory | PUT | `/api/player-saves/{playerSaveId}/inventory` | Player | Sync inventory |
| 9.11 | Lấy tiến trình quest | GET | `/api/save-slots/{slotId}/quests` | Player | F10.08 Quest Progress |
| 9.12 | Cập nhật tiến trình quest | PUT | `/api/save-slots/{slotId}/quests/{questId}` | Player | Cập nhật trạng thái quest |
| 9.13 | Lấy world progress | GET | `/api/save-slots/{slotId}/world-progress` | Player | F10.09 Portal/Boss/Rune |
| 9.14 | Mở portal | POST | `/api/save-slots/{slotId}/portals/{portalId}/unlock` | Player | Ghi vào `world_portal_unlock` |
| 9.15 | Cập nhật chapter progress | PUT | `/api/save-slots/{slotId}/chapter-progress/{mapId}` | Player | Boss defeated/rune collected theo map |

### 10. Nội dung web public và admin

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 10.1 | Danh sách news | GET | `/api/news` | Public | F08 News List |
| 10.2 | Chi tiết news | GET | `/api/news/{newsId}` | Public | F08 News Detail |
| 10.3 | Tạo news | POST | `/api/news` | Admin | F12.05 News Management |
| 10.4 | Cập nhật news | PUT | `/api/news/{newsId}` | Admin | Sửa news |
| 10.5 | Xóa news | DELETE | `/api/news/{newsId}` | Admin | Xóa news |
| 10.6 | Danh sách guide | GET | `/api/guides` | Public | F07 Game Guide |
| 10.7 | Chi tiết guide | GET | `/api/guides/{guideId}` | Public | Guide detail |
| 10.8 | Tạo guide | POST | `/api/guides` | Admin | Quản lý guide |
| 10.9 | Cập nhật guide | PUT | `/api/guides/{guideId}` | Admin | Quản lý guide |
| 10.10 | Xóa guide | DELETE | `/api/guides/{guideId}` | Admin | Quản lý guide |
| 10.11 | Danh sách game version | GET | `/api/game-versions` | Public | Download/version info |
| 10.12 | Tạo/cập nhật game version | POST/PUT | `/api/game-versions` `/api/game-versions/{versionId}` | Admin | Quản lý bản phát hành |

### 11. Admin quản lý người dùng và audit

| STT | API | Method | Endpoint | Phân quyền | Ghi chú |
|---|---|---|---|---|---|
| 11.1 | Danh sách user | GET | `/api/admin/users` | Admin | F12.01 Player List |
| 11.2 | Chi tiết user | GET | `/api/admin/users/{userId}` | Admin | F12.02 Player Detail |
| 11.3 | Khóa/mở khóa user | PATCH | `/api/admin/users/{userId}/status` | Admin | Cập nhật `is_active` |
| 11.4 | Thống kê tổng quan | GET | `/api/admin/dashboard/stats` | Admin | F12.03 Dashboard/Statistics |
| 11.5 | Danh sách activity log | GET | `/api/admin/activity-logs` | Admin | F12.08 Activity Logs |

## Ghi chú ưu tiên

- Làm nhóm 2-8 trước để có master data cho game/admin config.
- Nhóm 9 làm sau khi chốt contract save/load runtime (đặc biệt player_saves/inventory/world progress).
- Một số endpoint có thể gộp hoặc tách theo contract thực tế, nhưng nên giữ phân quyền và thứ tự phụ thuộc dữ liệu như trên.
