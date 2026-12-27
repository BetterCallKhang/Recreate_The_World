using System;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;

namespace Game.Core.Common.DTOs
{
    [Serializable]
    public sealed class CreateSaveSlotRequestDto
    {
        public string className;
        public int slotIndex = 1;
        public string saveName;
    }

    [Serializable]
    public sealed class SaveSlotResponseDto
    {
        public string id;
        public string playerSaveId;
        public string playerCharacterId;
        public int slotIndex;
        public string saveName;
        public string characterId;
        public string characterName;
        public string className;
        public int level;
        public int currentHp;
        public int currentMana;
        public int currentAttack;
        public int currentDefense;
        public int coins;
        public int playTimeSeconds;
        public int baseHp;
        public int baseMana;
        public int baseAttack;
        public float attackSpeed;
        public int baseDefense;
        public int speed;
        public float criticalRate;
        public float criticalDamage;

        public bool TryParseClass(out CharacterClass parsedClass)
        {
            if (Enum.TryParse(className, ignoreCase: true, out parsedClass))
            {
                return true;
            }

            parsedClass = CharacterClass.Warrior;
            return false;
        }

        public CharacterRecord ToCharacterRecord()
        {
            Guid.TryParse(characterId, out Guid parsedId);
            return new CharacterRecord
            {
                Id = parsedId,
                Name = characterName,
                ClassName = className,
                Hp = baseHp > 0 ? baseHp : currentHp,
                Mana = baseMana > 0 ? baseMana : currentMana,
                Attack = baseAttack > 0 ? baseAttack : currentAttack,
                AttackSpeed = (decimal)(attackSpeed > 0f ? attackSpeed : 1f),
                Defense = baseDefense > 0 ? baseDefense : currentDefense,
                Speed = speed > 0 ? speed : 8,
                CriticalRate = (decimal)criticalRate,
                CriticalDamage = (decimal)(criticalDamage > 0f ? criticalDamage : 1.5f),
            };
        }
    }
}
