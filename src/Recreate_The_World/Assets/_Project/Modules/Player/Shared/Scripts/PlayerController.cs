using System.IO;
using Game.Core.Common.Entities;
using Game.Core.Common.Enums;
using Game.Core.Events;
using Game.Core.Services;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Điều phối dữ liệu runtime (PlayerState) theo kiến trúc Hybrid (DB > SO > JSON),
    // áp dụng chỉ số vào PlayerMovement mà không bao giờ ghi ngược vào ScriptableObject.
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(CharacterAnimator))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Dữ liệu định nghĩa nhân vật (Chỉ đọc)")]
        [SerializeField]
        private PlayerCharacterConfig _characterConfig;

        [SerializeField, Range(1, 30)]
        private int _initialLevel = 1;

        [Header("Tham chiếu nội bộ")]
        [SerializeField]
        private PlayerMovement _playerMovement;

        [SerializeField]
        private CharacterAnimator _characterAnimator;

        [SerializeField]
        private PlayerAttack _playerAttack;

        public PlayerState State { get; private set; }
        public CharacterStatsSource StatsSource { get; private set; }

        //Bắt đầu với Awake theo kiến trúc của Monobihavior
        private void Awake()
        {
            if (_playerMovement == null)
            {
                _playerMovement = GetComponent<PlayerMovement>();
            }

            if (_characterAnimator == null)
            {
                _characterAnimator = GetComponent<CharacterAnimator>();
            }

            if (_playerAttack == null)
            {
                TryGetComponent(out _playerAttack);
            }

            InitializePlayerState();
        }

        // Update theo vòng đời
        private void Update()
        {
            if (State != null && !State.IsDead)
            {
                State.RegenerateMana(Time.deltaTime);
            }
        }

        // Khởi tạo PlayerState runtime riêng theo ưu tiên Hybrid: DB > ScriptableObject > JSON > Fallback.
        public void InitializePlayerState(CharacterRecord overrideDbRecord = null)
        {
            CharacterClass targetClass =
                _characterConfig != null
                    ? _characterConfig.CharacterClass
                    : CharacterSelectionSession.Instance.SelectedClass;

            CharacterRecord dbRecord =
                overrideDbRecord
                ?? CharacterSelectionSession.Instance.GetDatabaseRecord(targetClass);

            CharacterStats? soStats =
                _characterConfig != null
                    ? _characterConfig.ToCharacterStats()
                    : (CharacterStats?)null;

            string charId =
                _characterConfig != null && !string.IsNullOrWhiteSpace(_characterConfig.Id)
                    ? _characterConfig.Id
                    : $"char_{targetClass.ToString().ToLowerInvariant()}";

            CharacterSnapshotJson jsonSnapshot = TryLoadJsonFallback(charId);

            CharacterStats baseStats = HybridCharacterStatsResolver.ResolveBaseStats(
                targetClass,
                dbRecord,
                soStats,
                jsonSnapshot,
                out CharacterStatsSource source
            );
            StatsSource = source;

            string charName =
                dbRecord != null && !string.IsNullOrWhiteSpace(dbRecord.Name)
                    ? dbRecord.Name
                    : (
                        _characterConfig != null
                        && !string.IsNullOrWhiteSpace(_characterConfig.CharacterName)
                            ? _characterConfig.CharacterName
                            : targetClass.ToString()
                    );

            WeaponType weaponType =
                _characterConfig != null
                    ? _characterConfig.WeaponType
                    : HybridCharacterStatsResolver.GetDefaultWeaponType(targetClass);

            DamageCategory damageCategory =
                _characterConfig != null
                    ? _characterConfig.DamageCategory
                    : HybridCharacterStatsResolver.GetDefaultDamageCategory(targetClass);

            State = new PlayerState(
                charId,
                charName,
                targetClass,
                weaponType,
                damageCategory,
                baseStats,
                _initialLevel
            );

            if (_playerMovement != null)
            {
                _playerMovement.SetMoveSpeed(State.Stats.MoveSpeed);
            }

            if (_playerAttack != null)
            {
                _playerAttack.SetAttackSpeed(State.Stats.AttackSpeed);
            }
        }

        public void TakeDamage(float amount)
        {
            if (State == null || State.IsDead || amount <= 0f)
            {
                return;
            }

            float currentHp = State.TakeDamage(amount);
            GameEventBus.PublishHealthChanged(State.CharacterId, currentHp, State.Stats.MaxHp);

            if (State.IsDead)
            {
                if (_playerMovement != null)
                {
                    _playerMovement.SetLocalControlled(false);
                }

                if (_playerAttack != null)
                {
                    _playerAttack.SetLocalControlled(false);
                }

                if (_characterAnimator != null)
                {
                    _characterAnimator.SetDead(true);
                }
            }
            else if (_characterAnimator != null)
            {
                _characterAnimator.TriggerHurt();
            }
        }

        //Hàm hồi máu cho player
        public void Heal(float amount)
        {
            if (State == null || State.IsDead || amount <= 0f)
            {
                return;
            }

            float currentHp = State.Heal(amount);
            GameEventBus.PublishHealthChanged(State.CharacterId, currentHp, State.Stats.MaxHp);
        }

        public bool TryConsumeMana(float amount)
        {
            return State != null && State.TryConsumeMana(amount);
        }

        //Hàm cập nhật level cho player
        public void SetLevel(int newLevel)
        {
            if (State == null)
            {
                return;
            }

            State.SetLevel(newLevel);
            if (_playerMovement != null)
            {
                _playerMovement.SetMoveSpeed(State.Stats.MoveSpeed);
            }

            if (_playerAttack != null)
            {
                _playerAttack.SetAttackSpeed(State.Stats.AttackSpeed);
            }

            GameEventBus.PublishHealthChanged(
                State.CharacterId,
                State.CurrentHp,
                State.Stats.MaxHp
            );
        }

        private static CharacterSnapshotJson TryLoadJsonFallback(string characterId)
        {
            if (string.IsNullOrWhiteSpace(characterId))
            {
                return null;
            }

            string path = Path.Combine(
                Application.persistentDataPath,
                "Characters",
                $"{characterId}.json"
            );
            if (!File.Exists(path))
            {
                return null;
            }

            string json = File.ReadAllText(path);
            return string.IsNullOrWhiteSpace(json)
                ? null
                : JsonUtility.FromJson<CharacterSnapshotJson>(json);
        }
    }
}
