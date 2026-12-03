// REVIVAL: keeps the game at 16:9 on desktop, so resizing the window or switching between windowed and fullscreen only
// scales the picture. The 2.1 client ran on phones, whose screen never changes: its UI scales by height from 1280x720
// (CanvasScaler, match height), the battle camera adapts its projection to Screen.width/height every frame
// (PerspectiveResolutionAdapt) and hero bars rescale from Screen size, so any other aspect lays the game out differently
// (wider/narrower board, UI moving apart).
// Windowed: once a resize settles, the window snaps back to 16:9, following the side the player dragged.
// Fullscreen: the game renders at the largest 16:9 size that fits the display (bars on other displays).
using UnityEngine;

namespace Revival.Game
{
    public class ScreenAspect : MonoBehaviour
    {
        const float Aspect = 16f / 9f;
        const float Settle = 0.3f;   // seconds without size changes before snapping (a window drag is many changes)

        int _w, _h, _appliedW, _appliedH;
        FullScreenMode _mode;
        float _changedAt = -1f;

        void Start()
        {
            _w = _appliedW = Screen.width;
            _h = _appliedH = Screen.height;
            _mode = Screen.fullScreenMode;
            Apply();
        }

        void Update()
        {
            if (Screen.width != _w || Screen.height != _h || Screen.fullScreenMode != _mode)
            {
                _w = Screen.width;
                _h = Screen.height;
                _mode = Screen.fullScreenMode;
                _changedAt = Time.unscaledTime;
                return;
            }
            if (_changedAt >= 0f && Time.unscaledTime - _changedAt >= Settle)
            {
                _changedAt = -1f;
                Apply();
            }
        }

        void Apply()
        {
            if (Application.isBatchMode || Application.isMobilePlatform)
            {
                return;
            }
            int w = Screen.width, h = Screen.height;
            if (w <= 0 || h <= 0)
            {
                return;
            }
            int tw, th;
            if (Screen.fullScreenMode == FullScreenMode.Windowed)
            {
                if (Mathf.Abs((float)w / h - Aspect) < 0.005f)
                {
                    _appliedW = w;
                    _appliedH = h;
                    return;
                }
                // follow the side that changed more since the last size we set
                bool widthLed = Mathf.Abs(w - _appliedW) >= Mathf.Abs(h - _appliedH);
                tw = widthLed ? w : Mathf.RoundToInt(h * Aspect);
                th = widthLed ? Mathf.RoundToInt(w / Aspect) : h;
                // stay on the display
                DisplayInfo d = Screen.mainWindowDisplayInfo;
                if (d.height > 0 && th > d.height - 80) { th = d.height - 80; tw = Mathf.RoundToInt(th * Aspect); }
                if (d.width > 0 && tw > d.width) { tw = d.width; th = Mathf.RoundToInt(tw / Aspect); }
            }
            else
            {
                DisplayInfo d = Screen.mainWindowDisplayInfo;
                int dw = d.width > 0 ? d.width : Screen.currentResolution.width;
                int dh = d.height > 0 ? d.height : Screen.currentResolution.height;
                if ((float)dw / dh > Aspect) { th = dh; tw = Mathf.RoundToInt(dh * Aspect); }
                else { tw = dw; th = Mathf.RoundToInt(dw / Aspect); }
                if (tw == w && th == h)
                {
                    return;
                }
            }
            _appliedW = tw;
            _appliedH = th;
            Screen.SetResolution(tw, th, Screen.fullScreenMode);
        }
    }
}
