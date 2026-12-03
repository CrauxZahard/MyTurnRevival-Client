// Ported from the 2.1 arm64 build (Game.UI.Logic.PvpCardControlLayer). All methods ported, incl. <OnEndDrag>b__39_0,
// <OnCardReplaceEvent>b__78_0 and the ctor's initializers (maxAngle 160, drag distances 20, X 10, _lastPointerId -1,
// CheckInterval 1). Floats read from the .so: card anim end offset (0, -140, -10), 180 degrees, card hit width +-92.4,
// drag-try height factor 0.3. Several callee arguments the arm64 drops because the callee ignores them (eventData of
// DoDirectivitySkillCardEnd/DoSkillAllCardEnd, isReSort of ResetDragingArrowCard) are passed as in the source.
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class PvpCardControlLayer : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
	{
		public RectTransform cardStartArea;

		public RectTransform cardShowPos;

		public RectTransform myCardArea;

		public RectTransform arrwoArea;

		public RectTransform CardDragMaxArea;

		public Image PantlTouch;

		public PvpControlUILayer pvpControlUILayer;

		private float maxAngle = 160f;

		private float leftA;

		private float rightA;

		private float _dragUpMinDistance = 20f;

		private float _curDragUpMinDistance = 20f;

		private float X = 10f;

		private RectTransform _mParentRectTransform;

		private Canvas _mRootCanvas;

		private float _mCardAreaMaxHeight;

		private float _mCardAreaHeight;

		private float _lastResolutionScale;

		private PvpSceneModel _pvpSceneModel;

		private PvpSceneController _pvpSceneController;

		private PvpCardModel _cardModel;

		private PvpCardController _cardController;

		private bool _isTimeOut;

		private int _lastPointerId = -1;

		private Vector2 _startDragPoint;

		private Vector2 _lastDragPoint;

		private bool _isDragCardHero;

		[CompilerGenerated]
		private readonly float CheckInterval__BackingField = 1f;

		private float _lastCheckTime;

		public float CheckInterval
		{
			[CompilerGenerated]
			get
			{
				return CheckInterval__BackingField;
			}
		}


		private void Start()
		{
			_cardModel = Singleton<PvpCardModel>.Ref();
			_cardController = Singleton<PvpCardController>.Ref();
			_pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			_pvpSceneController = Singleton<PvpSceneController>.Ref();
			_mRootCanvas = GameObject.Find("LayerUI/Canvas").GetComponent<Canvas>();
			_mParentRectTransform = GameObject.Find("LayerUI/Canvas").GetComponent<RectTransform>();
			_lastResolutionScale = Singleton<SettingsController>.Ref().GetResolutionValue();
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(PvpScene.Instance.UICamera, CardDragMaxArea.transform.position);
			_mCardAreaMaxHeight = vector.y;
			_mCardAreaHeight = vector.y;
			_curDragUpMinDistance = _dragUpMinDistance;
			OnRegisterEvent();
			CleanCardArea();
			Vector3 position = cardStartArea.transform.position;
			Vector3 myCardEndPos = new Vector3(0f, cardStartArea.localPosition.y + -140f, cardStartArea.localPosition.z + -10f);
			Singleton<PvpNCardController>.Ref().InitMyCardAnimPos(myCardArea, arrwoArea, position, myCardEndPos, cardShowPos.transform.position);
			leftA = (180f - maxAngle) * 0.5f;
			rightA = maxAngle + leftA;
		}

		private void OnDestroy()
		{
			OnUnRegisterEvent();
		}

		private void OnRegisterEvent()
		{
			UITools.ReceiveMessage("RoleEvent.RoundTimer", OnRoundTimer);
			UITools.ReceiveMessage("RoleEvent.RoundTimerStop", OnRoundTimerStop);
			UITools.ReceiveMessage("RoleEvent.TimeOut", OnTimeOut);
			UITools.ReceiveMessage("RoleEvent.CardReplaceEvent", OnCardReplaceEvent);
			UITools.ReceiveMessage("RoleEvent.BattleEndEvent", BattleEndEvent);
			UITools.ReceiveMessage("CardEvent.CancelDirectivityCardEvent", OnCancelDirectivityCardEvent);
			UITools.ReceiveMessage("CardEvent.CardError", OnEventCardError);
			UITools.ReceiveMessage("SettingsController.ResetResolutionEvent", OnResetResolutionEvent);
		}

		private void OnUnRegisterEvent()
		{
			UITools.RemoveMessage("RoleEvent.RoundTimer", OnRoundTimer);
			UITools.RemoveMessage("RoleEvent.RoundTimerStop", OnRoundTimerStop);
			UITools.RemoveMessage("RoleEvent.TimeOut", OnTimeOut);
			UITools.RemoveMessage("RoleEvent.CardReplaceEvent", OnCardReplaceEvent);
			UITools.RemoveMessage("RoleEvent.BattleEndEvent", BattleEndEvent);
			UITools.RemoveMessage("CardEvent.CancelDirectivityCardEvent", OnCancelDirectivityCardEvent);
			UITools.RemoveMessage("CardEvent.CardError", OnEventCardError);
			UITools.RemoveMessage("SettingsController.ResetResolutionEvent", OnResetResolutionEvent);
		}

		private void OnResetResolutionEvent(object[] param)
		{
			float resolutionValue = Singleton<SettingsController>.Ref().GetResolutionValue();
			_curDragUpMinDistance = resolutionValue * _dragUpMinDistance;
			_mCardAreaHeight *= resolutionValue / _lastResolutionScale;
			_lastResolutionScale = resolutionValue;
		}

		private void CleanCardArea()
		{
			foreach (Transform item in myCardArea)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (_cardModel.LockCardTouch)
			{
				return;
			}
			if (eventData.pointerPress != null)
			{
				eventData.pointerPress.GetComponent<PvpBaseCardView>()?.SetLastEnterCard();
			}
			if (_cardModel.LastEnterCard == null || (_cardModel.SelectCard != null && (_cardModel.SelectCard.Cety == CardEventType.InitCardBegin || _cardModel.SelectCard.Cety == CardEventType.InitCardFinish)))
			{
				return;
			}
			if (!_pvpSceneModel.CheckTurnMe())
			{
				ShowNotNotTurnMyCardFx(_cardModel.LastEnterCard);
			}
			else if (!_pvpSceneModel.IsWatch && !_pvpSceneModel.IsTv)
			{
				_lastPointerId = eventData.pointerId;
				_startDragPoint = (_lastDragPoint = eventData.position);
				_cardModel.CurDragState = DragState.DragBegin;
				PantlTouch.raycastTarget = true;
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (!(eventData.position.x > (float)Screen.width) && !(eventData.position.x < 0f) && !(eventData.position.y > (float)Screen.height) && !(eventData.position.y < 0f) && _lastPointerId == eventData.pointerId && !_cardModel.LockCardTouch && _cardModel.LastEnterCard != null && _pvpSceneModel.CheckTurnMe() && !_pvpSceneModel.IsWatch && !_pvpSceneModel.IsTv)
			{
				if (_cardModel.LockCardDrag)
				{
					TryResetCardZoom(DragState.DragEnd);
					return;
				}
				MonitorDragCardStep1(eventData);
				MonitorDragCardStep2(eventData);
				MonitorDragCardStep3(eventData);
				MonitorDragCardStep4(eventData);
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (_lastPointerId != eventData.pointerId || (_cardModel.SelectCard != null && (_cardModel.SelectCard.Cety == CardEventType.InitCardBegin || _cardModel.SelectCard.Cety == CardEventType.InitCardFinish)))
			{
				return;
			}
			if (!_pvpSceneModel.CheckTurnMe())
			{
				if (_cardModel.LastEnterCard != null)
				{
					PvpCardView pvpCardView = _cardModel.LastEnterCard.CardView as PvpCardView;
					if (pvpCardView != null)
					{
						pvpCardView.ResetNoAnim();
					}
				}
				return;
			}
			_lastPointerId = -1;
			PantlTouch.raycastTarget = false;
			if (_cardModel.LastEnterCard != null && _cardModel.CurDragState != DragState.DragError && _cardModel.CurDragState != DragState.Draging)
			{
				_cardModel.LastEnterCard.CardView?.Reset();
				_cardModel.LastEnterCard = null;
			}
			if (_cardModel.UseDirectivityCard != null)
			{
				return;
			}
			if (_cardModel.SelectCard == null || _cardModel.SelectCard.CardView == null)
			{
				DragError();
				return;
			}
			if (_cardModel.SelectCard.ServerReplaceCard || _cardModel.SelectCard.IsError)
			{
				_cardModel.SelectCard.CardView?.Reset(delegate
				{
					PlayMySortCardAnim();
				});
				DragError();
				return;
			}
			if (_cardModel.CurDragState == DragState.DragingTry)
			{
				_cardModel.SelectCard.CardView?.Reset();
				SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
			}
			else
			{
				DoDragEndAction(eventData, _cardModel.SelectCard);
				ResetErrorZoomCard();
			}
			DragEndFinish();
		}

		private void DragEndFinish()
		{
			_cardModel.touchRole = null;
			_cardModel.SelectCard = null;
			_cardModel.LastEnterCard = null;
			_cardModel.CurDragState = DragState.DragEnd;
			_isDragCardHero = false;
		}

		private void ResetErrorZoomCard()
		{
			List<Card> cards = _cardModel.GetCards(TeamType.My);
			if (cards == null)
			{
				return;
			}
			foreach (Card item in cards)
			{
				if (item.IsZoom && item.CardView != null)
				{
					(item.CardView as PvpCardView).ZoomErrorReset();
				}
			}
		}

		private void DragError(bool isReSort = false)
		{
			ResetDirectivityCard(DragState.DragEnd);
			ResetDragingArrowCard(DragState.DragEnd, false);
			_cardModel.CurDragState = DragState.DragEnd;
			_cardModel.touchRole = null;
			_cardModel.LastEnterCard = null;
			_cardModel.SelectCard = null;
			_isDragCardHero = false;
			_cardController.HideAllHeroReadyAction();
			_pvpSceneController.ClearAllTargetAction();
		}

		private void MonitorDragCardStep1(PointerEventData eventData)
		{
			if (_cardModel.CurDragState != DragState.DragBegin)
			{
				return;
			}
			float num = Vector2.Distance(_lastDragPoint, eventData.position);
			if (!(num < 1f))
			{
				if ((num >= _curDragUpMinDistance && eventData.position.y >= _mCardAreaHeight) || eventData.position.y >= _mCardAreaHeight)
				{
					BeginDragCard(DragState.Draging);
					DragCardHeroReadyAction(_cardModel.SelectCard);
				}
				else
				{
					TryResetCardZoom(DragState.DragBegin);
				}
				_startDragPoint = _lastDragPoint;
				_lastDragPoint = eventData.position;
			}
		}

		private void MonitorDragCardStep2(PointerEventData eventData)
		{
			if (_cardModel.CurDragState == DragState.DragingTry)
			{
				_cardModel.SelectCard.CardView?.AnimTryDrag(_mParentRectTransform, eventData);
				if (!(eventData.position.y < _mCardAreaHeight * 0.3f))
				{
					_cardModel.CurDragState = SelectDragingType(_cardModel.SelectCard);
					DragCardHeroReadyAction(_cardModel.SelectCard);
				}
			}
		}

		private void MonitorDragCardStep3(PointerEventData eventData)
		{
			if (_cardModel.CurDragState == DragState.Draging)
			{
				_cardModel.SelectCard.CardView?.AnimDrag(_mParentRectTransform, eventData);
			}
		}

		private void MonitorDragCardStep4(PointerEventData eventData)
		{
			if ((_cardModel.CurDragState == DragState.Draging || _cardModel.CurDragState == DragState.DragingTry) && eventData.position.y < _mCardAreaHeight)
			{
				bool needZoom = IsPointInCard(eventData.position, _cardModel.SelectCard.CardView.GetPosition());
				if (_startDragPoint.y > _mCardAreaHeight || eventData.position.y < _mCardAreaHeight || eventData.position.y < _startDragPoint.y - X)
				{
					JustResetCardZoom(DragState.DragBegin, needZoom);
				}
			}
		}

		private bool IsPointInCard(Vector2 point, Vector3 cardPosition)
		{
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(PvpScene.Instance.UICamera, cardPosition);
			if (point.x > vector.x + -92.4f)
			{
				return point.x < vector.x + 92.4f;
			}
			return false;
		}

		private void DoDragEndAction(PointerEventData eventData, Card card)
		{
			switch (_pvpSceneController.GetCardType(card))
			{
			case CardType.SkillAll:
				DoSkillAllCardEnd(eventData, card);
				break;
			case CardType.OtherOne:
			case CardType.MyOne:
			case CardType.MyOneNoMe:
			case CardType.MyDieOne:
			case CardType.MyOneIncludeDead:
			case CardType.AllTeamOne:
			case CardType.MyOneOrOtherOneIncludeDead:
			case CardType.NotMyOne:
				DoDirectivitySkillCardEnd(eventData, card);
				break;
			default:
				DoSkillNull();
				break;
			}
		}

		private void DoSkillNull()
		{
			if (_cardModel.LastEnterCard != null)
			{
				_cardModel.LastEnterCard.CardView?.Reset();
			}
			if (_cardModel.SelectCard != null)
			{
				_cardModel.SelectCard.CardView?.Reset();
			}
		}

		private void DoDirectivitySkillCardEnd(PointerEventData eventData, Card dragCard)
		{
			if (_cardModel.CurDragState == DragState.Draging)
			{
				if (_cardModel.SelectCard != null)
				{
					dragCard.CardView.transform.localEulerAngles = Vector3.zero;
					_cardModel.SelectCard.CardView.CardDispearAnim(arrwoArea.transform);
					_cardModel.UseDirectivityCard = _cardModel.SelectCard;
					CardType cardType = _pvpSceneController.GetCardType(_cardModel.SelectCard);
					ShowSelectTarget(dragCard, cardType);
					_pvpSceneController.ShowHeroTargetAction(cardType, _cardModel.SelectCard.Owner, true);
					_cardModel.SelectCard.CardView?.HideCardView();
					UITools.DispatchMessage("PVP.CardEvent.PlayCard");
				}
			}
			else
			{
				if (_cardModel.SelectCard != null && _cardModel.SelectCard.CardView != null)
				{
					_cardModel.SelectCard.CardView.Reset();
				}
				SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
			}
		}

		private void ShowSelectTarget(Card card, CardType ty)
		{
			List<Role> list = _pvpSceneController.ShowHeroTargetAction(ty, card.Owner, true);
			PvpDirectivitySkillModel.SetSelectTargets(list);
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			if (role != null && !list.Contains(role))
			{
				list.Add(role);
			}
			PvpDirectivitySkillModel.SetSelectRoles(list);
			PvpDirectivitySkillModel.SetRoleLayer();
			ShowDirectivitySkillDialog(card);
		}

		private void ShowDirectivitySkillDialog(Card card)
		{
			Intent intent = new Intent(LayerType.UIBattleDirectivitySkillDialogLayer);
			intent.SetAction(Intent.ACTION_TOUCH_BLOCK | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_NONE);
			Bundle bundle = new Bundle();
			bundle.PutObject("card", card);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private void DoSkillAllCardEnd(PointerEventData eventData, Card dragCard)
		{
			if (_cardModel.CurDragState == DragState.Draging)
			{
				if (_cardModel.SelectCard != null)
				{
					dragCard.CardView.transform.localEulerAngles = Vector3.zero;
					_cardModel.SelectCard.CardView.CardDispearAnim(arrwoArea.transform);
					DragCardHeroIdelAction(_cardModel.SelectCard);
					_cardModel.SelectCard.CardView.PlayCard(TeamType.My, null);
					_isDragCardHero = false;
					UITools.DispatchMessage("PVP.CardEvent.PlayCard");
				}
			}
			else
			{
				if (_cardModel.SelectCard != null && _cardModel.SelectCard.CardView != null)
				{
					_cardModel.SelectCard.CardView.Reset();
				}
				SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
			}
		}

		private void TryResetCardZoom(DragState state)
		{
			if (_cardModel.LastEnterCard != null && _cardModel.LastEnterCard != _cardModel.SelectCard)
			{
				if (_cardModel.SelectCard != null)
				{
					_cardModel.SelectCard.CardView?.Reset();
					SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
				}
				_cardModel.SelectCard = _cardModel.LastEnterCard;
				_cardModel.SelectCard.CardView?.Zoom();
				SendSortCard(_cardModel.SelectCard, SortCardType.In);
				_cardModel.CurDragState = state;
			}
		}

		private void JustResetCardZoom(DragState state, bool needZoom = true)
		{
			if (_cardModel.SelectCard != null)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.CardCancel.ToString());
				DragCardHeroIdelAction(_cardModel.SelectCard);
				_cardModel.SelectCard.CardView?.Reset();
				if (needZoom)
				{
					_cardModel.SelectCard.CardView?.Zoom();
				}
				SendSortCard(_cardModel.SelectCard, SortCardType.In);
				_cardModel.CurDragState = state;
			}
		}

		private void BeginDragCard(DragState state)
		{
			if (_cardModel.SelectCard == null)
			{
				return;
			}
			if (CheckCanDrag(_cardModel.SelectCard))
			{
				_cardModel.CurDragState = state;
				_cardModel.SelectCard.CardView?.Reset();
				SendSortCard(_cardModel.SelectCard, SortCardType.Drag);
				return;
			}
			_cardModel.SelectCard.CardView?.Reset();
			SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
			_cardModel.SelectCard = null;
			_cardModel.CurDragState = DragState.DragError;
		}

		private void BeginDragOrExchangeCard(DragState state)
		{
			if (_cardModel.LastEnterCard == null)
			{
				return;
			}
			if (CheckCanDrag(_cardModel.LastEnterCard))
			{
				_cardModel.CurDragState = state;
				if (_cardModel.SelectCard != null && _cardModel.SelectCard != _cardModel.LastEnterCard)
				{
					_cardModel.SelectCard.CardView?.Reset();
					SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
				}
				_cardModel.SelectCard = _cardModel.LastEnterCard;
				_cardModel.SelectCard.CardView?.Reset();
				SendSortCard(_cardModel.SelectCard, SortCardType.Drag);
				return;
			}
			_cardModel.LastEnterCard.CardView?.Reset();
			_cardModel.LastEnterCard = null;
			if (_cardModel.SelectCard != null)
			{
				_cardModel.SelectCard.CardView?.Reset();
				SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
				_cardModel.SelectCard = null;
			}
			_cardModel.CurDragState = DragState.DragError;
		}

		private DragState GetDragingType(CardType cardType)
		{
			switch (cardType)
			{
			case CardType.SkillAll:
				return DragState.Draging;
			case CardType.OtherOne:
			case CardType.MyOne:
			case CardType.MyOneNoMe:
			case CardType.MyDieOne:
			case CardType.MyOneIncludeDead:
			case CardType.AllTeamOne:
			case CardType.MyOneOrOtherOneIncludeDead:
			case CardType.NotMyOne:
				return DragState.Draging;
			default:
				return DragState.None;
			}
		}

		private void SetCurDragState(DragState state)
		{
			_cardModel.CurDragState = state;
		}

		private DragState SelectDragingType(Card card)
		{
			CardType cardType = _pvpSceneController.GetCardType(card);
			return GetDragingType(cardType);
		}

		private void ResetDragingArrowCard(DragState state, bool isReSort = false)
		{
			SendSortCard(_cardModel.SelectCard, SortCardType.Reset);
		}

		private void ResetDragingArrowForCardIsNull()
		{
			myCardArea.localScale = Vector3.one;
			myCardArea.localPosition = Vector3.zero;
		}

		private bool IsInIntervalTime()
		{
			if (Time.fixedTime - _lastCheckTime < CheckInterval)
			{
				return false;
			}
			_lastCheckTime = Time.fixedTime;
			return true;
		}

		private void ShowNotNotTurnMyCardFx(Card card)
		{
			PvpCardView pvpCardView = card.CardView as PvpCardView;
			if (!(pvpCardView == null))
			{
				pvpCardView.ShowForbidCardFx(LanguageMgr.LanguageUI("ui_battle_19"));
			}
		}

		private void ShowForbidCardBuffFx(Card card)
		{
			PvpCardView pvpCardView = card.CardView as PvpCardView;
			if (!(pvpCardView == null))
			{
				if (IsComaBuff(card))
				{
					pvpCardView.ShowForbidCardFx(LanguageMgr.LanguageUI("ui_battle_15"));
				}
				else if (IsFrozenBuff(card))
				{
					pvpCardView.ShowForbidCardFx(LanguageMgr.LanguageUI("ui_battle_16"));
				}
			}
		}

		private void ShowForbidCardFx(Card card, string msg)
		{
			PvpCardView pvpCardView = card.CardView as PvpCardView;
			if (!(pvpCardView == null))
			{
				pvpCardView.ShowForbidCardFx(msg);
			}
		}

		private bool IsComaBuff(Card card)
		{
			Role role = _pvpSceneModel.GetRole(card.OwnerCellId);
			bool num = role.GetStateTypeCount("LE23") != 0;
			bool flag = role.GetStateTypeCount("LE24") != 0;
			bool flag2 = role.GetStateTypeCount("LE25") != 0;
			return num && flag && flag2;
		}

		private bool IsFrozenBuff(Card card)
		{
			Role role = _pvpSceneModel.GetRole(card.OwnerCellId);
			bool num = card.CfgSkillType == 1 || card.Cfg.skill_type_extra == 1;
			bool flag = role.GetStateTypeCount("LE23") != 0;
			return num && flag;
		}

		public bool CheckCanDrag(Card card)
		{
			if (!pvpControlUILayer.IsUIInControl || card.CardOwnerDie)
			{
				return false;
			}
			Role role = _pvpSceneModel.GetRole(card.OwnerCellId);
			if (role != null)
			{
				if (role.Status == RoleStatus.Die)
				{
					return false;
				}
				if (((card.CfgSkillType == 1 || card.Cfg.skill_type_extra == 1) && role.GetStateTypeCount("LE23") != 0) || (card.CfgSkillType != 1 && role.GetStateTypeCount("LE24") != 0))
				{
					ShowForbidCardBuffFx(card);
					if (IsInIntervalTime())
					{
						Singleton<HeroVoiceTipsController>.Ref().DoForbidVoice(card.OwnerCellId);
						AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString());
					}
					return false;
				}
			}
			if (card.CfgSkillType != 1 && !card.CanUseDirectly)
			{
				ShowForbidCardFx(card, LanguageMgr.LanguageUI("ui_battle_17"));
				return false;
			}
			if (PvpBuffController.GetStateTypeCount(card.Buffs, "LE101") != 0 || card.CfgSkillType == 1 || _pvpSceneModel.CheckPower(card.Power))
			{
				return true;
			}
			ShowForbidCardFx(card, LanguageMgr.LanguageUI("ui_battle_18"));
			if (IsInIntervalTime())
			{
				Singleton<HeroVoiceTipsController>.Ref().DoManaVoice(card.OwnerCellId);
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString());
			}
			return false;
		}

		private void DragCardHeroReadyAction(Card card)
		{
			if (card != null && !_isDragCardHero)
			{
				_isDragCardHero = true;
				_cardController.ShowHeroReadyAction(card.Owner, _pvpSceneModel.MyTeamIndex);
			}
		}

		private void DragCardHeroIdelAction(Card card)
		{
			if (card != null)
			{
				_isDragCardHero = false;
				_cardController.HideAllHeroReadyAction();
			}
		}

		private void HideAllHeroTargetAction()
		{
			Team[] teamList = _pvpSceneModel.teamList;
			for (int i = 0; i < teamList.Length; i++)
			{
				Role[] roles = teamList[i].Roles;
				for (int j = 0; j < roles.Length; j++)
				{
					Role role = roles[j];
					if (role.Status == RoleStatus.Alive)
					{
						role.heroPos.SetHeroTargetEffect(false, false, 1f, false);
					}
				}
			}
		}

		private void SendSortCard(Card card, SortCardType ty)
		{
			if (card != null)
			{
				Singleton<PVPCardSortController>.Ref().SendSortCardData(card.Id, ty);
			}
		}

		private void BattleEndEvent(object[] param)
		{
			_cardController.LockTouchDrag();
			if (pvpControlUILayer != null)
			{
				pvpControlUILayer.EnableTurnButton(false);
			}
			DOTween.Kill("CardDragEffect");
			if (_cardModel.SelectCard != null && _cardModel.SelectCard.CardView != null)
			{
				DragCardHeroIdelAction(_cardModel.SelectCard);
				_cardModel.SelectCard.CardView.DoTimeOutReset();
			}
			DragError();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.BattleEnd);
		}

		private void OnRoundTimer(params object[] param)
		{
			bool flag = PlayerModel.IsMyTeam(param[0] as string);
			_isTimeOut = !flag;
			_pvpSceneModel.IsRoundTimeOut = !flag;
		}

		private void OnRoundTimerStop(params object[] param)
		{
			_isTimeOut = false;
			_pvpSceneModel.IsRoundTimeOut = false;
		}

		private void OnTimeOut(params object[] param)
		{
			_pvpSceneModel.IsRoundTimeOut = true;
			_cardController.LockTouchDrag();
			_cardController.HideCardPower();
			if (pvpControlUILayer != null)
			{
				pvpControlUILayer.EnableTurnButton(false);
			}
			DOTween.Kill("CardDragEffect");
			if (_cardModel.SelectCard != null && _cardModel.SelectCard.CardView != null)
			{
				DragCardHeroIdelAction(_cardModel.SelectCard);
				_cardModel.SelectCard.CardView.DoTimeOutReset();
			}
			_pvpSceneController.CancelSuperSkill();
			DragError();
		}

		private void OnCardReplaceEvent(object[] param)
		{
			DOTween.Kill("CardDragEffect");
			if (_cardModel.SelectCard != null && _cardModel.SelectCard.CardView != null)
			{
				DragCardHeroIdelAction(_cardModel.SelectCard);
				_cardModel.SelectCard.CardView.Reset(delegate
				{
					Debug.LogWarning("OnCardReplaceEvent.......");
					PlayMySortCardAnim();
				});
			}
			DragError(true);
		}

		private void PlayMySortCardAnim()
		{
			List<Card> cards = _cardModel.GetCards(TeamType.My);
			if (cards != null && cards.Count >= 1 && cards[0].CardView != null)
			{
				cards[0].CardView.PlaySortCardAnim(TeamType.My, true);
			}
		}

		private void OnCancelDirectivityCardEvent(object[] param)
		{
			ResetDirectivityCard(DragState.DragEnd);
		}

		private void ResetDirectivityCard(DragState state)
		{
			if (_cardModel.UseDirectivityCard != null)
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.CardCancel.ToString());
				if (_cardModel.UseDirectivityCard.CardView != null)
				{
					_cardModel.UseDirectivityCard.CardView.ResetPlayCard();
				}
				_cardModel.CurDragState = state;
				_cardController.HideAllHeroReadyAction();
				_pvpSceneController.ClearAllTargetAction();
				SendSortCard(_cardModel.UseDirectivityCard, SortCardType.Reset);
				_cardModel.UseDirectivityCard = null;
			}
		}

		private void OnEventCardError(object[] param)
		{
			PantlTouch.raycastTarget = false;
			DragError();
		}
	}
}
