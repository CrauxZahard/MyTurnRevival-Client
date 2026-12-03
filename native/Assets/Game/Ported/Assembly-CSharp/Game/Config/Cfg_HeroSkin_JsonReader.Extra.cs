// Ported from the 2.1 arm64 build (Game.Config.Cfg_HeroSkin_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_HeroSkin_JsonReader
	{
		// Ported (2.1 arm64): field initializer, .ctor, OnFinishReadDataFromFile, RefreshHeroData, GetHeroSkins.
		private Dictionary<int, List<Cfg_HeroSkin_JsonData>> _heroIDToSkinData = new Dictionary<int, List<Cfg_HeroSkin_JsonData>>();

		public Cfg_HeroSkin_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnFinishReadDataFromFile));
		}

		private void OnFinishReadDataFromFile()
		{
			_heroIDToSkinData.Clear();
			RefreshHeroData();
		}

		private void RefreshHeroData()
		{
			foreach (KeyValuePair<int, Cfg_HeroSkin_JsonData> item in mDataInFile)
			{
				List<Cfg_HeroSkin_JsonData> value = null;
				if (!_heroIDToSkinData.TryGetValue(item.Value.heroId, out value))
				{
					value = new List<Cfg_HeroSkin_JsonData>();
					_heroIDToSkinData.Add(item.Value.heroId, value);
				}
				value.Add(item.Value);
			}
		}

		public List<Cfg_HeroSkin_JsonData> GetHeroSkins(int roleID)
		{
			List<Cfg_HeroSkin_JsonData> value = null;
			_heroIDToSkinData.TryGetValue(roleID, out value);
			return value;
		}

		// Ported (2.1 arm64).
		public static Cfg_HeroSkin_JsonData GetConfig(int id)
		{
			Cfg_HeroSkin_JsonData value = null;
			Cfg_HeroSkin_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_HeroSkin_Json.json") as Cfg_HeroSkin_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}
	}
}
