using System;
using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using Game.Core.Managers;
using Game.Core.Services;
using Game.UI.Network;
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

        [Header("API")]
        [SerializeField]
        private string _apiBaseUrl = "http://localhost:5000";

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

        [Header("Stats Values")]
        [SerializeField]
        private TMP_Text _hpValue;

        [SerializeField]
        private TMP_Text _mpValue;

        [SerializeField]
        private TMP_Text _atkValue;

        [SerializeField]
        private TMP_Text _defValue;

        [Header("Signature Skills")]
        [SerializeField]
        private Image[] _skillIcons = new Image[3];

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
        private ISaveSlotApiClient _saveSlotApiClient;
        private bool _isStarting;

        private void Awake()
        {
            if (_saveSlotApiClient == null)
            {
                _saveSlotApiClient = new SaveSlotApiClient(_apiBaseUrl);
            }
        }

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

            UpdateSkillIcons(stats);

            UpdateSelectedOutline();
        }

        private void UpdateStats(float hp, float mana, float attack, float defense)
        {
            _hpBar.fillAmount = hp / 200f;
            _mpBar.fillAmount = mana / 200f;
            _atkBar.fillAmount = attack / 25f;
            _defBar.fillAmount = defense / 150f;

            _hpValue.text = hp.ToString("0.##");
            _mpValue.text = mana.ToString("0.##");
            _atkValue.text = attack.ToString("0.##");
            _defValue.text = defense.ToString("0.##");
        }

        private void UpdateSkillIcons(CharacterStatsConfig stats)
        {
            Sprite[] icons = stats != null ? stats.SkillIcons : null;

            for (int i = 0; i < _skillIcons.Length; i++)
            {
                Image icon = _skillIcons[i];

                if (icon == null)
                {
                    continue;
                }

                icon.sprite = icons != null && i < icons.Length ? icons[i] : null;
                icon.transform.parent.gameObject.SetActive(icon.sprite != null);
            }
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
            if (_isStarting)
            {
                return;
            }

            _ = HandleStartJourneyAsync();
        }

        private async Task HandleStartJourneyAsync()
        {
            _isStarting = true;
            CharacterSelectionSession.Instance.SelectClass(_selectedClass);

            try
            {
                if (AuthSession.Instance.IsAuthenticated && _saveSlotApiClient != null)
                {
                    var request = new CreateSaveSlotRequestDto
                    {
                        className = _selectedClass.ToString(),
                        slotIndex = 1,
                    };
                    ApiResult<SaveSlotResponseDto> result =
                        await _saveSlotApiClient.CreateMySaveAsync(
                            AuthSession.Instance.AccessToken,
                            request
                        );

                    if (result != null && result.IsSuccess && result.Data != null)
                    {
                        CharacterSelectionSession.Instance.SetDatabaseRecord(
                            _selectedClass,
                            result.Data.ToCharacterRecord()
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning(
                    $"[CharacterSelectionController] Không lưu được nhân vật lên DB: {ex.Message}"
                );
            }
            finally
            {
                _isStarting = false;
            }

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
