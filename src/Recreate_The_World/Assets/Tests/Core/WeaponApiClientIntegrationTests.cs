using System.Threading.Tasks;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Common.Responses;
using Game.Core.Interfaces;
using Game.Core.Managers;
using Game.Core.Services;
using NUnit.Framework;

namespace Game.Tests.Core
{
    [TestFixture]
    public sealed class WeaponApiClientIntegrationTests
    {
        [TearDown]
        public void TearDown()
        {
            GameManager.ResetInstance();
            WeaponSession.Instance.Clear();
        }

        [Test]
        public void GameManager_RegisterWeaponApiClient_ExposesAndClearsOnReset()
        {
            GameManager manager = GameManager.CreateInstance();
            var fakeClient = new FakeWeaponApiClient(null);

            manager.RegisterWeaponApiClient(fakeClient);
            Assert.AreSame(fakeClient, manager.WeaponApiClient);

            GameManager.ResetInstance();
            Assert.IsNull(GameManager.Instance);
        }

        [Test]
        public void WeaponSession_StoresWeaponLoadedFromIWeaponApiClient()
        {
            WeaponRecord expected = new WeaponRecord
            {
                Id = "31000000-0000-0000-0000-000000000001",
                ItemId = WeaponRecord.StarterWarriorItemId,
                Name = "Kiếm Sắt Lính Mới",
                Rarity = "COMMON",
                RequiredLevel = 1,
                AttackBonus = 10f,
                AttackRange = 1.6f,
            };
            var fakeClient = new FakeWeaponApiClient(expected);

            ApiResult<WeaponRecord> result = fakeClient
                .GetWeaponByItemIdAsync(WeaponRecord.StarterWarriorItemId)
                .GetAwaiter()
                .GetResult();

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(WeaponRecord.StarterWarriorItemId, fakeClient.LastRequestedItemId);

            WeaponSession.Instance.SetEquippedWeapon(CharacterClass.Warrior, result.Data);
            Assert.IsTrue(WeaponSession.Instance.HasDatabaseWeapon(CharacterClass.Warrior));
            Assert.AreEqual(
                10f,
                WeaponSession.Instance.GetEquippedWeapon(CharacterClass.Warrior).AttackBonus,
                0.001f
            );
        }

        private sealed class FakeWeaponApiClient : IWeaponApiClient
        {
            private readonly WeaponRecord _weaponToReturn;

            public string LastRequestedItemId { get; private set; }

            public FakeWeaponApiClient(WeaponRecord weaponToReturn)
            {
                _weaponToReturn = weaponToReturn;
            }

            public Task<ApiResult<WeaponRecord>> GetWeaponByItemIdAsync(string itemId)
            {
                LastRequestedItemId = itemId;
                return Task.FromResult(
                    _weaponToReturn != null
                        ? ApiResult<WeaponRecord>.Success(200, _weaponToReturn)
                        : ApiResult<WeaponRecord>.Failure(404, "Not found")
                );
            }
        }
    }
}
