// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialMultiTextCompositeFieldItem). All methods ported, incl.
// <>c__DisplayClass5_0.<Create>b__0. Revival: none needed.
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_MultiTextCompositeField_Item")]
	public class UITutorialMultiTextCompositeFieldItem : UIView<UITutorialMultiTextCompositeFieldItem>
	{
		public RectTransform RectTrans;

		protected const string FieldKey = "MultiTextCompositeField";

		protected TutorialModel.TutorialColoredTextField[] _coloredTextFieldArray;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_coloredTextFieldArray = (TutorialModel.TutorialColoredTextField[])bundle.GetObjects("MultiTextCompositeField");
			}
			InitUI();
		}

		protected virtual void InitUI()
		{
			if (_coloredTextFieldArray != null)
			{
				for (int i = 0; i < _coloredTextFieldArray.Length; i++)
				{
					UITutorialColoredTextFieldItem.Create(_coloredTextFieldArray[i], RectTrans);
				}
			}
		}

		public static void Create(TutorialModel.TutorialColoredTextField[] _coloredTextFieldArray, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObjects("MultiTextCompositeField", _coloredTextFieldArray);
			UIView<UITutorialMultiTextCompositeFieldItem>.LoadAsync(parent, delegate(UITutorialMultiTextCompositeFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
