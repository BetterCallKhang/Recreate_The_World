-- Thêm equipped_slot cho vật phẩm tiêu thụ đã trang bị.
-- NULL = không trang bị, 1/2 = slot tiêu thụ 1 hoặc 2.
-- Ràng buộc "mỗi nhân vật chỉ có 1 item cho mỗi slot" cần validate ở tầng app/transaction
-- vì player_consumables không lưu trực tiếp player_character_id.

ALTER TABLE player_consumables
    ADD COLUMN equipped_slot SMALLINT;

ALTER TABLE player_consumables
    ADD CONSTRAINT chk_player_consumables_equipped_slot
        CHECK (equipped_slot IS NULL OR equipped_slot IN (1, 2));
