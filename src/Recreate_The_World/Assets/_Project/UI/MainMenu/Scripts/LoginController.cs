using System;
using System.Threading.Tasks;
using Game.Core.Common.DTOs;
using Game.Core.Common.Enums;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using Game.Core.Managers;
using Game.Core.Services;
using Game.UI.Common;
using Game.UI.Network;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.UI.MainMenu
{
    // Điều khiển form đăng nhập trong MainMenu, gọi POST /api/auth/login (bảng users) qua IAuthApiClient.
    public sealed class LoginController : MonoBehaviour
    {
        [Header("Navigation")]
        [SerializeField]
        private string _characterSceneName = "CharacterSelectionScene";

        [SerializeField]
        private string _gameplaySceneName = "SampleScene";

        [SerializeField]
        private GameObject _loginCanvas;

        [SerializeField]
        private GameObject _registerCanvas;

        [SerializeField]
        private GameObject _forgotPasswordCanvas;

        [Header("API")]
        [SerializeField]
        private string _apiBaseUrl = "http://localhost:5000";

        [Header("UI References")]
        [FormerlySerializedAs("_usernameInput")]
        [SerializeField]
        private TMP_InputField _emailInput;

        [SerializeField]
        private TMP_InputField _passwordInput;

        [SerializeField]
        private Button _loginButton;

        [SerializeField]
        private Button _registerButton;

        [SerializeField]
        private Button _forgotPasswordButton;

        [SerializeField]
        private TMP_Text _errorText;

        [SerializeField]
        private ErrorPopupView _errorPopup;

        private IAuthApiClient _authApiClient;
        private ISaveSlotApiClient _saveSlotApiClient;
        private bool _isSubmitting;

        private void Awake()
        {
            if (_authApiClient == null)
            {
                _authApiClient = new AuthApiClient(_apiBaseUrl);
            }

            if (_saveSlotApiClient == null)
            {
                _saveSlotApiClient = new SaveSlotApiClient(_apiBaseUrl);
            }

            SetError(string.Empty);
        }

        private void OnEnable()
        {
            if (_loginButton != null)
            {
                _loginButton.onClick.AddListener(OnLoginClicked);
            }

            if (_registerButton != null)
            {
                _registerButton.onClick.AddListener(OnRegisterClicked);
            }

            if (_forgotPasswordButton != null)
            {
                _forgotPasswordButton.onClick.AddListener(OnForgotPasswordClicked);
            }
        }

        private void OnDisable()
        {
            if (_loginButton != null)
            {
                _loginButton.onClick.RemoveListener(OnLoginClicked);
            }

            if (_registerButton != null)
            {
                _registerButton.onClick.RemoveListener(OnRegisterClicked);
            }

            if (_forgotPasswordButton != null)
            {
                _forgotPasswordButton.onClick.RemoveListener(OnForgotPasswordClicked);
            }
        }

        public void SetAuthApiClient(IAuthApiClient authApiClient)
        {
            _authApiClient = authApiClient;
        }

        public void OnLoginClicked()
        {
            if (_isSubmitting)
            {
                return;
            }

            _ = HandleLoginAsync();
        }

        // Chuyển sang Canvas Register khi người chơi chưa có tài khoản.
        public void OnRegisterClicked()
        {
            if (_isSubmitting)
            {
                return;
            }

            SetError(string.Empty);

            if (_registerCanvas != null)
            {
                GameObject currentLogin = _loginCanvas != null ? _loginCanvas : gameObject;
                currentLogin.SetActive(false);
                if (_forgotPasswordCanvas != null)
                {
                    _forgotPasswordCanvas.SetActive(false);
                }

                _registerCanvas.SetActive(true);
            }
            else
            {
                SetError("Register screen is not configured.");
            }
        }

        // Chuyển sang Canvas Forgot Password.
        public void OnForgotPasswordClicked()
        {
            if (_isSubmitting)
            {
                return;
            }

            SetError(string.Empty);

            if (_forgotPasswordCanvas != null)
            {
                GameObject currentLogin = _loginCanvas != null ? _loginCanvas : gameObject;
                currentLogin.SetActive(false);
                if (_registerCanvas != null)
                {
                    _registerCanvas.SetActive(false);
                }

                _forgotPasswordCanvas.SetActive(true);
            }
            else
            {
                SetError("Forgot Password screen is not configured.");
            }
        }

        private async Task HandleLoginAsync()
        {
            string email = _emailInput != null ? _emailInput.text.Trim() : string.Empty;
            string password = _passwordInput != null ? _passwordInput.text : string.Empty;

            if (!AuthSession.ValidateLoginInput(email, password, out string validationError))
            {
                SetError(validationError);
                return;
            }

            SetSubmitting(true);
            SetError(string.Empty);

            try
            {
                var request = new LoginRequestDto { email = email, password = password };
                ApiResult<AuthTokenResponseDto> result = await _authApiClient.LoginAsync(request);

                if (result != null && result.IsSuccess && result.Data != null)
                {
                    string targetScene = await ResolvePostLoginSceneAsync(result.Data.accessToken);
                    if (targetScene == null)
                    {
                        SetError("Không tải được nhân vật. Vui lòng đăng nhập lại.");
                        return;
                    }

                    AuthSession.Instance.SetTokens(
                        result.Data.accessToken,
                        result.Data.refreshToken,
                        result.Data.tokenType
                    );

                    if (GameManager.Instance != null)
                    {
                        if (targetScene == _gameplaySceneName)
                        {
                            GameManager.Instance.ChangeState(GameState.Playing);
                        }

                        GameManager.Instance.LoadScene(targetScene);
                    }
                    else
                    {
                        SceneManager.LoadScene(targetScene);
                    }

                    return;
                }

                string errorMessage =
                    result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? result.ErrorMessage
                        : "Login failed. Please check your email and password.";
                SetError(errorMessage);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[LoginController] Login error: {ex.Message}");
                SetError("Unable to connect to the server.");
            }
            finally
            {
                SetSubmitting(false);
            }
        }

        private async Task<string> ResolvePostLoginSceneAsync(string accessToken)
        {
            if (_saveSlotApiClient == null || string.IsNullOrWhiteSpace(accessToken))
            {
                return null;
            }

            try
            {
                ApiResult<SaveSlotResponseDto> saveResult = await _saveSlotApiClient.GetMySaveAsync(
                    accessToken
                );

                if (saveResult?.StatusCode == 404)
                {
                    return _characterSceneName;
                }

                if (
                    saveResult != null
                    && saveResult.IsSuccess
                    && saveResult.Data != null
                    && saveResult.Data.TryParseClass(out CharacterClass savedClass)
                )
                {
                    CharacterSelectionSession.Instance.SelectClass(savedClass);
                    CharacterSelectionSession.Instance.SetDatabaseRecord(
                        savedClass,
                        saveResult.Data.ToCharacterRecord()
                    );
                    GameManager.Instance?.SelectCharacterClass(savedClass);
                    return _gameplaySceneName;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[LoginController] Không kiểm tra được save slot: {ex.Message}");
            }

            return null;
        }

        private void SetSubmitting(bool isSubmitting)
        {
            _isSubmitting = isSubmitting;
            if (_loginButton != null)
            {
                _loginButton.interactable = !isSubmitting;
            }

            if (_registerButton != null)
            {
                _registerButton.interactable = !isSubmitting;
            }

            if (_forgotPasswordButton != null)
            {
                _forgotPasswordButton.interactable = !isSubmitting;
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
                    _errorPopup.Show(message, "Login Failed");
                }
            }
        }
    }
}
