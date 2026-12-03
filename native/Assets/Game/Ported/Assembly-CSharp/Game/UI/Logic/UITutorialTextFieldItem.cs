// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialTextFieldItem). All methods ported, incl. the .ctor
// (_middleCenterAnchor) and <>c__DisplayClass9_0.<Create>b__0. Revival: none needed.
// Note: like the original, this class has no [UIViewPath], so Create (UIView<UITutorialTextFieldItem>.LoadAsync) only
// works if one is added; the game creates the subclasses (which have their own paths) instead.
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialTextFieldItem : UIView<UITutorialTextFieldItem>
	{
		public RectTransform RectTrans;

		public Text Content;

		protected const string FieldKey = "TextField";

		protected TutorialModel.TutorialTextField _textField;

		private Vector2 _middleCenterAnchor = new Vector2(0.5f, 0.5f);

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_textField = bundle.GetObject<TutorialModel.TutorialTextField>("TextField");
			}
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_textField != null && !string.IsNullOrEmpty(_textField.VocalPath))
			{
				AudioMgr.FadeVocal(true);
			}
		}

		protected virtual void InitUI()
		{
			string text = (_textField != null) ? _textField.Content : string.Empty;
			if (Content != null)
			{
				Content.text = text;
			}
			if (!string.IsNullOrEmpty(_textField.VocalPath))
			{
				AudioMgr.PlayVocal(_textField.VocalPath);
			}
			Vector2 position = (_textField != null) ? _textField.Position : Vector2.zero;
			Vector2 anchorMin = (_textField != null) ? new Vector2(_textField.Anchors.x, _textField.Anchors.y) : _middleCenterAnchor;
			Vector2 anchorMax = (_textField != null) ? new Vector2(_textField.Anchors.z, _textField.Anchors.w) : _middleCenterAnchor;
			Vector2 pivot = (_textField != null) ? _textField.Pivot : _middleCenterAnchor;
			if (RectTrans != null)
			{
				RectTrans.anchorMin = anchorMin;
				RectTrans.anchorMax = anchorMax;
				RectTrans.pivot = pivot;
				RectTrans.anchoredPosition = position;
			}
		}

		protected static void ForceRebuildLayoutImmediate(RectTransform rectTrans)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTrans);
		}

		public static void Create(TutorialModel.TutorialTextField textField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("TextField", textField);
			UIView<UITutorialTextFieldItem>.LoadAsync(parent, delegate(UITutorialTextFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}
	}
}
