// Ported from the 2.1 arm64 build (Game.UI.Logic.InitCardDialogLayer, incl. the ShowTimer coroutine). All methods ported.
// Revival: the timer sound goes through FmodComponent as in the original (a no-op there). While this dialog is up the hero
// info popup (BattleRoleInfoTips) is hidden (IsUp, see OnEnter).
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using System.Collections;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class InitCardDialogLayer : BaseDialogLayer
	{
		public Text TextTitle;

		public Text TextTips;

		public Text TextTimer;

		public Font FontTime2;

		public Text TextFOLD;

		public Button BtnOk;

		public Button BtnHide;

		public Image ImgFOLD;

		public Transform ImgTitle;

		private TimeTools _timeTools;

		private PvpCardModel _cardModel;

		private int _finishTime;

		private bool _stopRunTimeer;

		private bool _isHide;

		private readonly int _showTimeMax = 15;

		public Sprite SpriteSecondIcon;

		public Sprite SpriteUpIcon;

		public Sprite SpriteDownIcon;

		private int _curPlayAudioID = -1;

		// REVIVAL: a hero info popup (BattleRoleInfoTips) opened before this dialog stayed drawn above it, and its tap-to-close
		// closed this dialog instead (the top layer), leaving no Confirm button. It is hidden while this dialog is up and shown
		// again afterwards (it stays an open layer: the game would not open another one, "Can not add same layer").
		public static bool IsUp;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			IsUp = true;   // REVIVAL
			BattleRoleInfoTips.HideForInitCards();
			_timeTools = Singleton<TimeTools>.Ref();
			_cardModel = Singleton<PvpCardModel>.Ref();
			TextTimer.gameObject.SetActive(false);
			_finishTime = _cardModel.InitEndTime;
			CheckInitCardFinsh();
			CheckFOLD();
			WatchUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			StopTimerAudio();
			IsUp = false;   // REVIVAL
			BattleRoleInfoTips.ShowAfterInitCards();
		}

		public override void OnExit()
		{
			base.OnExit();
			IsUp = false;   // REVIVAL
			BattleRoleInfoTips.ShowAfterInitCards();
			StopTimer();
			Singleton<TutorialController>.Ref().CloseTutorial(true);
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
		}

		public void OnClickOk()
		{
			Singleton<PvpSceneController>.Ref().ReqDiscardEvent(_cardModel.GetDiscard());
			BtnOk.gameObject.SetActive(false);
			BtnHide.gameObject.SetActive(false);
			_stopRunTimeer = true;
			StopTimer();
			SetTitle(true);
			ResetCardViewLight();
			Singleton<PvpInitCardController>.Ref().SelectCardFinish = true;
		}

		public void OnClickHide()
		{
			bool isHide = _isHide;
			_isHide = !_isHide;
			BtnHide.image.sprite = isHide ? SpriteDownIcon : SpriteUpIcon;
			HideAll(_isHide);
		}

		private void RemoveCardView()
		{
			RectTransform myCardEffectArea = Singleton<PvpNCardController>.Ref().MyCardEffectArea;
			foreach (string id in _cardModel.GetDiscard())
			{
				Card card = _cardModel.GetCard(id);
				if (card != null && card.CardView != null)
				{
					_cardModel.RemoveCardByClient(id, TeamType.My);
					card.CardView.CardDispearAnim(myCardEffectArea, 1.8f);
					card.CardView.DestoryCardView(false, 0f);
				}
			}
		}

		private void ResetCardViewLight()
		{
			List<Card> cards = _cardModel.GetCards(TeamType.My);
			if (cards == null || cards.Count < 1)
			{
				return;
			}
			foreach (Card card in cards)
			{
				if (card != null && card.CardView != null)
				{
					card.CardView.ShowLightEffect(false);
				}
			}
		}

		private void CheckInitCardFinsh()
		{
			if (Singleton<PvpInitCardController>.Ref().CheckInitSelectCardFinish() || Singleton<PvpSceneModel>.Ref().IsTv)
			{
				BtnOk.gameObject.SetActive(false);
				SetTitle(true);
				return;
			}
			StartTimer();
			BtnOk.gameObject.SetActive(true);
			SetTitle(false);
			Singleton<TutorialController>.Ref().CheckTriggerTutorial(TutorialController.TutorialType.InitHandCards, "", null);
		}

		private void SetTitle(bool isFinish)
		{
			TextTips.gameObject.SetActive(!isFinish);
			TextTitle.text = LanguageMgr.LanguageUI(isFinish ? "battle_init_card_1" : "battle_init_card_2");
		}

		private void StartTimer()
		{
			StopTimer();
			StartCoroutine(ShowTimer());
		}

		private void StopTimer()
		{
			// As the original: stopping by name does not stop the coroutine started from the IEnumerator
			// (it ends itself through _stopRunTimeer / the timeout).
			StopCoroutine("ShowTimer");
			TextTimer.gameObject.SetActive(false);
			StopTimerAudio();
		}

		private void PlayTimerAudio()
		{
			if (_curPlayAudioID == -1)
			{
				_curPlayAudioID = FmodComponent.Instance.PlayAudioByKey(UIPlaySound.CommonSoundType.CountDown.ToString());
			}
		}

		private void StopTimerAudio()
		{
			FmodComponent.Instance.StopAudio(_curPlayAudioID);
		}

		private void SetTime(int time)
		{
			if (_showTimeMax < time)
			{
				return;
			}
			if (!_isHide)
			{
				TextTimer.gameObject.SetActive(true);
				PlayTimerAudio();
			}
			if (time <= 5 && TextTimer.font != FontTime2)
			{
				TextTimer.font = FontTime2;
			}
			TextTimer.text = time.ToString();
		}

		private IEnumerator ShowTimer()
		{
			while (true)
			{
				int time = (int)(_finishTime - _timeTools.GetServerTime());
				if (time > 0)
				{
					if (_stopRunTimeer)
					{
						yield break;
					}
					SetTime(time);
					yield return Constant.WaitSec1;
					continue;
				}
				if (time == 0)
				{
					_isHide = false;
					StopTimerAudio();
					HideAll(_isHide);
					yield return Constant.WaitSec0_5;
				}
				OnClickOk();
				StopTimer();
				yield break;
			}
		}

		private void CheckFOLD()
		{
			if (Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				TextFOLD.text = LanguageMgr.LanguageUI("battle_init_card_4");
				return;
			}
			ImgFOLD.sprite = SpriteSecondIcon;
			TextFOLD.text = LanguageMgr.LanguageUI("battle_init_card_5");
		}

		private void HideAll(bool isHide)
		{
			int result = 0;
			ImgTitle.gameObject.SetActive(!isHide);
			TextTips.gameObject.SetActive(!isHide);
			BtnOk.gameObject.SetActive(!isHide);
			if (!string.IsNullOrEmpty(TextTimer.text))
			{
				int.TryParse(TextTimer.text, out result);
				if (result < _showTimeMax)
				{
					TextTimer.gameObject.SetActive(!isHide);
				}
			}
			Singleton<PvpNCardController>.Ref().HideCardArea(isHide);
			UITools.DispatchMessage("CardEvent.EventHideInitCard", isHide);
		}

		private void WatchUI()
		{
			if (Singleton<PvpSceneModel>.Ref().IsWatch || Singleton<PvpSceneModel>.Ref().IsTv)
			{
				if (BtnOk != null)
				{
					BtnOk.gameObject.SetActive(false);
				}
				if (BtnHide != null)
				{
					BtnHide.gameObject.SetActive(false);
				}
			}
		}
	}
}
