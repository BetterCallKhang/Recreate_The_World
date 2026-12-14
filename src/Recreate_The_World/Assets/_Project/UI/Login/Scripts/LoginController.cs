using Game.Core.Managers;
using Game.Core.Services;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.UI.Login
{
    /// Điều khiển màn hình Đăng nhập (LoginScene): xác thực đầu vào, gọi API /api/auth/login,
    /// lưu JWT vào AuthSession và chuyển sang scene tiếp theo qua GameManager.
    public sealed class LoginController : MonoBehaviour
    {
        [Header("Cấu hình API & Scene")]
        [Tooltip("Địa chỉ Backend API (ví dụ http://localhost:5000 hoặc https://localhost:5001).")]
        [SerializeField]
        private string _apiBaseUrl = "http://localhost:5000";

        [Tooltip("Scene sẽ mở sau khi đăng nhập thành công.")]
        [SerializeField]
        private string _nextSceneName = "CharacterSelectionScene";

        [Header("UI References")]
        [FormerlySerializedAs("_usernameInput")]
        [SerializeField]
        private TMP_InputField _emailInput;

        [SerializeField]
        private TMP_InputField _passwordInput;

        [SerializeField]
        private TMP_Text _statusText;

        [SerializeField]
        private Button _loginButton;

        private bool _isSubmitting;

        private void Awake()
        {
            ApplyInputTextColor(_emailInput);
            ApplyInputTextColor(_passwordInput);
        }

        private static void ApplyInputTextColor(TMP_InputField inputField)
        {
            if (inputField == null)
            {
                return;
            }

            if (inputField.textComponent != null)
            {
                inputField.textComponent.color = Color.white;
            }

            inputField.customCaretColor = true;
            inputField.caretColor = Color.white;
        }

        // Gán hàm này vào sự kiện OnClick() của nút Đăng nhập trong Inspector.
        public void OnClickLogin()
        {
            if (_isSubmitting)
            {
                return;
            }

            string email = _emailInput != null ? _emailInput.text : string.Empty;
            string password = _passwordInput != null ? _passwordInput.text : string.Empty;

            if (!AuthSession.ValidateLoginInput(email, password, out string validationError))
            {
                SetStatus(validationError);
                return;
            }

            SetSubmitting(true, "Đang đăng nhập...");
            StartCoroutine(
                AuthApiClient.LoginCoroutine(
                    _apiBaseUrl,
                    email,
                    password,
                    HandleLoginSuccess,
                    HandleLoginError
                )
            );
        }

        // Hàm thông báo trạng thái login thành công
        private void HandleLoginSuccess(AuthTokenResponseDto response)
        {
            AuthSession.Instance.SetTokens(
                response.accessToken,
                response.refreshToken,
                response.tokenType
            );
            SetSubmitting(false, "Đăng nhập thành công!");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadScene(_nextSceneName);
            }
            else
            {
                SceneManager.LoadScene(_nextSceneName);
            }
        }

        // Hàm show lỗi đưa ra thông báo cho user
        private void HandleLoginError(string errorMessage)
        {
            SetSubmitting(false, errorMessage);
        }

        private void SetSubmitting(bool isSubmitting, string statusMessage)
        {
            _isSubmitting = isSubmitting;
            if (_loginButton != null)
            {
                _loginButton.interactable = !isSubmitting;
            }

            SetStatus(statusMessage);
        }

        private void SetStatus(string message)
        {
            if (_statusText != null)
            {
                _statusText.text = message;
            }
        }
    }
}
