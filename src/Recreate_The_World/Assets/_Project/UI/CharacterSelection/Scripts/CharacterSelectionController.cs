using Game.Core.Common.Enums;
using Game.Core.Managers;
using Game.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.UI.CharacterSelection
{
    public sealed class CharacterSelectionController : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField]
        private string _gameplaySceneName = "SampleScene";

        [Header("Class Information")]
        [SerializeField]
        private Image _classIcon;

        [SerializeField]
        private TMP_Text _className;

        [SerializeField]
        private TMP_Text _description;

        [Header("Class Icons")]
        [SerializeField]
        private Sprite _warriorIcon;

        [SerializeField]
        private Sprite _archerIcon;

        [SerializeField]
        private Sprite _mageIcon;

        [Header("Base Stats")]
        [SerializeField]
        private Image _hpBar;

        [SerializeField]
        private Image _mpBar;

        [SerializeField]
        private Image _atkBar;

        [SerializeField]
        private Image _defBar;

        [Header("Stats Config")]
        [SerializeField]
        private CharacterStatsConfig _warriorStats;

        [SerializeField]
        private CharacterStatsConfig _archerStats;

        [SerializeField]
        private CharacterStatsConfig _mageStats;

        [Header("Selected Class Outline")]
        [SerializeField]
        private Outline _warriorOutline;

        [SerializeField]
        private Outline _archerOutline;

        [SerializeField]
        private Outline _mageOutline;

        private CharacterClass _selectedClass;

        private void Start()
        {
            SelectWarrior();
        }

        public void SelectWarrior()
        {
            ShowClass(
                CharacterClass.Warrior,
                _warriorIcon,
                "Melee fighter with high defense.",
                _warriorStats
            );
        }

        public void SelectArcher()
        {
            ShowClass(
                CharacterClass.Archer,
                _archerIcon,
                "Ranged fighter with physical attacks.",
                _archerStats
            );
        }

        public void SelectMage()
        {
            ShowClass(
                CharacterClass.Mage,
                _mageIcon,
                "Spellcaster with elemental magic.",
                _mageStats
            );
        }

        private void ShowClass(
            CharacterClass characterClass,
            Sprite icon,
            string description,
            CharacterStatsConfig stats
        )
        {
            _selectedClass = characterClass;

            Sprite displayIcon = stats != null && stats.Icon != null ? stats.Icon : icon;
            string displayDesc =
                stats != null && !string.IsNullOrWhiteSpace(stats.Description)
                    ? stats.Description
                    : description;

            _classIcon.sprite = displayIcon;
            _className.text = characterClass.ToString();
            _description.text = displayDesc;

            if (stats != null)
            {
                UpdateStats(stats.Hp, stats.Mana, stats.Attack, stats.Defense);
            }

            UpdateSelectedOutline();
        }

        private void UpdateStats(float hp, float mana, float attack, float defense)
        {
            _hpBar.fillAmount = hp / 200f;
            _mpBar.fillAmount = mana / 200f;
            _atkBar.fillAmount = attack / 25f;
            _defBar.fillAmount = defense / 150f;
        }

        private void UpdateSelectedOutline()
        {
            _warriorOutline.enabled = _selectedClass == CharacterClass.Warrior;

            _archerOutline.enabled = _selectedClass == CharacterClass.Archer;

            _mageOutline.enabled = _selectedClass == CharacterClass.Mage;
        }

        public void Back()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameState.MainMenu);
                GameManager.Instance.LoadScene("MainMenuScene");
            }
            else
            {
                SceneManager.LoadScene("MainMenuScene");
            }
        }

        public void StartJourney()
        {
            CharacterSelectionSession.Instance.SelectClass(_selectedClass);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SelectCharacterClass(_selectedClass);
                GameManager.Instance.ChangeState(GameState.Playing);
                GameManager.Instance.LoadScene(_gameplaySceneName);
            }
            else
            {
                SceneManager.LoadScene(_gameplaySceneName);
            }
        }
    }
}
