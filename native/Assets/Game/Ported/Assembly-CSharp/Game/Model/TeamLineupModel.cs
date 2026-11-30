// Ported from the 2.1 arm64 build (Game.Model.TeamLineupModel incl. <>c and <>c__DisplayClass41/42/43_0).
// All methods ported. Revival: none.
using System;
using System.Collections.Generic;
using System.Text;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class TeamLineupModel : BaseModel
	{
		[Serializable]
		public enum TeamLineupTy
		{
			Common = 0,
			Peak = 1
		}

		public enum TeamLineupOp
		{
			Add = 0,
			Dis = 1
		}

		public enum TeamLineupChooseType
		{
			PreGroup = 0,
			Peak = 1,
			Collect = 2,
			Exchange = 3,
			TrialLevel = 4
		}

		public class TeamLineup
		{
			public int itype;

			public int id;

			public int win;

			public bool isUse;

			public string name;

			public List<TeamLineupMember> teamLineupMembers = new List<TeamLineupMember>(4);

			public List<int> itemIDs = new List<int>(2);
		}

		public class TeamLineupMember
		{
			public string roleUid;

			public int roleID;

			public int equipID;

			public int roleLv;

			public int equipLv;

			public int skinID;

			public int talentID;

			public string roleUidLast;

			public int talentIDLast;
		}

		public class LineUpRoleInfo
		{
			public int LineUpPos;

			public string HeroUid = "";

			public int EquipCfgId;

			public int HeroCfgId;

			public int Herolv;

			public int EquipLv;

			public LineUpRoleInfo()
			{
			}

			public LineUpRoleInfo(string heroUid, int equipCfgId, int pos)
			{
				HeroUid = heroUid;
				EquipCfgId = equipCfgId;
				LineUpPos = pos;
			}
		}

		public class LineUpItemInfo
		{
			public int LineUpPos;

			public int ItemCfgId;

			public LineUpItemInfo()
			{
			}

			public LineUpItemInfo(int cfgId, int pos)
			{
				LineUpPos = pos;
				ItemCfgId = cfgId;
			}
		}

		public class LineUpInfo
		{
			public List<LineUpRoleInfo> roleLineUpList = new List<LineUpRoleInfo>(4);

			public List<LineUpItemInfo> itemLineUpList = new List<LineUpItemInfo>(2);
		}

		private CardModel _cardModel;

		public bool IsDraging;

		private Dictionary<Tuple<int, int>, TeamLineup> _teamLineups = new Dictionary<Tuple<int, int>, TeamLineup>();

		private TeamLineup _curServerTeamLineup;

		private TeamLineup _curTeamLineup;

		private TeamLineup _peakTeamLineup;

		private Dictionary<int, List<int>> _colorLineDict = new Dictionary<int, List<int>>();

		private readonly string[] colorName = new string[6] { "", "ui_lobby_teamlineup_1", "ui_lobby_teamlineup_2", "ui_lobby_teamlineup_3", "ui_lobby_teamlineup_4", "ui_lobby_teamlineup_5" };

		private readonly string[] colorValue = new string[6] { "", Constant.COLOR_YELLOW_16, Constant.COLOR_RED_16, Constant.COLOR_BLUE_16, Constant.COLOR_GREEN_16, Constant.COLOR_PURPLE_16 };

		public const int LineUpIndex6 = 5;

		public const int LineUpIndex7 = 6;

		public TeamLineupModel()
		{
			_cardModel = Singleton<CardModel>.Ref();
		}

		public void Clear()
		{
			_teamLineups.Clear();
		}

		public TeamLineup GetPeakTeamLineup()
		{
			return _peakTeamLineup;
		}

		public void SetPeakTeamLineup(TeamLineup teamLineup)
		{
			_peakTeamLineup = teamLineup;
		}

		public TeamLineup Get(int battleType, int indexID)
		{
			TeamLineup value = null;
			_teamLineups.TryGetValue(new Tuple<int, int>(battleType, indexID), out value);
			return value;
		}

		public Dictionary<Tuple<int, int>, TeamLineup> GetTeamLineups()
		{
			return _teamLineups;
		}

		public void InitTeamLineup(RepeatedField<Lineup> lineups)
		{
			if (lineups == null)
			{
				return;
			}
			Clear();
			foreach (Lineup lineup in lineups)
			{
				TeamLineup teamLineup = ParseTeamLineup(lineup);
				Tuple<int, int> key = new Tuple<int, int>(teamLineup.itype, teamLineup.id);
				if (!_teamLineups.ContainsKey(key))
				{
					_teamLineups.Add(key, teamLineup);
				}
				if (teamLineup.isUse && teamLineup.itype == 1)
				{
					_curTeamLineup = teamLineup;
					SetCurServerTeamLineup(teamLineup);
				}
			}
		}

		public void SwitchTeamLineupByBattleType(int battleType)
		{
			TeamLineup teamLineup = null;
			foreach (KeyValuePair<Tuple<int, int>, TeamLineup> teamLineup2 in _teamLineups)
			{
				if (teamLineup2.Value.itype == battleType)
				{
					teamLineup = teamLineup2.Value;
					if (teamLineup2.Value.isUse)
					{
						break;
					}
				}
			}
			if (teamLineup != null)
			{
				_curTeamLineup = teamLineup;
				SetCurServerTeamLineup(teamLineup);
			}
		}

		public TeamLineup CreateDefaultTeamLineup(int indexID)
		{
			TeamLineup teamLineup = new TeamLineup();
			string[] array = LoadConfigMgr.GetGlobalConfig("initTeam").value.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				CardModel.BaseCard baseCard = _cardModel.Get(int.Parse(array[i]));
				TeamLineupMember teamLineupMember = new TeamLineupMember();
				teamLineupMember.roleUid = baseCard.uid;
				teamLineup.teamLineupMembers.Add(teamLineupMember);
			}
			teamLineup.id = indexID;
			teamLineup.isUse = true;
			teamLineup.itemIDs.Add(0);
			teamLineup.itemIDs.Add(0);
			teamLineup.name = string.Format("{0}{1}", LanguageMgr.LanguageUI("ui_lobby_teamlineup_6"), indexID + 1);
			return teamLineup;
		}

		public void UpdateTeamLineup(TeamLineup teamLineup)
		{
			if (teamLineup == null)
			{
				return;
			}
			foreach (KeyValuePair<Tuple<int, int>, TeamLineup> teamLineup2 in _teamLineups)
			{
				if (teamLineup.id != teamLineup2.Value.id && teamLineup.itype == teamLineup2.Value.itype)
				{
					teamLineup2.Value.isUse = false;
				}
			}
			_teamLineups[new Tuple<int, int>(teamLineup.itype, teamLineup.id)] = teamLineup;
			if (teamLineup.isUse)
			{
				_curTeamLineup = teamLineup;
				SetCurServerTeamLineup(teamLineup);
			}
		}

		public TeamLineup ParseTeamLineup(Lineup lineup)
		{
			TeamLineup teamLineup = new TeamLineup();
			teamLineup.id = lineup.LineupId;
			teamLineup.itype = lineup.Itype;
			teamLineup.win = lineup.Win;
			teamLineup.isUse = lineup.Used == 1;
			teamLineup.name = lineup.Name;
			if (lineup.Itemsid != null)
			{
				foreach (int item in lineup.Itemsid)
				{
					teamLineup.itemIDs.Add(item);
				}
			}
			if (lineup.Members != null)
			{
				foreach (LineupMember member in lineup.Members)
				{
					TeamLineupMember teamLineupMember = new TeamLineupMember();
					teamLineupMember.roleUid = member.Roleuid;
					teamLineupMember.equipID = member.EquipId;
					teamLineupMember.talentID = member.TalentId;
					teamLineupMember.roleUidLast = member.Roleuid;
					teamLineupMember.talentIDLast = member.TalentId;
					teamLineup.teamLineupMembers.Add(teamLineupMember);
				}
			}
			return teamLineup;
		}

		public LineUpInfo ParseShowLineup(ShowLineup lineup)
		{
			if (lineup == null)
			{
				return null;
			}
			LineUpInfo lineUpInfo = new LineUpInfo();
			for (int i = 0; i < lineup.Members.Count; i++)
			{
				ShowLineupMember showLineupMember = lineup.Members[i];
				LineUpRoleInfo lineUpRoleInfo = new LineUpRoleInfo();
				lineUpRoleInfo.HeroCfgId = showLineupMember.Rolecfgid;
				lineUpRoleInfo.EquipCfgId = showLineupMember.EquipId;
				lineUpRoleInfo.Herolv = showLineupMember.Rolelv;
				lineUpRoleInfo.EquipLv = showLineupMember.EquipLv;
				lineUpRoleInfo.LineUpPos = i + 1;
				lineUpInfo.roleLineUpList.Add(lineUpRoleInfo);
			}
			for (int j = 0; j < lineup.Itemsid.Count; j++)
			{
				lineUpInfo.itemLineUpList.Add(new LineUpItemInfo(lineup.Itemsid[j], j + 1));
			}
			return lineUpInfo;
		}

		public void SetCurTeamLineup(TeamLineup teamLineup)
		{
			_curTeamLineup = teamLineup;
		}

		public void ResetCurTeamLineup()
		{
			if (_curTeamLineup == null || _curServerTeamLineup == null)
			{
				return;
			}
			for (int i = 0; i < _curServerTeamLineup.itemIDs.Count; i++)
			{
				_curTeamLineup.itemIDs[i] = _curServerTeamLineup.itemIDs[i];
			}
			for (int j = 0; j < _curServerTeamLineup.teamLineupMembers.Count; j++)
			{
				_curTeamLineup.teamLineupMembers[j].roleID = _curServerTeamLineup.teamLineupMembers[j].roleID;
				_curTeamLineup.teamLineupMembers[j].roleUid = _curServerTeamLineup.teamLineupMembers[j].roleUid;
				_curTeamLineup.teamLineupMembers[j].equipID = _curServerTeamLineup.teamLineupMembers[j].equipID;
				_curTeamLineup.teamLineupMembers[j].talentID = _curServerTeamLineup.teamLineupMembers[j].talentID;
			}
			UpdateTeamLineup(_curTeamLineup);
		}

		public void SetCurServerTeamLineup(TeamLineup teamLineup)
		{
			if (teamLineup == null)
			{
				return;
			}
			if (_curServerTeamLineup == null)
			{
				_curServerTeamLineup = new TeamLineup();
			}
			_curServerTeamLineup.itype = teamLineup.itype;
			_curServerTeamLineup.win = teamLineup.win;
			for (int i = 0; i < teamLineup.itemIDs.Count; i++)
			{
				int value = teamLineup.itemIDs[i];
				if (_curServerTeamLineup.itemIDs.Count > i)
				{
					_curServerTeamLineup.itemIDs[i] = value;
				}
				else
				{
					_curServerTeamLineup.itemIDs.Add(value);
				}
			}
			for (int j = 0; j < teamLineup.teamLineupMembers.Count; j++)
			{
				if (_curServerTeamLineup.teamLineupMembers.Count > j)
				{
					_curServerTeamLineup.teamLineupMembers[j].roleID = teamLineup.teamLineupMembers[j].roleID;
					_curServerTeamLineup.teamLineupMembers[j].equipID = teamLineup.teamLineupMembers[j].equipID;
					// PORT?: the original copies roleUid twice here (second store was likely meant for roleUidLast).
					_curServerTeamLineup.teamLineupMembers[j].roleUid = teamLineup.teamLineupMembers[j].roleUid;
					_curServerTeamLineup.teamLineupMembers[j].roleUid = teamLineup.teamLineupMembers[j].roleUid;
					_curServerTeamLineup.teamLineupMembers[j].talentID = teamLineup.teamLineupMembers[j].talentID;
				}
				else
				{
					TeamLineupMember teamLineupMember = new TeamLineupMember();
					teamLineupMember.roleID = teamLineup.teamLineupMembers[j].roleID;
					teamLineupMember.equipID = teamLineup.teamLineupMembers[j].equipID;
					teamLineupMember.roleUid = teamLineup.teamLineupMembers[j].roleUid;
					teamLineupMember.talentID = teamLineup.teamLineupMembers[j].talentID;
					_curServerTeamLineup.teamLineupMembers.Add(teamLineupMember);
				}
			}
		}

		public TeamLineup GetCurTeamLineup()
		{
			return _curTeamLineup;
		}

		public int GetTotalTeamLineupMp(TeamLineup teamLineup = null)
		{
			if (teamLineup == null)
			{
				teamLineup = _curTeamLineup;
			}
			int num = 0;
			foreach (TeamLineupMember teamLineupMember in teamLineup.teamLineupMembers)
			{
				CardModel.HeroCard heroCard = _cardModel.Get(teamLineupMember.roleUid) as CardModel.HeroCard;
				if (heroCard != null)
				{
					num += heroCard.mp;
				}
				CardModel.EquipCard equipCard = _cardModel.Get(teamLineupMember.equipID) as CardModel.EquipCard;
				if (equipCard != null)
				{
					num += equipCard.mp;
				}
			}
			return num;
		}

		public void GetTeamLineupInfo(out float avgMp, out float avgLv, out int totalStar, TeamLineup teamLineup = null)
		{
			avgMp = 0f;
			avgLv = 0f;
			totalStar = 0;
			if (teamLineup == null)
			{
				teamLineup = _curTeamLineup;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (TeamLineupMember teamLineupMember in teamLineup.teamLineupMembers)
			{
				CardModel.HeroCard heroCard = _cardModel.Get(teamLineupMember.roleUid) as CardModel.HeroCard;
				if (heroCard != null)
				{
					num += heroCard.mp;
					num2 += heroCard.lv;
					totalStar += heroCard.star;
					num3++;
					num4 += 5;
				}
				CardModel.EquipCard equipCard = _cardModel.Get(teamLineupMember.equipID) as CardModel.EquipCard;
				if (equipCard != null)
				{
					num += equipCard.mp;
					num2 += equipCard.lv;
					totalStar += equipCard.star;
					num3++;
					num4++;
				}
			}
			foreach (int itemID in teamLineup.itemIDs)
			{
				CardModel.ItemCard itemCard = _cardModel.Get(itemID) as CardModel.ItemCard;
				if (itemCard != null)
				{
					num4++;
					totalStar += itemCard.star;
				}
			}
			if (num3 >= 1)
			{
				avgMp = Mathf.Round((float)num / (float)num4 * 10f) / 10f;
				avgLv = Mathf.Round((float)num2 / (float)num3 * 10f) / 10f;
			}
		}

		private void AddColorLine(int mp, int skillType)
		{
			mp = Mathf.Clamp(mp, 0, 5);
			List<int> value = null;
			if (_colorLineDict.TryGetValue(mp, out value))
			{
				value.Add(skillType);
				return;
			}
			List<int> list = new List<int>();
			list.Add(skillType);
			_colorLineDict.Add(mp, list);
		}

		public int GetMaxColorLineMp()
		{
			int num = 0;
			foreach (KeyValuePair<int, List<int>> item in _colorLineDict)
			{
				item.Value.Sort((int a, int b) => a.CompareTo(b));
				if (item.Value.Count >= num)
				{
					num = item.Value.Count;
				}
			}
			return num;
		}

		public Dictionary<int, List<int>> GetcolorLineDict()
		{
			return _colorLineDict;
		}

		public void DoTeamLineupColorLine()
		{
			if (_curTeamLineup == null)
			{
				return;
			}
			_colorLineDict.Clear();
			foreach (TeamLineupMember teamLineupMember in _curTeamLineup.teamLineupMembers)
			{
				CardModel.HeroCard heroCard = _cardModel.Get(teamLineupMember.roleUid) as CardModel.HeroCard;
				int skillType = -1;
				if (heroCard != null && heroCard.skills != null)
				{
					skillType = heroCard.colorTy;
					foreach (CardModel.HeroCard.Skill skill in heroCard.skills)
					{
						if (skill.cfgSkill.skill_type == 2)
						{
							AddColorLine(skill.cfgSkill.mp, skillType);
						}
					}
				}
				CardModel.EquipCard equipCard = _cardModel.Get(teamLineupMember.equipID) as CardModel.EquipCard;
				if (equipCard != null)
				{
					AddColorLine(equipCard.cfgSkill.mp, skillType);
				}
			}
		}

		public bool DoTeamLineupForItem(int itemID, TeamLineupOp ty)
		{
			if (_curTeamLineup == null || itemID < 1)
			{
				return false;
			}
			if (ty != TeamLineupOp.Add)
			{
				int num = _curTeamLineup.itemIDs.FindIndex((int s) => s == itemID);
				if (num == -1)
				{
					return false;
				}
				_curTeamLineup.itemIDs[num] = 0;
				return true;
			}
			for (int i = 0; i < _curTeamLineup.itemIDs.Count; i++)
			{
				if (_curTeamLineup.itemIDs[i] == 0)
				{
					_curTeamLineup.itemIDs[i] = itemID;
					return true;
				}
			}
			return false;
		}

		public bool DoTeamLineupForEquip(int equipID, TeamLineupOp ty)
		{
			if (_curTeamLineup == null || equipID < 1)
			{
				return false;
			}
			if (ty != TeamLineupOp.Add)
			{
				int num = _curTeamLineup.teamLineupMembers.FindIndex((TeamLineupMember s) => s.equipID == equipID);
				if (num == -1)
				{
					return false;
				}
				_curTeamLineup.teamLineupMembers[num].equipID = 0;
				return true;
			}
			for (int i = 0; i < _curTeamLineup.teamLineupMembers.Count; i++)
			{
				if (_curTeamLineup.teamLineupMembers[i].equipID == 0)
				{
					_curTeamLineup.teamLineupMembers[i].equipID = equipID;
					return true;
				}
			}
			return false;
		}

		public bool DoTeamLineupForHero(string heroUID, TeamLineupOp ty)
		{
			if (_curTeamLineup == null || string.IsNullOrEmpty(heroUID))
			{
				return false;
			}
			if (ty != TeamLineupOp.Add)
			{
				int num = _curTeamLineup.teamLineupMembers.FindIndex((TeamLineupMember s) => s.roleUid == heroUID);
				if (num == -1)
				{
					return false;
				}
				_curTeamLineup.teamLineupMembers[num].roleUid = null;
				return true;
			}
			for (int i = 0; i < _curTeamLineup.teamLineupMembers.Count; i++)
			{
				if (string.IsNullOrEmpty(_curTeamLineup.teamLineupMembers[i].roleUid))
				{
					_curTeamLineup.teamLineupMembers[i].roleUid = heroUID;
					return true;
				}
			}
			return false;
		}

		public int[] GetTeamLineupBaseCardIDs()
		{
			if (_curTeamLineup == null)
			{
				return new int[0];
			}
			List<int> list = new List<int>();
			list.AddRange(_curTeamLineup.itemIDs.FindAll((int s) => s != 0));
			foreach (TeamLineupMember teamLineupMember in _curTeamLineup.teamLineupMembers)
			{
				if (teamLineupMember.equipID != 0)
				{
					list.Add(teamLineupMember.equipID);
				}
			}
			return list.ToArray();
		}

		public string[] GetTeamLineupBaseCardUIDs()
		{
			if (_curTeamLineup == null)
			{
				return new string[0];
			}
			List<string> list = new List<string>();
			foreach (TeamLineupMember teamLineupMember in _curTeamLineup.teamLineupMembers)
			{
				if (!string.IsNullOrEmpty(teamLineupMember.roleUid))
				{
					list.Add(teamLineupMember.roleUid);
				}
			}
			return list.ToArray();
		}

		public int[] CheckTeamLineupErrorPos()
		{
			int[] array = new int[10];
			List<int> list = new List<int>(4);
			int count = _curTeamLineup.teamLineupMembers.Count;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().Get(_curTeamLineup.teamLineupMembers[i].roleUid);
				if (baseCard == null)
				{
					continue;
				}
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j] == baseCard.colorTy)
					{
						array[i] = 1;
						array[j] = 1;
						flag = true;
					}
				}
				list.Add(baseCard.colorTy);
			}
			if (flag)
			{
				return array;
			}
			for (int k = 0; k < count; k++)
			{
				if (string.IsNullOrEmpty(_curTeamLineup.teamLineupMembers[k].roleUid))
				{
					array[k] = 1;
				}
				if (_curTeamLineup.teamLineupMembers[k].equipID == 0)
				{
					array[k + 4] = 1;
				}
			}
			for (int l = 0; l < _curTeamLineup.itemIDs.Count; l++)
			{
				if (_curTeamLineup.itemIDs[l] == 0)
				{
					array[l + 8] = 1;
				}
			}
			return array;
		}

		public bool CheckTeamLineup(out string errorMsg, TeamLineup teamLineup = null)
		{
			errorMsg = "";
			if (teamLineup == null && _curTeamLineup == null)
			{
				return false;
			}
			TeamLineup teamLineup2 = teamLineup ?? _curTeamLineup;
			StringBuilder stringBuilder = new StringBuilder();
			int[] array = new int[6];
			array[0] = -1;
			int num = 0;
			foreach (TeamLineupMember teamLineupMember in teamLineup2.teamLineupMembers)
			{
				num += (string.IsNullOrEmpty(teamLineupMember.roleUid) ? 1 : 0);
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().Get(teamLineupMember.roleUid);
				if (baseCard != null && baseCard.colorTy >= 1 && baseCard.colorTy <= 5)
				{
					array[baseCard.colorTy]++;
				}
			}
			bool flag = true;
			bool flag2 = true;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] >= 2)
				{
					if (!flag)
					{
						stringBuilder.Append("\n\r");
					}
					stringBuilder.Append(string.Format("<color={0}>{1}</color>{2}", colorValue[i], LanguageMgr.LanguageUI(colorName[i]), LanguageMgr.LanguageUI("ui_lobby_teamlineup_8")));
					flag = false;
					flag2 = false;
				}
			}
			bool result;
			if (!flag2)
			{
				result = false;
			}
			else if (num >= 1 || teamLineup2.teamLineupMembers.Exists((TeamLineupMember s) => s.equipID == 0) || teamLineup2.itemIDs.Exists((int s) => s == 0))
			{
				stringBuilder.Append(LanguageMgr.LanguageUI("UI_Lobby_PVPNew_16"));
				result = false;
			}
			else
			{
				result = true;
			}
			errorMsg = stringBuilder.ToString();
			return result;
		}

		public Lineup ChangeTeamLineup2Protocol(TeamLineup teamLineup)
		{
			Lineup lineup = new Lineup();
			lineup.LineupId = teamLineup.id;
			lineup.Name = teamLineup.name ?? "";
			lineup.Used = 1;
			lineup.Itype = teamLineup.itype;
			lineup.Itemsid.AddRange(teamLineup.itemIDs);
			if (teamLineup.teamLineupMembers != null)
			{
				foreach (TeamLineupMember teamLineupMember in teamLineup.teamLineupMembers)
				{
					LineupMember lineupMember = new LineupMember();
					lineupMember.Roleuid = teamLineupMember.roleUid ?? "";
					lineupMember.EquipId = teamLineupMember.equipID;
					lineupMember.TalentId = teamLineupMember.talentID;
					Debug.LogWarning(string.Format("Roleuid:{0},TalentId:{1} ", lineupMember.Roleuid, lineupMember.TalentId));
					lineup.Members.Add(lineupMember);
				}
			}
			return lineup;
		}
	}
}
