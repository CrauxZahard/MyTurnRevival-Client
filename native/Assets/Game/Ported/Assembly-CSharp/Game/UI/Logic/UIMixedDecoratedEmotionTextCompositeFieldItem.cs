// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMixedDecoratedEmotionTextCompositeFieldItem). All methods ported,
// incl. <>c__DisplayClass5_0.<Create>b__0 (a lambda here).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_MixedDecoratedEmotionTextCompositeField_Item")]
	public class UIMixedDecoratedEmotionTextCompositeFieldItem : UIView<UIMixedDecoratedEmotionTextCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "MixedDecoratedEmotionTextCompositeField";

		protected TutorialModel.TutorialMixedDecoratedEmotionTextCompositeField _mixedDecoratedEmotionTextCompositeField;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_mixedDecoratedEmotionTextCompositeField = bundle.GetObject<TutorialModel.TutorialMixedDecoratedEmotionTextCompositeField>("MixedDecoratedEmotionTextCompositeField");
			}
			InitUI();
		}

		protected virtual void InitUI()
		{
			if (_mixedDecoratedEmotionTextCompositeField == null)
			{
				return;
			}
			if (_mixedDecoratedEmotionTextCompositeField.Decorated3DEmotionCompositeField != null)
			{
				UI3DDecoratedEmotionCompositeFieldItem.Create(_mixedDecoratedEmotionTextCompositeField.Decorated3DEmotionCompositeField, RectTrans);
			}
			if (_mixedDecoratedEmotionTextCompositeField.Decorated2DTextField != null)
			{
				UI2DDecoratedTextCompositeFieldItem.Create(_mixedDecoratedEmotionTextCompositeField.Decorated2DTextField, RectTrans);
			}
		}

		public static void Create(TutorialModel.TutorialMixedDecoratedEmotionTextCompositeField mixedDecoratedEmotionTextCompositeField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("MixedDecoratedEmotionTextCompositeField", mixedDecoratedEmotionTextCompositeField);
			UIView<UIMixedDecoratedEmotionTextCompositeFieldItem>.LoadAsync(parent, delegate(UIMixedDecoratedEmotionTextCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
