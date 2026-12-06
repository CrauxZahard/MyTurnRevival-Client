// REVIVAL: the leaderboards' month pickers (UIRankView / UILobbyArenaNormalRankLayer .DropdownDate). Their template's Viewport
// is inset by 60 px (anchored to the list's edges, offsets top -14 / total -60), but UnityEngine.UI.Dropdown sizes the list to
// its rows alone (Show: "extraSpace" is taken off; 55 px for one row, same in Unity 2018 and 6), so the Viewport got a negative
// height and its Mask hid every row: the list opened as an empty plank. The Viewport is stretched over the list instead, and
// the list is made as tall as its rows (the template was sized for one), as content/lua/RankedMode.lua did on the live APK.
using UnityEngine;
using UnityEngine.UI;

namespace Revival.Game
{
    public static class DropdownFit
    {
        /// <summary>After the options are set: fix the template the list is built from.</summary>
        public static void Apply(Dropdown dropdown)
        {
            RectTransform template = (dropdown != null) ? dropdown.template : null;
            if (template == null) return;
            RectTransform viewport = template.Find("Viewport") as RectTransform;
            if (viewport == null) return;
            viewport.offsetMin = Vector2.zero;
            viewport.offsetMax = Vector2.zero;
            RectTransform item = viewport.Find("Content/Item") as RectTransform;
            if (item == null) return;
            float rows = item.rect.height * dropdown.options.Count;
            if (rows > template.sizeDelta.y)
            {
                template.sizeDelta = new Vector2(template.sizeDelta.x, rows);
            }
        }
    }
}
