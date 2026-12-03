// Ported from the 2.1 arm64 build (Game.UI.Logic.UI2DDecoratedEmotionCompositeFieldItem). All methods ported, incl.
// <>c__DisplayClass6_0.<Create>b__0 (a lambda here).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_2DDecoratedEmotionCompositeField_Item")]
	public class UI2DDecoratedEmotionCompositeFieldItem : UIView<UI2DDecoratedEmotionCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "2DDecoratedEmotionCompositeField";

		protected TutorialModel.Tutorial2DDecoratedEmotionCompositeField _2DDecoratedEmotionCompositeField;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_2DDecoratedEmotionCompositeField = bundle.GetObject<TutorialModel.Tutorial2DDecoratedEmotionCompositeField>("2DDecoratedEmotionCompositeField");
			}
			InitUI();
		}

		protected virtual void InitUI()
		{
			if (_2DDecoratedEmotionCompositeField == null)
			{
				return;
			}
			if (_2DDecoratedEmotionCompositeField.EmotionField != null)
			{
				UITutorialEmotionFieldItem.Create(_2DDecoratedEmotionCompositeField.EmotionField, RectTrans);
			}
			string text = (_2DDecoratedEmotionCompositeField.Decorated2DField != null) ? _2DDecoratedEmotionCompositeField.Decorated2DField.Path : null;
			if (!string.IsNullOrEmpty(text))
			{
				UITutorialTools.LoadEffect(text, OnLoadFinished);
			}
		}

		protected void OnLoadFinished(GameObject prefab)
		{
			if (_2DDecoratedEmotionCompositeField != null && _2DDecoratedEmotionCompositeField.Decorated2DField != null)
			{
				TutorialModel.Tutorial2DDecoratedField decorated2DField = _2DDecoratedEmotionCompositeField.Decorated2DField;
				UITutorialTools.OnLoadFinished(prefab, RectTrans, decorated2DField.Anchors, decorated2DField.Pivot, decorated2DField.Position);
			}
		}

		public static void Create(TutorialModel.Tutorial2DDecoratedEmotionCompositeField decorated2DCompositeField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("2DDecoratedEmotionCompositeField", decorated2DCompositeField);
			UIView<UI2DDecoratedEmotionCompositeFieldItem>.LoadAsync(parent, delegate(UI2DDecoratedEmotionCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
