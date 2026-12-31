using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.CharacterSelection
{
    public sealed class SkillTooltip
        : MonoBehaviour,
            IPointerEnterHandler,
            IPointerExitHandler,
            IPointerClickHandler
    {
        private TextMeshProUGUI _label;
        private string _content;
        private bool _pinned;

        public void Bind(TMP_FontAsset font, string title, string cost, string description)
        {
            if (_label == null)
            {
                CreatePanel(font);
            }

            Hide();
            _content =
                $"<size=22><color=#FFD987><b>{title}</b></color></size>   <size=17><color=#D5BCFF>{cost}</color></size><line-height=35>\n</line-height>{description}";
        }

        private void CreatePanel(TMP_FontAsset font)
        {
            var panel = new GameObject("Skill details", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(transform.parent.parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, 219);
            rect.sizeDelta = new Vector2(456, 126);
            var background = panel.GetComponent<Image>();
            background.color = new Color32(37, 16, 61, 255);
            background.raycastTarget = false;
            var border = panel.AddComponent<Outline>();
            border.effectDistance = new Vector2(2, -2);
            border.effectColor = new Color32(194, 134, 248, 255);

            AddTrim(rect, new Vector2(420, 2), new Vector2(0, -41), new Color32(136, 79, 182, 255));
            foreach (int side in new[] { -1, 1 })
            {
                AddTrim(
                    rect,
                    new Vector2(8, 8),
                    new Vector2(side * 210, -41),
                    new Color32(234, 181, 255, 255)
                ).localRotation = Quaternion.Euler(0, 0, 45);
            }

            _label = new GameObject(
                "Description",
                typeof(RectTransform)
            ).AddComponent<TextMeshProUGUI>();
            _label.rectTransform.SetParent(rect, false);
            _label.rectTransform.anchorMin = Vector2.zero;
            _label.rectTransform.anchorMax = Vector2.one;
            _label.rectTransform.offsetMin = new Vector2(18, 6);
            _label.rectTransform.offsetMax = new Vector2(-18, -10);
            _label.font = font;
            _label.fontSize = 19;
            _label.enableAutoSizing = true;
            _label.fontSizeMin = 16;
            _label.fontSizeMax = 19;
            _label.lineSpacing = 2;
            _label.alignment = TextAlignmentOptions.TopLeft;
            _label.raycastTarget = false;
        }

        private static RectTransform AddTrim(
            RectTransform parent,
            Vector2 size,
            Vector2 pos,
            Color color
        )
        {
            var image = new GameObject(
                "Trim",
                typeof(RectTransform),
                typeof(Image)
            ).GetComponent<Image>();
            image.raycastTarget = false;
            image.color = color;
            var rect = image.rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;
            return rect;
        }

        private void Show()
        {
            foreach (Transform slot in transform.parent)
            {
                if (slot != transform && slot.TryGetComponent<SkillTooltip>(out var other))
                {
                    other.Hide();
                }
            }

            var panel = (RectTransform)_label.transform.parent;
            panel.SetAsLastSibling();
            _label.text = _content;
            panel.gameObject.SetActive(true);
            float height = _label.GetPreferredValues(_content, 420, Mathf.Infinity).y + 20;
            panel.sizeDelta = new Vector2(456, Mathf.Clamp(height, 110, 126));
        }

        public void Hide()
        {
            _pinned = false;
            if (_label != null)
            {
                _label.transform.parent.gameObject.SetActive(false);
            }
        }

        public void OnPointerEnter(PointerEventData eventData) => Show();

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!_pinned)
            {
                Hide();
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_pinned)
            {
                Hide();
                return;
            }

            Show();
            _pinned = true;
        }
    }
}
