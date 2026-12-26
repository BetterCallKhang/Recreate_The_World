using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using UnityEngine;

namespace Game.UI.CharacterSelection
{
    // ScriptableObject cấu hình tĩnh cho nhân vật trên UI chọn Class (chỉ đọc, không ghi ngược runtime).
    [CreateAssetMenu(fileName = "SO_CharacterStats", menuName = "Game/Character Stats")]
    public sealed class CharacterStatsConfig : ScriptableObject
    {
        [Header("Định danh & Hiển thị")]
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _characterName;

        [SerializeField, TextArea(2, 4)]
        private string _description;

        [SerializeField]
        private Sprite _icon;

        [SerializeField]
        private Sprite _characterSprite;

        [Header("Vai trò & Vũ khí")]
        [SerializeField]
        private CharacterClass _characterClass;

        [SerializeField]
        private WeaponType _weaponType;

        [SerializeField]
        private DamageCategory _damageCategory;

        [Header("Chỉ số cơ bản (Level 1)")]
        [SerializeField, Min(0f)]
        private float _hp = 200f;

        [SerializeField, Min(0f)]
        private float _mana = 100f;

        [SerializeField, Min(0f)]
        private float _attack = 15f;

        [SerializeField, Min(0f)]
        private float _defense = 150f;

        [SerializeField, Min(0f)]
        private float _moveSpeed = 10f;

        [SerializeField, Min(0.01f)]
        private float _attackSpeed = 1.65f;

        [SerializeField, Range(0f, 1f)]
        private float _criticalRate = 0.10f;

        [SerializeField, Min(1f)]
        private float _criticalDamage = 1.50f;

        [Header("Skill Icons")]
        [SerializeField]
        private Sprite[] _skillIcons;

        public Sprite[] SkillIcons => _skillIcons;

        public string Id => _id;
        public string CharacterName => _characterName;
        public string Description => _description;
        public Sprite Icon => _icon;
        public Sprite CharacterSprite => _characterSprite;
        public CharacterClass CharacterClass => _characterClass;
        public WeaponType WeaponType => _weaponType;
        public DamageCategory DamageCategory => _damageCategory;
        public float Hp => _hp;
        public float Mana => _mana;
        public float Attack => _attack;
        public float Defense => _defense;
        public float MoveSpeed => _moveSpeed;
        public float AttackSpeed => _attackSpeed;
        public float CriticalRate => _criticalRate;
        public float CriticalDamage => _criticalDamage;

        public CharacterStats ToCharacterStats()
        {
            return new CharacterStats(
                maxHp: _hp,
                maxMana: _mana,
                baseAtk: _attack,
                baseDef: _defense,
                attackSpeed: _attackSpeed,
                moveSpeed: _moveSpeed,
                critRate: _criticalRate,
                critDamage: _criticalDamage
            );
        }
    }
}
