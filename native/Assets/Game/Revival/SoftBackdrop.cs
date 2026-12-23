// REVIVAL: a faint, soft oval behind a text that stands right on the battle map, so it stays readable on a bright one (the snow of Christmas
// (2026) and the yellow, see-through "Tap!" under a hero with full energy). It follows the text: shown and hidden with it, as wide as it is.
using UnityEngine;
using UnityEngine.UI;

namespace Revival.Game
{
    public class SoftBackdrop : MonoBehaviour
    {
        static readonly Color Tint = new Color(0.08f, 0.05f, 0.03f, 0.55f);   // dark wood brown, the strength in the middle
        static Sprite _oval;

        Text _text;
        RectTransform _back;
        string _shown;

        /// <summary>Gives the text of `label` its backdrop (once).</summary>
        public static void Behind(GameObject label)
        {
            if (label != null && label.GetComponent<SoftBackdrop>() == null && label.GetComponent<Text>() != null) label.AddComponent<SoftBackdrop>();
        }

        void Awake()
        {
            _text = GetComponent<Text>();
            Color c = _text.color;
            _text.color = new Color(c.r, c.g, c.b, 1f);   // see-through (60%) it would mix with the backdrop
            var go = new GameObject("SoftBackdrop", typeof(RectTransform), typeof(Image));
            _back = (RectTransform)go.transform;
            _back.SetParent(transform.parent, false);
            _back.SetSiblingIndex(transform.GetSiblingIndex());   // drawn before the text
            var image = go.GetComponent<Image>();
            image.sprite = Oval();
            image.color = Tint;
            image.raycastTarget = false;
        }

        void OnEnable()
        {
            _back.gameObject.SetActive(true);
            _shown = null;
        }

        void OnDisable()
        {
            if (_back != null) _back.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (_back != null) Destroy(_back.gameObject);
        }

        void LateUpdate()
        {
            if (_shown == _text.text) return;   // (the language text arrives after the first frame)
            _shown = _text.text;
            var rt = _text.rectTransform;
            float scale = rt.localScale.x;      // the game's AutoScaleText draws texts twice as large at half the scale
            _back.anchorMin = rt.anchorMin;
            _back.anchorMax = rt.anchorMax;
            _back.anchoredPosition = rt.anchoredPosition;
            _back.sizeDelta = new Vector2(Mathf.Min(_text.preferredWidth, rt.rect.width) * scale + 44f, _text.fontSize * scale + 16f);
        }

        static Sprite Oval()
        {
            if (_oval != null) return _oval;
            const int w = 64, h = 32;
            var picture = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "SoftBackdrop" };
            var pixels = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f) / w * 2f - 1f, dy = (y + 0.5f) / h * 2f - 1f;
                    float a = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.35f, 1f, Mathf.Sqrt(dx * dx + dy * dy)));
                    pixels[y * w + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            }
            picture.SetPixels32(pixels);
            picture.Apply(false, true);
            return _oval = Sprite.Create(picture, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
        }
    }
}
