// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialEmotionFieldItem). All methods ported, incl. the .ctor
// (CENTER), <DelayPlayAnim>d__11 (one WaitForEndOfFrame, then PlayAnim) and <>c__DisplayClass13_0.<Create>b__0.
// Float literals (0.3 start scale / default disappear time, 0.6 scale time, 0.001 end scale) read from the .so.
// OnEnter does not call base.OnEnter and Awake subscribes OnViewWillDisappearEvent a second time by hand (both as in
// the original). Revival: none needed.
using Tools;
using System.Collections;
using DG.Tweening;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Tutorial_EmotionField_Item")]
	public class UITutorialEmotionFieldItem : UITutorialTextFieldItem
	{
		public new const string FieldKey = "EmotionField";

		public Image EmotionIcon;

		private const string DOTWEEN_ANIM_ID = "UITutorialEmotionFieldItem.DoTweenAnimID";

		private Vector2 CENTER = new Vector2(0.5f, 0.5f);

		private const float SCALE_ANIM_TIME = 0.6f;

		protected TutorialModel.TutorialEmotionField _emotionField;

		public override void OnEnter(Bundle bundle)
		{
			if (bundle != null)
			{
				_emotionField = bundle.GetObject<TutorialModel.TutorialEmotionField>("EmotionField");
				if (_emotionField != null)
				{
					_textField = _emotionField.TextField;
				}
			}
			InitUI();
		}

		protected override void Awake()
		{
			base.Awake();
			UITools.ReceiveMessage("UITutorialLayer.ViewWillDisappearEvent", OnViewWillDisappearEvent);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			StopCoroutine("DelayPlayAnim");
			DOTween.Kill("UITutorialEmotionFieldItem.DoTweenAnimID");
		}

		protected override void InitUI()
		{
			base.InitUI();
			if (_emotionField != null)
			{
				EmotionIcon.gameObject.SetActive(!string.IsNullOrEmpty(_emotionField.EmotionIconPath));
				EmotionIcon.sprite = UIView<UITutorialTextFieldItem>.LoadAsset<Sprite>(_emotionField.EmotionIconPath);
				SetAnchors((EmotionAlignment)_emotionField.EmotionAlignment);
				UITutorialTextFieldItem.ForceRebuildLayoutImmediate(RectTrans);
				StartCoroutine("DelayPlayAnim");
			}
		}

		protected void SetAnchors(EmotionAlignment emotionAlignment)
		{
			Vector3 localEulerAngles = default(Vector3);
			RectTransform contentTrans = Content.GetComponent<RectTransform>();
			if (contentTrans == null)
			{
				return;
			}
			switch (emotionAlignment)
			{
			case EmotionAlignment.Left:
				RectTrans.localEulerAngles = Vector3.zero;
				contentTrans.localEulerAngles = Vector3.zero;
				break;
			case EmotionAlignment.Right:
				localEulerAngles = new Vector3(0f, 180f, 0f);
				RectTrans.localEulerAngles = localEulerAngles;
				contentTrans.localEulerAngles = localEulerAngles;
				break;
			}
		}

		protected IEnumerator DelayPlayAnim()
		{
			yield return new WaitForEndOfFrame();
			PlayAnim();
		}

		protected void PlayAnim()
		{
			if (_emotionField != null && _emotionField.TextField != null)
			{
				DOTween.Kill("UITutorialEmotionFieldItem.DoTweenAnimID");
				Vector3 localPosition = RectTrans.localPosition;
				RectTrans.anchorMin = CENTER;
				RectTrans.anchorMax = CENTER;
				RectTrans.localPosition = localPosition;
				Vector2 center = CENTER;
				Vector2 pivot = RectTrans.pivot;
				if (RectTrans.localEulerAngles.y == 180f || RectTrans.localScale.x < 0f)
				{
					center.x = 1f - center.x;
					pivot.x = 1f - pivot.x;
				}
				Vector2 offset = (center - pivot) * RectTrans.sizeDelta;
				RectTrans.pivot = CENTER;
				RectTrans.anchoredPosition = RectTrans.anchoredPosition + offset;
				RectTrans.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				RectTrans.DOScale(1f, 0.6f).SetEase(Ease.OutBounce).SetId("UITutorialEmotionFieldItem.DoTweenAnimID");
			}
		}

		public static void Create(TutorialModel.TutorialEmotionField emotionField, Transform parent)
		{
			Bundle bundle = new Bundle();
			bundle.PutObject("EmotionField", emotionField);
			UIView<UITutorialEmotionFieldItem>.LoadAsync(parent, delegate(UITutorialEmotionFieldItem fieldItem)
			{
				fieldItem.OnEnter(bundle);
			});
		}

		[EventMethod("UITutorialLayer.ViewWillDisappearEvent")]
		private void OnViewWillDisappearEvent(params object[] param)
		{
			float duration = 0.3f;
			if (param != null && param.Length != 0)
			{
				duration = (float)param[0];
			}
			DOTween.Kill("UITutorialEmotionFieldItem.DoTweenAnimID");
			RectTrans.DOScale(0.001f, duration).SetEase(Ease.InExpo).SetId("UITutorialEmotionFieldItem.DoTweenAnimID");
		}
	}
}
