// REVIVAL: cosmetics the player does not have are shown too: gray, with a lock, after the owned ones. Card backs, monuments and maps in the
// Cosmetics window and the portrait frames of the profile (the original left them out; a tap says where they come from, the tips are
// from tools/content_lock_tips.py), and a hero's skins (listed since the first port, but the original's lock was never put into
// that prefab). Not the emotes, and not the portraits: there are hundreds.
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Revival.Game
{
    public static class CosmeticLocks
    {
        static Material _gray;

        /// <summary>The gray the original gives monuments one does not have.</summary>
        static Material Gray
        {
            get
            {
                if (_gray == null) _gray = AssetBundleManager.Instance.LoadAsset<Material>("Assets/HotRes/UI/UI_Common/UI_Common_GrayHightLight.mat");
                return _gray;
            }
        }

        public static void SetGray(Image icon, bool gray)
        {
            if (icon == null) return;
            icon.material = gray ? Gray : null;
            // its shader (UI/SpriteHighLight) reads the colour as settings: r extra light, g saturation, b brightness
            icon.color = gray ? new Color(0f, 0.08f, 0.62f, 1f) : Color.white;
        }

        /// <summary>The lock of a skin in the hero's skin window, as the card frames window has it (made on first use).</summary>
        public static GameObject AddLock(Transform cell)
        {
            var go = new GameObject("Locked", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(cell, false);
            rt.anchorMin = rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(-16f, 2f);
            rt.sizeDelta = new Vector2(32f, 41f);
            var image = go.GetComponent<Image>();
            image.sprite = UITools.LoadObject<Sprite>("Assets/HotRes/UI/UI_Common/UI_Common_LockIcon.png");
            image.raycastTarget = false;
            return go;
        }
    }
}
