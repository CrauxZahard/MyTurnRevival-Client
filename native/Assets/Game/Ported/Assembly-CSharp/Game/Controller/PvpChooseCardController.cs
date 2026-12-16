// Ported from the 2.1 arm64 build (Game.Controller.PvpChooseCardController incl. <>c__DisplayClass11_0, 18_0, 20_0).
// All methods ported. Revival: AwaitMyChoice (the hand stays locked while my choice is open).
using System;
using System.Collections.Generic;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Google.Protobuf.WellKnownTypes;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpChooseCardController
	{
		private PvpCardModel _cardModel;

		private PvpNCardController _cardController;

		private PvpSceneController _pvpSceneController;

		private bool _canTouchUI = true;

		private bool _isShowChooseLayer;

		private bool _isPlaying;

		/// <summary>REVIVAL: my "Choose" arrived and is not made yet. The card that opened it unlocked the hand again as soon as it was
		/// taken out of it, before the choice was on screen, and so did every refused card: cards could be dropped underneath the open
		/// choice, the server refused them all and each one still cost Mana on the client (live report 2026-12-16).</summary>
		public bool AwaitingMyChoice { get; private set; }

		public void AwaitMyChoice()
		{
			AwaitingMyChoice = true;
		}

		public void EndAwaitMyChoice()
		{
			AwaitingMyChoice = false;
		}

		public PvpChooseCardController()
		{
			_cardModel = Singleton<PvpCardModel>.Ref();
			_cardController = Singleton<PvpNCardController>.Ref();
			_pvpSceneController = Singleton<PvpSceneController>.Ref();
		}

		public void AddChooseCardEventCache(Any pEnent)
		{
			_cardModel.ChooseEventCaches.Enqueue(pEnent);
		}

		public void PlayChooseCardEvent()
		{
			if (!_isPlaying)
			{
				PlayNextChooseCardEvent();
			}
		}

		public void PlayNextChooseCardEvent()
		{
			if (_cardModel.ChooseEventCaches.Count >= 1)
			{
				_isPlaying = true;
				StartFightStateForCard();
				Any any = _cardModel.ChooseEventCaches.Dequeue();
				if (any.Is(ShowChooseCardEvent.Descriptor))
				{
					DoShowChooseCardEvent(any.Unpack<ShowChooseCardEvent>());
				}
				else
				{
					DoShowChooseOneEvent(any.Unpack<ShowChooseOneEvent>());
				}
			}
			else
			{
				EndFightStateForCard();
				_isPlaying = false;
			}
		}

		public void DoShowChooseCardEvent(ShowChooseCardEvent pEnent)
		{
			bool isMy = PlayerModel.IsMyTeam(pEnent.Teamid);
			TeamType teamType = (!isMy) ? TeamType.Other : TeamType.My;
			_cardModel.SetChooseCard(pEnent, teamType);
			LockTouch(teamType);
			CreateShowChooseCards(teamType);
			if (isMy)
			{
				ShowMaskDialog();
			}
		}

		public void DoShowChooseOneEvent(ShowChooseOneEvent pEnent)
		{
			TeamType teamType = (!PlayerModel.IsMyTeam(pEnent.Teamid)) ? TeamType.Other : TeamType.My;
			ChooseCard chooseCard = _cardModel.GetChooseCard(teamType);
			if (chooseCard == null || chooseCard.cards == null)
			{
				if (teamType == TeamType.My)
				{
					PlayNextChooseCardEvent();
				}
				return;
			}
			if (pEnent.Cards == null || pEnent.Cards.Count < 1)
			{
				return;
			}
			Game.Model.PVP.Card card = chooseCard.cards.Find((Game.Model.PVP.Card s) => pEnent.Cards[0].Uid.Equals(s.Id));
			switch (chooseCard.ty)
			{
			case 1:
				if (chooseCard.cards.Count >= 1)
				{
					ShowChooseEffect(teamType, card, delegate
					{
						ClearNoChooseCard(pEnent.Cards[0].Uid, teamType);
						PlayNextChooseCardEvent();
					});
				}
				break;
			case 2:
				ShowChooseEffect(teamType, card, delegate
				{
					if (teamType != TeamType.My)
					{
						ClearNoChooseCardAndPlayChooseCard(pEnent.Cards[0].Uid, teamType, delegate
						{
							PlayNextChooseCardEvent();
						});
					}
					else
					{
						ClearAllChooseCard(teamType);
						PlayNextChooseCardEvent();
					}
				});
				break;
			case 3:
				ShowChooseEffect(teamType, card, delegate
				{
					if (teamType != TeamType.My)
					{
						ClearNoChooseCardAndPlayChooseCardByTy3(pEnent.Cards[0].Uid, teamType, delegate
						{
							PlayNextChooseCardEvent();
						});
					}
					else
					{
						ClearAllChooseCard(teamType);
						PlayNextChooseCardEvent();
					}
				});
				break;
			}
		}

		private void PlayNextCard(TeamType ty)
		{
			if (ty == TeamType.Other)
			{
				Singleton<PvpNCardController>.Ref().PlayCard();
			}
		}

		public void ChooseOneCard(Game.Model.PVP.Card card)
		{
			ChooseCard chooseCard = _cardModel.GetChooseCard(TeamType.My);
			if (chooseCard != null)
			{
				int ty = chooseCard.ty;
				if (ty == 2 || ty == 3)
				{
					ShowSelectTarget(card, TeamType.My);
				}
				else if (ty == 1)
				{
					ExecuteChooseCard4AddCard(card.Id, TeamType.My);
				}
			}
		}

		public void ExecuteChooseCard4AddCard(string cardUID, TeamType ty)
		{
			_pvpSceneController.ReqChooseCardEvent(cardUID, "");
			ClearAllChooseCard(ty);
			Singleton<PvpNCardController>.Ref().RefreshCurCardNum();
		}

		public void ExecuteChooseCard4Effect(Game.Model.PVP.Card card, TeamType ty, string defcellId)
		{
			_pvpSceneController.ReqChooseCardEvent(card.Id, defcellId);
			ClearAllChooseCard(ty);
		}

		private void ClearAllChooseCard(TeamType ty)
		{
			UnLockTouch(ty);
			_cardModel.RemoveChooseCard(ty);
			SetIsShowChooseLayer(ty, false);
			if (ty == TeamType.My)
			{
				LayerManager.CloseLayerByName(new Intent(LayerType.ChooseCardDialogLayer));
			}
			PlayNextCard(ty);
		}

		private void ClearNoChooseCard(string cardUID, TeamType ty)
		{
			Game.Model.PVP.Card chooseCard = _cardModel.RemoveOtherNoChooseCard(cardUID, ty);
			if (ty == TeamType.My)
			{
				LayerManager.CloseLayerByName(new Intent(LayerType.ChooseCardDialogLayer));
			}
			TryAddCardViewByClient(chooseCard, ty);
		}

		private void ClearNoChooseCardAndPlayChooseCard(string cardUID, TeamType ty, Action callback)
		{
			Game.Model.PVP.Card chooseCard = _cardModel.RemoveOtherNoChooseCard(cardUID, ty);
			if (chooseCard == null || chooseCard.CardView == null)
			{
				if (callback != null)
				{
					callback();
				}
				return;
			}
			PvpNCardController cardController = Singleton<PvpNCardController>.Ref();
			RectTransform cardEffectArea = (ty == TeamType.My) ? cardController.MyCardEffectArea : cardController.EnemyCardEffectArea;
			chooseCard.CardView.PlayFlopCardAnim(cardEffectArea, delegate
			{
				chooseCard.CardView.DestoryCardView(false, 0f);
				_cardModel.ClearAllChooseCard(ty);
				if (callback != null)
				{
					callback();
				}
			});
		}

		private void ClearNoChooseCardAndPlayChooseCardByTy3(string cardUID, TeamType ty, Action callback)
		{
			Game.Model.PVP.Card chooseCard = _cardModel.RemoveOtherNoChooseCard(cardUID, ty);
			if (chooseCard != null && !(chooseCard.CardView == null))
			{
				// PORT?: the original fetches Singleton<PvpNCardController>.Ref() here and discards it (an inlined no-op call?).
				Singleton<PvpNCardController>.Ref();
				chooseCard.CardView.DestoryCardView(false, 0f);
				_cardModel.ClearAllChooseCard(ty);
			}
			if (callback != null)
			{
				callback();
			}
		}

		private void TryAddCardViewByClient(Game.Model.PVP.Card chooseCard, TeamType ty)
		{
			if (chooseCard != null && chooseCard.CardView != null)
			{
				if (!chooseCard.CardView.gameObject.activeSelf)
				{
					chooseCard.CardView.gameObject.SetActive(true);
				}
				TryAddCardDataByClient(chooseCard, ty);
				chooseCard.CardView.PlayAddCardAnim(ty, delegate
				{
					_cardController.ReOrderCardSibling(ty);
					UnLockTouch(ty);
					SetIsShowChooseLayer(ty, false);
					PlayNextCard(ty);
				});
			}
			else
			{
				UnLockTouch(ty);
				SetIsShowChooseLayer(ty, false);
				PlayNextCard(ty);
			}
		}

		private void TryAddCardDataByClient(Game.Model.PVP.Card chooseCard, TeamType ty)
		{
			_cardModel.AddCard(chooseCard, ty);
			_cardModel.ClearAllChooseCard(chooseCard, ty);
		}

		private void ShowSelectTarget(Game.Model.PVP.Card card, TeamType ty)
		{
			switch (_pvpSceneController.GetCardType(card))
			{
			case CardType.SkillAll:
			case CardType.OtherOne:
			case CardType.MyOne:
			case CardType.MyOneNoMe:
			case CardType.MyDieOne:
			case CardType.MyOneIncludeDead:
			case CardType.AllTeamOne:
			case CardType.MyOneOrOtherOneIncludeDead:
			case CardType.NotMyOne:
				ExecuteChooseCard4Effect(card, TeamType.My, "");
				SetIsShowChooseLayer(ty, false);
				LayerManager.CloseLayerByName(new Intent(LayerType.ChooseCardDialogLayer));
				break;
			}
		}

		private void ShowRoleTarget(Game.Model.PVP.Card card, TeamType ty)
		{
			Game.Model.PVP.Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			if (role != null)
			{
				CardType cardType = Singleton<PvpSceneController>.Ref().GetCardType(card);
				PvpSuperSkillModel.SetSelectRoles(Singleton<PvpSceneController>.Ref().ShowSuerSkillTargetAction(cardType, role, true));
				PvpSuperSkillModel.SetRoleLayer();
				ShowOrHideChooseCards(ty, false);
				LayerManager.CloseLayerByName(new Intent(LayerType.ChooseCardDialogLayer));
				ShowMaskNoButtonDialog();
				_cardModel.SetCurChooseCard(card);
			}
			else
			{
				ExecuteChooseCard4Effect(card, TeamType.My, "");
				SetIsShowChooseLayer(ty, false);
			}
		}

		public void ShowMaskDialog()
		{
			Intent intent = new Intent(LayerType.ChooseCardDialogLayer);
			intent.SetAction(Intent.ACTION_TOUCH_NONE | Intent.ACTION_BG_NONE | Intent.ACTION_ANIM_NONE);
			Bundle bundle = new Bundle().PutBool("isHideButton", false);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowMaskNoButtonDialog()
		{
			Intent intent = new Intent(LayerType.ChooseCardDialogLayer);
			intent.SetAction(Intent.ACTION_TOUCH_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_NONE);
			Bundle bundle = new Bundle().PutBool("isHideButton", true);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowOrHideChooseCards(TeamType eType, bool isShow)
		{
			SetIsShowChooseLayer(eType, isShow);
			ChooseCard chooseCard = _cardModel.GetChooseCard(eType);
			if (chooseCard == null || chooseCard.cards == null)
			{
				return;
			}
			foreach (Game.Model.PVP.Card card in chooseCard.cards)
			{
				if (card.CardView != null)
				{
					card.CardView.gameObject.SetActive(isShow);
				}
			}
		}

		private void CreateShowChooseCards(TeamType eType)
		{
			ChooseCard chooseCard = _cardModel.GetChooseCard(eType);
			if (chooseCard == null)
			{
				return;
			}
			List<Game.Model.PVP.Card> cards = chooseCard.cards;
			if (cards == null)
			{
				return;
			}
			UITools.DispatchMessage("PVP.CardEvent.ExitCard", Array.Empty<object>());
			foreach (Game.Model.PVP.Card card in cards)
			{
				_cardController.CreateCardView(card, eType);
			}
			SetIsShowChooseLayer(eType, true);
			PvpCardAnimTool.PlayCardFlyAnim(eType, cards, null, delegate
			{
				PlayNextChooseCardEvent();
			}, null);
		}

		private void ShowChooseEffect(TeamType eType, Game.Model.PVP.Card card, Action callback)
		{
			if (eType != TeamType.My && card != null && card.CardView != null)
			{
				card.CardView.ShowLightEffect(callback);
			}
			else if (callback != null)
			{
				callback();
			}
		}

		private void LockTouch(TeamType eType)
		{
			if (eType != TeamType.Other)
			{
				Singleton<PvpCardController>.Ref().LockTouchDrag();
				_canTouchUI = false;
			}
		}

		private void UnLockTouch(TeamType eType)
		{
			if (eType != TeamType.Other)
			{
				EndAwaitMyChoice();
				Singleton<PvpCardController>.Ref().UnLockTouchDrag();
				_canTouchUI = true;
			}
		}

		public bool CanTouchUI()
		{
			return _canTouchUI;
		}

		public bool IsShowChooseLayer()
		{
			return _isShowChooseLayer;
		}

		private void SetIsShowChooseLayer(TeamType eType, bool show)
		{
			if (eType != TeamType.My)
			{
				return;
			}
			_isShowChooseLayer = show;
			if (show)
			{
				Singleton<PvpCardController>.Ref().LockTouchCard();
			}
			else
			{
				Singleton<PvpCardController>.Ref().UnLockTouchCard();
			}
		}

		public void StartFightStateForCard()
		{
			if (!(PvpScene.Instance != null) || PvpScene.Instance.GetState() == PvpScene.SceneState.ChooseCard)
			{
				return;
			}
			PvpScene.Instance.SetState(PvpScene.SceneState.ChooseCard, true);
		}

		public void EndFightStateForCard()
		{
			if (PvpScene.Instance != null && PvpScene.Instance.GetState() == PvpScene.SceneState.ChooseCard)
			{
				PvpScene.Instance.PopState();
			}
		}

		public void Clear()
		{
			EndAwaitMyChoice();
			_canTouchUI = true;
			_isShowChooseLayer = false;
			_isPlaying = false;
			EndFightStateForCard();
			LayerManager.CloseLayerByName(new Intent(LayerType.ChooseCardDialogLayer));
		}
	}
}
