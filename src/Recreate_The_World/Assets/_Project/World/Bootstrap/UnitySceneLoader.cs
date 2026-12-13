using Game.Core.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.World.Bootstrap
{
    ///
    /// Triển khai ISceneLoader ở tầng Unity bằng UnityEngine.SceneManagement.SceneManager.
    ///
    public sealed class UnitySceneLoader : ISceneLoader
    {
        ///
        /// Nạp scene theo tên thông qua SceneManager.LoadScene.
        ///
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("[UnitySceneLoader] Tên scene không hợp lệ.");
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}
