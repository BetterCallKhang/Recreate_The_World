-- Seed vật phẩm loại MATERIAL/QUEST_ITEM từ GDD.

INSERT INTO items (id, name, category, description, buy_price, sell_price, is_sellable, is_npc_sellable)
VALUES
    -- Thảo dược & thực vật
    ('10000000-0000-0000-0000-000000000001', 'Cỏ Hồi Máu', 'MATERIAL', 'Thảo dược hồi phục, tái mọc ngoài ruộng Làng. Nguyên liệu luyện kim chế Thuốc Hồi Máu.', 0, 8, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000002', 'Nấm Ma Lực', 'MATERIAL', 'Nấm mọc ở rừng/hang. Nguyên liệu luyện kim chế Thuốc Hồi Mana.', 0, 16, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000003', 'Giọt Sương Thủy Tinh', 'MATERIAL', 'Dung môi luyện kim và rèn giáp. Bán tại cửa hàng Richer.', 40, 12, TRUE, TRUE),
    ('10000000-0000-0000-0000-000000000004', 'Hạt Sen Biển', 'MATERIAL', 'Nguyên liệu thu thập từ Mãng Xà Thủy Ngục (Ch2). Dùng cho công thức chế tạo.', 0, 60, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000005', 'Hoa Nhung Tuyết', 'MATERIAL', 'Nguyên liệu quý từ Boss Thượng Cổ Golem Băng (Ch3).', 0, 100, TRUE, FALSE),

    -- Khoáng thạch
    ('10000000-0000-0000-0000-000000000011', 'Quặng Sắt Thô', 'MATERIAL', 'Quặng rơi từ Cốt Sĩ/mỏ quặng. Dùng rèn vũ khí và giáp.', 0, 20, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000012', 'Quặng Thạch Anh', 'MATERIAL', 'Quặng rơi từ Pháp Sĩ Bóng Tối/mỏ quặng. Dùng rèn vũ khí trấn phái.', 0, 40, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000013', 'Quặng Titan', 'MATERIAL', 'Khoáng thạch quý rơi từ Golem Đá Cổ Đại (Ch3).', 0, 150, TRUE, FALSE),

    -- Nguyên liệu quái thường
    ('10000000-0000-0000-0000-000000000021', 'Tinh Chất Slime', 'MATERIAL', 'Rơi từ Slime Hỏa/Thủy/Băng. Nguyên liệu chế Thuốc Hồi Máu.', 0, 12, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000022', 'Dầu Viêm Ma', 'MATERIAL', 'Loot phụ từ quái hệ Hỏa.', 0, 12, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000023', 'Nhớt Thủy Quái', 'MATERIAL', 'Loot phụ từ quái hệ Thủy.', 0, 12, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000024', 'Tim Dơi Quỷ', 'MATERIAL', 'Rơi từ Dơi Ác Ma (Ch1). Nguyên liệu rèn giáp.', 0, 18, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000025', 'Giấy Ma Thuật', 'MATERIAL', 'Rơi từ Ác Ma Cấp Thấp (Ch1). Nguyên liệu rèn giáp.', 0, 28, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000026', 'Nanh Ác Ma', 'MATERIAL', 'Rơi từ Ác Ma Cấp Thấp (Ch1). Nguyên liệu rèn giáp.', 0, 28, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000027', 'Thạch Anh Tím', 'MATERIAL', 'Rơi từ Pháp Sĩ Bóng Tối (Ch1).', 0, 40, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000028', 'Sừng Ma Lang', 'MATERIAL', 'Rơi từ Sói Băng Giá (Ch3). Nguyên liệu rèn giáp.', 0, 35, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000029', 'Thịt Sói', 'MATERIAL', 'Rơi từ Sói Băng Giá (Ch3).', 0, 35, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000030', 'Mật Gấu Băng', 'MATERIAL', 'Rơi từ Gấu Tuyết Vùng Cao (Ch3).', 0, 65, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000031', 'Thịt Quái', 'MATERIAL', 'Loot phụ từ quái.', 0, 65, TRUE, FALSE),

    -- Đá nguyên tố / tinh thạch
    ('10000000-0000-0000-0000-000000000041', 'Đá Hỏa Tinh', 'MATERIAL', 'Đá nguyên tố Hỏa, rơi từ quái tinh anh/boss Chapter 1.', 0, 75, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000042', 'Đá Thủy Tinh', 'MATERIAL', 'Đá nguyên tố Thủy, rơi từ quái tinh anh/boss Chapter 2.', 0, 75, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000043', 'Đá Băng Tinh', 'MATERIAL', 'Đá nguyên tố Băng, rơi từ quái tinh anh/boss Chapter 3.', 0, 75, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000044', 'Tinh Thạch Golem', 'MATERIAL', 'Lõi năng lượng rơi từ Golem Đá Cổ Đại. Dùng rèn giáp.', 0, 220, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000045', 'Mảnh Thiên Thạch (Rune)', 'MATERIAL', 'Rơi từ quái tinh anh và hidden chest. Nguyên liệu chế thuốc và rèn giáp.', 0, 120, TRUE, FALSE),

    -- Boss / key items
    ('10000000-0000-0000-0000-000000000051', 'Ma Thạch Quyền Năng', 'MATERIAL', 'Nguyên liệu hiếm rơi từ boss chiến dịch. Dùng chế tạo vũ khí trấn phái và giáp cao cấp.', 0, 500, TRUE, FALSE),
    ('10000000-0000-0000-0000-000000000052', 'Viên Đá Rune (Hỏa)', 'QUEST_ITEM', 'Viên đá rune thu được sau khi đánh bại Boss Chapter 1.', 0, 0, FALSE, FALSE),
    ('10000000-0000-0000-0000-000000000053', 'Viên Đá Rune (Thủy)', 'QUEST_ITEM', 'Viên đá rune thu được sau khi đánh bại Boss Chapter 2.', 0, 0, FALSE, FALSE),
    ('10000000-0000-0000-0000-000000000054', 'Viên Đá Rune (Băng)', 'QUEST_ITEM', 'Viên đá rune thu được sau khi đánh bại Boss Chapter 3.', 0, 0, FALSE, FALSE)
ON CONFLICT (id) DO NOTHING;
