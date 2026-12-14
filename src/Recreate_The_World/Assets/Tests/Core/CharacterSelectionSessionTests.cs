using Game.Core.Common.Enums;
using Game.Core.Managers;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    public sealed class CharacterSelectionSessionTests
    {
        [SetUp]
        public void SetUp()
        {
            CharacterSelectionSession.Instance.Clear();
            GameManager.ResetInstance();
        }

        [TearDown]
        public void TearDown()
        {
            CharacterSelectionSession.Instance.Clear();
            GameManager.ResetInstance();
        }

        [Test]
        public void DefaultState_IsWarriorAndHasNoExplicitSelection()
        {
            Assert.AreEqual(
                CharacterClass.Warrior,
                CharacterSelectionSession.Instance.SelectedClass
            );
            Assert.IsFalse(CharacterSelectionSession.Instance.HasSelection);
        }

        [Test]
        public void SelectClass_PersistsSelectedClassAndSyncsWithGameManager()
        {
            GameManager manager = GameManager.CreateInstance();
            manager.SelectCharacterClass(CharacterClass.Mage);

            Assert.IsTrue(CharacterSelectionSession.Instance.HasSelection);
            Assert.AreEqual(CharacterClass.Mage, CharacterSelectionSession.Instance.SelectedClass);
            Assert.AreEqual(CharacterClass.Mage, manager.SelectedCharacterClass);
        }

        [Test]
        public void Clear_ResetsBackToDefaultWarrior()
        {
            CharacterSelectionSession.Instance.SelectClass(CharacterClass.Archer);
            CharacterSelectionSession.Instance.Clear();

            Assert.AreEqual(
                CharacterClass.Warrior,
                CharacterSelectionSession.Instance.SelectedClass
            );
            Assert.IsFalse(CharacterSelectionSession.Instance.HasSelection);
        }
    }
}
