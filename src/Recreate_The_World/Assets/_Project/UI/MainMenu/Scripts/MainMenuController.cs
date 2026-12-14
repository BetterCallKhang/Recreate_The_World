using Game.Core.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.UI.MainMenu
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Canvas trong MainMenuScene")]
        [SerializeField]
        private GameObject _menuCanvas;

        [SerializeField]
        private GameObject _loginCanvas;

        [SerializeField]
        private GameObject _registerCanvas;

        [Header("Scene dự phòng (khi Login nằm ở scene riêng)")]
        [SerializeField]
        private string _loginSceneName = "LoginScene";

        private void Start()
        {
            if (_menuCanvas != null || _loginCanvas != null || _registerCanvas != null)
            {
                ShowMenu();
            }
        }

        // Hiện Canvas Menu, ẩn Login và Register.
        public void ShowMenu()
        {
            SetActiveCanvas(_menuCanvas, _loginCanvas, _registerCanvas);
        }

        // Hàm Chơi Mới: mở Canvas Login (hoặc nạp LoginScene nếu chưa gán Canvas).
        public void NewGame()
        {
            if (_loginCanvas != null)
            {
                ShowLogin();
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadScene(_loginSceneName);
            }
            else
            {
                SceneManager.LoadScene(_loginSceneName);
            }
        }

        // Hiện Canvas Login, ẩn Menu và Register.
        public void ShowLogin()
        {
            SetActiveCanvas(_loginCanvas, _menuCanvas, _registerCanvas);
        }

        // Hiện Canvas Register, ẩn Menu và Login.
        public void ShowRegister()
        {
            SetActiveCanvas(_registerCanvas, _menuCanvas, _loginCanvas);
        }

        // Hàm Thoát Game.
        public void ExitGame()
        {
            Application.Quit();
        }

        private static void SetActiveCanvas(
            GameObject activeCanvas,
            GameObject hiddenA,
            GameObject hiddenB
        )
        {
            if (activeCanvas != null)
            {
                activeCanvas.SetActive(true);
            }

            if (hiddenA != null)
            {
                hiddenA.SetActive(false);
            }

            if (hiddenB != null)
            {
                hiddenB.SetActive(false);
            }
        }
    }
}
