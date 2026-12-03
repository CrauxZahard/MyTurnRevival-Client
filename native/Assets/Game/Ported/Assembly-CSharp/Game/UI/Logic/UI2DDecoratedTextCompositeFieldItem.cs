// Ported from the 2.1 arm64 build (Game.UI.Logic.UI2DDecoratedTextCompositeFieldItem). All methods ported, incl.
// <>c__DisplayClass6_0.<Create>b__0 (a lambda here).
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_2DDecoratedTextCompositeField_Item")]
	public class UI2DDecoratedTextCompositeFieldItem : UIView<UI2DDecoratedTextCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "2DDecoratedTextCompositeField";

		protected TutorialModel.Tutorial2DDecoratedTextField _2DDecoratedTextField;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_2DDecoratedTextField = bundle.GetObject<TutorialModel.Tutorial2DDecoratedTextField>("2DDecoratedTextCompositeField");
			}
			InitUI();
		}

		protected virtual void InitUI()
		{
			if (_2DDecoratedTextField == null)
			{
				return;
			}
			if (_2DDecoratedTextField.ColoredTextField != null)
			{
				UITutorialColoredTextFieldItem.Create(_2DDecoratedTextField.ColoredTextField, RectTrans);
			}
			string text = (_2DDecoratedTextField.Decorated2DField != null) ? _2DDecoratedTextField.Decorated2DField.Path : null;
			if (!string.IsNullOrEmpty(text))
			{
				UITutorialTools.LoadEffect(text, OnLoadFinished);
			}
		}

		protected void OnLoadFinished(GameObject prefab)
		{
			if (_2DDecoratedTextField != null && _2DDecoratedTextField.Decorated2DField != null)
			{
				TutorialModel.Tutorial2DDecoratedField decorated2DField = _2DDecoratedTextField.Decorated2DField;
				UITutorialTools.OnLoadFinished(prefab, RectTrans, decorated2DField.Anchors, decorated2DField.Pivot, decorated2DField.Position);
			}
		}

		public static void Create(TutorialModel.Tutorial2DDecoratedTextField decorated2DTextField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("2DDecoratedTextCompositeField", decorated2DTextField);
			UIView<UI2DDecoratedTextCompositeFieldItem>.LoadAsync(parent, delegate(UI2DDecoratedTextCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
