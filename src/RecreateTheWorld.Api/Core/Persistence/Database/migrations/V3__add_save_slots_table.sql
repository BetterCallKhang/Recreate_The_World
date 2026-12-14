-- Bảng lưu slot save game của người chơi.
-- Mỗi user tối đa 5 slot, mỗi slot đi kèm 1 character mẫu trong game.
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
