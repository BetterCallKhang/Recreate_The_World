using Game.Core.Common.Enums;
using Game.Core.Managers;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class GameStateMachineTests
    {
        [Test]
        public void Constructor_SetsInitialStateToBootByDefault()
        {
            var machine = new GameStateMachine();

            Assert.AreEqual(GameState.Boot, machine.CurrentState);
            Assert.AreEqual(GameState.Boot, machine.PreviousState);
        }

        [Test]
        public void ChangeState_WhenDifferentState_UpdatesStateAndFiresEvent()
        {
            var machine = new GameStateMachine(GameState.Boot);
            GameState capturedPrev = GameState.Boot;
            GameState capturedNext = GameState.Boot;
            int eventCount = 0;

            machine.OnStateChanged += (prev, next) =>
            {
                capturedPrev = prev;
                capturedNext = next;
                eventCount++;
            };

            bool changed = machine.ChangeState(GameState.MainMenu);

            Assert.IsTrue(changed);
            Assert.AreEqual(GameState.MainMenu, machine.CurrentState);
            Assert.AreEqual(GameState.Boot, machine.PreviousState);
            Assert.AreEqual(1, eventCount);
            Assert.AreEqual(GameState.Boot, capturedPrev);
            Assert.AreEqual(GameState.MainMenu, capturedNext);
        }

        [Test]
        public void ChangeState_WhenSameState_ReturnsFalseAndDoesNotFireEvent()
        {
            var machine = new GameStateMachine(GameState.Playing);
            int eventCount = 0;
            machine.OnStateChanged += (_, _) => eventCount++;

            bool changed = machine.ChangeState(GameState.Playing);

            Assert.IsFalse(changed);
            Assert.AreEqual(0, eventCount);
        }

        [Test]
        public void PauseAndResume_OnlyWorkInValidStates()
        {
            var machine = new GameStateMachine(GameState.MainMenu);

            Assert.IsFalse(machine.Pause());
            Assert.IsFalse(machine.Resume());
            Assert.IsFalse(machine.ChangeState(GameState.Paused));

            machine.ChangeState(GameState.Playing);
            Assert.IsTrue(machine.Pause());
            Assert.AreEqual(GameState.Paused, machine.CurrentState);

            Assert.IsTrue(machine.Resume());
            Assert.AreEqual(GameState.Playing, machine.CurrentState);
        }

        [Test]
        public void ChangeState_RejectsInvalidTransitions()
        {
            var bootMachine = new GameStateMachine(GameState.Boot);
            Assert.IsFalse(bootMachine.ChangeState(GameState.Paused));
            Assert.IsFalse(bootMachine.ChangeState(GameState.GameOver));

            var gameOverMachine = new GameStateMachine(GameState.GameOver);
            Assert.IsFalse(gameOverMachine.ChangeState(GameState.Paused));
        }
    }
}
