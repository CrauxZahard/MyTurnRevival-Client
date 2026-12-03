// Ported from the 2.1 arm64 build (Game.UI.Logic.EmojiTips). All methods ported, incl. <FadeIn>b__17_0,
// <AutoFadeOut>b__19_0, the <AutoFadeOut>d__19 iterator and the ctor (Tag = "", _fixedScale = 1).
// Tween floats read from the .so: 0.175 / -0.08 scale offsets, 0.2 / 0.15 durations, Ease 6 = OutQuad.
using System.Collections;
using DG.Tweening;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class EmojiTips : MonoBehaviour
	{
		public const string EmojiGiveUpPath = "GiveUpFocus";

		public RectTransform GiveUpAnimTran;

		public RectTransform BarTarget;

		public Image Background;

		public RectTransform PanelAnim;

		public SpriteRenderer Icon;

		public Animator EmojiAnimator;

		public string Tag = string.Empty;

		private CollectingModel.EmojiIcon _emoji;

		private float _fixedScale = 1f;

		private string TargetOrId(string tweenId)
		{
			return Tag + "EmojiTips" + tweenId;
		}

		private void Awake()
		{
			_fixedScale = Mathf.Min((float)Screen.height / Constant.DesignResolution.y, (float)Screen.width / Constant.DesignResolution.x);
			if (BarTarget != null)
			{
				BarTarget.localScale = Vector3.one * _fixedScale;
			}
			if (GiveUpAnimTran != null)
			{
				GiveUpAnimTran.localScale = Vector3.one * _fixedScale;
			}
		}

		public void Init(CollectingModel.EmojiIcon emoji)
		{
			_emoji = emoji;
			Play();
		}

		public void Stop()
		{
			StopCoroutine("AutoFadeOut");
			SetActive(false);
		}

		private void Play()
		{
			SetActive(true);
			PlayAudio();
			PlayEmojiAnim();
			FadeIn();
			StopCoroutine("AutoFadeOut");
			StartCoroutine("AutoFadeOut");
		}

		private void PlayAudio()
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Bubble.ToString(), null, false, true);
		}

		private void PlayEmojiAnim()
		{
			if (Icon != null)
			{
				Icon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_emoji.IconPath);
			}
			if (EmojiAnimator != null)
			{
				EmojiAnimator.enabled = true;
			}
		}

		private void FadeIn()
		{
			DOTween.Kill(TargetOrId("FadeIn"));
			if (!(BarTarget == null))
			{
				BarTarget.localScale = Vector3.zero;
				DOTween.Sequence().Append(BarTarget.DOScale(_fixedScale + 0.175f, 0.2f)).Append(BarTarget.DOScale(_fixedScale + -0.08f, 0.15f))
					.Append(BarTarget.DOScale(_fixedScale, 0.15f))
					.SetEase(Ease.OutQuad)
					.OnComplete(delegate
					{
						if (_emoji.ID == 0)
						{
							GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("GiveUpFocus"), null, false);
							UITools.AddChildToParent(GiveUpAnimTran, gameObject.transform);
							(gameObject.transform as RectTransform).anchoredPosition = Vector3.zero;
						}
					})
					.SetId(TargetOrId("FadeIn"));
			}
		}

		private void FadeOut(TweenCallback action = null)
		{
			DOTween.Kill(TargetOrId("FadeOut"));
			if (!(BarTarget == null))
			{
				DOTween.Sequence().Append(BarTarget.DOScale(_fixedScale + 0.175f, 0.2f)).Append(BarTarget.DOScale(0f, 0.15f))
					.SetEase(Ease.OutQuad)
					.OnComplete(action)
					.SetId(TargetOrId("FadeOut"));
			}
		}

		private IEnumerator AutoFadeOut()
		{
			yield return Constant.WaitSec2;
			FadeOut(delegate
			{
				SetActive(false);
			});
			yield return null;
		}

		private void SetActive(bool active)
		{
			if (base.gameObject != null)
			{
				base.gameObject.SetActive(active);
			}
		}
	}
}
