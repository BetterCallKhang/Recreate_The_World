using System.Collections;
using Game.Core.Common.Enums;
using Game.Core.Managers;
using Game.World.Bootstrap;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests.PlayMode
{
    public sealed class GameManagerHostTests
    {
        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (GameManagerHost.Instance != null)
            {
                Object.Destroy(GameManagerHost.Instance.gameObject);
                yield return null;
            }

            GameManager.ResetInstance();
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator Awake_SetsDontDestroyOnLoad_AndDestroysDuplicateWithoutResettingCore()
        {
            var firstGo = new GameObject("GameManagerHost_First");
            firstGo.SetActive(false);
            var firstHost = firstGo.AddComponent<GameManagerHost>();
            firstGo.SetActive(true);

            yield return null;

            Assert.AreEqual(firstHost, GameManagerHost.Instance);
            Assert.IsNotNull(GameManager.Instance);
            Assert.AreEqual("DontDestroyOnLoad", firstGo.scene.name);

            GameManager originalCore = GameManager.Instance;

            var duplicateGo = new GameObject("GameManagerHost_Duplicate");
            duplicateGo.AddComponent<GameManagerHost>();

            yield return null;

            Assert.IsTrue(duplicateGo == null);
            Assert.AreEqual(firstHost, GameManagerHost.Instance);
            Assert.AreSame(originalCore, GameManager.Instance);
        }

        [UnityTest]
        public IEnumerator StateChange_SyncsUnityTimeScale_AndRestoresWhenLeavingPaused()
        {
            var hostGo = new GameObject("GameManagerHost_TimeScale");
            hostGo.AddComponent<GameManagerHost>();

            yield return null;

            GameManager.Instance.ChangeState(GameState.Playing);
            GameManager.Instance.PauseGame();
            Assert.AreEqual(0f, Time.timeScale);

            GameManager.Instance.ChangeState(GameState.MainMenu);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(GameState.MainMenu, GameManager.Instance.CurrentState);
        }

        [UnityTest]
        public IEnumerator LoadScene_ViaGameManager_KeepsHostAliveAcrossSceneTransition()
        {
            var hostGo = new GameObject("GameManagerHost_SceneLoad");
            var host = hostGo.AddComponent<GameManagerHost>();

            yield return null;

            GameManager.Instance.LoadScene("MainMenuScene");
            yield return null;

            Assert.AreEqual("MainMenuScene", SceneManager.GetActiveScene().name);
            Assert.AreEqual(host, GameManagerHost.Instance);
            Assert.IsNotNull(GameManager.Instance);
        }
    }
}
