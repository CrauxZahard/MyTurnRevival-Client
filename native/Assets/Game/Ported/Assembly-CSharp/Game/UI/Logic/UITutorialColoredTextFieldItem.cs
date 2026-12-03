// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialColoredTextFieldItem). All methods ported, incl.
// <>c__DisplayClass5_0.<Create>b__0. OnEnter does not call base.OnEnter (as in the original). Revival: none needed.
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_ColoredTextField_Item")]
	public class UITutorialColoredTextFieldItem : UITutorialTextFieldItem
	{
		public Image BackgroundImg;

		protected new const string FieldKey = "ColoredTextField";

		protected TutorialModel.TutorialColoredTextField _coloredTextField;

		public override void OnEnter(Bundle bundle)
		{
			if (bundle != null)
			{
				_coloredTextField = bundle.GetObject<TutorialModel.TutorialColoredTextField>("ColoredTextField");
				if (_coloredTextField != null)
				{
					_textField = _coloredTextField.TextField;
				}
			}
			InitUI();
		}

		protected override void InitUI()
		{
			base.InitUI();
			if (_coloredTextField != null)
			{
				if (BackgroundImg != null && _coloredTextField.BackgroundColor.HasValue)
				{
					BackgroundImg.color = _coloredTextField.BackgroundColor.Value;
				}
				if (Content != null && _coloredTextField.FontColor.HasValue)
				{
					Content.color = _coloredTextField.FontColor.Value;
				}
			}
		}

		public static void Create(TutorialModel.TutorialColoredTextField coloredTextField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("ColoredTextField", coloredTextField);
			UIView<UITutorialColoredTextFieldItem>.LoadAsync(parent, delegate(UITutorialColoredTextFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
