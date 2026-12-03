// Ported from the 2.1 arm64 build (Game.Model.PVP.PvpCardModel incl. <>c, <>c__DisplayClass47_0, 48_0, 55_0, 56_0, 57_0,
// 58_0, 60_0, 63_0, 67_0, 70_0, 82_0, 83_0, 90_0 as lambdas). All methods ported. Revival: none needed.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Controller;
using Game.Logic.Fight;
using Game.Manager;
using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using Protocol;
using Tools;

namespace Game.Model.PVP
{
	public class PvpCardModel : BaseModel
	{
		public static readonly string CardPrefabPath = "UI_Battle_Card_Prefab";

		public static readonly string EnemyCardPrefabPath = "UI_Battle_Card_Enemy_Prefab";

		public static readonly string HistoryCardPrefabPath = "UI_Battle_HistoryCard_Prefab";

		public static readonly string CardDispearPath = "UI_Battle_CardLysisEffect";

		public static readonly string CardDestructionEffectPath = "UI_Battle_CardDestructionEffect";

		public static readonly string RoundTurnPath = "UI_Battle_TurnStartEffect";

		public static readonly string UIBattleFxCardVisionEffectPrefab = "UI_Battle_CardVisionEffect";

		public static readonly string UIBattleFxCardResoundEffectPrefab = "UI_Battle_CardResoundEffect";

		public static readonly string UIBattleFxCardRecalledEffectPrefab = "UI_Battle_CardRecalledEffect";

		public static readonly string UIBattleFxCardTreasuryEffectPrefab = "UI_Battle_CardTreasuryEffect";

		public static readonly string UIBattleFxCardFrozenEffectPrefab = "UI_Battle_CardFrozenEffect";

		public static readonly string UIBattleFxCardAriseEffectPrefab = "UI_Battle_CardAriseEffect";

		public Role touchRole;

		public Card SelectCard;

		public Card LastEnterCard;

		public List<BCard>[] InitCards = new List<BCard>[2];

		public List<BCard>[] CheckInitCards = new List<BCard>[2];

		public int InitEndTime;

		private HashSet<string> _discardList = new HashSet<string>();

		public List<Card>[] CardInHandList = new List<Card>[2]
		{
			new List<Card>(),
			new List<Card>()
		};

		private ChooseCard[] _chooseCardList = new ChooseCard[2];

		public Queue<Any> ChooseEventCaches = new Queue<Any>();

		private Card _curChooseCard;

		public int PlayEnemyFlopCardCount;

		private List<SortCard> _sortCardIDs = new List<SortCard>();

		public HashSet<StateEventInfo> _cacheCardBuffs = new HashSet<StateEventInfo>();

		public Queue<Card> HistoryCardWait = new Queue<Card>();

		public Queue<Card> HistoryCards = new Queue<Card>();

		public Card UseDirectivityCard;

		public bool LockCardTouch { get; set; }

		public bool LockCardDrag { get; set; }

		public DragState CurDragState { get; set; }

		public static Card ParseCardData(BCard card, TeamType eType = TeamType.My)
		{
			Cfg_SkillDefine_JsonData cfg = null;
			Dictionary<int, Cfg_SkillDefine_JsonData> dataInFile = (Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader).DataInFile;
			dataInFile.TryGetValue(card.Cardid, out cfg);
			Card result = new Card();
			result.Id = card.Uid.ToString();
			result.SkillId = card.Cardid.ToString();
			result.Name = cfg.name;
			result.Desc = cfg.skillDesc;
			result.Lv = card.Level;
			result.Revol = card.Revol;
			result.CfgSkillType = cfg.skill_type;
			result.OwnerCellId = card.Cellid;
			result.Power = card.Mp;
			result.ServerPower = card.Mp;
			result.IsEnemy = eType == TeamType.Other;
			result.UnDirectUse = cfg.unDirectUse;
			result.Cety = (CardEventType)card.Ty;
			result.Type = cfg.GetSkillTarget();
			if (cfg.stateSkillTarget != null)
			{
				for (int i = 0; i < cfg.stateSkillTarget.Count; i += 2)
				{
					int value = cfg.stateSkillTarget[i + 1];
					result.MagicCardType[cfg.stateSkillTarget[i]] = (value != 0) ? value : (-1);
				}
			}
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(result.OwnerCellId);
			if (role != null)
			{
				result.OwnerPos = role.Pos;
				result.Owner = role.Id;
			}
			else
			{
				result.OwnerPos = -1;
				result.Owner = 0;
			}
			if (card.States != null)
			{
				RepeatedField<BState> states = card.States;
				if (result.Buffs == null)
				{
					result.Buffs = new List<State>();
				}
				result.Buffs.Clear();
				foreach (BState state in states)
				{
					result.Buffs.Add(ParseCardState(state));
				}
			}
			result.Cfg = cfg;
			return result;
		}

		public static State ParseCardState(BState state)
		{
			if (state == null)
			{
				return null;
			}
			State result = new State();
			result.Uid = state.Uid;
			result.Installer = state.Installer;
			result.Owner = state.Owner;
			result.NowStack = state.Nowstack;
			result.NowDuration = state.NowDuration;
			result.StateCfgId = state.Statecfgid;
			result.Seqtypes = state.Seqtype.ToList();
			result.Seqvalues = state.Seqvalue.ToArray();
			result.Disable = state.Disable == 1;
			return result;
		}

		public void ResetCardState(Card card, RepeatedField<BState> states)
		{
			if (card == null || states == null || states.Count < 1)
			{
				return;
			}
			if (card.Buffs == null)
			{
				card.Buffs = new List<State>();
			}
			card.Buffs.Clear();
			foreach (BState state in states)
			{
				card.Buffs.Add(ParseCardState(state));
			}
		}

		public ChooseCard ParseShowChooseCard(ShowChooseCardEvent showChooseCardEvent, TeamType eType)
		{
			ChooseCard chooseCard = new ChooseCard();
			chooseCard.num = showChooseCardEvent.Num;
			chooseCard.teamID = showChooseCardEvent.Teamid;
			chooseCard.ty = showChooseCardEvent.Ty;
			List<Card> cards = new List<Card>();
			foreach (BCard bCard in showChooseCardEvent.Cards)
			{
				Card card = ParseCardData(bCard, eType);
				card.CurChooseCardFlag = ChooseCardFlag.Start;
				cards.Add(card);
			}
			chooseCard.cards = cards;
			return chooseCard;
		}

		public void ParseInitFinishCardData(StartFightEvent startFightEvent)
		{
			RepeatedField<BTeam> teams = startFightEvent.Teams;
			if (teams == null || teams.Count != 2)
			{
				return;
			}
			foreach (BTeam team in teams)
			{
				bool isMyTeam = PlayerModel.IsMyTeam(team.Teamid);
				CheckInitCards[(!isMyTeam) ? 1 : 0] = team.Nowskills.ToList();
			}
		}

		public Card CreateTmpCardByEquipCard(string roleCellId, int roleID, CardModel.EquipCard equipCard)
		{
			Card card = new Card();
			card.SkillId = equipCard.id.ToString();
			card.Name = equipCard.cfgSkill.name;
			card.OwnerCellId = roleCellId;
			card.Owner = roleID;
			card.Lv = equipCard.lv;
			card.Power = equipCard.cfgSkill.mp;
			card.ServerPower = equipCard.cfgSkill.mp;
			card.CfgSkillType = equipCard.cfgSkill.skill_type;
			card.Cfg = equipCard.cfgSkill;
			return card;
		}

		public List<BCard>[] CheckInitCardDiff()
		{
			List<BCard>[] result = new List<BCard>[2];
			if (CheckInitCards == null)
			{
				return result;
			}
			for (int i = 0; i < CheckInitCards.Length; i++)
			{
				List<BCard> initCards = CheckInitCards[i];
				List<Card> handCards = CardInHandList[i];
				if (initCards == null || initCards.Count == 0 || handCards == null || handCards.Count == 0)
				{
					continue;
				}
				List<BCard> diff = null;
				foreach (BCard initCard in initCards)
				{
					if (!handCards.Exists((Card s) => initCard.Uid.Equals(s.Id)))
					{
						if (diff == null)
						{
							diff = new List<BCard>();
						}
						diff.Add(initCard);
					}
				}
				result[i] = diff;
			}
			return result;
		}

		private Card CheckCardInList(Card card, TeamType eType)
		{
			if (card == null)
			{
				return null;
			}
			return CardInHandList[(int)eType].Find((Card s) => s.Id.Equals(card.Id));
		}

		public void SortCard(TeamType eType)
		{
			CardInHandList[(int)eType].Sort((Card a, Card b) => SortCardDelegate(a, b));
		}

		public Card AddCard(Card card, TeamType eType)
		{
			Card exist = CheckCardInList(card, eType);
			if (exist != null)
			{
				return exist;
			}
			CardInHandList[(int)eType].Add(card);
			CardInHandList[(int)eType].Sort((Card a, Card b) => SortCardDelegate(a, b));
			return card;
		}

		public Card AddCard(BCard pCard, TeamType eType)
		{
			Card card = CheckChooseCard(pCard.Uid, eType);
			if (card != null)
			{
				ClearAllChooseCard(eType);
			}
			else
			{
				card = ParseCardData(pCard, eType);
			}
			Card exist = CheckCardInList(card, eType);
			if (exist != null)
			{
				return exist;
			}
			CardInHandList[(int)eType].Add(card);
			DoCardBuffCache();
			CardInHandList[(int)eType].Sort((Card a, Card b) => SortCardDelegate(a, b));
			return card;
		}

		public Card RemoveCard(BCard pCard, TeamType eType)
		{
			Card card = GetCard(eType, pCard.Uid);
			if (card != null)
			{
				card.RemoveFlag = CardRemoveFlag.ServerRm;
				CardInHandList[(int)eType].Remove(card);
			}
			return card;
		}

		public Card RemoveCardByClient(string id, TeamType eType)
		{
			Card card = GetCard(eType, id);
			if (card != null)
			{
				card.RemoveFlag = CardRemoveFlag.ClientRm;
				CardInHandList[(int)eType].Remove(card);
			}
			return card;
		}

		public void TryRemoveCard(Card card)
		{
			card.RemoveFlag = CardRemoveFlag.ClientRm;
		}

		public Card ReplaceCard(BCard pCard, TeamType eType)
		{
			Card newCard = ParseCardData(pCard, eType);
			Card oldCard = GetCard(eType, pCard.Uid);
			if (oldCard != null)
			{
				newCard.IsZoom = oldCard.IsZoom;
				RemoveCardsBuffCache(oldCard.Buffs);
				if (oldCard.CardView != null)
				{
					newCard.CardView = oldCard.CardView;
					newCard.CardView.ResetCardData(newCard);
				}
			}
			int typeIndex = (int)eType;
			if (CardInHandList.Length > typeIndex)
			{
				int index = CardInHandList[typeIndex].FindIndex((Card s) => pCard.Uid.Equals(s.Id));
				if (index >= 0 && index < CardInHandList[typeIndex].Count)
				{
					CardInHandList[typeIndex][index] = newCard;
					CardInHandList[typeIndex].Sort((Card a, Card b) => SortCardDelegate(a, b));
					return newCard;
				}
				UnityEngine.Debug.LogWarningFormat("ReplaceCard Error, typeIndex == {0} out of range!", typeIndex);
				return null;
			}
			UnityEngine.Debug.LogWarningFormat("ReplaceCard Error, typeIndex == {0} out of range!", typeIndex);
			return null;
		}

		public Card GetCard(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			Card card = CardInHandList[0].Find((Card s) => s.Id.Equals(id));
			if (card != null)
			{
				return card;
			}
			return CardInHandList[1].Find((Card s) => s.Id.Equals(id));
		}

		public Card GetCard(TeamType eType, string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			return CardInHandList[(int)eType].Find((Card s) => s.Id.Equals(id));
		}

		public Card GetCard(SkillType skillType)
		{
			List<Card> cards = GetCards(TeamType.My);
			if (cards != null && cards.Count > 0)
			{
				return cards.Find((Card c) => c.CfgSkillType == (int)skillType);
			}
			return null;
		}

		public List<Card> GetCards(TeamType eType)
		{
			return CardInHandList[(int)eType].FindAll((Card p) => p.RemoveFlag == CardRemoveFlag.None);
		}

		public List<Card> GetCardsByCellID(TeamType eType, string cellID)
		{
			return CardInHandList[(int)eType].FindAll((Card p) => cellID.Equals(p.OwnerCellId));
		}

		public int SortCardDelegate(Card cardA, Card cardB)
		{
			int result = cardB.OwnerPos.CompareTo(cardA.OwnerPos);
			if (result != 0)
			{
				return result;
			}
			result = cardA.SkillId.CompareTo(cardB.SkillId);
			if (result != 0)
			{
				return result;
			}
			return cardA.Id.CompareTo(cardB.Id);
		}

		public void AddDiscard(string cardID)
		{
			_discardList.Add(cardID);
		}

		public void RemoveDiscard(string cardID)
		{
			_discardList.RemoveWhere((string s) => cardID.Equals(s));
		}

		public HashSet<string> GetDiscard()
		{
			return _discardList;
		}

		public void ClearDiscard()
		{
			_discardList.Clear();
		}

		public void Clear()
		{
			for (int i = 0; i < 2; i++)
			{
				CardInHandList[i].Clear();
				if (InitCards[i] != null)
				{
					InitCards[i].Clear();
					InitCards[i] = null;
				}
				if (CheckInitCards[i] != null)
				{
					CheckInitCards[i].Clear();
					CheckInitCards[i] = null;
				}
			}
			ClearAllChooseCard();
			_curChooseCard = null;
			CurDragState = DragState.None;
			LastEnterCard = null;
			SelectCard = null;
			touchRole = null;
			_sortCardIDs.Clear();
			_cacheCardBuffs.Clear();
			ClearDiscard();
			InitEndTime = 0;
			HistoryCards.Clear();
			HistoryCardWait.Clear();
			PlayEnemyFlopCardCount = 0;
			UseDirectivityCard = null;
		}

		public Card CheckChooseCard(string uid, TeamType eType)
		{
			ChooseCard chooseCard = GetChooseCard(eType);
			if (chooseCard == null || chooseCard.cards == null)
			{
				return null;
			}
			Card card = chooseCard.cards.Find((Card s) => uid.Equals(s.Id));
			if (card != null)
			{
				card.CurChooseCardFlag = ChooseCardFlag.Finish;
			}
			return card;
		}

		public void SetChooseCard(ShowChooseCardEvent showChooseCardEvent, TeamType eType)
		{
			_chooseCardList[(int)eType] = ParseShowChooseCard(showChooseCardEvent, eType);
		}

		public ChooseCard GetChooseCard(TeamType eType)
		{
			return _chooseCardList[(int)eType];
		}

		public Card RemoveOtherNoChooseCard(string cardUID, TeamType eType)
		{
			if (string.IsNullOrEmpty(cardUID))
			{
				return null;
			}
			Card resultCard = null;
			ChooseCard chooseCard = _chooseCardList[(int)eType];
			if (chooseCard != null && chooseCard.cards != null)
			{
				chooseCard.cards.FindAll((Card s) => !cardUID.Equals(s.Id)).ForEach(delegate(Card s)
				{
					s.CardView.DestoryCardView();
					chooseCard.cards.Remove(s);
				});
				chooseCard.cards.ForEach(delegate(Card s)
				{
					resultCard = s;
					s.CurChooseCardFlag = ChooseCardFlag.None;
				});
			}
			return resultCard;
		}

		public void RemoveChooseCard(TeamType eType)
		{
			ChooseCard chooseCard = _chooseCardList[(int)eType];
			if (chooseCard != null && chooseCard.cards != null)
			{
				foreach (Card card in chooseCard.cards)
				{
					card.CardView.DestoryCardView();
				}
				chooseCard.cards.Clear();
			}
			_chooseCardList[(int)eType] = null;
			if (_curChooseCard != null)
			{
				_curChooseCard.CurChooseCardFlag = ChooseCardFlag.Start;
			}
			_curChooseCard = null;
		}

		public void ClearAllChooseCard(Card curChooseCard, TeamType eType)
		{
			ChooseCard chooseCard = _chooseCardList[(int)eType];
			if (chooseCard != null && chooseCard.cards != null)
			{
				foreach (Card card in chooseCard.cards)
				{
					if (curChooseCard.Id != card.Id)
					{
						// The original checks the reference only (no Unity null check).
						card.CardView?.DestoryCardView(true);
					}
				}
				chooseCard.cards.Clear();
			}
			_chooseCardList[(int)eType] = null;
		}

		public void ClearAllChooseCard(TeamType eType)
		{
			ChooseCard chooseCard = _chooseCardList[(int)eType];
			if (chooseCard != null && chooseCard.cards != null)
			{
				foreach (Card card in chooseCard.cards)
				{
					// The original checks the reference only (no Unity null check).
					card.CardView?.DestoryCardView(true);
				}
				chooseCard.cards.Clear();
			}
			_chooseCardList[(int)eType] = null;
		}

		public void ClearAllChooseCard()
		{
			ClearAllChooseCard(TeamType.My);
			ClearAllChooseCard(TeamType.Other);
			if (_curChooseCard != null)
			{
				_curChooseCard.CurChooseCardFlag = ChooseCardFlag.Start;
			}
			_curChooseCard = null;
			Singleton<PvpChooseCardController>.Ref().Clear();
			ChooseEventCaches.Clear();
		}

		public void SetCurChooseCard(Card card)
		{
			card.CurChooseCardFlag = ChooseCardFlag.Finish;
			_curChooseCard = card;
		}

		public Card GetCurChooseCard()
		{
			return _curChooseCard;
		}

		public void ClearCurChooseCard()
		{
			if (_curChooseCard != null)
			{
				_curChooseCard.CurChooseCardFlag = ChooseCardFlag.Start;
			}
			_curChooseCard = null;
		}

		public void ClearSortCardData()
		{
			_sortCardIDs.Clear();
		}

		public void AddSortCardData(SortCard sc)
		{
			_sortCardIDs.Add(sc);
		}

		public SortCard GetFristSortCardData()
		{
			if (_sortCardIDs.Count > 0)
			{
				return _sortCardIDs[0];
			}
			return null;
		}

		public void RemoveFristSortCardData()
		{
			if (_sortCardIDs.Count > 0)
			{
				_sortCardIDs.RemoveAt(0);
			}
		}

		public void ClearReleaseSortCard(string id)
		{
			_sortCardIDs.RemoveAll((SortCard s) => id.Equals(s.id));
		}

		public void ClearReleaseSortCard(SortCardType ty)
		{
			_sortCardIDs.RemoveAll((SortCard s) => ty == s.ty);
		}

		public void AddPlayEnemyFlopCardCount()
		{
			PlayEnemyFlopCardCount++;
		}

		public void ReducePlayEnemyFlopCardCount()
		{
			if (PlayEnemyFlopCardCount > 0)
			{
				PlayEnemyFlopCardCount--;
			}
		}

		public void ResetPlayEnemyFlopCardCount()
		{
			PlayEnemyFlopCardCount = 0;
		}

		public bool IsPlayEnemyCard()
		{
			return PlayEnemyFlopCardCount > 0;
		}

		public void AddCardBuffCache(StateEventInfo buff)
		{
			_cacheCardBuffs.Add(buff);
		}

		public void RemoveCardsBuffCache(List<State> buffs)
		{
			if (buffs == null)
			{
				return;
			}
			foreach (State buff in buffs)
			{
				RemoveCardBuffCache(buff.Uid);
			}
		}

		public void RemoveCardBuffCache(string stateUId)
		{
			_cacheCardBuffs.RemoveWhere((StateEventInfo s) => s.StateUId == stateUId);
		}

		public void DoCardBuffCache()
		{
			List<StateEventInfo> processed = new List<StateEventInfo>();
			foreach (StateEventInfo buff in _cacheCardBuffs)
			{
				if (Singleton<PvpCardBuffController>.Ref().ProcessBuff(buff) != null)
				{
					processed.Add(buff);
				}
			}
			foreach (StateEventInfo buff in processed)
			{
				_cacheCardBuffs.Remove(buff);
			}
		}
	}
}
