// REVIVAL: the "Battle map" entry on the Cosmetics page and its popup: a picture of each battle map, the chosen one marked.
// The choice (BattleMaps) applies from the next battle.
using System;
using System.Collections.Generic;
using Revival.Game.Core;
using UnityEngine;
using UnityEngine.UI;
using AssetBundleManager = global::Game.Manager.AssetBundleManager;

namespace Revival.Game.Battle
{
    [RevivalModule(Order = 210)]
    public sealed class BattleMapPicker : RevivalModule
    {
        const string Screen = "UI_Lobby_MyCollecting_Prefab";   // Collection -> Cosmetics
        const string ButtonName = "RevivalBattleMapButton";
        const string PopupName = "RevivalBattleMaps";
        const string PopupSprite = "Assets/HotRes/UI/UI_Common/UI_Common_Popup01.png";
        const string CloseSprite = "Assets/HotRes/UI/UI_Common/UI_Common_Window/UI_Common_NewCloseBTN.png";

        const float CardW = 232f, CardH = 131f, Gap = 14f;
        static readonly Color Brown = new Color(0.42f, 0.24f, 0.12f, 1f);
        static readonly Color Gold = new Color(1f, 0.76f, 0.16f, 1f);

        GameObject _popup;
        Font _font;
        readonly List<RenderTexture> _pictures = new List<RenderTexture>();
        readonly Dictionary<string, GameObject> _marks = new Dictionary<string, GameObject>();

        public override string Name
        {
            get { return "BattleMapPicker"; }
        }

        public override void OnInit()
        {
            RevivalHooks.On(RevivalHooks.LayerEnter, Screen, OnScreen);
            RevivalHooks.On(RevivalHooks.LayerExit, Screen, (name, go) => Close());
            RevivalHooks.On(RevivalHooks.LayerDestroy, Screen, (name, go) => Close());
        }

        public override void Reset()
        {
            Close();
        }

        // A fourth entry under the dialog's tabs (Card backs, Emotes, Monuments), drawn like them. It opens the popup
        // instead of switching the list, so it is not part of their toggle group.
        void OnScreen(string name, GameObject screen)
        {
            Transform panel = screen.transform.Find("Panel/Background");
            var tabs = panel != null ? panel.Find("ToggleGroup") as RectTransform : null;
            if (tabs == null || tabs.childCount == 0)
            {
                RevivalUI.Log("BattleMapPicker", "no tabs on " + name);
                return;
            }
            if (panel.Find(ButtonName) != null)
            {
                return;
            }
            var last = (RectTransform)tabs.GetChild(tabs.childCount - 1);
            var look = last.Find("Background");
            var title = last.GetComponentInChildren<Text>(true);
            if (look == null || title == null)
            {
                RevivalUI.Log("BattleMapPicker", "the tabs of " + name + " changed");
                return;
            }
            _font = title.font;

            RectTransform rt = Box(panel, ButtonName, tabs.anchorMin, Vector2.zero, last.rect.size);
            rt.pivot = tabs.pivot;
            rt.anchoredPosition = tabs.anchoredPosition - new Vector2(0f, tabs.childCount * last.rect.height);

            GameObject back = UnityEngine.Object.Instantiate(look.gameObject, rt, false);
            var chosen = back.transform.Find("Checkmark");
            if (chosen != null)
            {
                chosen.gameObject.SetActive(false);
            }

            Text label = UnityEngine.Object.Instantiate(title.gameObject, rt, false).GetComponent<Text>();
            foreach (var other in label.GetComponents<MonoBehaviour>())
            {
                if (!(other is Graphic))
                {
                    UnityEngine.Object.DestroyImmediate(other);   // the translator would put the copied tab's word back
                }
            }
            label.text = "Battle map";
            label.raycastTarget = false;

            Press(rt.gameObject, back.GetComponent<Image>(), Open);
        }

        void Open()
        {
            if (_popup != null)
            {
                return;
            }
            _popup = RevivalUI.Layer(PopupName, 0.6f);
            if (_popup == null)
            {
                return;
            }
            // the backdrop is a sibling of the panel: a tap on the panel must not close the popup
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform back = Box(_popup.transform, "Backdrop", middle, Vector2.zero, new Vector2(4000f, 3000f));
            Press(back.gameObject, Picture(back.gameObject, null, Color.clear), Close);

            BattleMap[] maps = BattleMaps.All;
            float width = maps.Length * CardW + (maps.Length + 1) * Gap + 20f;
            RectTransform panel = Box(_popup.transform, "Panel", middle, Vector2.zero, new Vector2(width, 300f));
            Picture(panel.gameObject, Sprite(PopupSprite), Color.white);
            Label(panel, "Battle Map", 30, Brown, new Vector2(0f, 108f), new Vector2(500f, 50f));

            RectTransform close = Box(panel, "Close", new Vector2(1f, 1f), new Vector2(22f, 18f), new Vector2(74f, 63f));
            Press(close.gameObject, Picture(close.gameObject, Sprite(CloseSprite), Color.white), Close);

            for (int i = 0; i < maps.Length; i++)
            {
                Card(panel, maps[i], (i - (maps.Length - 1) / 2f) * (CardW + Gap));
            }
            Mark();
        }

        void Card(Transform panel, BattleMap map, float x)
        {
            var middle = new Vector2(0.5f, 0.5f);
            // the gold frame behind the chosen card
            RectTransform mark = Box(panel, "Mark " + map.Id, middle, new Vector2(x, 0f), new Vector2(CardW + 10f, CardH + 10f));
            Picture(mark.gameObject, null, Gold).raycastTarget = false;
            _marks[map.Id] = mark.gameObject;

            RectTransform card = Box(panel, map.Id, middle, new Vector2(x, 0f), new Vector2(CardW, CardH));
            var picture = card.gameObject.AddComponent<RawImage>();
            picture.color = Color.black;
            try
            {
                GameObject board = BattleMaps.Spawn(map, null);
                if (board != null)
                {
                    RenderTexture shot = BattleMapPreview.Render(board, 640, 360);
                    _pictures.Add(shot);
                    picture.texture = shot;
                    picture.color = Color.white;
                }
            }
            catch (Exception e)
            {
                RevivalUI.Log("BattleMapPicker", "preview " + map.Id + ": " + e.Message);
            }
            string id = map.Id;
            Press(card.gameObject, picture, () =>
            {
                BattleMaps.Select(id);
                Mark();
            });
            Label(panel, map.Title, 24, Brown, new Vector2(x, -CardH / 2f - 30f), new Vector2(CardW, 36f));
        }

        void Mark()
        {
            string chosen = BattleMaps.Selected.Id;
            foreach (KeyValuePair<string, GameObject> m in _marks)
            {
                m.Value.SetActive(m.Key == chosen);
            }
        }

        void Close()
        {
            if (_popup != null)
            {
                UnityEngine.Object.Destroy(_popup);
                _popup = null;
            }
            _marks.Clear();
            foreach (RenderTexture picture in _pictures)
            {
                picture.Release();
                UnityEngine.Object.Destroy(picture);
            }
            _pictures.Clear();
        }

        // ------------------------------------------------------------------------------------------------- UI helpers
        static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        static Image Picture(GameObject go, Sprite sprite, Color color)
        {
            Image image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            return image;
        }

        static void Press(GameObject go, Graphic graphic, Action action)
        {
            Button button = go.AddComponent<Button>();
            button.targetGraphic = graphic;
            RevivalUI.OnClick(go, () =>
            {
                RevivalUI.PlayClick();
                action();
            });
        }

        void Label(Transform parent, string str, int size, Color color, Vector2 position, Vector2 box)
        {
            RectTransform rt = Box(parent, "Label", new Vector2(0.5f, 0.5f), position, box);
            Text text = rt.gameObject.AddComponent<Text>();
            text.font = _font != null ? _font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            text.text = str;
        }

        static Sprite Sprite(string path)
        {
            try
            {
                return AssetBundleManager.Instance.LuaLoadSprite(path);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
