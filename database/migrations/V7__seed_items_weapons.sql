-- Seed vũ khí (items + weapons) từ GDD.

INSERT INTO items (id, name, category, description, buy_price, sell_price, is_sellable, is_npc_sellable)
VALUES
    ('30000000-0000-0000-0000-000000000001', 'Kiếm Sắt Lính Mới', 'WEAPON', 'Vũ khí khởi đầu của Warrior.', 100, 30, TRUE, TRUE),
    ('30000000-0000-0000-0000-000000000002', 'Kỷ Băng Hà', 'WEAPON', 'Vũ khí trấn phái của Warrior. Nội tại Sương Giá Buốt Giá.', 0, 1200, TRUE, FALSE),
    ('30000000-0000-0000-0000-000000000003', 'Cung Thợ Săn', 'WEAPON', 'Vũ khí khởi đầu của Archer.', 100, 30, TRUE, TRUE),
    ('30000000-0000-0000-0000-000000000004', 'Cung Hỏa Diệm', 'WEAPON', 'Vũ khí trấn phái của Archer. Nội tại Lửa Vĩnh Cửu.', 0, 1200, TRUE, FALSE),
    ('30000000-0000-0000-0000-000000000005', 'Trượng Học Viện', 'WEAPON', 'Vũ khí khởi đầu của Mage.', 100, 30, TRUE, TRUE),
    ('30000000-0000-0000-0000-000000000006', 'Trượng Quyền Lực Biển Cả', 'WEAPON', 'Vũ khí trấn phái của Mage. Nội tại Mắt Bão.', 0, 1200, TRUE, FALSE)
ON CONFLICT (id) DO NOTHING;

INSERT INTO weapons (
    id, item_id, rarity, required_level,
    attack_bonus, attack_speed_bonus, attack_range,
    critical_rate_bonus, critical_damage_bonus,
    mana_bonus, mana_regen_bonus, passive_effect
)
VALUES
    ('31000000-0000-0000-0000-000000000001', '30000000-0000-0000-0000-000000000001', 'COMMON', 1, 10, 0, 0, 0, 0, 0, 0, 'Vũ khí khởi đầu hệ Vật lý.'),
    ('31000000-0000-0000-0000-000000000002', '30000000-0000-0000-0000-000000000002', 'LEGENDARY', 30, 45, 0, 0, 10.00, 0, 0, 0, 'Nội tại [Sương Giá Buốt Giá]: tăng 20% sát thương lên mục tiêu đang bị Làm chậm/Đóng băng; đòn chí mạng tạo nổ băng AoE bán kính 2.0 units gây 50% Total ATK sát thương Vật lý + Slow 20% trong 2s (CD nội tại 1.5s).'),
    ('31000000-0000-0000-0000-000000000003', '30000000-0000-0000-0000-000000000003', 'COMMON', 1, 15, 0, 0, 0, 0, 0, 0, 'Vũ khí khởi đầu hệ Vật lý.'),
    ('31000000-0000-0000-0000-000000000004', '30000000-0000-0000-0000-000000000004', 'LEGENDARY', 30, 52, 0, 0, 0, 35.00, 0, 0, 'Nội tại [Lửa Vĩnh Cửu]: tăng 25% sát thương đòn bắn thường và gắn hiệu ứng Thiêu đốt (15% Total ATK sát thương Hỏa/giây trong 3s).'),
    ('31000000-0000-0000-0000-000000000005', '30000000-0000-0000-0000-000000000005', 'COMMON', 1, 18, 0, 0, 0, 0, 30, 0, 'Vũ khí khởi đầu Pháp sư.'),
    ('31000000-0000-0000-0000-000000000006', '30000000-0000-0000-0000-000000000006', 'LEGENDARY', 30, 60, 0, 0, 0, 0, 80, 2.00, 'Nội tại [Mắt Bão]: giảm 30% thời gian hồi chiêu và giảm 15% tiêu hao Mana toàn bộ kỹ năng.')
ON CONFLICT (id) DO NOTHING;
