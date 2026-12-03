// Ported from the 2.1 arm64 build (Game.UI.Logic.UI3DDecoratedEmotionArrowTextCompositeFieldItem). All methods ported,
// incl. <>c__DisplayClass5_0.<Create>b__0 (a lambda here). OnEnter does not call base.OnEnter (as in the original).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_3DDecoratedEmotionArrowTextCompositeField_Item")]
	public class UI3DDecoratedEmotionArrowTextCompositeFieldItem : UIView<UI3DDecoratedEmotionArrowTextCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "3DDecoratedEmotionArrowTextCompositeField";

		protected TutorialModel.Tutorial3DDecoratedEmotionArrowTextCompositeField _3DDecoratedEmotionArrowTextCompositeField;

		public override void OnEnter(Bundle bundle)
		{
			if (bundle != null)
			{
				_3DDecoratedEmotionArrowTextCompositeField = bundle.GetObject<TutorialModel.Tutorial3DDecoratedEmotionArrowTextCompositeField>("3DDecoratedEmotionArrowTextCompositeField");
			}
			InitUI();
		}

		protected virtual void InitUI()
		{
			if (_3DDecoratedEmotionArrowTextCompositeField != null)
			{
				if (_3DDecoratedEmotionArrowTextCompositeField.Decorated3DEmotionCompositeField != null)
				{
					UI3DDecoratedEmotionCompositeFieldItem.Create(_3DDecoratedEmotionArrowTextCompositeField.Decorated3DEmotionCompositeField, RectTrans);
				}
				UI2DDecoratedEmotionArrowTextCompositeFieldItem.CreateArrowedTextField((TutorialArrowType)_3DDecoratedEmotionArrowTextCompositeField.ArrowType, _3DDecoratedEmotionArrowTextCompositeField.ArrowedTextField, RectTrans);
			}
		}

		public static void Create(TutorialModel.Tutorial3DDecoratedEmotionArrowTextCompositeField decorated3DArrowTextCompositeField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("3DDecoratedEmotionArrowTextCompositeField", decorated3DArrowTextCompositeField);
			UIView<UI3DDecoratedEmotionArrowTextCompositeFieldItem>.LoadAsync(parent, delegate(UI3DDecoratedEmotionArrowTextCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
