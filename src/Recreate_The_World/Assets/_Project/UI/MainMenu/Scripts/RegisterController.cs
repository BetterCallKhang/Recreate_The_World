using System;
using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using Game.Core.Managers;
using Game.Core.Services;
using Game.UI.Common;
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

        [SerializeField]
        private GameObject _loginCanvas;

        [SerializeField]
        private GameObject _registerCanvas;

        [Header("API")]
        [SerializeField]
        private string _apiBaseUrl = "http://localhost:5000";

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
        private Button _backToLoginButton;

        [SerializeField]
        private TMP_Text _errorText;

        [SerializeField]
        private ErrorPopupView _errorPopup;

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

            if (_backToLoginButton != null)
            {
                _backToLoginButton.onClick.AddListener(OnBackToLoginClicked);
            }
        }

        private void OnDisable()
        {
            if (_registerButton != null)
            {
                _registerButton.onClick.RemoveListener(OnRegisterClicked);
            }

            if (_backToLoginButton != null)
            {
                _backToLoginButton.onClick.RemoveListener(OnBackToLoginClicked);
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

        public void OnBackToLoginClicked()
        {
            if (_isSubmitting)
            {
                return;
            }

            SetError(string.Empty);

            if (_loginCanvas != null)
            {
                GameObject currentRegister = _registerCanvas != null ? _registerCanvas : gameObject;
                currentRegister.SetActive(false);
                _loginCanvas.SetActive(true);
            }
            else
            {
                SetError("Login screen is not configured.");
            }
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
                SetError("Please fill in all required fields.");
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                SetError("Passwords do not match.");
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

                string errorMessage =
                    result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? result.ErrorMessage
                        : "Registration failed. Please check your details and try again.";
                SetError(errorMessage);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[RegisterController] Register error: {ex.Message}");
                SetError("Unable to connect to the server.");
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

            if (_backToLoginButton != null)
            {
                _backToLoginButton.interactable = !isSubmitting;
            }
        }

        private void SetError(string message)
        {
            if (_errorText != null)
            {
                _errorText.text = message;
            }

            if (_errorPopup != null)
            {
                if (string.IsNullOrWhiteSpace(message))
                {
                    _errorPopup.Hide();
                }
                else
                {
                    _errorPopup.Show(message, "Registration Failed");
                }
            }
        }
    }
}
