// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialArrowStyle1TextFieldItem). All methods ported, incl. the
// .ctor (Offset = zero) and <>c__DisplayClass8_0.<Create>b__0. SetArrowLayout's switch on ArrowAlignment and
// GetArrowAngle's angle table were read from the .so. OnEnter does not call base.OnEnter (as in the original).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_ArrowStyle1TextField_Item")]
	public class UITutorialArrowStyle1TextFieldItem : UITutorialTextFieldItem
	{
		public RectTransform ArrowTrans;

		public Vector2 Offset = Vector2.zero;

		protected new const string FieldKey = "ArrowStyle1TextField";

		protected TutorialModel.TutorialArrowedTextField _arrowedTextField;

		public override void OnEnter(Bundle bundle)
		{
			if (bundle != null)
			{
				_arrowedTextField = bundle.GetObject<TutorialModel.TutorialArrowedTextField>("ArrowStyle1TextField");
				if (_arrowedTextField != null)
				{
					_textField = _arrowedTextField.TextField;
				}
			}
			InitUI();
		}

		protected override void InitUI()
		{
			base.InitUI();
			if (_arrowedTextField != null)
			{
				UITutorialTextFieldItem.ForceRebuildLayoutImmediate(RectTrans);
				SetArrowLayout();
			}
		}

		protected virtual void SetArrowLayout()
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
			case ArrowAlignment.Left:
				ArrowTrans.anchorMax = new Vector2(0f, 0.5f);
				ArrowTrans.anchorMin = new Vector2(0f, 0.5f);
				ArrowTrans.pivot = new Vector2(0.5f, 1f);
				anchoredPosition = new Vector2(0f - Offset.x, 0f);
				break;
			case ArrowAlignment.Bottom:
				ArrowTrans.anchorMax = new Vector2(0.5f, 1f);
				ArrowTrans.anchorMin = new Vector2(0.5f, 1f);
				ArrowTrans.pivot = new Vector2(0.5f, 1f);
				anchoredPosition = new Vector2(0f, 0f - RectTrans.sizeDelta.y - Offset.y);
				break;
			case ArrowAlignment.Right:
				// PORT?: the original really uses anchors (0, 0.5) here too (same as Left), only the position differs.
				ArrowTrans.anchorMax = new Vector2(0f, 0.5f);
				ArrowTrans.anchorMin = new Vector2(0f, 0.5f);
				ArrowTrans.pivot = new Vector2(0.5f, 1f);
				anchoredPosition = new Vector2(RectTrans.sizeDelta.x + Offset.x, 0f);
				break;
			case ArrowAlignment.Top:
				ArrowTrans.anchorMax = new Vector2(0.5f, 1f);
				ArrowTrans.anchorMin = new Vector2(0.5f, 1f);
				ArrowTrans.pivot = new Vector2(0.5f, 1f);
				anchoredPosition = new Vector2(0f, Offset.y);
				break;
			}
			ArrowTrans.localEulerAngles = new Vector3(0f, 0f, GetArrowAngle((ArrowDirection)arrowDirection));
			ArrowTrans.anchoredPosition = anchoredPosition;
		}

		protected virtual float GetArrowAngle(ArrowDirection direction)
		{
			switch (direction)
			{
			case ArrowDirection.Left:
				return -90f;
			case ArrowDirection.Down:
				return 0f;
			case ArrowDirection.Right:
				return 90f;
			case ArrowDirection.Up:
				return 180f;
			default:
				return 0f;
			}
		}

		public static void Create(TutorialModel.TutorialArrowedTextField arrowedTextField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("ArrowStyle1TextField", arrowedTextField);
			UIView<UITutorialArrowStyle1TextFieldItem>.LoadAsync(parent, delegate(UITutorialArrowStyle1TextFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
