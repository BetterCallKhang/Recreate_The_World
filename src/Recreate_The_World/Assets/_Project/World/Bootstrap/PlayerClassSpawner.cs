using Game.Core.Common.Enums;
using Game.Core.Managers;
using Game.Core.Services;
using Game.World.Camera;
using UnityEngine;

namespace Game.World.Bootstrap
{
    // Sinh (hoặc bật) đúng nhân vật tương ứng với CharacterClass người chơi đã chọn khi vào scene gameplay.
    public sealed class PlayerClassSpawner : MonoBehaviour
    {
        [Header("Prefabs theo Class (ưu tiên dùng khi không gán sẵn object trong Scene)")]
        [Tooltip("Prefab cho class Warrior (Raito).")]
        [SerializeField]
        private GameObject _warriorPrefab;

        [Tooltip("Prefab cho class Archer.")]
        [SerializeField]
        private GameObject _archerPrefab;

        [Tooltip("Prefab cho class Mage.")]
        [SerializeField]
        private GameObject _magePrefab;

        [Header("Hoặc gán sẵn nhân vật đặt trực tiếp trong Scene")]
        [SerializeField]
        private GameObject _warriorSceneObject;

        [SerializeField]
        private GameObject _archerSceneObject;

        [SerializeField]
        private GameObject _mageSceneObject;

        [Header("Vị trí xuất hiện & Camera")]
        [Tooltip(
            "Điểm xuất hiện của nhân vật. Nếu để trống sẽ dùng vị trí của PlayerClassSpawner."
        )]
        [SerializeField]
        private Transform _spawnPoint;

        [SerializeField]
        private PlayerCameraController _cameraController;

        public GameObject ActivePlayerObject { get; private set; }

        private void Start()
        {
            CharacterClass selectedClass =
                GameManager.Instance != null
                    ? GameManager.Instance.SelectedCharacterClass
                    : CharacterSelectionSession.Instance.SelectedClass;

            ActivePlayerObject = ResolveOrSpawnCharacter(selectedClass);

            if (ActivePlayerObject != null)
            {
                ActivePlayerObject.tag = "Player";

                if (_cameraController == null)
                {
                    _cameraController = FindFirstObjectByType<PlayerCameraController>();
                }

                if (_cameraController != null)
                {
                    _cameraController.SetFollowTarget(ActivePlayerObject.transform);
                }
            }

            GameManager.Instance?.InputReader?.EnableGameplayInput();
        }

        private GameObject ResolveOrSpawnCharacter(CharacterClass selectedClass)
        {
            if (HasAnySceneObject())
            {
                return ActivateSceneCharacter(selectedClass);
            }

            GameObject prefab = GetPrefabForClass(selectedClass);
            if (prefab == null)
            {
                Debug.LogWarning(
                    $"[PlayerClassSpawner] Chưa gán Prefab cho class {selectedClass}."
                );
                return null;
            }

            Vector3 position = _spawnPoint != null ? _spawnPoint.position : transform.position;
            Quaternion rotation = _spawnPoint != null ? _spawnPoint.rotation : Quaternion.identity;

            return Instantiate(prefab, position, rotation);
        }

        private bool HasAnySceneObject()
        {
            return _warriorSceneObject != null
                || _archerSceneObject != null
                || _mageSceneObject != null;
        }

        private GameObject ActivateSceneCharacter(CharacterClass selectedClass)
        {
            SetObjectActive(_warriorSceneObject, selectedClass == CharacterClass.Warrior);
            SetObjectActive(_archerSceneObject, selectedClass == CharacterClass.Archer);
            SetObjectActive(_mageSceneObject, selectedClass == CharacterClass.Mage);

            GameObject active = selectedClass switch
            {
                CharacterClass.Warrior => _warriorSceneObject,
                CharacterClass.Archer => _archerSceneObject,
                CharacterClass.Mage => _mageSceneObject,
                _ => _warriorSceneObject,
            };

            if (active != null && _spawnPoint != null)
            {
                active.transform.SetPositionAndRotation(_spawnPoint.position, _spawnPoint.rotation);
            }

            return active;
        }

        private GameObject GetPrefabForClass(CharacterClass selectedClass)
        {
            return selectedClass switch
            {
                CharacterClass.Warrior => _warriorPrefab,
                CharacterClass.Archer => _archerPrefab,
                CharacterClass.Mage => _magePrefab,
                _ => _warriorPrefab,
            };
        }

        private static void SetObjectActive(GameObject target, bool isActive)
        {
            if (target != null)
            {
                target.SetActive(isActive);
            }
        }
    }
}
