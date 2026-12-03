// Ported from the 2.1 arm64 build (Game.UI.Logic.UI2DDecoratedEmotionArrowTextCompositeFieldItem). All methods ported,
// incl. <>c__DisplayClass6_0.<Create>b__0 (a lambda here). OnEnter does not call base.OnEnter (as in the original).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_2DDecoratedEmotionArrowTextCompositeField_Item")]
	public class UI2DDecoratedEmotionArrowTextCompositeFieldItem : UIView<UI2DDecoratedEmotionArrowTextCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "2DDecoratedArrowTextCompositeField";

		protected TutorialModel.Tutorial2DDecoratedEmotionArrowTextCompositeField _2DDecoratedArrowTextCompositeField;

		public override void OnEnter(Bundle bundle)
		{
			if (bundle != null)
			{
				_2DDecoratedArrowTextCompositeField = bundle.GetObject<TutorialModel.Tutorial2DDecoratedEmotionArrowTextCompositeField>("2DDecoratedArrowTextCompositeField");
			}
			InitUI();
		}

		protected virtual void InitUI()
		{
			if (_2DDecoratedArrowTextCompositeField != null)
			{
				if (_2DDecoratedArrowTextCompositeField.Decorated2DEmotionCompositeField != null)
				{
					UI2DDecoratedEmotionCompositeFieldItem.Create(_2DDecoratedArrowTextCompositeField.Decorated2DEmotionCompositeField, RectTrans);
				}
				CreateArrowedTextField((TutorialArrowType)_2DDecoratedArrowTextCompositeField.ArrowType, _2DDecoratedArrowTextCompositeField.ArrowedTextField, RectTrans);
			}
		}

		public static void CreateArrowedTextField(TutorialArrowType arrowType, TutorialModel.TutorialArrowedTextField arrrowedTextField, Transform parent)
		{
			if (arrrowedTextField != null)
			{
				switch (arrowType)
				{
				case TutorialArrowType.Style1:
					UITutorialArrowStyle1TextFieldItem.Create(arrrowedTextField, parent);
					break;
				case TutorialArrowType.Style2:
					UITutorialArrowStyle2TextFieldItem.Create(arrrowedTextField, parent);
					break;
				}
			}
		}

		public static void Create(TutorialModel.Tutorial2DDecoratedEmotionArrowTextCompositeField decorated2DEmotionArrowTextCompositeField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("2DDecoratedArrowTextCompositeField", decorated2DEmotionArrowTextCompositeField);
			UIView<UI2DDecoratedEmotionArrowTextCompositeFieldItem>.LoadAsync(parent, delegate(UI2DDecoratedEmotionArrowTextCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
