-- ============================================================================
-- Online Game - Minimal Users Table for Auth / Login (PostgreSQL + .NET)
-- ============================================================================

CREATE TABLE IF NOT EXISTS users (
    id            UUID PRIMARY KEY,
    username      VARCHAR(32)  NOT NULL,
    email         VARCHAR(255) NOT NULL,
    password_hash TEXT         NOT NULL,
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,
    last_login_at TIMESTAMPTZ,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),

    CONSTRAINT chk_users_username_len CHECK (char_length(username) >= 3)
);

-- Unique index không phân biệt hoa/thường để chặn trùng email tài khoản
CREATE UNIQUE INDEX IF NOT EXISTS idx_users_email_lower_unique
    ON users (LOWER(email));

-- Partial index lọc nhanh tài khoản đang active
CREATE INDEX IF NOT EXISTS idx_users_active_id
    ON users (id)
    WHERE is_active = TRUE;