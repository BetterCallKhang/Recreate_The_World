using System;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Common.DTOs
{
    [Serializable]
    public sealed class CharacterListResponseDto
    {
        public CharacterSummaryDto[] items;
        public int page;
        public int pageSize;
        public int total;
    }

    [Serializable]
    public sealed class CharacterSummaryDto
    {
        public string id;
        public string name;
        public string className;
        public string description;

        public int hp;
        public int mana;
        public int attack;
        public float attackSpeed;
        public int defense;
        public int speed;
        public float criticalRate;
        public float criticalDamage;
        public int manaGen;

        public bool TryParseClass(out CharacterClass parsedClass)
        {
            return Enum.TryParse(className, true, out parsedClass)
                && Enum.IsDefined(typeof(CharacterClass), parsedClass);
        }

        public CharacterRecord ToCharacterRecord()
        {
            Guid.TryParse(id, out Guid parsedId);

            return new CharacterRecord
            {
                Id = parsedId,
                Name = name,
                ClassName = className,
                Description = description,
                Hp = hp,
                Mana = mana,
                Attack = attack,
                AttackSpeed = (decimal)attackSpeed,
                Defense = defense,
                Speed = speed,
                CriticalRate = (decimal)criticalRate,
                CriticalDamage = (decimal)criticalDamage,
                ManaGen = manaGen,
            };
        }
    }
}
