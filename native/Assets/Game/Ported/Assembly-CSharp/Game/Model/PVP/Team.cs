// Ported from the 2.1 arm64 build (Game.Model.PVP.Team incl. <>c, <>c__DisplayClass46_0, 47_0, 51_0). All methods ported. Revival: none needed.
using System.Collections.Generic;
using System.Linq;
using Game.Controller;
using Game.Manager;
using Game.Config;
using Game.Logic.Fight;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model.PVP
{
	public class Team
	{
		public int Manamax;

		public int Mananow;

		public int ClientManamax;

		public int ClientMananow;

		public string TeamId;

		public int CardLibraryNum;

		public int CardNum;

		public int RoundTime;

		public int baseManaMax;

		public string Nickname;

		public int avatarID;

		public int avatarFrameID;

		public int matchScore;

		public Role[] Roles;

		public int playerLv;

		public string signature;

		public bool isAI;

		public int rank;

		public string cardBackPath;

		public string cardLibraryPath;

		public string tombstonePath;

		public List<int> Items;

		public List<int> ItemSkills;

		public List<int> FlashCards;

		public int SameFlashCardTypeIndex;

		public bool isDifficultUp;

		public List<int> difficultUpIds;

		public RepeatedField<BCard> cardLibraryDatas;

		public const int CARD_LIBRARY_SLOT_COUNT = 5;

		public const string CardLibraryChangedEvent = "Team.CardLibraryChangedEvent";

		private readonly List<List<CardLibraryItemHandlerParam>> cardLibrarySlotItemHandlerParams;

		private readonly List<List<Card>> cardLibrarySlots;

		private string _avatar;

		public List<State> Buffs;

		private List<List<Card>> tempCardLibrarySlots;

		public string avatar
		{
			get
			{
				return _avatar;
			}
			set
			{
				_avatar = value;
				CollectingModel.ParseAvatar(value, ref avatarID, ref avatarFrameID);
			}
		}

		public Team()
		{
			Buffs = new List<State>();
			cardLibrarySlots = new List<List<Card>>(5);
			tempCardLibrarySlots = new List<List<Card>>(5);
			cardLibrarySlotItemHandlerParams = new List<List<CardLibraryItemHandlerParam>>(5);
			for (int i = 0; i < 5; i++)
			{
				cardLibrarySlots.Add(new List<Card>());
				tempCardLibrarySlots.Add(new List<Card>());
				cardLibrarySlotItemHandlerParams.Add(new List<CardLibraryItemHandlerParam>());
			}
		}

		public State ProcessBuff(StateEventInfo buff)
		{
			return PvpBuffController.ProcessBuff(Buffs, buff);
		}

		public List<State> GetBuffs(string stateType)
		{
			return PvpBuffController.GetBuffsByType(Buffs, stateType);
		}

		public float GetBuffValue(string stateType)
		{
			return PvpBuffController.GetBuffValue(Buffs, stateType);
		}

		public float GetBuffValueAdd(string stateType)
		{
			return PvpBuffController.GetBuffValueAdd(Buffs, stateType);
		}

		public List<Role> GetHasStateTypeRole(string stateType, bool IncludeDead = false)
		{
			List<Role> roles = new List<Role>();
			for (int i = 0; i < Roles.Length; i++)
			{
				Role role = Roles[i];
				if (!IncludeDead && role.Status == RoleStatus.Die)
				{
					continue;
				}
				List<State> buffs = PvpBuffController.GetBuffsByType(role.Buffs, stateType);
				if (buffs != null && buffs.Count >= 1)
				{
					roles.Add(role);
				}
			}
			return roles;
		}

		public int GetStateTypeCount(string stateType)
		{
			List<State> buffs = PvpBuffController.GetBuffsByType(Buffs, stateType);
			// The original reads Nullable<int>.Value, so a null list throws.
			return (buffs != null ? new int?(buffs.Count) : null).Value;
		}

		public string LangNickName()
		{
			if (isAI && !Singleton<PvpSceneModel>.Ref().IsTv)
			{
				return Singleton<NpcModel>.Ref().GetCfg(int.Parse(TeamId)).name;
			}
			return Nickname;
		}

		public void UpdateManaMax()
		{
			if (GetStateTypeCount("LE30") >= 1)
			{
				Manamax = baseManaMax + (int)PvpBuffController.GetBuffValueAdd(Buffs, "LE30");
				ClientManamax = Manamax;
			}
		}

		public string GetItemFlashCardPath(int skillID)
		{
			if (ItemSkills == null || FlashCards == null)
			{
				return string.Empty;
			}
			int index = ItemSkills.FindIndex((int s) => s == skillID);
			int flashCardTypeIndex = (index >= 0 && index < FlashCards.Count) ? FlashCards[index] : SameFlashCardTypeIndex;
			return FlashCardModel.CardFront("Item", flashCardTypeIndex, "Big");
		}

		public string GetItemFlashCardDispearPath(int skillID)
		{
			if (ItemSkills == null || FlashCards == null)
			{
				return string.Empty;
			}
			int index = ItemSkills.FindIndex((int s) => s == skillID);
			int flashCardTypeIndex = (index >= 0 && index < FlashCards.Count) ? FlashCards[index] : SameFlashCardTypeIndex;
			return FlashCardModel.CardDispearPath(flashCardTypeIndex);
		}

		public void PlayVictoryVoice()
		{
			List<Role> aliveRoles = Roles.ToList().FindAll((Role r) => r.Status == RoleStatus.Alive);
			Role role = aliveRoles[UnityEngine.Random.Range(0, aliveRoles.Count - 1)];
			if (role != null)
			{
				Cfg_HeroSkin_JsonData skinCfg = Cfg_HeroSkin_JsonReader.GetConfig(role.Skin);
				bool isMy = Singleton<PvpSceneModel>.Ref().GetMyTeam().TeamId == role.TeamId;
				string voice = skinCfg.victoryVoice;
				if (isMy)
				{
					AudioMgr.PlayVocal(voice);
				}
				else
				{
					AudioMgr.PlayVocal2(voice);
				}
			}
		}

		public void OnCardLibraryChanged(RepeatedField<BCard> cards)
		{
			cardLibraryDatas = cards;
			UITools.DispatchMessage("Team.CardLibraryChangedEvent");
		}

		public bool TryGenerateCardLibraryHandlerParams(out List<List<CardLibraryItemHandlerParam>> handlerParamsGroups)
		{
			cardLibrarySlotItemHandlerParams.ForEach(delegate(List<CardLibraryItemHandlerParam> l)
			{
				l.Clear();
			});
			handlerParamsGroups = cardLibrarySlotItemHandlerParams;
			if (cardLibraryDatas == null || cardLibraryDatas.Count < 1)
			{
				return false;
			}
			tempCardLibrarySlots.ForEach(delegate(List<Card> l)
			{
				l.Clear();
			});
			foreach (BCard cardData in cardLibraryDatas)
			{
				Card card = PvpCardModel.ParseCardData(cardData, TeamType.My);
				int slot = (card.OwnerPos == -1) ? 4 : card.OwnerPos;
				tempCardLibrarySlots[slot].Add(card);
			}
			tempCardLibrarySlots.ForEach(delegate(List<Card> l)
			{
				l.Sort(Sort);
			});
			for (int i = 0; i < 5; i++)
			{
				int count = tempCardLibrarySlots[i].Count;
				if (count >= 1)
				{
					for (int j = 0; j < count; j++)
					{
						string id = tempCardLibrarySlots[i][j].Id;
						int index = cardLibrarySlots[i].FindIndex((Card c) => c.Id.Equals(id));
						CardLibraryItemHandlerParam param = CreateCardLibraryItemHandlerParam(tempCardLibrarySlots[i][j], j, index);
						cardLibrarySlotItemHandlerParams[i].Add(param);
						if (index != -1)
						{
							cardLibrarySlots[i].RemoveAt(index);
						}
					}
				}
				for (int k = cardLibrarySlots[i].Count - 1; k >= 0; k--)
				{
					// As in the original: the removed entries get no card, only their position.
					CardLibraryItemHandlerParam param = CreateCardLibraryItemHandlerParam(null, count + k, int.MaxValue);
					cardLibrarySlotItemHandlerParams[i].Add(param);
				}
			}
			for (int i = 0; i < 5; i++)
			{
				cardLibrarySlots[i].Clear();
				cardLibrarySlots[i].AddRange(tempCardLibrarySlots[i]);
			}
			return true;
		}

		public void ClearCardLibraryCache()
		{
			cardLibrarySlots.ForEach(delegate(List<Card> l)
			{
				l.Clear();
			});
		}

		private CardLibraryItemHandlerParam CreateCardLibraryItemHandlerParam(Card card, int arrayIndex, int index = int.MaxValue)
		{
			CardLibraryItemHandlerParam param = new CardLibraryItemHandlerParam();
			param.card = card;
			param.index = arrayIndex;
			if (index == -1)
			{
				param.handleType = CardLibrarySlotItemHandleType.Insert;
			}
			else if (index == 0)
			{
				param.handleType = CardLibrarySlotItemHandleType.None;
			}
			else if (index == int.MaxValue)
			{
				param.handleType = CardLibrarySlotItemHandleType.Remove;
			}
			else
			{
				param.handleType = CardLibrarySlotItemHandleType.Move;
				param.secondIndex = index + arrayIndex;
			}
			return param;
		}

		private int Sort(Card card1, Card card2)
		{
			return GetCardPriorityBySkillType((SkillType)card1.CfgSkillType).CompareTo(GetCardPriorityBySkillType((SkillType)card2.CfgSkillType));
		}

		private static int GetCardPriorityBySkillType(SkillType skillType)
		{
			// Values from the switch table at 0x26ef660.
			switch (skillType)
			{
			case SkillType.BASE_SKILL:
				return 1;
			case SkillType.SUPER_SKILL:
				return 0;
			case SkillType.DERIVATIVE_SKILL:
				return 2;
			case SkillType.SPECIAL:
				return 1;
			case SkillType.TALENT:
				return 1;
			case SkillType.SELECTION:
				return 1;
			case SkillType.EQUIP:
				return 3;
			case SkillType.ITEM:
				return 4;
			default:
				return 0;
			}
		}
	}
}
