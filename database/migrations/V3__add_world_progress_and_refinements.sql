-- Bổ sung schema: mở rộng nhân vật/map/scene/item/crafting, thêm world progress theo save_slot.

-- ============================================================================
-- Characters: bổ sung thông tin hiển thị và mana_gen
-- ============================================================================
ALTER TABLE characters
    ADD COLUMN IF NOT EXISTS description TEXT,
    ADD COLUMN IF NOT EXISTS image_url TEXT,
    ADD COLUMN IF NOT EXISTS mana_gen INTEGER NOT NULL DEFAULT 0;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'chk_characters_mana_gen'
    ) THEN
        ALTER TABLE characters
            ADD CONSTRAINT chk_characters_mana_gen CHECK (mana_gen >= 0);
    END IF;
END $$;

-- ============================================================================
-- Player saves: gắn owner user cho từng player_save (hỗ trợ co-op)
-- ============================================================================
ALTER TABLE player_saves
    ADD COLUMN IF NOT EXISTS user_id UUID;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'fk_player_saves_user_id'
    ) THEN
        ALTER TABLE player_saves
            ADD CONSTRAINT fk_player_saves_user_id
                FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE;
    END IF;
END $$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'uq_player_saves_save_slot_id_user_id'
    ) THEN
        ALTER TABLE player_saves
            ADD CONSTRAINT uq_player_saves_save_slot_id_user_id
                UNIQUE (save_slot_id, user_id);
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS idx_player_saves_user_id
    ON player_saves (user_id);

-- Nếu dữ liệu cũ đã tồn tại, cần backfill user_id trước khi bật NOT NULL.
DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'player_saves'
          AND column_name = 'user_id'
          AND is_nullable = 'YES'
    ) AND NOT EXISTS (
        SELECT 1 FROM player_saves WHERE user_id IS NULL
    ) THEN
        ALTER TABLE player_saves
            ALTER COLUMN user_id SET NOT NULL;
    END IF;
END $$;

-- ============================================================================
-- Maps / Scenes: bổ sung chapter, thứ tự, loại scene
-- ============================================================================
ALTER TABLE maps
    ADD COLUMN IF NOT EXISTS chapter_no SMALLINT,
    ADD COLUMN IF NOT EXISTS sort_order INTEGER NOT NULL DEFAULT 0;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'chk_maps_chapter_no'
    ) THEN
        ALTER TABLE maps
            ADD CONSTRAINT chk_maps_chapter_no
                CHECK (chapter_no IS NULL OR chapter_no >= 0);
    END IF;
END $$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'chk_maps_sort_order'
    ) THEN
        ALTER TABLE maps
            ADD CONSTRAINT chk_maps_sort_order
                CHECK (sort_order >= 0);
    END IF;
END $$;

ALTER TABLE scenes
    ADD COLUMN IF NOT EXISTS scene_type VARCHAR(30),
    ADD COLUMN IF NOT EXISTS sort_order INTEGER NOT NULL DEFAULT 0;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'chk_scenes_sort_order'
    ) THEN
        ALTER TABLE scenes
            ADD CONSTRAINT chk_scenes_sort_order
                CHECK (sort_order >= 0);
    END IF;
END $$;

-- ============================================================================
-- Items: NPC bán item
-- ============================================================================
ALTER TABLE items
    ADD COLUMN IF NOT EXISTS sold_by_npc_id UUID,
    ADD COLUMN IF NOT EXISTS is_npc_sellable BOOLEAN NOT NULL DEFAULT FALSE;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'fk_items_sold_by_npc_id'
    ) THEN
        ALTER TABLE items
            ADD CONSTRAINT fk_items_sold_by_npc_id
                FOREIGN KEY (sold_by_npc_id) REFERENCES npcs (id);
    END IF;
END $$;

-- ============================================================================
-- Crafting recipes: loại chế tạo
-- ============================================================================
ALTER TABLE crafting_recipes
    ADD COLUMN IF NOT EXISTS craft_type VARCHAR(20);

UPDATE crafting_recipes
SET craft_type = 'FORGE'
WHERE craft_type IS NULL;

DO $$
BEGIN
    IF EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'crafting_recipes'
          AND column_name = 'craft_type'
          AND is_nullable = 'YES'
    ) THEN
        ALTER TABLE crafting_recipes
            ALTER COLUMN craft_type SET NOT NULL;
    END IF;
END $$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint WHERE conname = 'chk_crafting_recipes_craft_type'
    ) THEN
        ALTER TABLE crafting_recipes
            ADD CONSTRAINT chk_crafting_recipes_craft_type
                CHECK (craft_type IN ('FORGE', 'ALCHEMY'));
    END IF;
END $$;

-- ============================================================================
-- Quests: bổ sung type HIDDEN/COOP
-- ============================================================================
ALTER TABLE quests
    DROP CONSTRAINT IF EXISTS chk_quests_quest_type;

ALTER TABLE quests
    ADD CONSTRAINT chk_quests_quest_type
        CHECK (quest_type IN ('MAIN', 'SIDE', 'HIDDEN', 'COOP'));

-- ============================================================================
-- Portal master table
-- ============================================================================
CREATE TABLE IF NOT EXISTS portal (
    id              UUID PRIMARY KEY,
    code            VARCHAR(100) NOT NULL,
    name            VARCHAR(100) NOT NULL,
    from_scene_id   UUID         NOT NULL,
    to_scene_id     UUID         NOT NULL,
    to_position_x   REAL,
    to_position_y   REAL,
    description     TEXT,
    sort_order      INTEGER      NOT NULL DEFAULT 0,
    is_active       BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ  NOT NULL DEFAULT NOW(),

    CONSTRAINT uq_portal_code UNIQUE (code),
    CONSTRAINT fk_portal_from_scene_id
        FOREIGN KEY (from_scene_id) REFERENCES scenes (id),
    CONSTRAINT fk_portal_to_scene_id
        FOREIGN KEY (to_scene_id) REFERENCES scenes (id),
    CONSTRAINT chk_portal_code_len
        CHECK (char_length(code) >= 1),
    CONSTRAINT chk_portal_name_len
        CHECK (char_length(name) >= 1),
    CONSTRAINT chk_portal_sort_order
        CHECK (sort_order >= 0)
);

CREATE INDEX IF NOT EXISTS idx_portal_from_scene_id
    ON portal (from_scene_id);

CREATE INDEX IF NOT EXISTS idx_portal_to_scene_id
    ON portal (to_scene_id);

-- ============================================================================
-- Save slot world progress
-- ============================================================================
CREATE TABLE IF NOT EXISTS world_chapter_progress (
    id                UUID PRIMARY KEY,
    save_slot_id      UUID        NOT NULL,
    map_id            UUID        NOT NULL,
    boss_enemy_id     UUID,
    boss_defeated_at  TIMESTAMPTZ,
    rune_item_id      UUID,
    rune_collected_at TIMESTAMPTZ,
    created_at        TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at        TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_world_chapter_progress_save_slot_id
        FOREIGN KEY (save_slot_id) REFERENCES save_slot (id) ON DELETE CASCADE,
    CONSTRAINT fk_world_chapter_progress_map_id
        FOREIGN KEY (map_id) REFERENCES maps (id),
    CONSTRAINT fk_world_chapter_progress_boss_enemy_id
        FOREIGN KEY (boss_enemy_id) REFERENCES enemies (id),
    CONSTRAINT fk_world_chapter_progress_rune_item_id
        FOREIGN KEY (rune_item_id) REFERENCES items (id),
    CONSTRAINT uq_world_chapter_progress_save_slot_id_map_id
        UNIQUE (save_slot_id, map_id)
);

CREATE INDEX IF NOT EXISTS idx_world_chapter_progress_map_id
    ON world_chapter_progress (map_id);

CREATE INDEX IF NOT EXISTS idx_world_chapter_progress_boss_enemy_id
    ON world_chapter_progress (boss_enemy_id);

CREATE INDEX IF NOT EXISTS idx_world_chapter_progress_rune_item_id
    ON world_chapter_progress (rune_item_id);

CREATE TABLE IF NOT EXISTS world_portal_unlock (
    id           UUID PRIMARY KEY,
    save_slot_id UUID        NOT NULL,
    portal_id    UUID        NOT NULL,
    unlocked_at  TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    created_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT fk_world_portal_unlock_save_slot_id
        FOREIGN KEY (save_slot_id) REFERENCES save_slot (id) ON DELETE CASCADE,
    CONSTRAINT fk_world_portal_unlock_portal_id
        FOREIGN KEY (portal_id) REFERENCES portal (id),
    CONSTRAINT uq_world_portal_unlock_save_slot_id_portal_id
        UNIQUE (save_slot_id, portal_id)
);

CREATE INDEX IF NOT EXISTS idx_world_portal_unlock_portal_id
    ON world_portal_unlock (portal_id);

