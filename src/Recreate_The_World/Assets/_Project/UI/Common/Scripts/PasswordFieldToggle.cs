using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Common
{
    public sealed class PasswordFieldToggle : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private TMP_InputField _inputField;

        [SerializeField]
        private Button _toggleButton;

        [SerializeField]
        private Image _iconImage;

        [SerializeField]
        private TMP_Text _toggleLabel;

        [Header("Icons")]
        [SerializeField]
        private Sprite _showIcon;

        [SerializeField]
        private Sprite _hideIcon;

        [Header("Fallback Text")]
        [SerializeField]
        private string _showText = "Show";

        [SerializeField]
        private string _hideText = "Hide";

        private bool _isVisible;

        private void Awake()
        {
            ApplyVisibility(false);
        }

        private void OnEnable()
        {
            ApplyVisibility(false);

            if (_toggleButton != null)
            {
                _toggleButton.onClick.AddListener(ToggleVisibility);
            }
        }

        private void OnDisable()
        {
            if (_toggleButton != null)
            {
                _toggleButton.onClick.RemoveListener(ToggleVisibility);
            }
        }

        public void ToggleVisibility()
        {
            ApplyVisibility(!_isVisible);
        }

        private void ApplyVisibility(bool visible)
        {
            _isVisible = visible;

            if (_inputField != null)
            {
                int caretPos = _inputField.caretPosition;
                _inputField.contentType = visible
                    ? TMP_InputField.ContentType.Standard
                    : TMP_InputField.ContentType.Password;
                _inputField.ForceLabelUpdate();
                _inputField.caretPosition = caretPos;
            }

            if (_iconImage != null)
            {
                Sprite targetSprite = visible ? _showIcon : _hideIcon;
                if (targetSprite != null)
                {
                    _iconImage.sprite = targetSprite;
                }
            }

            if (_toggleLabel != null)
            {
                _toggleLabel.text = visible ? _hideText : _showText;
            }
        }
    }
}
