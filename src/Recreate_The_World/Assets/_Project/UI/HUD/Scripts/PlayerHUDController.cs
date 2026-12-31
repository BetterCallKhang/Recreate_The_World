using Game.Core.Common.Enums;
using Game.Modules.Player.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.HUD
{
    public class PlayerHUDController : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField]
        private PlayerController _player;

        [Header("Player Information")]
        [SerializeField]
        private Image _classIcon;

        [SerializeField]
        private TMP_Text _playerName;

        [SerializeField]
        private TMP_Text _levelText;

        [Header("Health")]
        [SerializeField]
        private Image _hpFill;

        [SerializeField]
        private TMP_Text _hpValue;

        [Header("Mana")]
        [SerializeField]
        private Image _mpFill;

        [SerializeField]
        private TMP_Text _mpValue;

        [Header("Class Icons")]
        [SerializeField]
        private Sprite _warriorIcon;

        [SerializeField]
        private Sprite _mageIcon;

        [SerializeField]
        private Sprite _archerIcon;

        [Header("Skill Icons")]
        [SerializeField]
        private Image[] _skillIcons = new Image[3];

        [Header("Warrior Skills")]
        [SerializeField]
        private Sprite[] _warriorSkills = new Sprite[3];

        [Header("Archer Skills")]
        [SerializeField]
        private Sprite[] _archerSkills = new Sprite[3];

        [Header("Mage Skills")]
        [SerializeField]
        private Sprite[] _mageSkills = new Sprite[3];

        private CharacterClass? _lastClass;

        private void Update()
        {
            if (_player == null)
            {
                _player = FindFirstObjectByType<PlayerController>();
            }

            if (_player == null || _player.State == null)
                return;

            UpdatePlayerInfo();
            UpdateHealth();
            UpdateMana();
        }

        private void UpdatePlayerInfo()
        {
            var state = _player.State;

            _playerName.text = state.CharacterName;
            _levelText.text = $"Lv. {state.Level}";

            if (_lastClass == state.CharacterClass)
                return;

            _lastClass = state.CharacterClass;

            Debug.Log(
                $"[HUD] Character: {state.CharacterName} | "
                    + $"Class: {state.CharacterClass} | "
                    + $"Source: {_player.StatsSource}"
            );

            switch (state.CharacterClass)
            {
                case CharacterClass.Warrior:
                    _classIcon.sprite = _warriorIcon;
                    UpdateSkillIcons(_warriorSkills);
                    break;

                case CharacterClass.Archer:
                    _classIcon.sprite = _archerIcon;
                    UpdateSkillIcons(_archerSkills);
                    break;

                case CharacterClass.Mage:
                    _classIcon.sprite = _mageIcon;
                    UpdateSkillIcons(_mageSkills);
                    break;
            }
        }

        private void UpdateHealth()
        {
            var state = _player.State;

            float currentHp = state.CurrentHp;
            float maxHp = state.Stats.MaxHp;

            _hpFill.fillAmount = maxHp > 0 ? Mathf.Clamp01(currentHp / maxHp) : 0f;

            _hpValue.text = $"{Mathf.CeilToInt(currentHp)}/{Mathf.CeilToInt(maxHp)}";
        }

        private void UpdateMana()
        {
            var state = _player.State;

            float currentMana = state.CurrentMana;
            float maxMana = state.Stats.MaxMana;

            _mpFill.fillAmount = maxMana > 0 ? Mathf.Clamp01(currentMana / maxMana) : 0f;

            _mpValue.text = $"{Mathf.CeilToInt(currentMana)}/{Mathf.CeilToInt(maxMana)}";
        }

        private void UpdateSkillIcons(Sprite[] skills)
        {
            for (int i = 0; i < _skillIcons.Length && i < skills.Length; i++)
            {
                if (_skillIcons[i] != null)
                {
                    _skillIcons[i].sprite = skills[i];
                }
            }
        }
    }
}
