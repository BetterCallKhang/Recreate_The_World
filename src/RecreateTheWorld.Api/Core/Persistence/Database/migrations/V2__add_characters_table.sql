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

    CONSTRAINT uq_characters_name UNIQUE (name),
    CONSTRAINT chk_characters_name_len CHECK (char_length(name) >= 1),
    CONSTRAINT chk_characters_class_name_len CHECK (char_length(class_name) >= 1),
    CONSTRAINT chk_characters_hp CHECK (hp >= 0),
    CONSTRAINT chk_characters_mana CHECK (mana >= 0),
    CONSTRAINT chk_characters_attack CHECK (attack >= 0),
    CONSTRAINT chk_characters_attack_speed CHECK (attack_speed > 0),
    CONSTRAINT chk_characters_defense CHECK (defense >= 0),
    CONSTRAINT chk_characters_speed CHECK (speed >= 0),
    CONSTRAINT chk_characters_critical_rate CHECK (critical_rate >= 0 AND critical_rate <= 100),
    CONSTRAINT chk_characters_critical_damage CHECK (critical_damage >= 0)
);
