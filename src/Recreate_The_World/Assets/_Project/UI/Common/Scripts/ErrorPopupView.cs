using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Common
{
    public sealed class ErrorPopupView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField]
        private GameObject _rootPanel;

        [SerializeField]
        private TMP_Text _titleText;

        [SerializeField]
        private TMP_Text _messageText;

        [SerializeField]
        private Button _closeButton;

        [SerializeField]
        private Button _backdropButton;

        private void Awake()
        {
            Hide();
        }

        private void OnEnable()
        {
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(Hide);
            }

            if (_backdropButton != null)
            {
                _backdropButton.onClick.AddListener(Hide);
            }
        }

        private void OnDisable()
        {
            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveListener(Hide);
            }

            if (_backdropButton != null)
            {
                _backdropButton.onClick.RemoveListener(Hide);
            }
        }

        public void Show(string message, string title = "Error")
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                Hide();
                return;
            }

            if (_titleText != null)
            {
                _titleText.text = string.IsNullOrWhiteSpace(title) ? "Error" : title;
            }

            if (_messageText != null)
            {
                _messageText.text = message;
            }

            if (_rootPanel != null)
            {
                _rootPanel.SetActive(true);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }

        public void Hide()
        {
            if (_rootPanel != null)
            {
                _rootPanel.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
