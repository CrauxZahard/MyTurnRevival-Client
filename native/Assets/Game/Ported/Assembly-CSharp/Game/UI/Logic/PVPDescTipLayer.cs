// Ported from the 2.1 arm64 build (Game.UI.Logic.PVPDescTipLayer). All methods ported, incl. the .ctor initializers
// (ArrowOffset = 19, basePosition = Vector3.zero) and ArrowOffset's [Header] (string from the .so).
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class PVPDescTipLayer : BaseDialogLayer
	{
		public enum Style
		{
			BaseTop = 0,
			BaseLeft = 1,
			BaseRight = 2,
			BaseBottom = 3
		}

		public const string DescKey = "Desc";

		public const string StyleKey = "Style";

		public const string BasePositionKey = "BasePosition";

		public RectTransform TransformArrowTop;

		public RectTransform TransformArrowLeft;

		public RectTransform TransformArrowRight;

		public RectTransform TransformArrowBottom;

		public Image ImageBg;

		public Text TextDesc;

		public Style TipStyle;

		[Header("Tip Arrow Offset to the text desc rect")]
		public float ArrowOffset = 19f;

		public Vector3 basePosition = Vector3.zero;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				if (TextDesc != null)
				{
					TextDesc.text = extras.GetString(DescKey);
				}
				TipStyle = (Style)extras.GetInt(StyleKey);
				basePosition = (Vector3)extras.GetObject(BasePositionKey);
				RefreshArrow();
				ResetLayout();
			}
		}

		public void Refresh()
		{
			RefreshArrow();
			ResetLayout();
		}

		public void RefreshArrow()
		{
			if (TransformArrowTop != null)
			{
				TransformArrowTop.gameObject.SetActive(TipStyle == Style.BaseTop);
			}
			if (TransformArrowLeft != null)
			{
				TransformArrowLeft.gameObject.SetActive(TipStyle == Style.BaseLeft);
			}
			if (TransformArrowRight != null)
			{
				TransformArrowRight.gameObject.SetActive(TipStyle == Style.BaseRight);
			}
			if (TransformArrowBottom != null)
			{
				TransformArrowBottom.gameObject.SetActive(TipStyle == Style.BaseBottom);
			}
		}

		// Sizes the background to the text plus the sprite border, then puts it (and the arrow) on the style's side of
		// basePosition.
		public void ResetLayout()
		{
			if (ImageBg == null)
			{
				return;
			}
			Vector2 textSize = Vector2.zero;
			if (TextDesc != null)
			{
				_ = TextDesc.rectTransform.sizeDelta;
				textSize = new Vector2(TextDesc.preferredWidth, TextDesc.preferredHeight);
				TextDesc.rectTransform.sizeDelta = textSize;
			}
			_ = ImageBg.rectTransform.sizeDelta;
			float width = textSize.x + (ImageBg.sprite.border.x + ImageBg.sprite.border.z);
			float height = textSize.y + (ImageBg.sprite.border.y + ImageBg.sprite.border.w);
			ImageBg.rectTransform.sizeDelta = new Vector2(width, height);
			Vector3 local = base.transform.InverseTransformPoint(basePosition);
			float x = local.x;
			float y = local.y;
			switch (TipStyle)
			{
			case Style.BaseTop:
				y = local.y - (height * 0.5f + ArrowOffset);
				if (TransformArrowTop != null)
				{
					TransformArrowTop.localPosition = new Vector3(local.x, local.y + ArrowOffset * -0.5f, 0f);
				}
				break;
			case Style.BaseLeft:
				x = local.x + (width * 0.5f + ArrowOffset);
				if (TransformArrowLeft != null)
				{
					TransformArrowLeft.localPosition = new Vector3(local.x + ArrowOffset * 0.5f, local.y, 0f);
				}
				break;
			case Style.BaseRight:
				x = local.x - (width * 0.5f + ArrowOffset);
				if (TransformArrowRight != null)
				{
					TransformArrowRight.localPosition = new Vector3(local.x + ArrowOffset * -0.5f, local.y, 0f);
				}
				break;
			case Style.BaseBottom:
				y = local.y + (height * 0.5f + ArrowOffset);
				if (TransformArrowBottom != null)
				{
					TransformArrowBottom.localPosition = new Vector3(local.x, local.y + ArrowOffset * 0.5f, 0f);
				}
				break;
			}
			ImageBg.rectTransform.localPosition = new Vector3(x, y, 0f);
		}
	}
}
