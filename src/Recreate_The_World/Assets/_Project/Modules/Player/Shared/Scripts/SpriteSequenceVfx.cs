using UnityEngine;

namespace Game.Modules.Player.Shared
{
    // Phát chuỗi Sprite frame gọn nhẹ cho đạn bay (loop) hoặc vũ khí bắn (one-shot), tối ưu cho Object Pooling.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteSequenceVfx : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Sprite[] _frames;

        [SerializeField]
        private float _framesPerSecond = 14f;

        [SerializeField]
        private bool _loop = true;

        private float _timer;
        private int _currentIndex;

        public void Restart()
        {
            _timer = 0f;
            _currentIndex = 0;
            ApplyFrame(0);
        }

        private void Awake()
        {
            if (_spriteRenderer == null)
            {
                TryGetComponent(out _spriteRenderer);
            }
        }

        private void OnEnable()
        {
            Restart();
        }

        private void Update()
        {
            if (_frames == null || _frames.Length <= 1 || _framesPerSecond <= 0f)
            {
                return;
            }

            _timer += Time.deltaTime;
            float frameDuration = 1f / _framesPerSecond;
            if (_timer < frameDuration)
            {
                return;
            }

            int advance = Mathf.FloorToInt(_timer / frameDuration);
            _timer -= advance * frameDuration;

            int nextIndex = _currentIndex + advance;
            if (_loop)
            {
                nextIndex %= _frames.Length;
            }
            else if (nextIndex >= _frames.Length)
            {
                nextIndex = _frames.Length - 1;
            }

            if (nextIndex != _currentIndex)
            {
                _currentIndex = nextIndex;
                ApplyFrame(_currentIndex);
            }
        }

        private void ApplyFrame(int index)
        {
            if (_spriteRenderer == null || _frames == null || index < 0 || index >= _frames.Length)
            {
                return;
            }

            _spriteRenderer.sprite = _frames[index];
        }
    }
}
