// Ported from the 2.1 arm64 build (Game.Model.TalentModel incl. Talent and all compiler-generated closures).
// All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class TalentModel : BaseModel
	{
		public enum TalentState
		{
			Locked = 0,
			Unlocked = 1,
			InUse = 2
		}

		public enum TelentUIType
		{
			Lobby = 0,
			Trial = 1,
			Peak = 2,
			Lineup = 3
		}

		public class Talent
		{
			public int ID;

			public int HeroID;

			public int TalentStoneItemID;

			public TalentState State;

			public long ForgottenTime;

			public Talent(int id, int heroID, int talentStoneItemID, TalentState talentState = TalentState.Locked)
			{
				ID = id;
				HeroID = heroID;
				TalentStoneItemID = talentStoneItemID;
				State = talentState;
			}

			public void SetTalentState(TalentState state)
			{
				State = state;
			}
		}

		public const string DEFAULT_TALENT_ICON = "UI_Common_Talent_IconDefault";

		private Dictionary<int, Talent> _talentDic = new Dictionary<int, Talent>();

		private int _trialModeInUseTalentId;

		public void Init()
		{
			_talentDic.Clear();
			Cfg_HeroTalent_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return;
			}
			foreach (Cfg_HeroTalent_JsonData cfg in reader.DataInFile.Values)
			{
				if (!_talentDic.ContainsKey(cfg.id))
				{
					Cfg_Hero_JsonData heroCfg = Cfg_Hero_JsonReader.GetConfig(cfg.heroId);
					if (heroCfg != null)
					{
						Talent talent = new Talent(cfg.id, cfg.heroId, heroCfg.talentStoneConsume);
						_talentDic.Add(cfg.id, talent);
					}
				}
			}
		}

		public int Parse(RepeatedField<Protocol.Talent> talents)
		{
			int inUseTalentId = 0;
			if (talents == null)
			{
				return inUseTalentId;
			}
			if (talents.Count < 1)
			{
				return 0;
			}
			foreach (Protocol.Talent talent in talents)
			{
				Talent value;
				bool found = _talentDic.TryGetValue(talent.TalentId, out value);
				if (value != null && found)
				{
					value.SetTalentState((TalentState)talent.State);
					value.ForgottenTime = talent.Forget;
				}
				if (talent.State == 2)
				{
					inUseTalentId = talent.TalentId;
				}
			}
			return inUseTalentId;
		}

		public void Clear()
		{
			_talentDic.Clear();
		}

		public Talent FindTalent(int talentID)
		{
			Talent value = null;
			_talentDic.TryGetValue(talentID, out value);
			return value;
		}

		public bool CanLearnTalent(int talentID)
		{
			Talent talent = FindTalent(talentID);
			if (talent == null || talent.State == TalentState.Unlocked)
			{
				return false;
			}
			int consumeNum = GetLearningNextTalentConsumeNum(talent.HeroID);
			return Singleton<ItemModel>.Ref().IsEnough(talent.TalentStoneItemID, consumeNum);
		}

		public bool IsTalentLearned(int talentID)
		{
			Talent talent = FindTalent(talentID);
			if (talent != null)
			{
				return talent.State == TalentState.Unlocked;
			}
			return false;
		}

		public void LearnTalent(int talentID)
		{
			Talent value = null;
			if (_talentDic.TryGetValue(talentID, out value) && value != null)
			{
				value.SetTalentState(TalentState.Unlocked);
			}
		}

		public bool CanForgetTalent(int talentID, bool trialMode = false)
		{
			if (trialMode)
			{
				return false;
			}
			Talent talent = FindTalent(talentID);
			if (talent == null)
			{
				return false;
			}
			if (talent.State == TalentState.Locked)
			{
				return false;
			}
			Cfg_HeroTalent_JsonData config = Cfg_HeroTalent_JsonReader.GetConfig(talentID);
			if (config == null)
			{
				return false;
			}
			if (!Singleton<TimeTools>.Ref().IsDuringPeriod(config.talentForgetStart, config.talentForgetEnd))
			{
				return false;
			}
			return talent.ForgottenTime != config.talentForgetStart;
		}

		public bool ForgetTalent(Protocol.Talent talent)
		{
			Talent value = null;
			if (talent == null)
			{
				return false;
			}
			if (!_talentDic.TryGetValue(talent.TalentId, out value))
			{
				return false;
			}
			if (value == null)
			{
				return false;
			}
			TalentState state = value.State;
			value.SetTalentState(TalentState.Locked);
			value.ForgottenTime = talent.Forget;
			if (state != TalentState.InUse)
			{
				return false;
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(value.HeroID);
			if (baseCard != null)
			{
				(baseCard as CardModel.HeroCard).inUseTalentID = 0;
			}
			return true;
		}

		public void UseTalent(int heroID, int talentID)
		{
			Talent value = null;
			Talent value2 = null;
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(heroID);
			if (baseCard != null)
			{
				CardModel.HeroCard heroCard = baseCard as CardModel.HeroCard;
				if (_talentDic.TryGetValue(heroCard.inUseTalentID, out value) && value != null)
				{
					value.SetTalentState(TalentState.Unlocked);
				}
				heroCard.inUseTalentID = talentID;
			}
			if (_talentDic.TryGetValue(talentID, out value2) && value2 != null)
			{
				value2.SetTalentState(TalentState.InUse);
			}
		}

		public int GetHeroLearnedTalentNum(int heroID)
		{
			int num = 0;
			foreach (Talent value in _talentDic.Values)
			{
				if (value.HeroID == heroID && (value.State == TalentState.Unlocked || value.State == TalentState.InUse))
				{
					num++;
				}
			}
			return num;
		}

		public int GetLearningPreviousTalentConsumeNum(int heroID)
		{
			return Cfg_HeroTalentConsume_JsonReader.GetTalentConsumeNum(GetHeroLearnedTalentNum(heroID), heroID);
		}

		public int GetLearningNextTalentConsumeNum(int heroID)
		{
			int learnedNum = GetHeroLearnedTalentNum(heroID);
			if (learnedNum < GetHeroMaxTalentNum(heroID))
			{
				return Cfg_HeroTalentConsume_JsonReader.GetTalentConsumeNum(learnedNum + 1, heroID);
			}
			return 0;
		}

		public int GetHeroUnlockableTalentNum(int heroID)
		{
			int learnedNum = GetHeroLearnedTalentNum(heroID);
			int maxNum = GetHeroMaxTalentNum(heroID);
			if (learnedNum >= maxNum)
			{
				return 0;
			}
			Cfg_Hero_JsonData heroCfg = Cfg_Hero_JsonReader.GetConfig(heroID);
			if (heroCfg == null)
			{
				return 0;
			}
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(heroCfg.talentStoneConsume);
			if (item == null)
			{
				return 0;
			}
			int num = item.num;
			if (num < 1)
			{
				return 0;
			}
			int count = 0;
			for (int i = learnedNum; i < maxNum && num > 0; i++)
			{
				// PORT?: the arm64 always asks the consume of the talent after the learned ones (learnedNum + 1), not i + 1
				int consumeNum = Cfg_HeroTalentConsume_JsonReader.GetTalentConsumeNum(learnedNum + 1, heroID);
				if (num - consumeNum >= 0)
				{
					count++;
					num -= consumeNum;
				}
			}
			return count;
		}

		public List<CardDetailModel.CollectingItem> GetHeroTalents(int heroID)
		{
			List<CardDetailModel.CollectingItem> list = new List<CardDetailModel.CollectingItem>();
			Cfg_HeroTalent_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return list;
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(heroID);
			bool owned;
			CollectingStatus defaultStatus;
			if (baseCard != null && baseCard.active)
			{
				defaultStatus = ((baseCard as CardModel.HeroCard).inUseTalentID != 0) ? CollectingStatus.Activated : CollectingStatus.InUse;
				owned = true;
			}
			else
			{
				owned = false;
				defaultStatus = CollectingStatus.InUse;
			}
			list.Add(new CardDetailModel.TalentItem(0, 0, LoadConfigMgr.GetResourceCode("UI_Common_Talent_IconDefault"), LanguageMgr.LanguageUI("HeroTalent_name_default"), LanguageMgr.LanguageUI("HeroTalent_story_default"), 0, defaultStatus, -1, heroID, LanguageMgr.LanguageUI("HeroTalent_desc_default")));
			foreach (Cfg_HeroTalent_JsonData cfg in reader.DataInFile.Values)
			{
				if (cfg.heroId != heroID || cfg.visible != 1)
				{
					continue;
				}
				Talent talent = FindTalent(cfg.id);
				if (talent != null)
				{
					CollectingStatus status = owned ? ConvertTalentToCollectingStatus(talent.State) : CollectingStatus.Hide;
					list.Add(new CardDetailModel.TalentItem(cfg.id, talent.TalentStoneItemID, cfg.icon, cfg.name, cfg.story, talent.TalentStoneItemID, status, cfg.sort, cfg.heroId, cfg.GetTalentDescription(), cfg.talentForgetStart, cfg.talentForgetEnd));
				}
			}
			return list;
		}

		public List<CardDetailModel.CollectingItem> GetTrialModeHeroTalents(int heroID)
		{
			List<CardDetailModel.CollectingItem> list = new List<CardDetailModel.CollectingItem>();
			Cfg_HeroTalent_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return list;
			}
			CollectingStatus defaultStatus = (_trialModeInUseTalentId != 0) ? CollectingStatus.Activated : CollectingStatus.InUse;
			list.Add(new CardDetailModel.TalentItem(0, 0, LoadConfigMgr.GetResourceCode("UI_Common_Talent_IconDefault"), LanguageMgr.LanguageUI("HeroTalent_name_default"), LanguageMgr.LanguageUI("HeroTalent_story_default"), 0, defaultStatus, -1, heroID, LanguageMgr.LanguageUI("HeroTalent_desc_default")));
			Game.Model.PVP.Role role = null;
			bool hasRole = false;
			int equipLv = 0;
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null)
			{
				role = System.Array.Find(myTeam.Roles, (Game.Model.PVP.Role r) => r.Id == heroID);
				if (role != null)
				{
					CardModel.EquipCard equipCard = role.HaveEquip();
					equipLv = (equipCard != null) ? equipCard.lv : 0;
					hasRole = true;
				}
			}
			foreach (Cfg_HeroTalent_JsonData cfg in reader.DataInFile.Values)
			{
				if (cfg.heroId == heroID && cfg.visible == 1)
				{
					CollectingStatus status = (_trialModeInUseTalentId == cfg.id) ? CollectingStatus.InUse : CollectingStatus.Activated;
					string description = hasRole ? GetTalentDescription(role, cfg, equipLv) : cfg.GetTalentDescription();
					list.Add(new CardDetailModel.TalentItem(cfg.id, 0, cfg.icon, cfg.name, cfg.story, 0, status, cfg.sort, cfg.heroId, description));
				}
			}
			return list;
		}

		public List<CardDetailModel.CollectingItem> GetTrialModeHeroTalentsWithPeak(int heroID, int telentID)
		{
			List<CardDetailModel.CollectingItem> list = new List<CardDetailModel.CollectingItem>();
			int equipLv = GetEquipLvFromPeakTeamLineup(heroID);
			return GetTrialModeHeroTalents(heroID, telentID, equipLv);
		}

		public List<CardDetailModel.CollectingItem> GetTrialModeHeroTalentsWithLineup(int heroID, int talentID)
		{
			List<CardDetailModel.CollectingItem> list = new List<CardDetailModel.CollectingItem>();
			Cfg_HeroTalent_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return list;
			}
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(heroID);
			bool notOwned = baseCard == null || !baseCard.active;
			Debug.LogWarning(string.Format("GetTrialModeHeroTalentsWithLineup inUseTalentId:{0}, heroID:{1}", talentID, heroID));
			CollectingStatus defaultStatus = (talentID != 0) ? CollectingStatus.Activated : CollectingStatus.InUse;
			list.Add(new CardDetailModel.TalentItem(0, 0, LoadConfigMgr.GetResourceCode("UI_Common_Talent_IconDefault"), LanguageMgr.LanguageUI("HeroTalent_name_default"), LanguageMgr.LanguageUI("HeroTalent_story_default"), 0, defaultStatus, -1, heroID, LanguageMgr.LanguageUI("HeroTalent_desc_default")));
			foreach (Cfg_HeroTalent_JsonData cfg in reader.DataInFile.Values)
			{
				if (cfg.heroId != heroID || cfg.visible != 1)
				{
					continue;
				}
				Talent talent = FindTalent(cfg.id);
				if (talent != null)
				{
					TalentState talentState = (cfg.id == talentID) ? TalentState.InUse : ((talent.State == TalentState.InUse) ? TalentState.Unlocked : talent.State);
					CollectingStatus status = notOwned ? CollectingStatus.Hide : ConvertTalentToCollectingStatus(talentState);
					list.Add(new CardDetailModel.TalentItem(cfg.id, talent.TalentStoneItemID, cfg.icon, cfg.name, cfg.story, talent.TalentStoneItemID, status, cfg.sort, cfg.heroId, cfg.GetTalentDescription(), cfg.talentForgetStart, cfg.talentForgetEnd));
				}
			}
			return list;
		}

		public List<CardDetailModel.CollectingItem> GetTrialModeHeroTalents(int heroID, int telentID, int equipLv)
		{
			List<CardDetailModel.CollectingItem> list = new List<CardDetailModel.CollectingItem>();
			Cfg_HeroTalent_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return list;
			}
			CollectingStatus defaultStatus = (telentID != 0) ? CollectingStatus.Activated : CollectingStatus.InUse;
			list.Add(new CardDetailModel.TalentItem(0, 0, LoadConfigMgr.GetResourceCode("UI_Common_Talent_IconDefault"), LanguageMgr.LanguageUI("HeroTalent_name_default"), LanguageMgr.LanguageUI("HeroTalent_story_default"), 0, defaultStatus, -1, heroID, LanguageMgr.LanguageUI("HeroTalent_desc_default")));
			foreach (Cfg_HeroTalent_JsonData cfg in reader.DataInFile.Values)
			{
				if (cfg.heroId == heroID && cfg.visible == 1)
				{
					CollectingStatus status = (cfg.id == telentID) ? CollectingStatus.InUse : CollectingStatus.Activated;
					// equipLv is not used here in the original either
					list.Add(new CardDetailModel.TalentItem(cfg.id, 0, cfg.icon, cfg.name, cfg.story, 0, status, cfg.sort, cfg.heroId, cfg.GetTalentDescription()));
				}
			}
			return list;
		}

		private int GetEquipLvFromPeakTeamLineup(int heroID)
		{
			TeamLineupModel.TeamLineup peakTeamLineup = Singleton<TeamLineupModel>.Ref().GetPeakTeamLineup();
			int index = peakTeamLineup.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember m) => m.roleID == heroID);
			return peakTeamLineup.teamLineupMembers[index].equipLv;
		}

		public void SetTrialModeInUseTalentId(int talentId)
		{
			_trialModeInUseTalentId = talentId;
		}

		public static string GetTalentDescription(Game.Model.PVP.Role role, Cfg_HeroTalent_JsonData talentCfg, int equipLv = 0)
		{
			Game.Model.PVP.Role ownerRole = role;
			if (talentCfg == null || ownerRole == null)
			{
				return LanguageMgr.LanguageUI("HeroTalent_desc_default");
			}
			TeamType teamType = PlayerModel.IsMyTeam(ownerRole.TeamId) ? TeamType.My : TeamType.Other;
			Game.Model.PVP.Card card = new Game.Model.PVP.Card();
			card.OwnerCellId = ownerRole.CellId;
			card.CfgSkillType = talentCfg.dscParaType;
			card.IsEnemy = teamType == TeamType.Other;
			TalentExpressionParam exprParam = new TalentExpressionParam();
			exprParam.CfgSkillDefine = talentCfg;
			exprParam.EquipLv = equipLv;
			int curAtk;
			if (ownerRole != null)
			{
				PvpNCardController pvpNCardController = Singleton<PvpNCardController>.Ref();
				int baseAtk = ownerRole.BaseAtk;
				CardModel.EquipCard equipCard = ownerRole.HaveEquip();
				int atkAdd = 0;
				if (equipCard != null && equipCard.cfgLvUp != null)
				{
					atkAdd = equipCard.cfgLvUp.atkAdd;
				}
				curAtk = pvpNCardController.GetAtkValueAdd(atkAdd + baseAtk, card);
			}
			else
			{
				curAtk = 0;
			}
			exprParam.CurAtk = curAtk;
			exprParam.CurHp = (ownerRole != null) ? ownerRole.CurHp : 0;
			exprParam.MaxHp = (ownerRole != null) ? ownerRole.MaxHp : 0;
			exprParam.CurMp = Singleton<PvpSceneModel>.Ref().GetCurMp(true);
			exprParam.MaxMp = Singleton<PvpSceneModel>.Ref().GetMaxMp(true);
			exprParam.Damage = () => Singleton<PvpNCardController>.Ref().GetDamageBuffValue(card);
			exprParam.Energy = () => Singleton<PvpNCardController>.Ref().GetEnergyBuffValue(card);
			exprParam.Heal = () => Singleton<PvpNCardController>.Ref().GetHealBuffValue(card);
			exprParam.Shield = () => Singleton<PvpNCardController>.Ref().GetShieldBuffValue(card);
			exprParam.CardsNowNum = () => Singleton<PvpCardModel>.Ref().GetCards(teamType).Count;
			exprParam.DeadAtkCellsNum = () => Singleton<PvpSceneModel>.Ref().GetDeadAtkCellsNum(true);
			exprParam.DeadAllCellsNum = () => Singleton<PvpSceneModel>.Ref().GetDeadAllCellsNum();
			exprParam.FuncCellStateStack = (int stateID) => PvpBuffController.GetBuffsStateNum((ownerRole != null) ? ownerRole.Buffs : null, stateID);
			return TalentDescExpression.RunParameterExpr(exprParam);
		}

		public static int GetHeroMaxTalentNum(int heroID)
		{
			Cfg_HeroTalent_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroTalent_Json.json") as Cfg_HeroTalent_JsonReader;
			if (reader == null)
			{
				return 0;
			}
			int num = 0;
			foreach (Cfg_HeroTalent_JsonData cfg in reader.DataInFile.Values)
			{
				if (cfg.heroId == heroID && cfg.visible == 1)
				{
					num++;
				}
			}
			return num;
		}

		private static CollectingStatus ConvertTalentToCollectingStatus(TalentState talentState)
		{
			switch (talentState)
			{
			case TalentState.Locked:
				return CollectingStatus.Locked;
			case TalentState.Unlocked:
				return CollectingStatus.Activated;
			case TalentState.InUse:
				return CollectingStatus.InUse;
			default:
				return CollectingStatus.Hide;
			}
		}
	}
}
