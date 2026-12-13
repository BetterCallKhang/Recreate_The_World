using UnityEngine;

namespace Game.UI.CharacterSelection
{
    [CreateAssetMenu(fileName = "SO_CharacterStats", menuName = "Game/Character Stats")]
    public sealed class CharacterStatsConfig : ScriptableObject
    {
        [SerializeField, Min(0f)]
        private float _hp;

        [SerializeField, Min(0f)]
        private float _mana;

        [SerializeField, Min(0f)]
        private float _attack;

        [SerializeField, Min(0f)]
        private float _defense;

        public float Hp => _hp;
        public float Mana => _mana;
        public float Attack => _attack;
        public float Defense => _defense;
    }
}
