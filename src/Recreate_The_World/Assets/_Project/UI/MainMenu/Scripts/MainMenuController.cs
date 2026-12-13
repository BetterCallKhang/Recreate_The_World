using Game.Core.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.UI.MainMenu
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField]
        private string _loginSceneName = "LoginScene";

        //Hàm Chơi Mới
        public void NewGame()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadScene(_loginSceneName);
            }
            else
            {
                SceneManager.LoadScene(_loginSceneName);
            }
        }

        //Hàm Thoát Game
        public void ExitGame()
        {
            Application.Quit();
        }
    }
}
