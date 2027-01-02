using System;
using System.Collections.Generic;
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

        [Header("Warrior Skills")]
        [SerializeField]
        private Sprite[] _warriorSkillIcons = new Sprite[3];

        [Header("Archer Skills")]
        [SerializeField]
        private Sprite[] _archerSkillIcons = new Sprite[3];

        [Header("Mage Skills")]
        [SerializeField]
        private Sprite[] _mageSkillIcons = new Sprite[3];

        [Header("API Loading")]
        [SerializeField]
        private Button _startButton;

        [SerializeField]
        private Button _retryButton;

        [Header("Selected Class Outline")]
        [SerializeField]
        private Outline _warriorOutline;

        [SerializeField]
        private Outline _archerOutline;

        [SerializeField]
        private Outline _mageOutline;

        private CharacterClass _selectedClass;
        private ISaveSlotApiClient _saveSlotApiClient;
        private ICharacterApiClient _characterApiClient;

        private readonly Dictionary<CharacterClass, CharacterRecord> _characters =
            new Dictionary<CharacterClass, CharacterRecord>();

        private bool _isStarting;
        private bool _isLoading;
        private bool _hasValidSelection;

        private void Awake()
        {
            if (_saveSlotApiClient == null)
            {
                _saveSlotApiClient = new SaveSlotApiClient(_apiBaseUrl);
            }

            if (_characterApiClient == null)
            {
                _characterApiClient = new CharacterApiClient(_apiBaseUrl);
            }

            if (_startButton != null)
            {
                _startButton.interactable = false;
            }

            if (_retryButton != null)
            {
                _retryButton.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            _ = LoadCharactersAsync();
        }

        private async Task LoadCharactersAsync()
        {
            if (_isLoading || _isStarting)
            {
                return;
            }

            _isLoading = true;
            _hasValidSelection = false;
            _characters.Clear();

            if (_startButton != null)
            {
                _startButton.interactable = false;
            }

            if (_retryButton != null)
            {
                _retryButton.gameObject.SetActive(false);
            }

            _className.text = "Loading...";
            _description.text = "Loading character data...";

            UpdateStats(0, 0, 0, 0);

            try
            {
                ApiResult<CharacterListResponseDto> result =
                    await _characterApiClient.GetCharactersAsync();

                if (this == null)
                {
                    return;
                }

                if (
                    result == null
                    || !result.IsSuccess
                    || result.Data == null
                    || result.Data.items == null
                )
                {
                    ShowLoadError("Unable to load character data.");
                    return;
                }

                foreach (CharacterSummaryDto item in result.Data.items)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    if (!item.TryParseClass(out CharacterClass characterClass))
                    {
                        continue;
                    }

                    CharacterRecord record = item.ToCharacterRecord();

                    if (record.Id == Guid.Empty)
                    {
                        continue;
                    }

                    _characters[characterClass] = record;
                }

                if (_characters.Count == 0)
                {
                    ShowLoadError("No characters available.");
                    return;
                }

                Debug.Log($"[CharacterSelection] Loaded {_characters.Count} characters from API.");

                if (_characters.ContainsKey(CharacterClass.Warrior))
                {
                    SelectWarrior();
                }
                else if (_characters.ContainsKey(CharacterClass.Archer))
                {
                    SelectArcher();
                }
                else
                {
                    SelectMage();
                }
            }
            catch (Exception ex)
            {
                if (this == null)
                {
                    return;
                }

                Debug.LogError($"[CharacterSelection] Load error: {ex.Message}");

                _characters.Clear();
                ShowLoadError("Unable to load character data.");
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void ShowLoadError(string message)
        {
            _hasValidSelection = false;

            _className.text = "Unavailable";
            _description.text = message;

            UpdateStats(0, 0, 0, 0);

            if (_startButton != null)
            {
                _startButton.interactable = false;
            }

            if (_retryButton != null)
            {
                _retryButton.gameObject.SetActive(true);
            }
        }

        public void RetryLoadCharacters()
        {
            _ = LoadCharactersAsync();
        }

        public void SelectWarrior()
        {
            ShowClass(CharacterClass.Warrior, _warriorIcon, _warriorSkillIcons);
        }

        public void SelectArcher()
        {
            ShowClass(CharacterClass.Archer, _archerIcon, _archerSkillIcons);
        }

        public void SelectMage()
        {
            ShowClass(CharacterClass.Mage, _mageIcon, _mageSkillIcons);
        }

        private void ShowClass(CharacterClass characterClass, Sprite icon, Sprite[] skillIcons)
        {
            if (_isStarting)
            {
                return;
            }

            if (!_characters.TryGetValue(characterClass, out CharacterRecord character))
            {
                return;
            }

            _selectedClass = characterClass;
            _hasValidSelection = true;

            _classIcon.sprite = icon;

            _className.enableAutoSizing = true;
            _className.fontSizeMax = 36;

            _className.text = $"{character.Name} - {character.ClassName}";

            _description.text = character.Description ?? string.Empty;

            UpdateStats(character.Hp, character.Mana, character.Attack, character.Defense);

            UpdateSkillIcons(skillIcons);
            UpdateSelectedOutline();

            if (_startButton != null)
            {
                _startButton.interactable = true;
            }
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

        private static readonly (string Name, string Cost, string Effect)[] WarriorSkills =
        {
            ("Aegis", "50 mana / 10s CD", "Gain 30% Defense and 20% Max HP for 6 seconds."),
            (
                "Valiant",
                "80 mana / 30s CD",
                "Create a barrier for 2s that knocks enemies back and deals 50% ATK as physical damage."
            ),
            (
                "Vanguard Cleave",
                "40 mana / 8s CD",
                "Dash forward and slash in a wide arc, dealing 160% ATK damage and slowing enemies by 25% for 2.5s."
            ),
        };

        private static readonly (string Name, string Cost, string Effect)[] ArcherSkills =
        {
            (
                "Fated Arrow",
                "20 mana / 2s CD",
                "Your next shot deals 50% to 150% physical damage at random. It cannot critically hit."
            ),
            (
                "Frenzied Barrage",
                "80 mana / 12s CD",
                "For 5s, double your attack speed and boost nearby allies by 50%. Hits deal 80% damage and may reduce armor or deal double damage."
            ),
            (
                "Evasive Volley",
                "45 mana / 10s CD",
                "Fire 5 arrows in a fan. Each deals 110% ATK damage and slows enemies by 20% for 2s."
            ),
        };

        private static readonly (string Name, string Cost, string Effect)[] MageSkills =
        {
            (
                "Fireball",
                "20 mana  /  2s CD",
                "Launch a fireball at one enemy, dealing fire damage and applying a Fire Mark."
            ),
            (
                "Aqua Slasher",
                "20 mana  /  3s CD",
                "Send two blades of water through enemies, dealing water damage and applying a Water Mark."
            ),
            (
                "Ice Shard",
                "20 mana  /  2.5s CD",
                "Fire three ice shards in a fan. They apply an Ice Mark and slow enemies by 20% for 2 seconds."
            ),
        };

        private void UpdateSkillIcons(Sprite[] icons)
        {
            var skills = _selectedClass switch
            {
                CharacterClass.Warrior => WarriorSkills,
                CharacterClass.Archer => ArcherSkills,
                CharacterClass.Mage => MageSkills,
                _ => throw new ArgumentOutOfRangeException(),
            };

            for (int i = 0; i < _skillIcons.Length; i++)
            {
                Image icon = _skillIcons[i];
                if (icon == null || i >= skills.Length)
                {
                    continue;
                }

                icon.sprite = icons != null && i < icons.Length ? icons[i] : null;
                icon.preserveAspect = true;
                icon.enabled = icon.sprite != null;
                icon.rectTransform.localRotation = Quaternion.identity;

                var slot = icon.transform.parent.gameObject;
                slot.SetActive(true);
                slot.GetComponent<Image>().raycastTarget = true;
                if (!slot.TryGetComponent<SkillTooltip>(out var tooltip))
                {
                    tooltip = slot.AddComponent<SkillTooltip>();
                }

                var skill = skills[i];
                tooltip.Bind(_description.font, skill.Name, skill.Cost, skill.Effect);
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
            if (_isStarting)
            {
                return;
            }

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
            if (_isStarting || _isLoading || !_hasValidSelection)
            {
                return;
            }

            _ = HandleStartJourneyAsync();
        }

        private async Task HandleStartJourneyAsync()
        {
            _isStarting = true;

            try
            {
                if (AuthSession.Instance.IsAuthenticated)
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

                    if (
                        result == null
                        || !result.IsSuccess
                        || result.Data == null
                        || !result.Data.TryParseClass(out CharacterClass savedClass)
                        || savedClass != _selectedClass
                    )
                    {
                        _description.text =
                            result?.StatusCode == 401
                                ? "Session expired. Go back and sign in again."
                                : "Could not save character. Please try again.";
                        return;
                    }

                    CharacterSelectionSession.Instance.SetDatabaseRecord(
                        _selectedClass,
                        result.Data.ToCharacterRecord()
                    );
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning(
                    $"[CharacterSelectionController] Không lưu được nhân vật lên DB: {ex.Message}"
                );
                _description.text = "Could not save character. Please try again.";
                return;
            }
            finally
            {
                _isStarting = false;
            }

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
