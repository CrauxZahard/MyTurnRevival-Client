// Ported from the 2.1 arm64 build (Game.Model.Battle.BattleStatusModel incl. <>c, <>c__DisplayClass8_0). All methods ported. Revival: none needed.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model.PVP;
using Tools;

namespace Game.Model.Battle
{
	public class BattleStatusModel : BaseModel
	{
		public class BattleStatus
		{
			public int id;

			public string name;

			public int value;

			public string desc;

			public string iconPath;

			public bool isOn;
		}

		public static string UIBattleStatusHelpItemPath = "UI_Battle_StatusHelpItem_Prefab";

		private List<BattleStatus> _battleStatusList = new List<BattleStatus>();

		private Dictionary<int, int> _battleStatusMap = new Dictionary<int, int>();

		public void Clear()
		{
			_battleStatusList.Clear();
			_battleStatusMap.Clear();
		}

		public void Create()
		{
			Cfg_SkillState_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader;
			foreach (KeyValuePair<int, Cfg_SkillState_JsonData> item in reader.DataInFile)
			{
				if (item.Value.state_type == 0 || _battleStatusMap.ContainsKey(item.Value.state_type))
				{
					continue;
				}
				_battleStatusMap.Add(item.Value.state_type, item.Value.state_id);
				BattleStatus status = new BattleStatus();
				status.id = item.Value.state_type;
				status.name = item.Value.name;
				status.desc = item.Value.desc;
				status.iconPath = item.Value.icon;
				_battleStatusList.Add(status);
			}
			CheckAllHeroStatus();
		}

		public List<BattleStatus> Get()
		{
			return _battleStatusList;
		}

		public List<BattleStatus> GetBySort()
		{
			_battleStatusList.Sort((a, b) =>
			{
				int result = b.isOn.CompareTo(a.isOn);
				if (result != 0)
				{
					return result;
				}
				return a.id.CompareTo(b.id);
			});
			return _battleStatusList;
		}

		public void Refresh(int id)
		{
			Cfg_SkillState_JsonData cfg = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader).DataInFile.TryGetValue(id, out cfg);
			BattleStatus status = _battleStatusList.Find((BattleStatus s) => s.id == cfg.state_type);
			if (status != null)
			{
				if (!string.IsNullOrEmpty(cfg.state_value))
				{
					status.value = 1;
				}
				status.isOn = true;
			}
		}

		public void Reset()
		{
			_battleStatusList.ForEach(delegate(BattleStatus s)
			{
				s.isOn = false;
				s.value = 0;
			});
		}

		public void CheckAllHeroStatus()
		{
			Team[] teamList = Singleton<PvpSceneModel>.Ref().teamList;
			if (teamList == null)
			{
				return;
			}
			for (int i = 0; i < teamList.Length; i++)
			{
				Team team = teamList[i];
				if (team == null)
				{
					continue;
				}
				Role[] roles = team.Roles;
				for (int j = 0; j < roles.Length; j++)
				{
					foreach (State state in roles[j].Buffs)
					{
						if (!state.Disable)
						{
							Refresh(state.StateCfgId);
						}
					}
				}
			}
		}
	}
}
