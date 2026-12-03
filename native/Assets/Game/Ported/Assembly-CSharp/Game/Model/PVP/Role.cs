// Ported from the 2.1 arm64 build (Game.Model.PVP.Role incl. <>c__DisplayClass53_0). All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Logic.Fight;
using Game.UI.Logic;
using Protocol;
using Tools;
using UnityEngine;
using Game.Manager;

namespace Game.Model.PVP
{
	[Serializable]
	public class Role
	{
		public const int DefaultAddAnger = 22;

		public const int DefaultMaxSuperSkill = 100;

		public int Id;

		public int SkinID;

		public int FlashCard;

		public string FlashCardPath;

		public int TalentID;

		public int SpecialStateFlag;

		public string UID;

		public string CellId;

		public string TeamId;

		public string CharacterPath;

		public int Pos;

		public Cfg_Hero_JsonData HeroData;

		public HeroPos heroPos;

		private RoleStatus mStatus;

		public bool CanActionSuperskill;

		public EmojiTips emojiTips;

		public HeroVoiceAndTips heroVoiceAndTips;

		private int skillReadyVoicePlayNum;

		private bool IsNeedRefresh;

		public int Lv;

		public int CurHp;

		public int BaseHp;

		public int ChangeHp;

		public int Anger;

		public int MaxAnger;

		public int ChangeAnger;

		public int Shield;

		public int ChangeShield;

		public int CommonSkillId;

		public PvpSuperSkillModel.SuperSkill SuperSkillData;

		public int BaseAtk;

		public string Name;

		public Cfg_Hero_JsonData Cfg;

		public List<CardModel.EquipCard> Equips;

		public List<State> Buffs;

		public int Skin
		{
			get
			{
				if (SkinID != 0)
				{
					return SkinID;
				}
				return Id * 10;
			}
		}

		public RoleStatus Status
		{
			get
			{
				return mStatus;
			}
			set
			{
				if (mStatus != value)
				{
					mStatus = value;
					IsNeedRefresh = true;
					UITools.DispatchMessage("RoleEvent.UpdateRoleStatus", this);
				}
			}
		}

		public int BaseMaxHp
		{
			get
			{
				return BaseHp + GetExtraHP();
			}
		}

		public int MaxHp
		{
			get
			{
				return Singleton<PvpNCardController>.Ref().GetMaxHpValueAdd(BaseMaxHp, this);
			}
		}

		public int Atk
		{
			get
			{
				return BaseAtk + GetExtraATK();
			}
		}

		public Role()
		{
			SpecialStateFlag = -1;
			CharacterPath = "";
			Buffs = new List<State>();
			MaxAnger = 100;
		}

		public bool CheckCanPlaySkillReadyVoice()
		{
			return skillReadyVoicePlayNum == 0;
		}

		public void AddSkillReadyVoicePlayNum()
		{
			skillReadyVoicePlayNum = 1;
		}

		public void ResetSkillReadyVoicePlayNum()
		{
			skillReadyVoicePlayNum = 0;
		}

		public void CheckRoleStatus()
		{
			if (IsNeedRefresh)
			{
				IsNeedRefresh = false;
				if (heroPos != null)
				{
					// As in the original: DoHeroDieVoice is called on every refreshed status change.
					Singleton<HeroVoiceTipsController>.Ref().DoHeroDieVoice(CellId);
					heroPos.RefreshRoleStatus(mStatus);
				}
			}
		}

		public State ProcessBuff(StateEventInfo buff)
		{
			ProcessSpecialState(buff);
			return PvpBuffController.ProcessBuff(Buffs, buff);
		}

		private void ProcessSpecialState(StateEventInfo buff)
		{
			int index = Cfg.specialState.FindIndex((int s) => s == buff.StateCfgId);
			if (index >= 0)
			{
				if (buff.actionType == StateActionType.Add)
				{
					SpecialStateFlag = index;
				}
				else if (buff.actionType == StateActionType.Del)
				{
					SpecialStateFlag = -1;
				}
			}
		}

		public void ReplaceSuperskillData(BCard card)
		{
			Cfg_SkillDefine_JsonData cfg = null;
			if (SuperSkillData != null)
			{
				(Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader).DataInFile.TryGetValue(card.Cardid, out cfg);
				if (cfg != null)
				{
					SuperSkillData.SuperSkillCardType = cfg.GetSkillTarget();
				}
				SuperSkillData.SuperSkillCfgId = card.Cardid.ToString();
				SuperSkillData.SuperSkillId = card.Uid;
				SuperSkillData.CardData = PvpCardModel.ParseCardData(card, TeamType.My);
			}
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

		public int GetStateTypeCount(string stateType)
		{
			List<State> buffs = PvpBuffController.GetBuffsByType(Buffs, stateType);
			// The original reads Nullable<int>.Value, so a null list throws.
			return (buffs != null ? new int?(buffs.Count) : null).Value;
		}

		public void Dispose()
		{
			for (int i = 0; i < Buffs.Count; i++)
			{
				if (!(Buffs[i].StateEffectObj == null))
				{
					Buffs[i].StateEffectObj.DoRecycle();
				}
			}
			if (emojiTips != null)
			{
				emojiTips.Stop();
			}
			if (heroVoiceAndTips != null)
			{
				heroVoiceAndTips.Stop();
			}
		}

		public int GetExtraHP()
		{
			CardModel.EquipCard equip = HaveEquip();
			if (equip == null)
			{
				return 0;
			}
			if (equip.cfgLvUp == null)
			{
				return 0;
			}
			return equip.cfgLvUp.hpMaxAdd;
		}

		public int GetExtraATK()
		{
			CardModel.EquipCard equip = HaveEquip();
			if (equip == null)
			{
				return 0;
			}
			if (equip.cfgLvUp == null)
			{
				return 0;
			}
			return equip.cfgLvUp.atkAdd;
		}

		public void ReplaceEquip(CardModel.EquipCard equipCard)
		{
			if (equipCard != null)
			{
				if (Equips == null)
				{
					Equips = new List<CardModel.EquipCard>();
				}
				Equips.Clear();
				Equips.Add(equipCard);
			}
		}

		public CardModel.EquipCard HaveEquip()
		{
			if (Equips != null && Equips.Count >= 1)
			{
				return Equips[0];
			}
			return null;
		}

		public bool IsAngerFull()
		{
			return Anger >= MaxAnger;
		}

		public int AddRoleAnger(int addAnger)
		{
			ChangeAnger = addAnger;
			Anger += addAnger;
			Anger = Mathf.Clamp(Anger, 0, MaxAnger);
			return Anger;
		}

		public int ResetRoleAnger()
		{
			Anger = 0;
			return 0;
		}

		public int AddRoleShield(int addShield)
		{
			Shield += addShield;
			ChangeShield = addShield;
			return Shield;
		}

		public int RedRoleShield(int redShield)
		{
			Shield -= redShield;
			ChangeShield = -redShield;
			Shield = ((Shield >= 0) ? Shield : 0);
			return Shield;
		}

		public int ResetRoleShield()
		{
			Shield = 0;
			return 0;
		}

		public string GetEquipFlashCardPath()
		{
			int colorType = (Cfg != null) ? Cfg.heroType : 1;
			int flashCardType = 0;
			if (Equips != null && Equips.Count >= 1)
			{
				flashCardType = Equips[0].flashCardType;
			}
			return FlashCardModel.CardFront(colorType, flashCardType, true);
		}
	}
}
