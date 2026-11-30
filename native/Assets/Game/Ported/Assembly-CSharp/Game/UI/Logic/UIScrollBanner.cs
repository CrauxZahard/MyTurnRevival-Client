// Ported from the 2.1 arm64 build (Game.UI.Logic.UIScrollBanner incl. <DoScrollAnimation>b__17_0). All methods ported. Revival: none.
using DG.Tweening;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIScrollBanner : MonoBehaviour
	{
		public GameObject ScrollObj;

		public Canvas Canvas;

		public CanvasGroup CanvasGrp;

		public Text ContentTxt;

		private const string SCROLL_ANIM_ID = "UIScrollBanner.ScrollAnimID";

		private const float HALF_MASK_WIDTH = 350f;

		private const float MOVE_ANIM_SPEED = 33.333332f;

		private const float FADE_TIME = 0.4f;

		private const int LayerSortingOrderStep = 5;

		private Vector3 _initPos = new Vector3(350f, 0f, 0f);

		private MarqueeModel _marqueeModel;

		private Marquee _marquee;

		private void Awake()
		{
			_marqueeModel = Singleton<MarqueeModel>.Ref();
			UITools.ReceiveMessage("MarqueeController.MarqueeUpdateEvent", OnMarqueeChangedEvent);
			UITools.ReceiveMessage("MarqueeController.MarqueeRemoveEvent", OnMarqueeChangedEvent);
			StartIfAvailable();
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("MarqueeController.MarqueeUpdateEvent", OnMarqueeChangedEvent);
			UITools.RemoveMessage("MarqueeController.MarqueeRemoveEvent", OnMarqueeChangedEvent);
			StopScroll();
		}

		private void StartIfAvailable()
		{
			long delayTime = 0L;
			_marquee = _marqueeModel.GetFirstValidMarquee();
			if (_marquee == null)
			{
				SetScrollActive(false);
				_marqueeModel.GetUpcomingMarquee(out _marquee, out delayTime);
				if (_marquee == null)
				{
					return;
				}
			}
			SetBannerContent(_marquee.Msg);
			InvokeRepeating("ScrollIfAvailable", delayTime, _marquee.Interval);
		}

		private void StopScroll()
		{
			CancelInvoke("ScrollIfAvailable");
		}

		private void ScrollIfAvailable()
		{
			if (_marquee != null && MarqueeModel.IsValid(_marquee))
			{
				SetScrollActive(true);
				DoScrollAnimation();
				return;
			}
			StopScroll();
			SetScrollActive(false);
			Fade(false).onComplete = StartIfAvailable;
		}

		private void DoScrollAnimation()
		{
			if (!(ContentTxt == null) && !string.IsNullOrEmpty(ContentTxt.text))
			{
				ResetScrollPos();
				if (CanvasGrp != null && CanvasGrp.alpha < 1f)
				{
					Fade(true);
				}
				float num = ContentTxt.preferredWidth + 350f;
				float duration = num / 33.333332f;
				DOTween.Kill("UIScrollBanner.ScrollAnimID");
				ContentTxt.rectTransform.DOLocalMoveX(0f - num, duration, true).SetEase(Ease.Linear).OnComplete(delegate
				{
					Fade(false);
				})
					.SetId("UIScrollBanner.ScrollAnimID");
			}
		}

		private Tweener Fade(bool fadeIn)
		{
			// The original checks CanvasGrp with a raw (non-Unity) null test.
			if ((object)CanvasGrp == null)
			{
				return null;
			}
			return CanvasGrp.DOFade(fadeIn ? 1f : 0f, 0.4f);
		}

		private void SetScrollActive(bool active)
		{
			if (ScrollObj != null && ScrollObj.activeSelf != active)
			{
				ScrollObj.SetActive(active);
			}
		}

		private void SetBannerContent(string content)
		{
			if (ContentTxt == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(content))
			{
				ContentTxt.text = string.Empty;
			}
			else if (!content.Equals(ContentTxt.text))
			{
				ContentTxt.text = content;
			}
		}

		private void ResetScrollPos()
		{
			if (!(ContentTxt == null))
			{
				ContentTxt.rectTransform.anchoredPosition = _initPos;
			}
		}

		private void OnMarqueeChangedEvent(params object[] param)
		{
			StopScroll();
			SetScrollActive(false);
			Fade(false).onComplete = StartIfAvailable;
		}
	}
}
