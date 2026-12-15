using System;
using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using Game.Core.Managers;
using Game.Core.Services;
using Game.UI.Network;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.UI.MainMenu
{
    public sealed class RegisterController : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField]
        private string _characterSceneName = "CharacterSelectionScene";

        [Header("API")]
        [SerializeField]
        private string _apiBaseUrl = "http://localhost:8080";

        [Header("UI References")]
        [SerializeField]
        private TMP_InputField _usernameInput;

        [SerializeField]
        private TMP_InputField _emailInput;

        [SerializeField]
        private TMP_InputField _passwordInput;

        [SerializeField]
        private TMP_InputField _confirmPasswordInput;

        [SerializeField]
        private Button _registerButton;

        [SerializeField]
        private TMP_Text _errorText;

        private IAuthApiClient _authApiClient;
        private bool _isSubmitting;

        private void Awake()
        {
            if (_authApiClient == null)
            {
                _authApiClient = new AuthApiClient(_apiBaseUrl);
            }

            SetError(string.Empty);
        }

        private void OnEnable()
        {
            if (_registerButton != null)
            {
                _registerButton.onClick.AddListener(OnRegisterClicked);
            }
        }

        private void OnDisable()
        {
            if (_registerButton != null)
            {
                _registerButton.onClick.RemoveListener(OnRegisterClicked);
            }
        }

        public void SetAuthApiClient(IAuthApiClient authApiClient)
        {
            _authApiClient = authApiClient;
        }

        public void OnRegisterClicked()
        {
            if (_isSubmitting)
            {
                return;
            }

            _ = HandleRegisterAsync();
        }

        private async Task HandleRegisterAsync()
        {
            string username = _usernameInput != null ? _usernameInput.text.Trim() : string.Empty;
            string email = _emailInput != null ? _emailInput.text.Trim() : string.Empty;
            string password = _passwordInput != null ? _passwordInput.text : string.Empty;
            string confirmPassword =
                _confirmPasswordInput != null ? _confirmPasswordInput.text : string.Empty;

            if (
                string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(email)
                || string.IsNullOrWhiteSpace(password)
                || string.IsNullOrWhiteSpace(confirmPassword)
            )
            {
                SetError("Vui lòng nhập đầy đủ thông tin đăng ký.");
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                SetError("Mật khẩu xác nhận không khớp.");
                return;
            }

            SetSubmitting(true);
            SetError(string.Empty);

            try
            {
                var request = new RegisterRequestDto
                {
                    username = username,
                    email = email,
                    password = password,
                    confirmPassword = confirmPassword,
                };

                ApiResult<AuthTokenResponseDto> result = await _authApiClient.RegisterAsync(
                    request
                );
                if (result != null && result.IsSuccess && result.Data != null)
                {
                    AuthSession.Instance.SetTokens(
                        result.Data.accessToken,
                        result.Data.refreshToken,
                        result.Data.tokenType
                    );
                    LoadCharacterSelectionScene();
                    return;
                }

                SetError(result.ErrorMessage);
            }
            catch (Exception ex)
            {
                SetError("Không thể kết nối máy chủ: " + ex.Message);
            }
            finally
            {
                SetSubmitting(false);
            }
        }

        private void LoadCharacterSelectionScene()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadScene(_characterSceneName);
            }
            else
            {
                SceneManager.LoadScene(_characterSceneName);
            }
        }

        private void SetSubmitting(bool isSubmitting)
        {
            _isSubmitting = isSubmitting;
            if (_registerButton != null)
            {
                _registerButton.interactable = !isSubmitting;
            }
        }

        private void SetError(string message)
        {
            if (_errorText != null)
            {
                _errorText.text = message;
            }
        }
    }
}
