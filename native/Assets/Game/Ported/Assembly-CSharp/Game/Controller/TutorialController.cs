// Ported from the 2.1 arm64 build (Game.Controller.TutorialController incl. <>c, <>c__DisplayClass21_0..3 and
// <>c__DisplayClass72_0). All methods ported.
// Revival: none needed here; the SDK events ("reportTutorialLevel", "reportFinishGuide") go through SDKManager.AddSDKEvents,
// which already skips the SDK (SysPlatform.IsUsingSDK is false).
using System;
using System.Collections.Generic;
using System.IO;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.SDK;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class TutorialController
	{
		public enum TutorialType
		{
			Begin = -1,
			PlayingInstrution = 0,
			Mana = 1,
			AvailableSuperSkill = 2,
			FirstHero = 3,
			NextLevel = 4,
			Failure = 5,
			AvailableCards = 6,
			DrawCard = 7,
			EndTurn = 8,
			NoAction = 9,
			DragCard = 10,
			CardCount = 11,
			PowerFull = 12,
			HeroAttribute = 13,
			EquipCard = 14,
			ColoredCards = 15,
			Victory_Level1 = 16,
			Victory_Level2 = 17,
			TryPVP = 18,
			InitHandCards = 19,
			DefensivePosition = 20,
			EditLineup = 21,
			Lineup = 22,
			AvailableCardsForLineup = 23,
			Victory = 24,
			NoAvailableCards = 25,
			ManaIncreased = 26,
			Idle = 27,
			CardLibrary = 50,
			Defeat = 51,
			ForceChangeName = 52
		}

		public const string TutorialType_CustomKey_Idle = "01";

		private const int TURN_LIMIT_LEVEL = 2;

		private const int BUFF_SKILL_ID = 28;

		private PBNetMgr _pBNetMgr;

		private TutorialModel _tutorialModel;

		private bool _registerEvent;

		private bool _triggeredFirstPowerFull;

		private bool _cardAction;

		private bool _triggerdTurnEnd;

		private const string LineupTutorial = "TutorialController.LineupTutorial";

		public const string BattleIdleEvent = "TutorialController.BattleIdleEvent";

		public const string ClickSuperSkillEvent = "TutorialController.ClickSuperSkillEvent";

		private const int PID2201 = 2201;

		private const int PID2202 = 2202;

		private const int PID2203 = 2203;

		public bool IsNewbie
		{
			get
			{
				if (Singleton<NewArenaModel>.Ref().newArena == null)
				{
					return true;
				}
				return Singleton<NewArenaModel>.Ref().newArena.winBattleCount < 1;
			}
		}

		private int BattleRoundNum
		{
			get
			{
				return Singleton<PvpSceneModel>.Ref().RoundNum;
			}
		}

		public bool NeedVSLoading
		{
			get
			{
				return true;
			}
		}

		public TutorialController()
		{
			_pBNetMgr = Singleton<PBNetMgr>.Ref();
			_tutorialModel = Singleton<TutorialModel>.Ref();
			_pBNetMgr.RegMessage(PID2201, OnRsp2201);
			_pBNetMgr.RegMessage(PID2202, OnRsp2202);
		}

		public void OnReq2201(int id, Action<AddField> action = null)
		{
			request2201 request = new request2201();
			request.TutorialID = id;
			_pBNetMgr.SendMessage(PID2201, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp2201(AddField extMessage, Stream stream)
		{
			response2201 response = response2201.Parser.ParseFrom(stream);
			TutorialModel.Tutorial newTutorial = _tutorialModel.ParseTutorial(response.Tutorial);
			_tutorialModel.Update(newTutorial);
			return true;
		}

		private bool OnRsp2202(AddField extMessage, Stream stream)
		{
			AwardModel awardModel = null;
			response2202 response = response2202.Parser.ParseFrom(stream);
			AwardController.OnRefreshAward(response.Awards, out awardModel);
			if (response.Tutorials.Count > 0)
			{
				_tutorialModel.InitTutorial(response.Tutorials);
				int count = response.Tutorials.Count;
				SDKManager.AddSDKEvents("reportTutorialLevel", count - 1, "");
			}
			if (response.Lups != null)
			{
				Singleton<TeamLineupModel>.Ref().InitTeamLineup(response.Lups);
			}
			AudioMgr.StopEffect();
			CloseTutorial();
			if (response.SkipType == 1 || response.SkipType == 2)
			{
				Singleton<PvpSceneController>.Ref().ExitFight();
				OnNext();
			}
			else
			{
				Singleton<PlayerModel>.Ref().BaseInfo.battleCount = response.BattleCount;
				PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
				pvpSceneModel.battleStatus = ((response.Res == 1) ? BattleStatus.GameWin : BattleStatus.GameLose);
				List<CardModel.CardDetail> list = null;
				if (response.SkipType == 0)
				{
					list = awardModel?.CreateCardDetailList();
				}
				pvpSceneModel.SetBattleResult(response.Res == 1, response.EndType == 2, BattleType.PVPTutorial, list);
				if (response.EndType == 2)
				{
					ShowUIBattleResultLayer(response.Res == 1, list, BattleType.PVPTutorial);
				}
				UITools.DispatchMessage("RoleEvent.BattleEndEvent");
			}
			if (!Singleton<TutorialModel>.Ref().IsTutorialLevel())
			{
				SDKManager.AddSDKEvents("reportFinishGuide", 0f, "");
			}
			return false;
		}

		public void OnReq2203(Action<AddField> action = null)
		{
			_pBNetMgr.SendMessage(PID2203, new request2203(), action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void TriggerTutorial(TutorialType tutorialType, params object[] param)
		{
			TutorialModel.TutorialLevel curLevel = _tutorialModel.CurTutorialLevel();
			switch (tutorialType)
			{
			case TutorialType.Begin:
			{
				Action callback = ((param != null && param.Length != 0) ? (param[0] as Action) : null);
				GameSceneManager.Instance.EnterCommonScene("assets/hotres/ui/ui_tutoriallevel.bundle", delegate
				{
					ShowUIVideoLayer(curLevel, callback);
				});
				break;
			}
			case TutorialType.PlayingInstrution:
				PlayInstrution();
				break;
			case TutorialType.Victory:
			{
				List<CardModel.CardDetail> cardDetailList = ((param != null && param.Length != 0) ? (param[0] as List<CardModel.CardDetail>) : null);
				GameSceneManager.Instance.EnterCommonScene("assets/hotres/ui/ui_tutoriallevel.bundle", delegate
				{
					if (cardDetailList != null)
					{
						ShowCardProfileLayer(cardDetailList, OnNext);
					}
					else
					{
						ShowUIVideoLayer(curLevel, OnNext);
					}
				});
				break;
			}
			case TutorialType.Defeat:
				OnNext();
				break;
			case TutorialType.ForceChangeName:
			{
				Action callback2 = ((param != null && param.Length != 0) ? (param[0] as Action) : null);
				Action onStoryEnded = delegate
				{
					UnregisterStoryEvent();
					callback2?.Invoke();
				};
				GameSceneManager.Instance.EnterCommonScene("assets/hotres/ui/ui_separated.bundle", delegate
				{
					if (Singleton<StoryController>.Ref().Trigger(StoryController.StoryType.ChangeName, onStoryEnded))
					{
						// The original calls RegisterEvent here (not RegisterStoryEvent, which nothing calls).
						RegisterEvent();
						LogByStep(10601);
					}
				});
				break;
			}
			default:
				ShowUITutorialLayer(tutorialType, param);
				break;
			}
		}

		public void CloseTutorial(bool animated = true)
		{
			UITools.DispatchMessage("UITutorialLayer.PrepareViewDisappearEvent", animated);
		}

		public bool CanTriggerTutorial(TutorialType tutorialType)
		{
			int heroIndex = 0;
			if (!_registerEvent)
			{
				return false;
			}
			TutorialModel.TutorialLevel tutorialLevel = _tutorialModel.CurTutorialLevel();
			switch (tutorialType)
			{
			case TutorialType.AvailableCards:
				if (tutorialLevel == TutorialModel.TutorialLevel.Level1 || tutorialLevel == TutorialModel.TutorialLevel.Level2)
				{
					if (Singleton<PvpNCardController>.Ref().CheckEnableCardSkillAction(SkillType.ATTACK) || Singleton<PvpNCardController>.Ref().CheckEnableSuperSkillAction(out heroIndex))
					{
						TriggerTutorial(TutorialType.AvailableCards);
						return true;
					}
				}
				return false;
			case TutorialType.AvailableSuperSkill:
				return tutorialLevel != TutorialModel.TutorialLevel.Level1 || _triggeredFirstPowerFull;
			default:
				return false;
			}
		}

		public bool CheckTriggerTutorial(TutorialType tutorialType, string customKey = "", Action callback = null)
		{
			bool flag = string.IsNullOrEmpty(customKey);
			string text = tutorialType.ToString();
			if (!flag)
			{
				text += customKey;
			}
			string text2 = TutorialStateKey(text);
			switch (tutorialType)
			{
			case TutorialType.InitHandCards:
				if (HasTriggeredTutorial(text2))
				{
					return false;
				}
				if (!IsNewbie)
				{
					return false;
				}
				break;
			case TutorialType.DefensivePosition:
			{
				if (HasTriggeredTutorial(text2))
				{
					return false;
				}
				if (BattleRoundNum != 0)
				{
					return false;
				}
				Game.Model.PVP.Card card = Singleton<PvpCardModel>.Ref().GetCard(SkillType.SPECIAL);
				if (card != null && card.CardView != null)
				{
					TriggerTutorial(tutorialType, card.CardView.RootTransform);
					SetTutorialState(text2);
				}
				return true;
			}
			case TutorialType.EditLineup:
			case TutorialType.Lineup:
			{
				if (tutorialType == TutorialType.EditLineup)
				{
					if (HasTriggeredTutorial(TutorialStateKey(TutorialType.EditLineup.ToString())))
					{
						return false;
					}
					if (HasTriggeredTutorial(TutorialStateKey(TutorialType.Lineup.ToString())))
					{
						return false;
					}
				}
				else if (HasTriggeredTutorial(text2))
				{
					return false;
				}
				List<CardModel.BaseCard> list = Singleton<CardModel>.Ref().Query(LineupTutorial, true, false, new CardModel.CardItemType[3]
				{
					CardModel.CardItemType.HeroCard,
					CardModel.CardItemType.EquipCard,
					CardModel.CardItemType.ItemCard
				});
				bool flag2 = list != null && list.Count > 0;
				Singleton<CardModel>.Ref().ClearQueryResult(LineupTutorial);
				if (!flag2)
				{
					return false;
				}
				break;
			}
			case TutorialType.Idle:
				if (HasTriggeredTutorial(text2))
				{
					return false;
				}
				break;
			case TutorialType.CardLibrary:
				if (HasTriggeredTutorial(text2))
				{
					return false;
				}
				return !Singleton<TutorialModel>.Ref().IsTutorialLevel();
			default:
				return false;
			}
			TriggerTutorial(tutorialType, callback);
			switch (tutorialType)
			{
			case TutorialType.InitHandCards:
			case TutorialType.EditLineup:
			case TutorialType.Lineup:
			case TutorialType.Idle:
				SetTutorialState(text2);
				break;
			}
			return true;
		}

		public void SetTriggeredTutorial(TutorialType tutorialType, string customKey = "")
		{
			bool flag = string.IsNullOrEmpty(customKey);
			string text = tutorialType.ToString();
			if (!flag)
			{
				text += customKey;
			}
			SetTutorialState(TutorialStateKey(text));
		}

		public bool NeedPauseState()
		{
			return Singleton<TutorialModel>.Ref().IsTutorialLevel();
		}

		public void RequestTutorialLevelOnReconnect()
		{
			if (_tutorialModel.IsTutorialLevel())
			{
				Singleton<PvpSceneController>.Ref().ExitFight();
				RequestTutorialLevel();
			}
		}

		public void RequestTutorialLevel()
		{
			OnReq2201((int)_tutorialModel.CurTutorialLevel());
		}

		public void OnNext()
		{
			TutorialModel.TutorialLevel tutorialLevel = _tutorialModel.CurTutorialLevel();
			if ((int)tutorialLevel > 4)
			{
				Action action = delegate
				{
					GameSceneManager.Instance.EnterHomeScene();
				};
				if (Singleton<PlayerModel>.Ref().BaseInfo.isNewbie)
				{
					TriggerTutorial(TutorialType.ForceChangeName, action);
				}
				else
				{
					action?.Invoke();
				}
			}
			else
			{
				OnReq2201((int)tutorialLevel);
			}
		}

		public void OnStartFight()
		{
			if (!(PvpScene.Instance == null))
			{
				PvpScene.Instance.fightRoot.SetHerosActive();
				if (PvpScene.Instance.GetState() == PvpScene.SceneState.Pause)
				{
					PvpScene.Instance.PopState();
				}
				PvpScene.Instance.SetState(PvpScene.SceneState.PostMsg);
			}
		}

		private void PlayInstrution()
		{
			ShowPlayingInstrutionLayer(_tutorialModel.CurTutorialLevel(), OnStartFight);
		}

		private string TutorialStateKey(string stateKey)
		{
			return stateKey + Singleton<PlayerModel>.Ref().AccountInfo.userId;
		}

		private bool HasTriggeredTutorial(string tutorialStateKey)
		{
			return PlayerPrefs.GetInt(tutorialStateKey, 0) == 1;
		}

		private void SetTutorialState(string tutorialStateKey)
		{
			PlayerPrefs.SetInt(tutorialStateKey, 1);
			PlayerPrefs.Save();
		}

		public void RegisterEvent()
		{
			_registerEvent = true;
			UITools.ReceiveMessage("CardEvent.ShowKeyWord", OnShowKeyWordEvent);
			UITools.ReceiveMessage("CardEvent.Reset", OnResetEvent);
			UITools.ReceiveMessage("CardEvent.EnableSkillActionEvent", OnEnableSkillAction);
			UITools.ReceiveMessage("CardEvent.TurnEvent", OnTurnEvent);
			UITools.ReceiveMessage("PVP.CardEvent.PlayCard", OnPlayCardEvent);
			UITools.ReceiveMessage("RoleEvent.UpdateAnger", OnUpdateAngerEvent);
			UITools.ReceiveMessage("PvpSceneController.PrepareMyTurnEvent", OnPrepareMyTurnEvent);
			UITools.ReceiveMessage("PvpSceneController.PlayMyTurnAnimEvent", OnPlayMyTurnAnimEvent);
			UITools.ReceiveMessage(BattleIdleEvent, OnBattleIdleEvent);
			UITools.ReceiveMessage("PvpSceneController.ClickEndTurnEvent", OnClickEndTurnEvent);
			UITools.ReceiveMessage(ClickSuperSkillEvent, OnClickSuperSkillEvent);
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnReconnectEvent);
		}

		public void UnregisterEvent()
		{
			if (_registerEvent)
			{
				UITools.RemoveMessage("CardEvent.ShowKeyWord", OnShowKeyWordEvent);
				UITools.RemoveMessage("CardEvent.Reset", OnResetEvent);
				UITools.RemoveMessage("CardEvent.EnableSkillActionEvent", OnEnableSkillAction);
				UITools.RemoveMessage("CardEvent.TurnEvent", OnTurnEvent);
				UITools.RemoveMessage("PVP.CardEvent.PlayCard", OnPlayCardEvent);
				UITools.RemoveMessage("RoleEvent.UpdateAnger", OnUpdateAngerEvent);
				UITools.RemoveMessage("PvpSceneController.PrepareMyTurnEvent", OnPrepareMyTurnEvent);
				UITools.RemoveMessage("PvpSceneController.PlayMyTurnAnimEvent", OnPlayMyTurnAnimEvent);
				UITools.RemoveMessage(BattleIdleEvent, OnBattleIdleEvent);
				UITools.RemoveMessage("PvpSceneController.ClickEndTurnEvent", OnClickEndTurnEvent);
				UITools.RemoveMessage(ClickSuperSkillEvent, OnClickSuperSkillEvent);
				UITools.RemoveMessage("BattleReconnectController.ReconnectEvent", OnReconnectEvent);
				_registerEvent = false;
			}
		}

		private void RegisterStoryEvent()
		{
			UnregisterStoryEvent();
			UITools.ReceiveMessage("UIStoryLayer.OptionViewAppearedEvent", OnStoryOptionViewAppearedEvent);
			UITools.ReceiveMessage("UIStoryLayer.OptionClickedEvent", OnStoryOptionClickedEvent);
			UITools.ReceiveMessage("UIStoryLayer.ViewWillDismiss", OnStoryViewWillDismiss);
		}

		private void UnregisterStoryEvent()
		{
			UITools.RemoveMessage("UIStoryLayer.OptionViewAppearedEvent", OnStoryOptionViewAppearedEvent);
			UITools.RemoveMessage("UIStoryLayer.OptionClickedEvent", OnStoryOptionClickedEvent);
			UITools.RemoveMessage("UIStoryLayer.ViewWillDismiss", OnStoryViewWillDismiss);
		}

		private void OnStoryOptionViewAppearedEvent(params object[] param)
		{
			LogByStep(10602);
		}

		private void OnStoryOptionClickedEvent(params object[] param)
		{
			LogByStep(10603);
		}

		private void OnStoryViewWillDismiss(params object[] param)
		{
			LogByStep(10607);
		}

		private void OnShowKeyWordEvent(params object[] param)
		{
			if (_registerEvent)
			{
				_cardAction = true;
				Singleton<PvpSceneModel>.Ref().BattleIdleTime = 0;
				if (!_triggerdTurnEnd)
				{
					CloseTutorial();
				}
			}
		}

		private void OnResetEvent(params object[] param)
		{
			if (_registerEvent)
			{
				_cardAction = false;
			}
		}

		private void OnEnableSkillAction(params object[] param)
		{
			if (param != null && _registerEvent && param.Length != 0 && !(bool)param[0] && !Singleton<PvpSceneModel>.Ref().battleResult.HasResult)
			{
				TriggerTutorial(TutorialType.EndTurn);
				_triggerdTurnEnd = true;
			}
		}

		private void OnPrepareMyTurnEvent(params object[] param)
		{
			if (_registerEvent && !IsTutorialDisabled())
			{
				int battleRoundNum = BattleRoundNum;
				TutorialModel.TutorialLevel tutorialLevel = _tutorialModel.CurTutorialLevel();
				if (battleRoundNum == 0 && tutorialLevel == TutorialModel.TutorialLevel.Level1)
				{
					CheckDragCardTutorial();
				}
			}
		}

		private void OnPlayMyTurnAnimEvent(params object[] param)
		{
			if (!_registerEvent || IsTutorialDisabled())
			{
				return;
			}
			int battleRoundNum = BattleRoundNum;
			switch (_tutorialModel.CurTutorialLevel())
			{
			case TutorialModel.TutorialLevel.Level3:
				if (battleRoundNum == 0)
				{
					CheckTriggerColoredCardsTutorial();
				}
				break;
			case TutorialModel.TutorialLevel.Level1:
				if (battleRoundNum != 1 || !CheckTriggerEquipTutorial())
				{
					CheckTriggerSuperSkillTutorial();
				}
				break;
			}
		}

		private void OnTurnEvent(params object[] param)
		{
			if (!_registerEvent)
			{
				return;
			}
			if (!Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				_triggerdTurnEnd = false;
				CloseTutorial();
			}
			else
			{
				if (IsTutorialDisabled())
				{
					return;
				}
				int battleRoundNum = BattleRoundNum;
				switch (_tutorialModel.CurTutorialLevel())
				{
				case TutorialModel.TutorialLevel.Level3:
					if (battleRoundNum == 1)
					{
						TriggerTutorial(TutorialType.CardCount);
					}
					break;
				case TutorialModel.TutorialLevel.Level2:
					if (battleRoundNum == 1)
					{
						TriggerTutorial(TutorialType.ManaIncreased);
					}
					break;
				}
			}
		}

		private void OnClickEndTurnEvent(params object[] param)
		{
			if (_registerEvent)
			{
				_triggerdTurnEnd = false;
				CloseTutorial();
			}
		}

		private void OnBattleIdleEvent(params object[] param)
		{
			if (_registerEvent && !_cardAction && !IsTutorialDisabled() && !Singleton<PvpSceneModel>.Ref().battleResult.HasResult && Singleton<PvpNCardController>.Ref().CheckEnableCardSkillAction())
			{
				TriggerTutorial(TutorialType.NoAction);
			}
		}

		private void OnClickSuperSkillEvent(params object[] param)
		{
			if (_registerEvent)
			{
				CloseTutorial();
			}
		}

		private void OnPlayCardEvent(params object[] param)
		{
			if (_registerEvent)
			{
				Singleton<PvpSceneModel>.Ref().BattleIdleTime = 0;
				CloseTutorial();
			}
		}

		private void OnUpdateAngerEvent(params object[] param)
		{
			if (!_registerEvent || _triggeredFirstPowerFull || !Singleton<PvpSceneModel>.Ref().CheckTurnMe() || IsTutorialDisabled())
			{
				return;
			}
			TutorialModel.TutorialLevel tutorialLevel = _tutorialModel.CurTutorialLevel();
			if (param != null && tutorialLevel == TutorialModel.TutorialLevel.Level1)
			{
				Game.Model.PVP.Role role = ((param.Length != 0) ? (param[0] as Game.Model.PVP.Role) : null);
				if (param.Length >= 2 && (BattleModel.EValue)param[1] == BattleModel.EValue.ADD_RAGE)
				{
					CheckTriggerFirstPowerFull(role);
				}
			}
		}

		private void OnReconnectEvent(params object[] param)
		{
			if (_registerEvent)
			{
				OnStartFight();
			}
		}

		private bool CheckDragCardTutorial()
		{
			List<Game.Model.PVP.Card> cards = Singleton<PvpCardModel>.Ref().GetCards(TeamType.My);
			if (cards == null)
			{
				return false;
			}
			if (cards.Count > 0)
			{
				TriggerTutorial(TutorialType.DragCard);
				return true;
			}
			return false;
		}

		private bool CheckTriggerBuffTutorial()
		{
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam == null)
			{
				return false;
			}
			if (myTeam.Roles == null || myTeam.Roles.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < myTeam.Roles.Length; i++)
			{
				Game.Model.PVP.Role role = myTeam.Roles[i];
				if (role != null && PvpBuffController.GetBuffsStateID(role.Buffs, BUFF_SKILL_ID) != null && role.heroPos != null)
				{
					Transform transform = ((!(role.heroPos.heroBar != null) || !(role.heroPos.heroBar.heroBarMp != null)) ? role.heroPos.transform : role.heroPos.heroBar.heroBarMp.MpFx2);
					Vector3 vector = PvpScene.Instance.SceneCamera.WorldToScreenPoint(transform.position);
					TriggerTutorial(TutorialType.HeroAttribute, role.heroPos.Actor?.ObjRoot.transform, vector);
					return true;
				}
			}
			return false;
		}

		private bool CheckTriggerSuperSkillTutorial()
		{
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam == null)
			{
				return false;
			}
			if (myTeam.Roles == null || myTeam.Roles.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < myTeam.Roles.Length; i++)
			{
				if (CheckTriggerFirstPowerFull(myTeam.Roles[i]))
				{
					return true;
				}
			}
			return false;
		}

		private bool CheckTriggerAvailableSuperSkillTutorial()
		{
			RectTransform rectTrans = null;
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam == null)
			{
				return false;
			}
			if (myTeam.Roles == null || myTeam.Roles.Length == 0)
			{
				return false;
			}
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < myTeam.Roles.Length; i++)
			{
				if (CheckRolePowerFull(myTeam.Roles[i], out rectTrans) && !(rectTrans == null))
				{
					list.Add(PvpScene.Instance.SceneCamera.WorldToScreenPoint(rectTrans.position));
				}
			}
			if (list.Count < 1)
			{
				return false;
			}
			TriggerTutorial(TutorialType.AvailableSuperSkill, list.ToArray());
			return true;
		}

		private bool CheckTriggerEquipTutorial()
		{
			Game.Model.PVP.Card card = Singleton<PvpCardModel>.Ref().GetCard(SkillType.EQUIP);
			if (card == null)
			{
				return false;
			}
			if (card.CardView != null)
			{
				TriggerTutorial(TutorialType.EquipCard, card.CardView.RootTransform);
				return true;
			}
			return false;
		}

		private bool CheckTriggerColoredCardsTutorial()
		{
			List<Game.Model.PVP.Card> cards = Singleton<PvpCardModel>.Ref().GetCards(TeamType.My);
			if (cards == null || cards.Count < 1)
			{
				return false;
			}
			Game.Model.PVP.Card card = cards.FindLast((Game.Model.PVP.Card c) => c.OwnerPos == 0);
			if (card == null || !(card.CardView != null))
			{
				return false;
			}
			RectTransform cardTransform = card.CardView.CardTransform;
			Vector3 vector = Vector3.zero;
			Game.Model.PVP.Role roleFromPos = Singleton<PvpSceneModel>.Ref().GetRoleFromPos(0, 0);
			if (roleFromPos != null && roleFromPos.heroPos != null && roleFromPos.heroPos.heroBar != null && roleFromPos.heroPos.heroBar.ImgHeroType != null)
			{
				Transform transform = roleFromPos.heroPos.heroBar.ImgHeroType.transform;
				vector = PvpScene.Instance.SceneCamera.WorldToScreenPoint(transform.position);
			}
			TriggerTutorial(TutorialType.ColoredCards, cardTransform, vector);
			return true;
		}

		private bool CheckTriggerFirstPowerFull(Game.Model.PVP.Role role)
		{
			if (CheckRolePowerFull(role, out var rectTrans) && rectTrans != null)
			{
				Vector3 vector = PvpScene.Instance.SceneCamera.WorldToScreenPoint(rectTrans.position);
				TriggerTutorial(TutorialType.PowerFull, vector, new Action(SetTriggeredPowerFull));
				return true;
			}
			return false;
		}

		private static bool CheckRolePowerFull(Game.Model.PVP.Role role, out RectTransform rectTrans)
		{
			rectTrans = null;
			if (role == null || !role.IsAngerFull())
			{
				return false;
			}
			if (role.heroPos != null && role.heroPos.heroBar != null && role.heroPos.heroBar.heroBarMp != null)
			{
				rectTrans = role.heroPos.heroBar.heroBarMp.MpFx2;
				return true;
			}
			return false;
		}

		private bool IsTutorialDisabled()
		{
			string name = LayerManager.GetCurLayerIntent().LayerType.Name;
			if (LayerType.UI_SettingsLayer_Prefab.Name.Equals(name) || LayerType.UI_Debug_Dialog_Prefab.Name.Equals(name) || LayerType.AlertDialogLayer.Name.Equals(name) || LayerType.UIBattleSuperSkillDialogLayer.Name.Equals(name) || LayerType.UIBattleDirectivitySkillDialogLayer.Name.Equals(name) || LayerType.UIBattleTrialModeCustomItems.Name.Equals(name) || LayerType.UIBattleCardLibraryLayer.Name.Equals(name) || LayerType.UI_Common_Hero_Talent_Layer.Name.Equals(name))
			{
				return true;
			}
			return LayerType.UI_Tutorial_Prefab.Name.Equals(name);
		}

		private void SetTriggeredPowerFull()
		{
			_triggeredFirstPowerFull = true;
		}

		public void ShowUIVideoLayer(TutorialModel.TutorialLevel tutorialLevel, Action callback)
		{
			Intent intent = new Intent(LayerType.UI_TutorialLevel_Video);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutInt("TutorialLevel", (int)tutorialLevel);
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private static void ShowPlayingInstrutionLayer(TutorialModel.TutorialLevel tutorialLevel, Action callback)
		{
			Intent intent = new Intent(LayerType.UI_TutorialLevel_Playing_Instrution);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutInt("TutorialLevel", (int)tutorialLevel);
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowCardProfileLayer(List<CardModel.CardDetail> cardDetailList, Action callback)
		{
			List<CardModel.CardDetail> items = null;
			List<CardModel.CardDetail> equips = null;
			Action showItems = null;
			if (cardDetailList != null && cardDetailList.Count > 0)
			{
				List<CardModel.CardDetail> list = cardDetailList.FindAll((CardModel.CardDetail c) => c != null && c.ty == CardModel.CardDetailType.HeroCard);
				equips = cardDetailList.FindAll((CardModel.CardDetail c) => c != null && c.ty == CardModel.CardDetailType.EquipCard);
				items = cardDetailList.FindAll((CardModel.CardDetail c) => c != null && c.ty == CardModel.CardDetailType.ItemCard);
				showItems = delegate
				{
					ShowClassifiedCardProfileLayer(items, callback);
				};
				ShowClassifiedCardProfileLayer(list, delegate
				{
					ShowClassifiedCardProfileLayer(equips, showItems);
				});
			}
			else
			{
				callback?.Invoke();
			}
		}

		private static void ShowClassifiedCardProfileLayer(List<CardModel.CardDetail> cardDetailList, Action callback)
		{
			if (cardDetailList == null || cardDetailList.Count <= 0)
			{
				callback?.Invoke();
				return;
			}
			CardModel.CardDetail cardDetail = cardDetailList[0];
			LayerType type = LayerType.UI_TutorialLevel_Hero_Profile_1;
			switch (cardDetail.ty)
			{
			case CardModel.CardDetailType.ItemCard:
				type = LayerType.UI_TutorialLevel_Item_Profile;
				break;
			case CardModel.CardDetailType.EquipCard:
				type = LayerType.UI_TutorialLevel_Equip_Profile;
				break;
			case CardModel.CardDetailType.HeroCard:
				type = ((Singleton<TutorialModel>.Ref().CurTutorialLevel() == TutorialModel.TutorialLevel.Level2) ? LayerType.UI_TutorialLevel_Hero_Profile_1 : LayerType.UI_TutorialLevel_Hero_Profile_2);
				break;
			}
			Intent intent = new Intent(type);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutObject("CardDetailListKey", cardDetailList);
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowChangeNameLayer(Action callback)
		{
			Intent intent = new Intent(LayerType.UI_Tutorial_ChangeName);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutObject("Callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private void ShowUIFirstCardLayer(Action callback)
		{
			Intent intent = new Intent(LayerType.UI_TutorialLevel_FirstCard_Prefab);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_BLUR | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutObject("CallBackKey", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void ShowUIPreludeTaskLayer()
		{
			Intent intent = new Intent(LayerType.UI_TutorialLevel_Prelude_Task_Prefab);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
			LayerManager.ShowLayer(intent);
		}

		public void ShowUIRewardLayer(List<CardModel.CardDetail> cardDetailList)
		{
			if (cardDetailList != null)
			{
				Intent intent = new Intent(LayerType.UI_TutorialLevel_Reward_Prefab);
				intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_GRAY | Intent.ACTION_TOUCH_BLOCK);
				Bundle bundle = new Bundle();
				bundle.PutObject("CardDetailListKey", cardDetailList);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		private static void ShowUIBattleResultLayer(bool isWin, object resultExtraObject, BattleType battleType = BattleType.PVPTutorial)
		{
			Singleton<PvpSceneController>.Ref().ShowBattleResultLayer(battleType, isWin, resultExtraObject);
		}

		private static void ShowUITutorialLayer(TutorialType tutorialType, params object[] param)
		{
			Intent intent = new Intent(LayerType.UI_Tutorial_Prefab);
			intent.SetAction((tutorialType == TutorialType.Lineup || tutorialType == TutorialType.AvailableCardsForLineup) ? (Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_NONE | Intent.ACTION_TOUCH_CLOSE) : (Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_NONE | Intent.ACTION_TOUCH_NONE));
			Bundle bundle = new Bundle();
			bundle.PutInt("TutorialType", (int)tutorialType);
			bundle.PutObjects("Param", param);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private static void ShowVictoryLayer(TutorialModel.TutorialLevel tutorialLevel)
		{
			Intent intent = new Intent(LayerType.UI_Tutorial_Victory_Prefab);
			intent.SetAction(Intent.ACTION_ANIM_NONE | Intent.ACTION_BG_NONE | Intent.ACTION_TOUCH_BLOCK);
			Bundle bundle = new Bundle();
			bundle.PutInt("TutorialLevel", (int)tutorialLevel);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void Log(int position, TutorialModel.TutorialLevel tutorialLevel)
		{
			Singleton<PlayerController>.Ref().OnReq1618((int)tutorialLevel * 100 + position + 10000);
		}

		public static void LogByStep(int stepId)
		{
			Singleton<PlayerController>.Ref().OnReq1618(stepId);
		}
	}
}
