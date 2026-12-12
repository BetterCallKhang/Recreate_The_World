using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.UI.MainMenu
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField]
        private string _loginSceneName = "LoginScene";

        public void NewGame()
        {
            SceneManager.LoadScene(_loginSceneName);
        }

        public void ExitGame()
        {
            Application.Quit();
        }
    }
}
