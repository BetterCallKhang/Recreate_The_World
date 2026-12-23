-- Schema khoi tao: users, characters, save_slots.

-- ============================================================================
-- Users table (Auth / Role / Portal progress)
-- ============================================================================
CREATE TABLE IF NOT EXISTS users (
    id                       UUID PRIMARY KEY,
    username                 VARCHAR(32)  NOT NULL,
    email                    VARCHAR(255) NOT NULL,
    password_hash            TEXT         NOT NULL,
    role                     VARCHAR(20)  NOT NULL DEFAULT 'PLAYER',
    is_active                BOOLEAN      NOT NULL DEFAULT TRUE,
    last_login_at            TIMESTAMPTZ,
    best_clear_time_seconds  INTEGER,
    highest_ng_plus_cycle    SMALLINT     NOT NULL DEFAULT 0,
    created_at               TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at               TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT chk_users_role CHECK (role IN ('PLAYER', 'ADMIN')),
    CONSTRAINT chk_users_username_len CHECK (char_length(username) >= 3),
    CONSTRAINT chk_users_best_clear_time
        CHECK (best_clear_time_seconds IS NULL OR best_clear_time_seconds >= 0),
    CONSTRAINT chk_users_highest_ng_plus_cycle
        CHECK (highest_ng_plus_cycle BETWEEN 0 AND 3)
);

-- Unique index không phân biệt hoa/thường để chặn trùng email tài khoản
CREATE UNIQUE INDEX IF NOT EXISTS idx_users_email_lower_unique
    ON users (LOWER(email));

-- Partial index lọc nhanh tài khoản đang active
CREATE INDEX IF NOT EXISTS idx_users_active_id
    ON users (id)
    WHERE is_active = TRUE;

-- ============================================================================
-- Characters table
-- ============================================================================
-- Tạo bảng nhân vật và các chỉ số cơ bản.
CREATE TABLE IF NOT EXISTS characters (
    id              UUID PRIMARY KEY,
    name            VARCHAR(50)  NOT NULL,
    class_name      VARCHAR(30)  NOT NULL,
    hp              INTEGER      NOT NULL,
    mana            INTEGER      NOT NULL,
    attack          INTEGER      NOT NULL,
    attack_speed    NUMERIC(5,2) NOT NULL,
    defense         INTEGER      NOT NULL,
    speed           INTEGER      NOT NULL,
    critical_rate   NUMERIC(5,2) NOT NULL,
    critical_damage NUMERIC(6,2) NOT NULL,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT uq_characters_name UNIQUE (name),
    CONSTRAINT chk_characters_name_len CHECK (char_length(name) >= 1),
    CONSTRAINT chk_characters_hp CHECK (hp > 0),
    CONSTRAINT chk_characters_mana CHECK (mana >= 0),
    CONSTRAINT chk_characters_attack CHECK (attack > 0),
    CONSTRAINT chk_characters_attack_speed CHECK (attack_speed > 0),
    CONSTRAINT chk_characters_defense CHECK (defense >= 0),
    CONSTRAINT chk_characters_speed CHECK (speed > 0),
    CONSTRAINT chk_characters_critical_rate CHECK (critical_rate BETWEEN 0 AND 100),
    CONSTRAINT chk_characters_critical_damage CHECK (critical_damage > 0)
);

-- ============================================================================
-- Save slots table
-- ============================================================================
-- Bảng lưu slot save game của người chơi.
-- Mỗi user tối đa 5 slot, mỗi slot đi kèm 1 character mẫu trong game.
-- Tạm giữ schema cũ để API SaveSlots hiện tại tiếp tục chạy;
-- sẽ refactor sang save_slot / player_saves / player_characters sau khi xong schema.
CREATE TABLE IF NOT EXISTS save_slots (
    id                UUID PRIMARY KEY,
    user_id           UUID         NOT NULL,
    character_id      UUID         NOT NULL,
    slot_index        SMALLINT     NOT NULL,
    save_name         VARCHAR(100),
    level             INTEGER      NOT NULL DEFAULT 1,
    current_hp        INTEGER      NOT NULL,
    current_mana      INTEGER      NOT NULL,
    current_attack    INTEGER      NOT NULL,
    current_defense   INTEGER      NOT NULL,
    coins             INTEGER      NOT NULL DEFAULT 0,
    play_time_seconds INTEGER      NOT NULL DEFAULT 0,
    payload           JSONB        NOT NULL DEFAULT '{}'::jsonb,
    created_at        TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at        TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_save_slots_user_id
        FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE,
    CONSTRAINT fk_save_slots_character_id
        FOREIGN KEY (character_id) REFERENCES characters (id),
    CONSTRAINT uq_save_slots_user_id_slot_index
        UNIQUE (user_id, slot_index),
    CONSTRAINT chk_save_slots_slot_index
        CHECK (slot_index BETWEEN 1 AND 5),
    CONSTRAINT chk_save_slots_level
        CHECK (level >= 1),
    CONSTRAINT chk_save_slots_current_hp
        CHECK (current_hp >= 0),
    CONSTRAINT chk_save_slots_current_mana
        CHECK (current_mana >= 0),
    CONSTRAINT chk_save_slots_current_attack
        CHECK (current_attack >= 0),
    CONSTRAINT chk_save_slots_current_defense
        CHECK (current_defense >= 0),
    CONSTRAINT chk_save_slots_coins
        CHECK (coins >= 0),
    CONSTRAINT chk_save_slots_play_time_seconds
        CHECK (play_time_seconds >= 0)
);

-- ============================================================================
-- Save slot table (new schema)
-- ============================================================================
-- Bảng mới (tên không có s) dùng làm bảng chính sau khi refactor API.
-- Mỗi user tối đa 3 slot; chỉ lưu metadata của slot.
-- Trạng thái chơi chi tiết sẽ nằm ở player_saves / player_characters.
CREATE TABLE IF NOT EXISTS save_slot (
    id         UUID PRIMARY KEY,
    user_id    UUID         NOT NULL,
    slot_index SMALLINT     NOT NULL,
    save_name  VARCHAR(100),
    created_at TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_save_slot_user_id
        FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE,
    CONSTRAINT uq_save_slot_user_id_slot_index
        UNIQUE (user_id, slot_index),
    CONSTRAINT chk_save_slot_slot_index
        CHECK (slot_index BETWEEN 1 AND 3),
    CONSTRAINT chk_save_slot_save_name_len
        CHECK (save_name IS NULL OR char_length(save_name) >= 1)
);

-- ============================================================================
-- Player saves table
-- ============================================================================
-- Mỗi save_slot có thể có nhiều bản lưu; nếu chơi co-op thì tạo thêm player_save.
-- Trạng thái nhân vật chi tiết nằm ở player_characters (1 - 1).
CREATE TABLE IF NOT EXISTS player_saves (
    id           UUID PRIMARY KEY,
    save_slot_id UUID         NOT NULL,
    created_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_saves_save_slot_id
        FOREIGN KEY (save_slot_id) REFERENCES save_slot (id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_player_saves_save_slot_id
    ON player_saves (save_slot_id);

-- ============================================================================
-- Player characters table
-- ============================================================================
-- Mỗi player_save gắn đúng 1 nhân vật đang chơi và trạng thái tiến trình.
CREATE TABLE IF NOT EXISTS player_characters (
    id                 UUID PRIMARY KEY,
    player_save_id     UUID         NOT NULL,
    character_id       UUID         NOT NULL,
    level              INTEGER      NOT NULL DEFAULT 1,
    current_exp        INTEGER      NOT NULL DEFAULT 0,
    current_hp         INTEGER      NOT NULL,
    current_mana       INTEGER      NOT NULL,
    gold               INTEGER      NOT NULL DEFAULT 0,
    lives_remaining    SMALLINT     NOT NULL DEFAULT 3,
    ng_plus_cycle      SMALLINT     NOT NULL DEFAULT 0,
    is_bad_end_locked  BOOLEAN      NOT NULL DEFAULT FALSE,
    current_scene_name VARCHAR(100),
    spawn_point_id     VARCHAR(100),
    position_x         REAL         NOT NULL DEFAULT 0,
    position_y         REAL         NOT NULL DEFAULT 0,
    play_time_seconds  INTEGER      NOT NULL DEFAULT 0,
    created_at         TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at         TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_characters_player_save_id
        FOREIGN KEY (player_save_id) REFERENCES player_saves (id) ON DELETE CASCADE,
    CONSTRAINT fk_player_characters_character_id
        FOREIGN KEY (character_id) REFERENCES characters (id),
    CONSTRAINT uq_player_characters_player_save_id
        UNIQUE (player_save_id),
    CONSTRAINT chk_player_characters_level
        CHECK (level BETWEEN 1 AND 120),
    CONSTRAINT chk_player_characters_current_exp
        CHECK (current_exp >= 0),
    CONSTRAINT chk_player_characters_current_hp
        CHECK (current_hp >= 0),
    CONSTRAINT chk_player_characters_current_mana
        CHECK (current_mana >= 0),
    CONSTRAINT chk_player_characters_gold
        CHECK (gold >= 0),
    CONSTRAINT chk_player_characters_lives_remaining
        CHECK (lives_remaining BETWEEN 0 AND 3),
    CONSTRAINT chk_player_characters_ng_plus_cycle
        CHECK (ng_plus_cycle BETWEEN 0 AND 3),
    CONSTRAINT chk_player_characters_scene_name_len
        CHECK (
            current_scene_name IS NULL
            OR char_length(current_scene_name) >= 1
        ),
    CONSTRAINT chk_player_characters_spawn_point_len
        CHECK (spawn_point_id IS NULL OR char_length(spawn_point_id) >= 1),
    CONSTRAINT chk_player_characters_play_time_seconds
        CHECK (play_time_seconds >= 0)
);

CREATE INDEX IF NOT EXISTS idx_player_characters_character_id
    ON player_characters (character_id);

-- ============================================================================
-- Skills table
-- ============================================================================
-- Danh sách kỹ năng chủ động của từng nhân vật/class.
CREATE TABLE IF NOT EXISTS skills (
    id                UUID PRIMARY KEY,
    character_id      UUID          NOT NULL,
    name              VARCHAR(100)  NOT NULL,
    description       TEXT,
    element           VARCHAR(20)   NOT NULL DEFAULT 'PHYSICAL',
    mana_cost         INTEGER       NOT NULL DEFAULT 0,
    cooldown_seconds  NUMERIC(5,2)  NOT NULL DEFAULT 0,
    damage_multiplier NUMERIC(5,2)  NOT NULL DEFAULT 1.00,
    created_at        TIMESTAMPTZ   NOT NULL DEFAULT NOW(),
    updated_at        TIMESTAMPTZ   NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_skills_character_id
        FOREIGN KEY (character_id) REFERENCES characters (id) ON DELETE CASCADE,
    CONSTRAINT uq_skills_character_id_name
        UNIQUE (character_id, name),
    CONSTRAINT chk_skills_name_len
        CHECK (char_length(name) >= 1),
    CONSTRAINT chk_skills_element
        CHECK (element IN ('PHYSICAL', 'FIRE', 'WATER', 'ICE')),
    CONSTRAINT chk_skills_mana_cost
        CHECK (mana_cost >= 0),
    CONSTRAINT chk_skills_cooldown_seconds
        CHECK (cooldown_seconds >= 0),
    CONSTRAINT chk_skills_damage_multiplier
        CHECK (damage_multiplier >= 0)
);

-- ============================================================================
-- Player skills table
-- ============================================================================
-- Kỹ năng nhân vật đã mở khóa; equipped_slot NULL nghĩa là chưa gắn vào khe nào.
CREATE TABLE IF NOT EXISTS player_skills (
    id                  UUID PRIMARY KEY,
    player_character_id UUID        NOT NULL,
    skill_id            UUID        NOT NULL,
    equipped_slot       SMALLINT,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_skills_player_character_id
        FOREIGN KEY (player_character_id) REFERENCES player_characters (id) ON DELETE CASCADE,
    CONSTRAINT fk_player_skills_skill_id
        FOREIGN KEY (skill_id) REFERENCES skills (id) ON DELETE CASCADE,
    CONSTRAINT uq_player_skills_player_character_id_skill_id
        UNIQUE (player_character_id, skill_id),
    CONSTRAINT chk_player_skills_equipped_slot
        CHECK (equipped_slot IS NULL OR equipped_slot BETWEEN 1 AND 3)
);

-- Mỗi nhân vật chỉ gắn tối đa 1 kỹ năng cho mỗi khe 1..3
CREATE UNIQUE INDEX IF NOT EXISTS uq_player_skills_equipped_slot
    ON player_skills (player_character_id, equipped_slot)
    WHERE equipped_slot IS NOT NULL;

CREATE INDEX IF NOT EXISTS idx_player_skills_skill_id
    ON player_skills (skill_id);

-- ============================================================================
-- Maps table
-- ============================================================================
-- Các khu vực lớn: Làng Tị Nạn và 3 Map theo Chapter.
CREATE TABLE IF NOT EXISTS maps (
    id          UUID PRIMARY KEY,
    name        VARCHAR(100) NOT NULL,
    description TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT uq_maps_name UNIQUE (name),
    CONSTRAINT chk_maps_name_len CHECK (char_length(name) >= 1)
);

-- ============================================================================
-- Scenes table
-- ============================================================================
-- Các màn/phòng thuộc một map.
CREATE TABLE IF NOT EXISTS scenes (
    id          UUID PRIMARY KEY,
    map_id      UUID         NOT NULL,
    name        VARCHAR(100) NOT NULL,
    description TEXT,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_scenes_map_id
        FOREIGN KEY (map_id) REFERENCES maps (id) ON DELETE CASCADE,
    CONSTRAINT uq_scenes_map_id_name
        UNIQUE (map_id, name),
    CONSTRAINT chk_scenes_name_len CHECK (char_length(name) >= 1)
);

-- ============================================================================
-- NPCs table
-- ============================================================================
-- NPC thuộc một scene; role là vai trò/chức năng (Trưởng Làng, Thợ Rèn...).
CREATE TABLE IF NOT EXISTS npcs (
    id               UUID PRIMARY KEY,
    scene_id         UUID         NOT NULL,
    name             VARCHAR(100) NOT NULL,
    role             VARCHAR(100) NOT NULL,
    description      TEXT,
    default_dialogue TEXT,
    created_at       TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at       TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_npcs_scene_id
        FOREIGN KEY (scene_id) REFERENCES scenes (id) ON DELETE CASCADE,
    CONSTRAINT uq_npcs_scene_id_name
        UNIQUE (scene_id, name),
    CONSTRAINT chk_npcs_name_len CHECK (char_length(name) >= 1),
    CONSTRAINT chk_npcs_role_len CHECK (char_length(role) >= 1)
);

-- ============================================================================
-- Enemies table (MOB / ELITE / BOSS)
-- ============================================================================
-- Quái thường, quái tinh anh và boss dùng chung chỉ số/hành vi; phân loại bằng enemy_type.
CREATE TABLE IF NOT EXISTS enemies (
    id                 UUID PRIMARY KEY,
    map_id             UUID         NOT NULL,
    name               VARCHAR(100) NOT NULL,
    enemy_type         VARCHAR(20)  NOT NULL DEFAULT 'MOB',
    hp                 INTEGER      NOT NULL,
    attack             INTEGER      NOT NULL,
    attack_speed       NUMERIC(5,2) NOT NULL DEFAULT 1.00,
    defense            INTEGER      NOT NULL,
    movement_speed     INTEGER      NOT NULL,
    element            VARCHAR(20)  NOT NULL DEFAULT 'PHYSICAL',
    element_resistance SMALLINT     NOT NULL DEFAULT 0,
    behavior           TEXT,
    created_at         TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at         TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_enemies_map_id
        FOREIGN KEY (map_id) REFERENCES maps (id) ON DELETE CASCADE,
    CONSTRAINT uq_enemies_map_id_name
        UNIQUE (map_id, name),
    CONSTRAINT chk_enemies_name_len CHECK (char_length(name) >= 1),
    CONSTRAINT chk_enemies_enemy_type
        CHECK (enemy_type IN ('MOB', 'ELITE', 'BOSS')),
    CONSTRAINT chk_enemies_hp CHECK (hp >= 0),
    CONSTRAINT chk_enemies_attack CHECK (attack >= 0),
    CONSTRAINT chk_enemies_attack_speed CHECK (attack_speed >= 0),
    CONSTRAINT chk_enemies_defense CHECK (defense >= 0),
    CONSTRAINT chk_enemies_movement_speed CHECK (movement_speed >= 0),
    CONSTRAINT chk_enemies_element
        CHECK (element IN ('PHYSICAL', 'FIRE', 'WATER', 'ICE')),
    CONSTRAINT chk_enemies_element_resistance
        CHECK (element_resistance BETWEEN 0 AND 100)
);

-- Mỗi map tối đa 1 boss
CREATE UNIQUE INDEX IF NOT EXISTS uq_enemies_map_id_boss
    ON enemies (map_id)
    WHERE enemy_type = 'BOSS';

-- ============================================================================
-- Items table
-- ============================================================================
-- Catalog vật phẩm; phân loại bằng category. WEAPON/ARMOR/CONSUMABLE có bảng
-- phân nhánh riêng (IS_A), MATERIAL/QUEST_ITEM nằm trực tiếp ở bảng này.
CREATE TABLE IF NOT EXISTS items (
    id          UUID PRIMARY KEY,
    name        VARCHAR(100) NOT NULL,
    category    VARCHAR(20)  NOT NULL,
    description TEXT,
    image_url   TEXT,
    buy_price   INTEGER      NOT NULL DEFAULT 0,
    sell_price  INTEGER      NOT NULL DEFAULT 0,
    is_sellable BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT uq_items_name UNIQUE (name),
    CONSTRAINT chk_items_name_len CHECK (char_length(name) >= 1),
    CONSTRAINT chk_items_category
        CHECK (category IN ('WEAPON', 'ARMOR', 'CONSUMABLE', 'MATERIAL', 'QUEST_ITEM')),
    CONSTRAINT chk_items_buy_price CHECK (buy_price >= 0),
    CONSTRAINT chk_items_sell_price CHECK (sell_price >= 0)
);

-- ============================================================================
-- Weapons table
-- ============================================================================
-- Phân nhánh 1-1 của items cho category = 'WEAPON'; chỉ chứa thuộc tính riêng
-- của vũ khí. Hiệu ứng nội tại phức tạp lưu dạng mô tả text.
CREATE TABLE IF NOT EXISTS weapons (
    id                    UUID PRIMARY KEY,
    item_id               UUID         NOT NULL,
    rarity                VARCHAR(20)  NOT NULL,
    required_level        SMALLINT     NOT NULL DEFAULT 1,
    attack_bonus          INTEGER      NOT NULL DEFAULT 0,
    attack_speed_bonus    NUMERIC(5,2) NOT NULL DEFAULT 0,
    attack_range          NUMERIC(5,2) NOT NULL DEFAULT 0,
    critical_rate_bonus   NUMERIC(5,2) NOT NULL DEFAULT 0,
    critical_damage_bonus NUMERIC(6,2) NOT NULL DEFAULT 0,
    mana_bonus            INTEGER      NOT NULL DEFAULT 0,
    mana_regen_bonus      NUMERIC(5,2) NOT NULL DEFAULT 0,
    image_url             TEXT,
    passive_effect        TEXT,
    created_at            TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at            TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_weapons_item_id
        FOREIGN KEY (item_id) REFERENCES items (id) ON DELETE CASCADE,
    CONSTRAINT uq_weapons_item_id UNIQUE (item_id),
    CONSTRAINT chk_weapons_rarity
        CHECK (rarity IN ('COMMON', 'UNCOMMON', 'RARE', 'EPIC', 'LEGENDARY', 'MYTHIC')),
    CONSTRAINT chk_weapons_required_level
        CHECK (required_level BETWEEN 1 AND 120),
    CONSTRAINT chk_weapons_attack_bonus
        CHECK (attack_bonus >= 0),
    CONSTRAINT chk_weapons_attack_speed_bonus
        CHECK (attack_speed_bonus >= 0),
    CONSTRAINT chk_weapons_attack_range
        CHECK (attack_range >= 0),
    CONSTRAINT chk_weapons_critical_rate_bonus
        CHECK (critical_rate_bonus >= 0),
    CONSTRAINT chk_weapons_critical_damage_bonus
        CHECK (critical_damage_bonus >= 0),
    CONSTRAINT chk_weapons_mana_bonus
        CHECK (mana_bonus >= 0),
    CONSTRAINT chk_weapons_mana_regen_bonus
        CHECK (mana_regen_bonus >= 0)
);

-- ============================================================================
-- Armors table
-- ============================================================================
-- Phân nhánh 1-1 của items cho category = 'ARMOR'; chỉ chứa thuộc tính riêng
-- của giáp (HP, Mana, DEF, CR cộng thêm).
CREATE TABLE IF NOT EXISTS armors (
    id                     UUID PRIMARY KEY,
    item_id                UUID         NOT NULL,
    rarity                 VARCHAR(20)  NOT NULL,
    required_level         SMALLINT     NOT NULL DEFAULT 1,
    hp_bonus               INTEGER      NOT NULL DEFAULT 0,
    mana_bonus             INTEGER      NOT NULL DEFAULT 0,
    defense_bonus          INTEGER      NOT NULL DEFAULT 0,
    critical_rate_bonus    NUMERIC(5,2) NOT NULL DEFAULT 0,
    critical_damage_bonus  NUMERIC(6,2) NOT NULL DEFAULT 0,
    image_url              TEXT,
    created_at             TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at             TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_armors_item_id
        FOREIGN KEY (item_id) REFERENCES items (id) ON DELETE CASCADE,
    CONSTRAINT uq_armors_item_id UNIQUE (item_id),
    CONSTRAINT chk_armors_rarity
        CHECK (rarity IN ('COMMON', 'UNCOMMON', 'RARE', 'EPIC', 'LEGENDARY', 'MYTHIC')),
    CONSTRAINT chk_armors_required_level
        CHECK (required_level BETWEEN 1 AND 120),
    CONSTRAINT chk_armors_hp_bonus
        CHECK (hp_bonus >= 0),
    CONSTRAINT chk_armors_mana_bonus
        CHECK (mana_bonus >= 0),
    CONSTRAINT chk_armors_defense_bonus
        CHECK (defense_bonus >= 0),
    CONSTRAINT chk_armors_critical_rate_bonus
        CHECK (critical_rate_bonus >= 0),
    CONSTRAINT chk_armors_critical_damage_bonus
        CHECK (critical_damage_bonus >= 0)
);

-- ============================================================================
-- Consumables table
-- ============================================================================
-- Phân nhánh 1-1 của items cho category = 'CONSUMABLE'; lưu hiệu ứng hồi HP/Mana
-- và mô tả hiệu ứng buff/đặc biệt (ví dụ Thuốc Vệ Sĩ, Dược Thủy Tái Sinh).
CREATE TABLE IF NOT EXISTS consumables (
    id                    UUID PRIMARY KEY,
    item_id               UUID         NOT NULL,
    hp_restore                  INTEGER      NOT NULL DEFAULT 0,
    mana_restore                INTEGER      NOT NULL DEFAULT 0,
    hp_restore_percent          NUMERIC(5,2) NOT NULL DEFAULT 0,
    mana_restore_percent        NUMERIC(5,2) NOT NULL DEFAULT 0,
    hp_buff_percent             NUMERIC(5,2) NOT NULL DEFAULT 0,
    mana_buff_percent           NUMERIC(5,2) NOT NULL DEFAULT 0,
    attack_buff_percent         NUMERIC(5,2) NOT NULL DEFAULT 0,
    attack_speed_buff_percent   NUMERIC(5,2) NOT NULL DEFAULT 0,
    defense_buff_percent        NUMERIC(5,2) NOT NULL DEFAULT 0,
    speed_buff_percent          NUMERIC(5,2) NOT NULL DEFAULT 0,
    critical_rate_buff_percent  NUMERIC(5,2) NOT NULL DEFAULT 0,
    critical_damage_buff_percent NUMERIC(5,2) NOT NULL DEFAULT 0,
    duration_seconds            INTEGER      NOT NULL DEFAULT 0,
    effect_description          TEXT,
    image_url                   TEXT,
    created_at                  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at                  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_consumables_item_id
        FOREIGN KEY (item_id) REFERENCES items (id) ON DELETE CASCADE,
    CONSTRAINT uq_consumables_item_id UNIQUE (item_id),
    CONSTRAINT chk_consumables_hp_restore
        CHECK (hp_restore >= 0),
    CONSTRAINT chk_consumables_mana_restore
        CHECK (mana_restore >= 0),
    CONSTRAINT chk_consumables_hp_restore_percent
        CHECK (hp_restore_percent BETWEEN 0 AND 100),
    CONSTRAINT chk_consumables_mana_restore_percent
        CHECK (mana_restore_percent BETWEEN 0 AND 100),
    CONSTRAINT chk_consumables_hp_buff_percent
        CHECK (hp_buff_percent >= 0),
    CONSTRAINT chk_consumables_mana_buff_percent
        CHECK (mana_buff_percent >= 0),
    CONSTRAINT chk_consumables_attack_buff_percent
        CHECK (attack_buff_percent >= 0),
    CONSTRAINT chk_consumables_attack_speed_buff_percent
        CHECK (attack_speed_buff_percent >= 0),
    CONSTRAINT chk_consumables_defense_buff_percent
        CHECK (defense_buff_percent >= 0),
    CONSTRAINT chk_consumables_speed_buff_percent
        CHECK (speed_buff_percent >= 0),
    CONSTRAINT chk_consumables_critical_rate_buff_percent
        CHECK (critical_rate_buff_percent >= 0),
    CONSTRAINT chk_consumables_critical_damage_buff_percent
        CHECK (critical_damage_buff_percent >= 0),
    CONSTRAINT chk_consumables_duration_seconds
        CHECK (duration_seconds >= 0)
);

-- ============================================================================
-- Player items table
-- ============================================================================
-- Vật phẩm trong túi nhân vật; mỗi item gộp stack theo số lượng.
CREATE TABLE IF NOT EXISTS player_items (
    id                  UUID PRIMARY KEY,
    player_character_id UUID        NOT NULL,
    item_id             UUID        NOT NULL,
    quantity            INTEGER     NOT NULL DEFAULT 1,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_items_player_character_id
        FOREIGN KEY (player_character_id) REFERENCES player_characters (id) ON DELETE CASCADE,
    CONSTRAINT fk_player_items_item_id
        FOREIGN KEY (item_id) REFERENCES items (id),
    CONSTRAINT uq_player_items_player_character_id_item_id
        UNIQUE (player_character_id, item_id),
    CONSTRAINT chk_player_items_quantity
        CHECK (quantity > 0)
);

CREATE INDEX IF NOT EXISTS idx_player_items_item_id
    ON player_items (item_id);

-- ============================================================================
-- Player weapons table
-- ============================================================================
-- Phân nhánh của player_items cho item thuộc loại WEAPON; is_equipped đánh dấu
-- vũ khí đang mặc (mỗi nhân vật tối đa 1 vũ khí đang mặc, validate ở tầng app).
CREATE TABLE IF NOT EXISTS player_weapons (
    id             UUID PRIMARY KEY,
    player_item_id UUID        NOT NULL,
    is_equipped    BOOLEAN     NOT NULL DEFAULT FALSE,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_weapons_player_item_id
        FOREIGN KEY (player_item_id) REFERENCES player_items (id) ON DELETE CASCADE,
    CONSTRAINT uq_player_weapons_player_item_id UNIQUE (player_item_id)
);

-- ============================================================================
-- Player armors table
-- ============================================================================
-- Phân nhánh của player_items cho item thuộc loại ARMOR; is_equipped đánh dấu
-- giáp đang mặc (mỗi nhân vật tối đa 1 giáp đang mặc, validate ở tầng app).
CREATE TABLE IF NOT EXISTS player_armors (
    id             UUID PRIMARY KEY,
    player_item_id UUID        NOT NULL,
    is_equipped    BOOLEAN     NOT NULL DEFAULT FALSE,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_armors_player_item_id
        FOREIGN KEY (player_item_id) REFERENCES player_items (id) ON DELETE CASCADE,
    CONSTRAINT uq_player_armors_player_item_id UNIQUE (player_item_id)
);

-- ============================================================================
-- Player consumables table
-- ============================================================================
-- Phân nhánh của player_items cho item thuộc loại CONSUMABLE; số lượng dùng
-- chung từ player_items, bảng này chỉ xác nhận item là consumable.
CREATE TABLE IF NOT EXISTS player_consumables (
    id             UUID PRIMARY KEY,
    player_item_id UUID        NOT NULL,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_consumables_player_item_id
        FOREIGN KEY (player_item_id) REFERENCES player_items (id) ON DELETE CASCADE,
    CONSTRAINT uq_player_consumables_player_item_id UNIQUE (player_item_id)
);

-- ============================================================================
-- Crafting recipes table
-- ============================================================================
-- Công thức chế tạo. Nguyên liệu nằm ở recipe_items.
CREATE TABLE IF NOT EXISTS crafting_recipes (
    id              UUID PRIMARY KEY,
    name            VARCHAR(100) NOT NULL,
    result_item_id  UUID         NOT NULL,
    result_quantity INTEGER      NOT NULL DEFAULT 1,
    gold_cost       INTEGER      NOT NULL DEFAULT 0,
    description     TEXT,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_crafting_recipes_result_item_id
        FOREIGN KEY (result_item_id) REFERENCES items (id),
    CONSTRAINT uq_crafting_recipes_name UNIQUE (name),
    CONSTRAINT chk_crafting_recipes_name_len
        CHECK (char_length(name) >= 1),
    CONSTRAINT chk_crafting_recipes_result_quantity
        CHECK (result_quantity > 0),
    CONSTRAINT chk_crafting_recipes_gold_cost
        CHECK (gold_cost >= 0)
);

CREATE INDEX IF NOT EXISTS idx_crafting_recipes_result_item_id
    ON crafting_recipes (result_item_id);

-- ============================================================================
-- Recipe items table
-- ============================================================================
-- Nguyên liệu cần cho một công thức chế tạo.
CREATE TABLE IF NOT EXISTS recipe_items (
    id                 UUID PRIMARY KEY,
    crafting_recipe_id UUID        NOT NULL,
    item_id            UUID        NOT NULL,
    quantity           INTEGER     NOT NULL,
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_recipe_items_crafting_recipe_id
        FOREIGN KEY (crafting_recipe_id) REFERENCES crafting_recipes (id) ON DELETE CASCADE,
    CONSTRAINT fk_recipe_items_item_id
        FOREIGN KEY (item_id) REFERENCES items (id),
    CONSTRAINT uq_recipe_items_crafting_recipe_id_item_id
        UNIQUE (crafting_recipe_id, item_id),
    CONSTRAINT chk_recipe_items_quantity
        CHECK (quantity > 0)
);

CREATE INDEX IF NOT EXISTS idx_recipe_items_item_id
    ON recipe_items (item_id);

-- ============================================================================
-- Enemy drops table
-- ============================================================================
-- Bảng drop dùng chung cho MOB/ELITE/BOSS (phân loại qua enemies.enemy_type).
-- Mỗi enemy có tối đa 1 dòng cấu hình phần thưởng cố định khi chết: vàng và EXP.
-- Các item rơi kèm (có xác suất) nằm ở enemy_drop_items.
CREATE TABLE IF NOT EXISTS enemy_drops (
    id          UUID PRIMARY KEY,
    enemy_id    UUID        NOT NULL,
    gold_amount INTEGER     NOT NULL DEFAULT 0,
    exp_amount  INTEGER     NOT NULL DEFAULT 0,
    created_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_enemy_drops_enemy_id
        FOREIGN KEY (enemy_id) REFERENCES enemies (id) ON DELETE CASCADE,
    CONSTRAINT uq_enemy_drops_enemy_id UNIQUE (enemy_id),
    CONSTRAINT chk_enemy_drops_gold_amount
        CHECK (gold_amount >= 0),
    CONSTRAINT chk_enemy_drops_exp_amount
        CHECK (exp_amount >= 0)
);

-- ============================================================================
-- Enemy drop items table
-- ============================================================================
-- Danh sách item có thể rơi của một enemy_drops; số lượng cố định, xác suất
-- rơi tính theo phần trăm (0..100).
CREATE TABLE IF NOT EXISTS enemy_drop_items (
    id            UUID PRIMARY KEY,
    enemy_drop_id UUID         NOT NULL,
    item_id       UUID         NOT NULL,
    drop_chance   NUMERIC(5,2) NOT NULL DEFAULT 100,
    quantity      INTEGER      NOT NULL DEFAULT 1,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_enemy_drop_items_enemy_drop_id
        FOREIGN KEY (enemy_drop_id) REFERENCES enemy_drops (id) ON DELETE CASCADE,
    CONSTRAINT fk_enemy_drop_items_item_id
        FOREIGN KEY (item_id) REFERENCES items (id),
    CONSTRAINT uq_enemy_drop_items_enemy_drop_id_item_id
        UNIQUE (enemy_drop_id, item_id),
    CONSTRAINT chk_enemy_drop_items_drop_chance
        CHECK (drop_chance BETWEEN 0 AND 100),
    CONSTRAINT chk_enemy_drop_items_quantity
        CHECK (quantity > 0)
);

CREATE INDEX IF NOT EXISTS idx_enemy_drop_items_item_id
    ON enemy_drop_items (item_id);

-- ============================================================================
-- Quests table
-- ============================================================================
-- Catalog nhiệm vụ (Main/Side/Hidden). Thưởng EXP/Vàng lưu trực tiếp; thưởng
-- item nằm ở quest_rewards.
CREATE TABLE IF NOT EXISTS quests (
    id            UUID PRIMARY KEY,
    name          VARCHAR(150) NOT NULL,
    description   TEXT,
    quest_type    VARCHAR(20)  NOT NULL,
    npc_giver_id  UUID,
    exp_reward    INTEGER      NOT NULL DEFAULT 0,
    gold_reward   INTEGER      NOT NULL DEFAULT 0,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT uq_quests_name UNIQUE (name),
    CONSTRAINT fk_quests_npc_giver_id
        FOREIGN KEY (npc_giver_id) REFERENCES npcs (id),
    CONSTRAINT chk_quests_name_len
        CHECK (char_length(name) >= 1),
    CONSTRAINT chk_quests_quest_type
        CHECK (quest_type IN ('MAIN', 'SIDE', 'COOP')),
    CONSTRAINT chk_quests_exp_reward
        CHECK (exp_reward >= 0),
    CONSTRAINT chk_quests_gold_reward
        CHECK (gold_reward >= 0)
);

-- ============================================================================
-- Quest objectives table
-- ============================================================================
-- Mục tiêu của quest. Mỗi dòng là 1 mục tiêu; nếu quest yêu cầu nhiều loại
-- quái/item khác nhau thì tạo nhiều dòng. Các cột target có thể NULL.
CREATE TABLE IF NOT EXISTS quest_objectives (
    id               UUID PRIMARY KEY,
    quest_id         UUID         NOT NULL,
    description      TEXT,
    target_quantity  INTEGER      NOT NULL DEFAULT 1,
    target_item_id   UUID,
    target_enemy_id  UUID,
    target_npc_id    UUID,
    target_scene_id  UUID,
    sort_order       SMALLINT     NOT NULL DEFAULT 1,
    created_at       TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at       TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_quest_objectives_quest_id
        FOREIGN KEY (quest_id) REFERENCES quests (id) ON DELETE CASCADE,
    CONSTRAINT fk_quest_objectives_target_item_id
        FOREIGN KEY (target_item_id) REFERENCES items (id),
    CONSTRAINT fk_quest_objectives_target_enemy_id
        FOREIGN KEY (target_enemy_id) REFERENCES enemies (id),
    CONSTRAINT fk_quest_objectives_target_npc_id
        FOREIGN KEY (target_npc_id) REFERENCES npcs (id),
    CONSTRAINT fk_quest_objectives_target_scene_id
        FOREIGN KEY (target_scene_id) REFERENCES scenes (id),
    CONSTRAINT chk_quest_objectives_target_quantity
        CHECK (target_quantity > 0),
    CONSTRAINT chk_quest_objectives_sort_order
        CHECK (sort_order >= 1)
);

CREATE INDEX IF NOT EXISTS idx_quest_objectives_quest_id
    ON quest_objectives (quest_id);

-- ============================================================================
-- Quest rewards table
-- ============================================================================
-- Phần thưởng item của quest; EXP/Vàng lưu trực tiếp ở bảng quests.
CREATE TABLE IF NOT EXISTS quest_rewards (
    id         UUID PRIMARY KEY,
    quest_id   UUID        NOT NULL,
    item_id    UUID        NOT NULL,
    quantity   INTEGER     NOT NULL DEFAULT 1,
    created_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_quest_rewards_quest_id
        FOREIGN KEY (quest_id) REFERENCES quests (id) ON DELETE CASCADE,
    CONSTRAINT fk_quest_rewards_item_id
        FOREIGN KEY (item_id) REFERENCES items (id),
    CONSTRAINT uq_quest_rewards_quest_id_item_id
        UNIQUE (quest_id, item_id),
    CONSTRAINT chk_quest_rewards_quantity
        CHECK (quantity > 0)
);

CREATE INDEX IF NOT EXISTS idx_quest_rewards_item_id
    ON quest_rewards (item_id);

-- ============================================================================
-- Player quests table
-- ============================================================================
-- Quest người chơi đã nhận theo save_slot (schema mới); tạo record khi nhận quest.
CREATE TABLE IF NOT EXISTS player_quests (
    id           UUID PRIMARY KEY,
    save_slot_id UUID        NOT NULL,
    quest_id     UUID        NOT NULL,
    status       VARCHAR(20) NOT NULL DEFAULT 'IN_PROGRESS',
    is_pinned    BOOLEAN     NOT NULL DEFAULT FALSE,
    completed_at TIMESTAMPTZ,
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_quests_save_slot_id
        FOREIGN KEY (save_slot_id) REFERENCES save_slot (id) ON DELETE CASCADE,
    CONSTRAINT fk_player_quests_quest_id
        FOREIGN KEY (quest_id) REFERENCES quests (id) ON DELETE CASCADE,
    CONSTRAINT uq_player_quests_save_slot_id_quest_id
        UNIQUE (save_slot_id, quest_id),
    CONSTRAINT chk_player_quests_status
        CHECK (status IN ('LOCKED', 'IN_PROGRESS', 'COMPLETED'))
);

CREATE INDEX IF NOT EXISTS idx_player_quests_quest_id
    ON player_quests (quest_id);

-- ============================================================================
-- Player quest objectives table
-- ============================================================================
-- Tiến trình từng mục tiêu của quest đã nhận; 1 dòng tương ứng 1 objective.
CREATE TABLE IF NOT EXISTS player_quest_objectives (
    id                   UUID PRIMARY KEY,
    player_quest_id      UUID        NOT NULL,
    quest_objective_id   UUID        NOT NULL,
    current_quantity     INTEGER     NOT NULL DEFAULT 0,
    is_completed         BOOLEAN     NOT NULL DEFAULT FALSE,
    completed_at         TIMESTAMPTZ,
    created_at           TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at           TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_player_quest_objectives_player_quest_id
        FOREIGN KEY (player_quest_id) REFERENCES player_quests (id) ON DELETE CASCADE,
    CONSTRAINT fk_player_quest_objectives_quest_objective_id
        FOREIGN KEY (quest_objective_id) REFERENCES quest_objectives (id) ON DELETE CASCADE,
    CONSTRAINT uq_player_quest_objectives_player_quest_id_objective_id
        UNIQUE (player_quest_id, quest_objective_id),
    CONSTRAINT chk_player_quest_objectives_current_quantity
        CHECK (current_quantity >= 0)
);

CREATE INDEX IF NOT EXISTS idx_player_quest_objectives_quest_objective_id
    ON player_quest_objectives (quest_objective_id);

-- ============================================================================
-- Game versions table
-- ============================================================================
-- Phiên bản game phát hành cho web portal/download.
CREATE TABLE IF NOT EXISTS game_versions (
    id            UUID PRIMARY KEY,
    version       VARCHAR(50)  NOT NULL,
    release_notes TEXT,
    released_at   TIMESTAMPTZ,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT uq_game_versions_version UNIQUE (version),
    CONSTRAINT chk_game_versions_version_len
        CHECK (char_length(version) >= 1)
);

-- ============================================================================
-- News table
-- ============================================================================
-- Bài viết/thông báo trên web portal.
CREATE TABLE IF NOT EXISTS news (
    id              UUID PRIMARY KEY,
    game_version_id UUID,
    author_id       UUID,
    title           VARCHAR(200) NOT NULL,
    content         TEXT         NOT NULL,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_news_game_version_id
        FOREIGN KEY (game_version_id) REFERENCES game_versions (id),
    CONSTRAINT fk_news_author_id
        FOREIGN KEY (author_id) REFERENCES users (id),
    CONSTRAINT chk_news_title_len
        CHECK (char_length(title) >= 1)
);

CREATE INDEX IF NOT EXISTS idx_news_game_version_id
    ON news (game_version_id);

CREATE INDEX IF NOT EXISTS idx_news_author_id
    ON news (author_id);

-- ============================================================================
-- Guides table
-- ============================================================================
-- Bài hướng dẫn trên web portal.
CREATE TABLE IF NOT EXISTS guides (
    id         UUID PRIMARY KEY,
    author_id  UUID,
    title      VARCHAR(200) NOT NULL,
    content    TEXT         NOT NULL,
    created_at TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_guides_author_id
        FOREIGN KEY (author_id) REFERENCES users (id),
    CONSTRAINT chk_guides_title_len
        CHECK (char_length(title) >= 1)
);

CREATE INDEX IF NOT EXISTS idx_guides_author_id
    ON guides (author_id);

-- ============================================================================
-- Activity logs table
-- ============================================================================
-- Nhật ký hành động admin/portal để audit.
CREATE TABLE IF NOT EXISTS activity_logs (
    id          UUID PRIMARY KEY,
    user_id     UUID,
    action      VARCHAR(100) NOT NULL,
    entity_type VARCHAR(100),
    entity_id   UUID,
    description TEXT,
    metadata    JSONB        NOT NULL DEFAULT '{}'::jsonb,
    created_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_activity_logs_user_id
        FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE SET NULL,
    CONSTRAINT chk_activity_logs_action_len
        CHECK (char_length(action) >= 1)
);

CREATE INDEX IF NOT EXISTS idx_activity_logs_user_id
    ON activity_logs (user_id);

CREATE INDEX IF NOT EXISTS idx_activity_logs_created_at
    ON activity_logs (created_at);
