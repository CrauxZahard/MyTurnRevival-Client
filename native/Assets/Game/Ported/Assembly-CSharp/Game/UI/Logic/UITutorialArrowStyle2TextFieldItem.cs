// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialArrowStyle2TextFieldItem). All methods ported, incl.
// <>c__DisplayClass2_0.<Create>b__0. GetArrowAngle's angle table was read from the .so. Revival: none needed.
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_ArrowStyle2TextField_Item")]
	public class UITutorialArrowStyle2TextFieldItem : UITutorialArrowStyle1TextFieldItem
	{
		protected override void SetArrowLayout()
		{
			Vector2 anchoredPosition = Vector2.zero;
			if (_arrowedTextField == null)
			{
				return;
			}
			int arrowAlignment = _arrowedTextField.ArrowAlignment;
			int arrowDirection = _arrowedTextField.ArrowDirection;
			switch ((ArrowAlignment)arrowAlignment)
			{
			case ArrowAlignment.Bottom:
				ArrowTrans.anchorMax = new Vector2(0.5f, 1f);
				ArrowTrans.anchorMin = new Vector2(0.5f, 1f);
				ArrowTrans.pivot = new Vector2(0.5f, 1f);
				anchoredPosition = new Vector2(0f, 0f - RectTrans.sizeDelta.y - Offset.y);
				break;
			case ArrowAlignment.Right:
				ArrowTrans.anchorMax = new Vector2(0f, 0.5f);
				ArrowTrans.anchorMin = new Vector2(0f, 0.5f);
				ArrowTrans.pivot = new Vector2(0f, 0.5f);
				anchoredPosition = new Vector2(RectTrans.sizeDelta.x + Offset.x, 0f);
				break;
			case ArrowAlignment.Top:
				ArrowTrans.anchorMax = new Vector2(0.5f, 1f);
				ArrowTrans.anchorMin = new Vector2(0.5f, 1f);
				ArrowTrans.pivot = new Vector2(0.5f, 0f);
				anchoredPosition = new Vector2(0f, Offset.y);
				break;
			}
			ArrowTrans.localEulerAngles = new Vector3(0f, 0f, GetArrowAngle((ArrowDirection)arrowDirection));
			ArrowTrans.anchoredPosition = anchoredPosition;
		}

		protected override float GetArrowAngle(ArrowDirection direction)
		{
			switch (direction)
			{
			case ArrowDirection.Left:
				return 90f;
			case ArrowDirection.Down:
				return 180f;
			case ArrowDirection.Right:
				return 270f;
			case ArrowDirection.Up:
				return 360f;
			default:
				return 180f;
			}
		}

		public new static void Create(TutorialModel.TutorialArrowedTextField arrowedTextField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("ArrowStyle1TextField", arrowedTextField);
			UIView<UITutorialArrowStyle2TextFieldItem>.LoadAsync(parent, delegate(UITutorialArrowStyle2TextFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
