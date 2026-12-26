using System.Collections.Generic;
using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Object Pool gọn nhẹ theo Prefab cho VFX tấn công, giảm cấp phát GC khi đánh liên tục.
    public sealed class AttackVfxPool
    {
        private readonly Dictionary<int, Queue<GameObject>> _pools =
            new Dictionary<int, Queue<GameObject>>();
        private readonly Transform _poolContainer;

        public AttackVfxPool(Transform poolContainer)
        {
            _poolContainer = poolContainer;
        }

        // Lấy 1 instance từ pool hoặc tạo mới nếu pool trống.
        public GameObject Rent(
            GameObject prefab,
            Vector3 position,
            Quaternion localRotation,
            Transform parent
        )
        {
            if (prefab == null)
            {
                return null;
            }

            int key = prefab.GetInstanceID();
            GameObject instance = null;

            if (_pools.TryGetValue(key, out Queue<GameObject> queue))
            {
                while (queue.Count > 0 && instance == null)
                {
                    instance = queue.Dequeue();
                }
            }

            if (instance == null)
            {
                instance = Object.Instantiate(prefab, position, localRotation, parent);
            }
            else
            {
                instance.transform.SetParent(parent, false);
                instance.transform.position = position;
                instance.transform.localRotation = localRotation;
                instance.transform.localScale = prefab.transform.localScale;
                instance.SetActive(true);
            }

            return instance;
        }

        // Trả instance về pool, tắt Hitbox và ẩn object để tái sử dụng cho đòn tiếp theo.
        public void Return(GameObject prefab, GameObject instance)
        {
            if (instance == null)
            {
                return;
            }

            if (prefab == null)
            {
                Object.Destroy(instance);
                return;
            }

            MeleeWeaponHitbox hitbox = instance.GetComponentInChildren<MeleeWeaponHitbox>(true);
            if (hitbox != null)
            {
                hitbox.ResetHitbox();
            }

            instance.SetActive(false);
            if (_poolContainer != null)
            {
                instance.transform.SetParent(_poolContainer, false);
            }

            int key = prefab.GetInstanceID();
            if (!_pools.TryGetValue(key, out Queue<GameObject> queue))
            {
                queue = new Queue<GameObject>();
                _pools[key] = queue;
            }

            queue.Enqueue(instance);
        }

        // Hủy toàn bộ instance đang nằm trong pool khi nhân vật bị Destroy.
        public void Clear()
        {
            foreach (Queue<GameObject> queue in _pools.Values)
            {
                while (queue.Count > 0)
                {
                    GameObject item = queue.Dequeue();
                    if (item != null)
                    {
                        Object.Destroy(item);
                    }
                }
            }

            _pools.Clear();
        }
    }
}
