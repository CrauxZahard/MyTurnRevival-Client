// Ported from the 2.1 arm64 build (Game.UI.Logic.UI3DDecoratedEmotionCompositeFieldItem). All methods ported, incl.
// <>c__DisplayClass8_0.<Create>b__0 (a lambda here).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_3DDecoratedEmotionCompositeField_Item")]
	public class UI3DDecoratedEmotionCompositeFieldItem : UIView<UI3DDecoratedEmotionCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "3DDecoratedEmotionCompositeField";

		protected TutorialModel.Tutorial3DDecoratedEmotionCompositeField _3DDecoratedEmotionCompositeField;

		protected GameObject _effectGo;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_3DDecoratedEmotionCompositeField = bundle.GetObject<TutorialModel.Tutorial3DDecoratedEmotionCompositeField>("3DDecoratedEmotionCompositeField");
			}
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_effectGo != null)
			{
				GameObjectExpand.Destroy(_effectGo, 0f);
			}
		}

		protected virtual void InitUI()
		{
			if (_3DDecoratedEmotionCompositeField == null)
			{
				return;
			}
			if (_3DDecoratedEmotionCompositeField.EmotionField != null)
			{
				UITutorialEmotionFieldItem.Create(_3DDecoratedEmotionCompositeField.EmotionField, RectTrans);
			}
			string effectPath = _3DDecoratedEmotionCompositeField.EffectPath;
			if (!string.IsNullOrEmpty(effectPath))
			{
				UITutorialTools.LoadEffect(effectPath, OnLoadFinished);
			}
		}

		protected void OnLoadFinished(GameObject prefab)
		{
			_effectGo = UITutorialTools.OnLoadFinished(prefab, (_3DDecoratedEmotionCompositeField != null) ? _3DDecoratedEmotionCompositeField.EffectParent : null, _3DDecoratedEmotionCompositeField != null && _3DDecoratedEmotionCompositeField.AsFirstSibling);
		}

		public static void Create(TutorialModel.Tutorial3DDecoratedEmotionCompositeField decorated3DCompositeField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("3DDecoratedEmotionCompositeField", decorated3DCompositeField);
			UIView<UI3DDecoratedEmotionCompositeFieldItem>.LoadAsync(parent, delegate(UI3DDecoratedEmotionCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
