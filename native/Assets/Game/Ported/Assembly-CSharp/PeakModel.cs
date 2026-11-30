// Ported from the 2.1 arm64 build (PeakModel incl. PeakCard, PeakStageObj and all compiler-generated closures).
// All methods ported.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Manager;
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

public class PeakModel : BaseModel
{
	public enum BuyType
	{
		Coin = 0,
		Diamond = 1,
		Ticket = 2
	}

	public enum PeakState
	{
		State1 = 1,
		State2 = 2
	}

	public enum PrePeakState
	{
		None = -1,
		Free = 0,
		NoTicket = 1,
		Start = 2,
		RewardUnclaimed = 3
	}

	public class PeakCard
	{
		public int id;

		public int lv;

		public int colorTy;

		public int talentId;

		public CardModel.CardItemType ty;

		public int order;
	}

	public class PeakStageObj
	{
		public PeakStage peakStage;

		public int selectCardID;

		public int selectUserID;

		public int selectSkinID;

		public int turnUserID;

		public int cdTime;

		public int endTime;

		public void CLear()
		{
			peakStage = null;
			selectCardID = 0;
			selectUserID = 0;
			selectSkinID = 0;
			turnUserID = 0;
			cdTime = 0;
			endTime = 0;
		}
	}

	public const string Path_PeakStage1_Prefab = "UI_Lobby_PeakStage_1_Prefab";

	public const string Path_PeakStage3_Prefab = "UI_Lobby_PeakStage_3_Prefab";

	public NewPeak NewPeak;

	public int lastScore;

	public List<PeakCard> heroPeakCards = new List<PeakCard>(12);

	public List<PeakCard> equipPeakCards = new List<PeakCard>(8);

	public List<PeakCard> itemPeakCards = new List<PeakCard>(4);

	public PeakStageObj peakStageObj = new PeakStageObj();

	private List<int> _readyUserIDs = new List<int>(2);

	public void Clear()
	{
		heroPeakCards.Clear();
		equipPeakCards.Clear();
		itemPeakCards.Clear();
		// the original zeroes peakStageObj's fields inline (same as PeakStageObj.CLear)
		peakStageObj.CLear();
	}

	public void ParsePeakStage(PeakStage p)
	{
		peakStageObj.peakStage = p;
	}

	public void ParseSelectCard(int cardID, int userID)
	{
		peakStageObj.selectCardID = cardID;
		peakStageObj.selectUserID = userID;
	}

	public void ParseSelectSkin(int cardID, int userID, int skinID)
	{
		peakStageObj.selectCardID = cardID;
		peakStageObj.selectUserID = userID;
		peakStageObj.selectSkinID = skinID;
	}

	public void ParseTurn(int userID, int cdTime, int endTime)
	{
		peakStageObj.turnUserID = userID;
		peakStageObj.cdTime = cdTime;
		peakStageObj.endTime = endTime;
	}

	public void ParseReadyUserID(RepeatedField<int> userIDs, int cdTime, int endTime)
	{
		_readyUserIDs.Clear();
		foreach (int userID in userIDs)
		{
			_readyUserIDs.Add(userID);
		}
		peakStageObj.cdTime = cdTime;
		peakStageObj.endTime = endTime;
	}

	public void ParseCardPool(RepeatedField<int> cards, RepeatedField<HeroTalent> heroTalents, int lv)
	{
		CardModel cardModel = Singleton<CardModel>.Ref();
		heroPeakCards.Clear();
		equipPeakCards.Clear();
		itemPeakCards.Clear();
		foreach (int card in cards)
		{
			int cardID = card;
			CardModel.BaseCard baseCard = cardModel.GetBaseCard(cardID);
			PeakCard peakCard = new PeakCard();
			peakCard.id = baseCard.id;
			peakCard.lv = lv;
			peakCard.ty = baseCard.ty;
			peakCard.colorTy = baseCard.colorTy;
			peakCard.talentId = 0;
			switch (baseCard.ty)
			{
			case CardModel.CardItemType.HeroCard:
			{
				ReSetPeakCardOrder(peakCard, baseCard.colorTy);
				int talentId = 0;
				if (heroTalents != null)
				{
					HeroTalent heroTalent = heroTalents.Find((HeroTalent t) => t != null && t.HeroId == cardID);
					talentId = heroTalent != null ? heroTalent.TalentId : 0;
				}
				peakCard.talentId = talentId;
				heroPeakCards.Add(peakCard);
				break;
			}
			case CardModel.CardItemType.EquipCard:
				equipPeakCards.Add(peakCard);
				break;
			case CardModel.CardItemType.ItemCard:
				itemPeakCards.Add(peakCard);
				break;
			}
		}
		heroPeakCards.Sort((PeakCard a, PeakCard b) => b.order.CompareTo(a.order));
	}

	public TeamLineupModel.TeamLineup ChangeTeamLineupData()
	{
		TeamLineupModel.TeamLineup teamLineup = new TeamLineupModel.TeamLineup();
		teamLineup.itype = 6;
		foreach (int item in peakStageObj.peakStage.Left.Items)
		{
			teamLineup.itemIDs.Add(item);
		}
		RepeatedField<Role> roles = peakStageObj.peakStage.Left.Roles;
		RepeatedField<Equip> equips = peakStageObj.peakStage.Left.Equips;
		int count = roles.Count;
		for (int i = 0; i < count; i++)
		{
			Protocol.Talent talent = (roles[i].Talents != null && roles[i].Talents.Count > 0) ? roles[i].Talents[0] : null;
			TeamLineupModel.TeamLineupMember member = new TeamLineupModel.TeamLineupMember();
			member.roleUid = roles[i].Roleuid;
			member.roleID = roles[i].Rolecfgid;
			member.roleLv = roles[i].Rolelv;
			member.equipID = equips[i].EquipId;
			member.equipLv = equips[i].EquipLv;
			member.skinID = roles[i].Skin;
			member.talentID = talent != null ? talent.TalentId : 0;
			teamLineup.teamLineupMembers.Add(member);
		}
		return teamLineup;
	}

	private bool CheckCardInTeamByPeak(Peak peak, int id)
	{
		IEnumerable<Role> roles = peak.Roles.Where((Role r) => r.Rolecfgid == id);
		if (roles != null && roles.Count() > 0)
		{
			return true;
		}
		IEnumerable<Equip> equips = peak.Equips.Where((Equip e) => e.EquipId == id);
		if (equips != null && equips.Count() > 0)
		{
			return true;
		}
		IEnumerable<int> items = peak.Items.Where((int i) => id == i);
		return items != null && items.Count() > 0;
	}

	public bool CheckCardInMyTeam(int id)
	{
		if (peakStageObj.peakStage == null)
		{
			return false;
		}
		return CheckCardInTeamByPeak(peakStageObj.peakStage.Left, id);
	}

	public bool CheckCardInOtherTeam(int id)
	{
		if (peakStageObj.peakStage == null)
		{
			return false;
		}
		return CheckCardInTeamByPeak(peakStageObj.peakStage.Right, id);
	}

	public bool IsTurnMy()
	{
		return PlayerModel.IsMyTeam(peakStageObj.turnUserID);
	}

	public List<int> GetReadyUsers()
	{
		return _readyUserIDs;
	}

	private void ReSetPeakCardOrder(PeakCard card, int colorTy)
	{
		switch (colorTy)
		{
		case 1:
			card.order = 1;
			break;
		case 2:
			card.order = 2;
			break;
		case 3:
			card.order = 4;
			break;
		case 4:
			card.order = 5;
			break;
		case 5:
			card.order = 3;
			break;
		}
	}

	public PeakCard GetPeakCard(int row, int clo)
	{
		if (row >= 5)
		{
			return itemPeakCards[clo];
		}
		if (row >= 3)
		{
			return equipPeakCards[clo + row * 4 - 12];
		}
		return heroPeakCards[clo + row * 4];
	}

	public PeakCard GetPeakCard(int index)
	{
		switch (GetCardItemTypeByIndex(index))
		{
		case CardModel.CardItemType.HeroCard:
			return heroPeakCards[index / 4 + index % 4 * 3];
		case CardModel.CardItemType.EquipCard:
			return equipPeakCards[index - heroPeakCards.Count];
		case CardModel.CardItemType.ItemCard:
			return itemPeakCards[index - heroPeakCards.Count - equipPeakCards.Count];
		default:
			return null;
		}
	}

	private CardModel.CardItemType GetCardItemTypeByIndex(int index)
	{
		int heroCount = heroPeakCards.Count;
		if (equipPeakCards.Count + heroCount > index)
		{
			return (heroCount <= index) ? CardModel.CardItemType.EquipCard : CardModel.CardItemType.HeroCard;
		}
		return CardModel.CardItemType.ItemCard;
	}

	public int GetSelectAward()
	{
		Cfg_PeakAward_JsonData value = null;
		if (NewPeak != null)
		{
			int[] results = NewPeak.BattleResult.ToArray();
			if (results != null && results.Length != 0)
			{
				int[] wins = System.Array.FindAll(results, (int r) => r == 1);
				int winCount = (wins != null) ? (wins.Length + 1) : 1;
				Cfg_PeakAward_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_PeakAward_Json.json") as Cfg_PeakAward_JsonReader;
				if (reader.DataInFile.TryGetValue(winCount, out value) && value.selectAward >= 1)
				{
					return value.selectAward;
				}
			}
		}
		return -1;
	}

	public int GetWinNum()
	{
		if (NewPeak == null)
		{
			return 0;
		}
		int[] results = NewPeak.BattleResult.ToArray();
		if (results == null)
		{
			return 0;
		}
		if (results.Length == 0)
		{
			return 0;
		}
		int[] losses = System.Array.FindAll(results, (int r) => r == 0);
		int lossCount = (losses != null) ? losses.Length : 0;
		return results.Length - lossCount;
	}

	public bool IsPeakUnavailable(out int star)
	{
		int result = 0;
		int.TryParse(LoadConfigMgr.GetGlobalConfig("duelModeOpenStar").value, out result);
		star = result;
		if (NewPeak == null)
		{
			return true;
		}
		return NewPeak.NextRefreshTime < 1;
	}

	public int GetRedPointNum()
	{
		int star = 0;
		if (IsPeakUnavailable(out star))
		{
			return 0;
		}
		if (NewPeak == null)
		{
			return 0;
		}
		return (NewPeak.CurrState == 0) ? 1 : 0;
	}
}
