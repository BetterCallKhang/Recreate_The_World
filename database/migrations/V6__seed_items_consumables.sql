-- Seed vật phẩm loại CONSUMABLE từ GDD.

INSERT INTO items (id, name, category, description, buy_price, sell_price, is_sellable, is_npc_sellable)
VALUES
    ('20000000-0000-0000-0000-000000000001', 'Thuốc Hồi Máu', 'CONSUMABLE', 'Hồi lập tức 200 HP.', 80, 25, TRUE, TRUE),
    ('20000000-0000-0000-0000-000000000002', 'Thuốc Hồi Mana', 'CONSUMABLE', 'Hồi lập tức 100 Mana.', 90, 30, TRUE, TRUE),
    ('20000000-0000-0000-0000-000000000003', 'Thuốc Vệ Sĩ', 'CONSUMABLE', 'Tăng 30% phòng thủ trong 60 giây.', 180, 60, TRUE, TRUE),
    ('20000000-0000-0000-0000-000000000004', 'Dược Thủy Tái Sinh', 'CONSUMABLE', 'Hồi 100% HP và Mana, xóa toàn bộ trạng thái bất lợi. Chỉ chế tại Iris hoặc nhận từ quest.', 0, 300, TRUE, FALSE)
ON CONFLICT (id) DO NOTHING;

INSERT INTO consumables (
    id, item_id,
    hp_restore, mana_restore,
    hp_restore_percent, mana_restore_percent,
    hp_buff_percent, mana_buff_percent,
    attack_buff_percent, attack_speed_buff_percent,
    defense_buff_percent, speed_buff_percent,
    critical_rate_buff_percent, critical_damage_buff_percent,
    duration_seconds, effect_description
)
VALUES
    (
        '21000000-0000-0000-0000-000000000001', '20000000-0000-0000-0000-000000000001',
        200, 0,
        0, 0,
        0, 0,
        0, 0,
        0, 0,
        0, 0,
        0, 'Hồi lập tức 200 HP.'
    ),
    (
        '21000000-0000-0000-0000-000000000002', '20000000-0000-0000-0000-000000000002',
        0, 100,
        0, 0,
        0, 0,
        0, 0,
        0, 0,
        0, 0,
        0, 'Hồi lập tức 100 Mana.'
    ),
    (
        '21000000-0000-0000-0000-000000000003', '20000000-0000-0000-0000-000000000003',
        0, 0,
        0, 0,
        0, 0,
        0, 0,
        30, 0,
        0, 0,
        60, 'Tăng +30% Defense trong 60 giây.'
    ),
    (
        '21000000-0000-0000-0000-000000000004', '20000000-0000-0000-0000-000000000004',
        0, 0,
        100, 100,
        0, 0,
        0, 0,
        0, 0,
        0, 0,
        0, 'Hồi 100% HP và Mana, xóa toàn bộ trạng thái bất lợi.'
    )
ON CONFLICT (id) DO NOTHING;
