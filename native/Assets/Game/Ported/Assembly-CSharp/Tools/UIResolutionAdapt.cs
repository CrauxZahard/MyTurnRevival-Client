// Ported from the 2.1 arm64 IL2CPP code (Tools.UIResolutionAdapt). All ported.
using UnityEngine;

namespace Tools
{
	public class UIResolutionAdapt : MonoBehaviour
	{
		public enum AdaptType
		{
			To1280x720P = 0,
			RevertScale1280x720P = 1
		}

		public AdaptType adaptType;

		public bool IgnoreSafeArea;

		private bool _isFix;

		private float _screenWdth;

		private float _screenHeight;

		private void Start()
		{
			ResetResolutionByResolution(adaptType);
		}

		private void ResetResolution_SafeArea(AdaptType adaptType)
		{
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform == null)
			{
				return;
			}
			Resolution currentResolution = Screen.currentResolution;
			// REVIVAL: the safe area is the whole screen (docs/CLIENT_PATCHES.md, Screen.get_safeArea), so cut-out
			// phones and Android 15 edge-to-edge get no dark bars.
			Rect safeArea = new Rect(0f, 0f, Screen.width, Screen.height);
			Vector2 anchorMin = rectTransform.anchorMin;
			Vector2 anchorMax = rectTransform.anchorMax;
			switch (adaptType)
			{
			case AdaptType.To1280x720P:
				anchorMin.x = safeArea.x / (float)Screen.width;
				anchorMin.y = safeArea.y / (float)Screen.height;
				anchorMax.x = safeArea.xMax / (float)Screen.width;
				anchorMax.y = safeArea.yMax / (float)Screen.height;
				break;
			case AdaptType.RevertScale1280x720P:
				anchorMin.x = (float)Screen.width / safeArea.x;
				anchorMin.y = (float)Screen.height / safeArea.y;
				anchorMax.x = (float)Screen.width / safeArea.xMax;
				anchorMax.y = (float)Screen.height / safeArea.yMax;
				break;
			}
			rectTransform.anchorMin = anchorMin;
			rectTransform.anchorMax = anchorMax;
		}

		private void ResetResolutionByResolution(AdaptType adaptType)
		{
			if (_screenWdth == (float)Screen.width && _screenHeight == (float)Screen.height)
			{
				if (_isFix)
				{
					return;
				}
			}
			else
			{
				_isFix = false;
			}
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform == null)
			{
				return;
			}
			// The original also reads Screen.currentResolution and Screen.safeArea here without using them.
			Vector2 anchorMin = rectTransform.anchorMin;
			Vector2 anchorMax = rectTransform.anchorMax;
			Vector2 offsetMin = rectTransform.offsetMin;
			Vector2 offsetMax = rectTransform.offsetMax;
			float num = (float)Screen.width / (float)Screen.height;
			switch (adaptType)
			{
			case AdaptType.RevertScale1280x720P:
			{
				if (num < 1.7777778f)
				{
					return;
				}
				float num2 = ((float)Screen.height * -1.7777778f / (float)Screen.width + 1f) * 0.5f;
				float num3 = 1f / (num2 * -2f + 1f) - 1f;
				anchorMin.x = num3 * -0.5f;
				anchorMax.x = num3 * 0.5f + 1f;
				break;
			}
			case AdaptType.To1280x720P:
			{
				if (num < 1.7777778f)
				{
					float num4 = (float)Screen.height * 1.7777778f / (float)Screen.width;
					transform.localScale = Vector3.one / num4;
					float x = (1f - transform.localScale.x) * -0.5f * 1280f;
					float x2 = (1f - transform.localScale.x) * 0.5f * 1280f + 1f;
					rectTransform.offsetMin = new Vector2(x, offsetMin.y);
					rectTransform.offsetMax = new Vector2(x2, offsetMax.y);
					return;
				}
				transform.localScale = Vector3.one;
				int width = Screen.width;
				int height = Screen.height;
				int height2 = Screen.height;
				int width2 = Screen.width;
				float num5 = (((float)width * 720f / (float)height + -1280f) * 160f / 280f + 1280f) / 720f * (float)height2 / (float)width2;
				anchorMin.x = (1f - num5) * 0.5f;
				anchorMax.x = 1f - anchorMin.x;
				offsetMin.x = 0f;
				offsetMax.x = 0f;
				break;
			}
			}
			if (!IgnoreSafeArea)
			{
				rectTransform.anchorMin = anchorMin;
				rectTransform.anchorMax = anchorMax;
				rectTransform.offsetMin = offsetMin;
				rectTransform.offsetMax = offsetMax;
			}
			_screenWdth = Screen.width;
			_screenHeight = Screen.height;
			_isFix = true;
		}

		public void Update()
		{
			ResetResolutionByResolution(adaptType);
		}
	}
}
