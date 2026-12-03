// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelFirstCardLayer). All methods ported, incl. the [Header]
// strings read from the .so. OnEnter reads the callback under "CallBackKey" (as in the original). Revival: none needed.
using Tools;
using System;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialLevelFirstCardLayer : BaseDialogLayer
	{
		[Header("Welcome")]
		public GameObject WelcomeObj;

		public Image BackgroundImg;

		public Image EmotionIcon;

		[Header("Draw Card")]
		public GameObject DrawCardObj;

		public UIDrawCardItem UIDrawCardItem;

		public Transform BottomTrans;

		public Animator OKButtonEffectAnimator;

		public Button OKButton;

		private const string EMOTION_ICON_PATH = "UI_Lobby_Guide_Character";

		private const string BACKGROUND_IMAGE_PATH = "UI_Lobby_Guide_Welcome";

		private const float SCALE_FROM = 0.5f;

		private const float ALPHA_FADE_TIME = 0.2f;

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_callback = extras.GetObject<Action>("CallBackKey");
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_callback != null)
			{
				_callback();
			}
		}

		public override void OnRegisterEvent()
		{
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnReconnectEvent);
		}

		private void InitUI()
		{
			InitWelcome();
		}

		private void InitWelcome()
		{
			LoadAsset(BackgroundImg, LoadConfigMgr.GetResourceCode("UI_Lobby_Guide_Welcome"));
			LoadAsset(EmotionIcon, LoadConfigMgr.GetResourceCode("UI_Lobby_Guide_Character"));
		}

		private void InitCard()
		{
			DrawCardObj.SetActive(true);
			FadeBottomTrans(0f, 0f, 0.2f, false, null);
			CardModel.CardDetail cardDetail = Singleton<CardModel>.Ref().CreateSingleCardDetail(110001, 0, -1, 0, 1);
			AwardDetail awardDetail = new AwardDetail(cardDetail);
			if (UIDrawCardItem != null)
			{
				UIDrawCardItem.Init(awardDetail, 2, OnPrepareNextAnim, OnDrawCardEvent, OnDrawCardAnimFinished);
				UIDrawCardItem.PlayAnim("Idle");
			}
		}

		private void FadeInOKButton()
		{
			FadeBottomTrans(0.5f, 1f, 0.2f, true, OnFadeInComplete);
		}

		private void OnFadeInComplete()
		{
			if (OKButton != null)
			{
				OKButton.enabled = true;
			}
			if (OKButtonEffectAnimator != null)
			{
				OKButtonEffectAnimator.enabled = true;
			}
		}

		private void FadeBottomTrans(float from, float to, float duration = 0.2f, bool animated = true, TweenCallback onComplete = null)
		{
			if (BottomTrans == null)
			{
				return;
			}
			BottomTrans.localScale = new Vector3(from, from, from);
			if (animated)
			{
				BottomTrans.DOScale(new Vector3(to, to, to), duration).OnComplete(onComplete);
			}
			else
			{
				BottomTrans.localScale = new Vector3(to, to, to);
			}
		}

		private void LoadAsset(Image img, string assetPath)
		{
			if (!string.IsNullOrEmpty(assetPath) && !(img == null))
			{
				img.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(assetPath);
			}
		}

		public void OnStartButtonClicked()
		{
			WelcomeObj.SetActive(false);
			InitCard();
		}

		public void OnNextStep()
		{
			OnCloseLayer();
			Singleton<TutorialController>.Ref().ShowUIPreludeTaskLayer();
		}

		public void OnPrepareNextAnim()
		{
			Singleton<TutorialController>.Ref().TriggerTutorial(TutorialController.TutorialType.DrawCard);
		}

		public void OnDrawCardEvent(UIDrawCardItem item)
		{
			if (item != null)
			{
				item.PlayDrawCardAnim(false);
			}
			FmodComponent.Instance.StopAllAudio();
			Singleton<TutorialController>.Ref().CloseTutorial(true);
		}

		public void OnDrawCardAnimFinished()
		{
			FadeInOKButton();
			Singleton<TutorialController>.Ref().TriggerTutorial(TutorialController.TutorialType.FirstHero);
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerByName(new Intent(LayerType.UI_TutorialLevel_FirstCard_Prefab));
		}

		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}
	}
}
