-- Bỏ cột image_url dư thừa ở bảng con của items.
-- Ảnh vật phẩm dùng chung tại items.image_url; các bảng 1-1 weapons/armors/consumables không cần cột riêng.

ALTER TABLE weapons
    DROP COLUMN image_url;

ALTER TABLE armors
    DROP COLUMN image_url;

ALTER TABLE consumables
    DROP COLUMN image_url;
