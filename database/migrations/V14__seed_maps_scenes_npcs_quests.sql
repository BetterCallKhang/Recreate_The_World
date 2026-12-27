-- Bổ sung seed master data cơ bản từ GDD (maps, scenes, npcs, quests).
-- Chỉ seed dữ liệu được nêu rõ trong GDD; không suy đoán chỉ số còn thiếu.

-- GDD có Hidden Quest (HQ) nên mở rộng quest_type.
ALTER TABLE quests DROP CONSTRAINT chk_quests_quest_type;
ALTER TABLE quests
    ADD CONSTRAINT chk_quests_quest_type
        CHECK (quest_type IN ('MAIN', 'SIDE', 'HIDDEN', 'COOP'));

-- Maps
INSERT INTO maps (id, code, name, description)
VALUES
    ('50000000-0000-0000-0000-000000000001', 'MAP_VILLAGE', 'Làng Tị Nạn', 'Khu vực an toàn, trung tâm dịch vụ và cốt truyện.'),
    ('50000000-0000-0000-0000-000000000002', 'MAP_CH1_VOLCANO', 'Chapter 1 - Hang Núi Lửa', 'Khu vực Chapter 1 với chủ đề hỏa và hang núi lửa.'),
    ('50000000-0000-0000-0000-000000000003', 'MAP_CH2_SWAMP', 'Chapter 2 - Đầm Lầy Thủy Cung', 'Khu vực Chapter 2 với chủ đề thủy và đầm lầy.'),
    ('50000000-0000-0000-0000-000000000004', 'MAP_CH3_ICE_FOREST', 'Chapter 3 - Rừng Băng Giá', 'Khu vực Chapter 3 với chủ đề băng và rừng băng giá.')
ON CONFLICT (id) DO NOTHING;

-- Scenes (tối thiểu để gắn NPC; chi tiết scene gameplay bổ sung sau)
INSERT INTO scenes (id, code, map_id, name, description)
VALUES
    ('51000000-0000-0000-0000-000000000001', 'SCENE_VILLAGE_CENTER', '50000000-0000-0000-0000-000000000001', 'Làng Tị Nạn - Trung tâm', 'Khu trung tâm làng, nơi có NPC dịch vụ chính.'),
    ('51000000-0000-0000-0000-000000000002', 'SCENE_CH1_VOLCANO_MAIN', '50000000-0000-0000-0000-000000000002', 'Hang Núi Lửa - Khu chính', 'Scene khởi đầu cho khu vực Chapter 1.'),
    ('51000000-0000-0000-0000-000000000003', 'SCENE_CH2_SWAMP_MAIN', '50000000-0000-0000-0000-000000000003', 'Đầm Lầy Thủy Cung - Khu chính', 'Scene khởi đầu cho khu vực Chapter 2.'),
    ('51000000-0000-0000-0000-000000000004', 'SCENE_CH3_ICE_FOREST_MAIN', '50000000-0000-0000-0000-000000000004', 'Rừng Băng Giá - Khu chính', 'Scene khởi đầu cho khu vực Chapter 3.')
ON CONFLICT (id) DO NOTHING;

-- Major NPCs tại Làng Tị Nạn (GDD 9.1)
INSERT INTO npcs (id, code, scene_id, name, role, description, default_dialogue)
VALUES
    ('52000000-0000-0000-0000-000000000001', 'NPC_ELDER_KHUONG', '51000000-0000-0000-0000-000000000001', 'Khương Lão', 'Trưởng Làng', 'Dẫn dắt cốt truyện, giao/trả Main Quest và hướng dẫn tân thủ.', 'Hãy cẩn thận, bên ngoài thế giới còn nhiều điều mà ta chưa biết lắm.'),
    ('52000000-0000-0000-0000-000000000002', 'NPC_BLACKSMITH_BEN', '51000000-0000-0000-0000-000000000001', 'Bác Ben', 'Thợ Rèn', 'Chế tạo (Rèn) Vũ khí và Giáp cho 3 Class.', 'Sao, muốn rèn vũ khí à? Hahahaha, ông đây có thể giúp đấy!'),
    ('52000000-0000-0000-0000-000000000003', 'NPC_ALCHEMIST_IRIS', '51000000-0000-0000-0000-000000000001', 'Iris', 'Thợ hái thuốc & Giả kim', 'Quản lý Bàn Luyện Kim (chế tạo Thuốc & Dược phẩm), giao Side Quest thu thập thảo dược và thu mua thảo dược dư.', 'Nếu cháu nhặt được loại thảo dược nào lạ trong rừng, cứ mang lại đây cho cô nhé!'),
    ('52000000-0000-0000-0000-000000000004', 'NPC_MERCHANT_RICHER', '51000000-0000-0000-0000-000000000001', 'Richer', 'Thương nhân', 'Mua bán vật phẩm tiêu thụ, nguyên liệu cơ bản và thu mua chiến lợi phẩm (loot quái) lấy Gold.', 'Mua rẻ bán mắ… À, mua hàng định giá sẵn!')
ON CONFLICT (id) DO NOTHING;

-- Quests (GDD 9.2) - chỉ thông tin quest header, chưa seed objectives/rewards chi tiết.
INSERT INTO quests (id, code, name, description, quest_type, npc_giver_id, exp_reward, gold_reward)
VALUES
    ('53000000-0000-0000-0000-000000000001', 'QUEST_MQ_01', 'Bước chân vào Làng Tị Nạn', 'Nói chuyện với Khương Lão, Bác Ben và Iris để làm quen dịch vụ Làng.', 'MAIN', '52000000-0000-0000-0000-000000000001', 100, 50),
    ('53000000-0000-0000-0000-000000000002', 'QUEST_MQ_02', 'Khởi đầu của Người được chọn', 'Ra Đồng trống 1 & Rừng 1, hạ 5× Slime Hỏa và thu 3× Tinh Chất Slime.', 'MAIN', '52000000-0000-0000-0000-000000000002', 200, 100),
    ('53000000-0000-0000-0000-000000000003', 'QUEST_MQ_03', 'Tiến sâu vào Chân Núi', 'Vượt qua Rừng 2 → Rừng 3 → Chân núi, mở cổng vào Dungeon 1.', 'MAIN', '52000000-0000-0000-0000-000000000001', 350, 150),
    ('53000000-0000-0000-0000-000000000004', 'QUEST_MQ_04', 'Chân tướng Hang Núi Lửa', 'Vượt Dungeon 1 → Dungeon 4, đánh bại Boss Malakor và đoạt Viên Đá Rune (Hỏa).', 'MAIN', '52000000-0000-0000-0000-000000000001', 1000, 1500),
    ('53000000-0000-0000-0000-000000000005', 'QUEST_MQ_05', 'Vùng Nước Dâng', 'Khám phá Đầm Lầy Thủy Cung, tiêu diệt 1× Mãng Xà Thủy Ngục (Tinh Anh).', 'MAIN', '52000000-0000-0000-0000-000000000001', 1200, 600),
    ('53000000-0000-0000-0000-000000000006', 'QUEST_MQ_06', 'Cổ Long Biển Sâu', 'Đánh bại Boss Oceanus và thu hồi Viên Đá Rune (Thủy).', 'MAIN', '52000000-0000-0000-0000-000000000001', 2000, 2500),
    ('53000000-0000-0000-0000-000000000007', 'QUEST_MQ_07', 'Đỉnh Băng Vĩnh Cửu', 'Vượt qua Rừng Băng Giá, hạ 1× Golem Đá Cổ Đại để mở lối vào Đền Băng.', 'MAIN', '52000000-0000-0000-0000-000000000001', 2500, 1000),
    ('53000000-0000-0000-0000-000000000008', 'QUEST_MQ_08', 'Tái tạo Thế giới', 'Đánh bại Thượng Cổ Golem Băng, thu hồi Viên Đá Rune (Băng) và kích hoạt True Ending.', 'MAIN', '52000000-0000-0000-0000-000000000001', 0, 0),
    ('53000000-0000-0000-0000-000000000011', 'QUEST_SQ_01', 'Bài học Luyện Kim', 'Thu hoạch 4× Cỏ Hồi Máu ngoài ruộng Làng và chế 1× Thuốc Hồi Máu.', 'SIDE', '52000000-0000-0000-0000-000000000003', 150, 80),
    ('53000000-0000-0000-0000-000000000012', 'QUEST_SQ_02', 'Rèn Giáp Tân Binh', 'Thu thập 5× Quặng Sắt Thô và rèn Giáp Sắt Tân Binh tại lò rèn Bác Ben.', 'SIDE', '52000000-0000-0000-0000-000000000002', 250, 150),
    ('53000000-0000-0000-0000-000000000013', 'QUEST_SQ_03', 'Tuyến đường Ngoại Vi', 'Khám phá Ngoại vi rừng 1 → Rừng 4 → Rừng 5 và hạ 6× Dơi Ác Ma.', 'SIDE', '52000000-0000-0000-0000-000000000004', 300, 250),
    ('53000000-0000-0000-0000-000000000014', 'QUEST_SQ_04', 'Thảo dược Hiếm', 'Thu thập 4× Nấm Ma Lực và 2× Mảnh Thiên Thạch (Rune) chế Thuốc Hồi Mana.', 'SIDE', '52000000-0000-0000-0000-000000000003', 450, 300),
    ('53000000-0000-0000-0000-000000000015', 'QUEST_SQ_05', 'Thợ Săn Tinh Anh', 'Tiêu diệt 1× Yêu Tinh Lửa tại khu vực Hang Núi Lửa.', 'SIDE', '52000000-0000-0000-0000-000000000002', 600, 400),
    ('53000000-0000-0000-0000-000000000016', 'QUEST_SQ_06', 'Thương vụ Băng Giá', 'Thu thập 3× Sừng Ma Lang và 2× Mật Gấu Băng tại Chapter 3.', 'SIDE', '52000000-0000-0000-0000-000000000004', 1000, 800),
    ('53000000-0000-0000-0000-000000000021', 'QUEST_HQ_01', 'Bí mật Mê Cung Rừng', 'Khám phá nhánh phụ Rừng 6 → Dungeon 6, dọn sạch quái phòng ẩn.', 'HIDDEN', '52000000-0000-0000-0000-000000000001', 500, 400),
    ('53000000-0000-0000-0000-000000000022', 'QUEST_HQ_02', 'Kho Báu Bị Lãng Quên', 'Mở rương cổ tại cuối Dungeon 5 hoặc Dungeon 7.', 'HIDDEN', '52000000-0000-0000-0000-000000000001', 700, 0)
ON CONFLICT (id) DO NOTHING;
