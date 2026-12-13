using Game.Core.Common.Enums;
using Game.Core.Interfaces;
using Game.Core.Managers;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class GameManagerTests
    {
        private sealed class FakeSceneLoader : ISceneLoader
        {
            public string LastLoadedScene { get; private set; }
            public int LoadCount { get; private set; }

            public void LoadScene(string sceneName)
            {
                LastLoadedScene = sceneName;
                LoadCount++;
            }
        }

        [SetUp]
        public void SetUp()
        {
            GameManager.ResetInstance();
        }

        [TearDown]
        public void TearDown()
        {
            GameManager.ResetInstance();
        }

        [Test]
        public void CreateInstance_PreventsDuplicateInstances()
        {
            var first = GameManager.CreateInstance();
            var second = GameManager.CreateInstance();

            Assert.AreSame(first, second);
            Assert.AreSame(first, GameManager.Instance);
        }

        [Test]
        public void Lifecycle_InitializeAndStart_TransitionsToInitialState()
        {
            var manager = GameManager.CreateInstance(initialState: GameState.MainMenu);

            Assert.AreEqual(GameState.Boot, manager.CurrentState);

            manager.Initialize();
            Assert.AreEqual(GameState.Boot, manager.CurrentState);

            manager.Start();
            Assert.AreEqual(GameState.MainMenu, manager.CurrentState);
        }

        [Test]
        public void StartGame_ChangesStateToPlayingAndLoadsGameplayScene()
        {
            var fakeLoader = new FakeSceneLoader();
            var manager = GameManager.CreateInstance(
                sceneLoader: fakeLoader,
                gameplaySceneName: "SampleScene"
            );

            manager.Start();
            manager.StartGame();

            Assert.AreEqual(GameState.Playing, manager.CurrentState);
            Assert.AreEqual(1f, manager.TimeScale);
            Assert.AreEqual("SampleScene", fakeLoader.LastLoadedScene);
            Assert.AreEqual(1, fakeLoader.LoadCount);
        }

        [Test]
        public void PauseAndResume_UpdatesStateAndTimeScale()
        {
            var manager = GameManager.CreateInstance();
            manager.Start();
            manager.ChangeState(GameState.Playing);

            Assert.IsTrue(manager.PauseGame());
            Assert.AreEqual(GameState.Paused, manager.CurrentState);
            Assert.AreEqual(0f, manager.TimeScale);

            Assert.IsTrue(manager.ResumeGame());
            Assert.AreEqual(GameState.Playing, manager.CurrentState);
            Assert.AreEqual(1f, manager.TimeScale);
        }

        [Test]
        public void Start_CalledTwice_DoesNotResetStateBackToInitial()
        {
            var manager = GameManager.CreateInstance(initialState: GameState.MainMenu);
            manager.Start();
            manager.ChangeState(GameState.Playing);

            manager.Start();

            Assert.AreEqual(GameState.Playing, manager.CurrentState);
        }

        [Test]
        public void ChangeState_FromPausedToMainMenu_RestoresTimeScaleToOne()
        {
            var manager = GameManager.CreateInstance(initialState: GameState.MainMenu);
            manager.Start();
            manager.ChangeState(GameState.Playing);
            manager.PauseGame();
            Assert.AreEqual(0f, manager.TimeScale);

            Assert.IsTrue(manager.ChangeState(GameState.MainMenu));
            Assert.AreEqual(1f, manager.TimeScale);
        }
    }
}
