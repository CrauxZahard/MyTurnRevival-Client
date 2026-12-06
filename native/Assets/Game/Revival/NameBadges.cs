// REVIVAL: badges next to player names (staff roles; more can be added from Lua, e.g. event badges). Replaces the live APK's
// content/lua/StaffBadge.lua, which had to find marked names by scanning every Text.
//
// The server decides who wears a badge (server/src/names.ts) and appends a mark to that player's name in everything it sends:
// MARK (U+2063, invisible separator) + one key character. Players cannot type these (the server removes them from chosen
// names), so a mark only ever comes from the server. The game's fonts carry empty zero-width glyphs for MARK and every key
// (tools/native_fonts.py), so a marked name shows as the plain name wherever the game prints it; PlayerName (the game's name
// label, UI_Common_PlayerName_Prefab) shows the badge on its OfficialIcon.
//
// Keys (one character each; only these are in the fonts): U+200B developer, U+200C moderator, U+200D tester, U+2060 official
// (the four names.ts ROLE_CHAR sends), free for new badges: U+2061, U+2062, U+2064, U+206A, U+206B, U+206C, U+206D, U+206E,
// U+206F.
//
// From Lua (tolua wrap Revival.Game.NameBadges):
//   Revival.Game.NameBadges.Register('\226\129\161', 'event', sprite, 1, 1, 1, 1)   -- U+2061 as UTF-8; sprite nil = gold icon
//   Revival.Game.NameBadges.Register('\226\129\161', 'event', 1, 0.8, 0.8, 1)       -- the gold icon, tinted
//   Revival.Game.NameBadges.Strip(name), .BadgeOf(name) -> id or nil, .Show(iconGameObject, name) -> shown
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Revival.Game
{
    public static class NameBadges
    {
        internal const char Mark = '⁣';

        /// <summary>The mark as a string (for Lua: tolua cannot export a char constant).</summary>
        public static string MarkText => "⁣";

        /// <summary>The characters a badge key may be (the fonts have zero-width glyphs for exactly these and Mark).</summary>
        public const string KeyChars = "\u200B\u200C\u200D\u2060\u2061\u2062\u2064\u206A\u206B\u206C\u206D\u206E\u206F";

        internal sealed class Badge
        {
            public string Id;
            public Sprite Icon;   // null: the icon's own sprite (the gold OfficialIcon)
            public Color Tint;
        }

        sealed class Original
        {
            public Sprite Sprite;
            public Color Color;
        }

        static readonly Dictionary<char, Badge> Badges = new Dictionary<char, Badge>
        {
            // tints multiply the gold icon: moderator comes out green, tester bronze (as StaffBadge.lua)
            { '\u200B', new Badge { Id = "developer", Tint = Color.white } },
            { '\u200C', new Badge { Id = "moderator", Tint = new Color(0.55f, 0.85f, 1f, 1f) } },
            { '\u200D', new Badge { Id = "tester", Tint = new Color(0.9f, 0.62f, 0.48f, 1f) } },
            { '\u2060', new Badge { Id = "official", Tint = Color.white } },
        };

        static readonly Dictionary<Image, Original> Originals = new Dictionary<Image, Original>();

        /// <summary>Adds or replaces the badge for a key character (see KeyChars). icon null = the name label's gold icon.</summary>
        public static bool Register(string key, string id, Sprite icon, float r, float g, float b, float a)
        {
            if (string.IsNullOrEmpty(key) || key.Length != 1 || KeyChars.IndexOf(key[0]) < 0)
            {
                Debug.LogWarning("[NameBadges] not a badge key: " + (key == null ? "null" : "U+" + ((int)(key.Length > 0 ? key[0] : '\0')).ToString("X4")));
                return false;
            }
            Badges[key[0]] = new Badge { Id = id, Icon = icon, Tint = new Color(r, g, b, a) };
            return true;
        }

        /// <summary>The same with the name label's own (gold) icon.</summary>
        public static bool Register(string key, string id, float r, float g, float b, float a)
        {
            return Register(key, id, null, r, g, b, a);
        }

        public static bool Unregister(string key)
        {
            return !string.IsNullOrEmpty(key) && key.Length == 1 && Badges.Remove(key[0]);
        }

        /// <summary>The name without any marks.</summary>
        public static string Strip(string name)
        {
            if (string.IsNullOrEmpty(name) || name.IndexOf(Mark) < 0)
            {
                return name;
            }
            var sb = new System.Text.StringBuilder(name.Length);
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == Mark)
                {
                    i++;   // and its key
                    continue;
                }
                sb.Append(name[i]);
            }
            return sb.ToString();
        }

        /// <summary>The id of the badge the name ends with (a registered key), else null.</summary>
        public static string BadgeOf(string name)
        {
            Badge b = Find(name);
            return b != null ? b.Id : null;
        }

        /// <summary>For Lua-built screens: shows the name's badge on an icon object (an Image; sprite and tint set, object
        /// switched on) or, without a badge, puts the icon's own look back and switches it off.</summary>
        public static bool Show(GameObject iconObject, string name)
        {
            if (iconObject == null)
            {
                return false;
            }
            Badge b = Find(name);
            Image img = iconObject.GetComponent<Image>();
            if (b != null)
            {
                Apply(img, b);
            }
            else
            {
                Restore(img);
            }
            if (iconObject.activeSelf != (b != null))
            {
                iconObject.SetActive(b != null);
            }
            return b != null;
        }

        internal static Badge Find(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length < 2 || name[name.Length - 2] != Mark)
            {
                return null;
            }
            Badge b;
            return Badges.TryGetValue(name[name.Length - 1], out b) ? b : null;
        }

        /// <summary>The badge's look on an icon Image (its own sprite and colour are kept for Restore).</summary>
        internal static void Apply(Image img, Badge b)
        {
            if (img == null)
            {
                return;
            }
            Original o = Remember(img);
            img.sprite = b.Icon != null ? b.Icon : o.Sprite;
            img.color = b.Tint;
        }

        /// <summary>The icon's own look again (after Apply; no-op otherwise).</summary>
        internal static void Restore(Image img)
        {
            Original o;
            if (img != null && Originals.TryGetValue(img, out o))
            {
                img.sprite = o.Sprite;
                img.color = o.Color;
            }
        }

        static Original Remember(Image img)
        {
            Original o;
            if (!Originals.TryGetValue(img, out o))
            {
                if (Originals.Count >= 256)
                {
                    Prune();
                }
                o = new Original { Sprite = img.sprite, Color = img.color };
                Originals[img] = o;
            }
            return o;
        }

        // icons of destroyed name labels
        static void Prune()
        {
            var gone = new List<Image>();
            foreach (var kv in Originals)
            {
                if (kv.Key == null)
                {
                    gone.Add(kv.Key);
                }
            }
            foreach (Image img in gone)
            {
                Originals.Remove(img);
            }
        }
    }
}
