// Not ported yet: the members of Cfg_Hero_JsonReader outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_Hero_JsonReader
	{
		private Dictionary<int, List<int>> RankUnlockHeroCfgId;

		private void OnFinishReadDataFromFile()
		{
		}

		public List<int> GetRankUnlockHeroIdList(int rankGrade)
		{
			return null;
		}

		// Ported (2.1 arm64).
		public static List<int> GetOwerSkillIDList(int heroID, bool derivativeSkill = false)
		{
			List<int> list = new List<int>();
			Cfg_Hero_JsonData value = null;
			if ((Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader).mDataInFile.TryGetValue(heroID, out value))
			{
				if (!string.IsNullOrEmpty(value.skills))
				{
					string[] array = value.skills.Split(';');
					for (int i = 0; i < array.Length; i++)
					{
						list.Add(int.Parse(array[i]));
					}
				}
				if (derivativeSkill && !string.IsNullOrEmpty(value.derivedSkill))
				{
					string[] array2 = value.derivedSkill.Split(';');
					for (int j = 0; j < array2.Length; j++)
					{
						list.Add(int.Parse(array2[j]));
					}
				}
			}
			return list;
		}

		// Ported (2.1 arm64).
		public static Cfg_Hero_JsonData GetConfig(int id)
		{
			Cfg_Hero_JsonData value = null;
			Cfg_Hero_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}
