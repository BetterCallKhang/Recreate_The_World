-- Seed 3 nhân vật mẫu mặc định theo GDD v2.0 (Warrior = Raito, Archer = Zakor, Mage = Yuui).
INSERT INTO characters (
    id, name, class_name, hp, mana, attack, attack_speed, defense, speed, critical_rate, critical_damage
)
VALUES
    ('11111111-1111-1111-1111-111111111111', 'Raito', 'Warrior', 200, 100, 15, 1.65, 150, 10, 10.00, 150.00),
    ('22222222-2222-2222-2222-222222222222', 'Zakor', 'Archer',  120, 120, 20, 1.50,  70,  9,  5.00, 150.00),
    ('33333333-3333-3333-3333-333333333333', 'Yuui',  'Mage',    100, 200, 25, 0.50,  60,  8,  0.00, 150.00)
ON CONFLICT (name) DO NOTHING;
