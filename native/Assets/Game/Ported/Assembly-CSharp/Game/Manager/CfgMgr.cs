// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.CfgMgr: .ctor, Clear, Add, GetFile). All ported.
// The reader classes it instantiates (Game.Config.Cfg_*_JsonReader, by reflection from the file name) and
// MojoUnity.Json are not part of this port.
using System;
using System.Collections.Generic;
using Game.Config;
using UnityEngine;

namespace Game.Manager
{
	public class CfgMgr
	{
		private Dictionary<string, CfgFileBase> _cfgFiles = new Dictionary<string, CfgFileBase>();

		public void Clear()
		{
			foreach (KeyValuePair<string, CfgFileBase> cfgFile in _cfgFiles)
			{
				cfgFile.Value.Clear();
			}
			_cfgFiles.Clear();
		}

		// name is the file name, e.g. "Cfg_Hero_Json.json" -> reader type "Game.Config.Cfg_Hero_JsonReader".
		public void Add(string name, string json)
		{
			try
			{
				MojoUnity.JsonValue jsonObj = MojoUnity.Json.Parse(json);
				string typeName = string.Format("Game.Config.{0}Reader", name.Substring(0, name.LastIndexOf('.')));
				CfgFileBase cfgFileBase = typeof(CfgMgr).Assembly.CreateInstance(typeName) as CfgFileBase;
				if (cfgFileBase == null)
				{
					Debug.LogWarning(string.Format("{0} is not exist!", typeName));
					return;
				}
				cfgFileBase.Init(jsonObj);
				// REVIVAL: LoadConfigMgr.LoadCfgAsync parses tables on worker threads and the original added them to this
				// Dictionary without a lock, which loses tables (then login fails in HeroCard.InitSkin). Fixed here, where the
				// bug is; the APK had to give up the parallel loading instead (docs/CLIENT_PATCHES.md).
				lock (_cfgFiles)
				{
					_cfgFiles.Add(name, cfgFileBase);
				}
			}
			catch (Exception ex)
			{
				// PORT?: the try range is not recoverable from the arm64; it is assumed to cover the whole body.
				Debug.LogWarningFormat("无效的Json: {0} || Ex:{1}", name, ex.ToString());
			}
		}

		public CfgFileBase GetFile(string table)
		{
			CfgFileBase value = null;
			_cfgFiles.TryGetValue(table, out value);
			return value;
		}
	}
}
