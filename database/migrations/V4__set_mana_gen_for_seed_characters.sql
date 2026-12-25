-- Cập nhật mana_gen cho các nhân vật seed ở V2.

UPDATE characters
SET mana_gen = 2,
    updated_at = NOW()
WHERE id IN (
    '11111111-1111-1111-1111-111111111111',
    '22222222-2222-2222-2222-222222222222',
    '33333333-3333-3333-3333-333333333333'
);
