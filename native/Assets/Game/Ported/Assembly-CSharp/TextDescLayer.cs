// Ported from the 2.1 arm64 build (TextDescLayer). All methods ported, incl. the .cctor keys and the ctor initializer
// (descBeginOffset = zero). As in the original, the anchoredPosition/sizeDelta read in OnEnter are discarded.
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

public class TextDescLayer : BaseDialogLayer
{
	public static readonly string CreatorKey = "Creator";

	public static readonly string DescKey = "Desc";

	public static readonly string OffsetX = "OffsetX";

	public static readonly string OffsetY = "OffsetY";

	public Text TextDesc;

	public Image ImageDescBg;

	public Vector2 descBeginOffset = Vector2.zero;

	public override void OnEnter(Intent intent)
	{
		base.OnEnter(intent);
		Bundle extras = intent.GetExtras();
		GameObject creator = extras.GetObject(CreatorKey) as GameObject;
		if (creator != null)
		{
			transform.position = creator.transform.position;
		}
		descBeginOffset.x = extras.GetFloat(OffsetX);
		descBeginOffset.y = extras.GetFloat(OffsetY);
		string desc = extras.GetString(DescKey);
		if (desc != null)
		{
			TextDesc.text = desc;
		}
		RectTransform rectTransform = ImageDescBg.transform as RectTransform;
		if (rectTransform != null)
		{
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			float x = descBeginOffset.x + TextDesc.preferredWidth * -0.5f;
			float y = descBeginOffset.y + TextDesc.preferredHeight * -0.5f;
			rectTransform.sizeDelta = new Vector2(TextDesc.preferredWidth, TextDesc.preferredHeight);
			rectTransform.anchoredPosition = new Vector2(x, y);
		}
	}

	private void UpdateRect()
	{
		RectTransform rectTransform = ImageDescBg.transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.position = transform.position;
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			float x = descBeginOffset.x + TextDesc.preferredWidth * 0.5f;
			float y = descBeginOffset.y + TextDesc.preferredHeight * -0.5f;
			rectTransform.sizeDelta = new Vector2(TextDesc.preferredWidth, TextDesc.preferredHeight);
			rectTransform.anchoredPosition = new Vector2(anchoredPosition.x + x, anchoredPosition.y + y);
		}
	}

	private void Update()
	{
		UpdateRect();
	}

	public void Close()
	{
		LayerManager.CloseLayer();
	}
}
