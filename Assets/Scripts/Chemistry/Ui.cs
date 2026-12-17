using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AtomicCrush
{
    /// <summary>Petites fonctions pour construire l'interface par le code (mêmes couleurs partout).</summary>
    public static class Ui
    {
        public static readonly Color Panel = new Color(0.06f, 0.09f, 0.20f, 0.92f);
        public static readonly Color Card = new Color(0.13f, 0.19f, 0.36f, 1f);
        public static readonly Color Accent = new Color(1f, 0.83f, 0.29f);
        public static readonly Color Good = new Color(0.22f, 0.72f, 0.42f);
        public static readonly Color Bad = new Color(0.86f, 0.29f, 0.29f);

        static Sprite s_Rounded, s_Circle, s_Star;

        public static Sprite Rounded => s_Rounded != null ? s_Rounded : s_Rounded = Create(64, 20f, p => Vector2.Max(new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - Vector2.one * 12f, Vector2.zero).magnitude - 19f);
        public static Sprite Circle => s_Circle != null ? s_Circle : s_Circle = Create(128, 0f, p => p.magnitude - 62f);
        public static Sprite Star => s_Star != null ? s_Star : s_Star = Create(128, 0f, StarDistance);

        static float StarDistance(Vector2 p)
        {
            float angle = Mathf.Repeat(Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg, 72f) - 36f;
            float t = Mathf.Abs(angle) / 36f; // 0 entre deux branches, 1 au bout d'une branche
            return p.magnitude - Mathf.Lerp(27f, 60f, t * t * (0.6f + 0.4f * t));
        }

        static Sprite Create(int size, float border, System.Func<Vector2, float> distance)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float alpha = Mathf.Clamp01(0.5f - distance(new Vector2(x + 0.5f - size / 2f, y + 0.5f - size / 2f)));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect, Vector4.one * border);
        }

        /// <param name="anchor">Point d'accroche dans le parent, de (0, 0) en bas à gauche à (1, 1) en haut à droite.</param>
        public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static RectTransform Stretch(Transform parent, string name)
        {
            var rect = Rect(parent, name, Vector2.one * 0.5f, Vector2.zero, Vector2.zero);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            return rect;
        }

        public static Image Box(Transform parent, string name, Color color, Vector2 anchor, Vector2 position, Vector2 size, Sprite sprite = null)
        {
            var image = Rect(parent, name, anchor, position, size).gameObject.AddComponent<Image>();
            image.sprite = sprite != null ? sprite : Rounded;
            image.type = sprite != null ? Image.Type.Simple : Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI Label(Transform parent, string text, float size, Vector2 anchor, Vector2 position, Vector2 dimensions,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var label = Rect(parent, "Texte", anchor, position, dimensions).gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.color = Color.white;
            label.alignment = alignment;
            label.raycastTarget = false;
            return label;
        }

        public static Button Button(Transform parent, string text, float size, Color color, Vector2 anchor, Vector2 position, Vector2 dimensions, UnityAction action)
        {
            var image = Box(parent, "Bouton " + text, color, anchor, position, dimensions);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(action);
            Label(image.transform, text, size, Vector2.one * 0.5f, Vector2.zero, dimensions).fontStyle = FontStyles.Bold;
            return button;
        }

        /// <summary>Pastille colorée avec le symbole de l'élément : la couleur seule ne suffit pas aux daltoniens.</summary>
        public static Image Atom(Transform parent, Element element, Vector2 anchor, Vector2 position, float diameter)
        {
            var rim = Box(parent, element.Symbol, new Color(1f, 1f, 1f, 0.85f), anchor, position, Vector2.one * diameter, Circle);
            var disc = Box(rim.transform, "Fond", element.Color, Vector2.one * 0.5f, Vector2.zero, Vector2.one * (diameter - 6f), Circle);
            var label = Label(disc.transform, element.Symbol, diameter * 0.48f, Vector2.one * 0.5f, Vector2.zero, Vector2.one * diameter);
            label.color = element.LabelColor;
            label.fontStyle = FontStyles.Bold;
            return rim;
        }
    }
}
