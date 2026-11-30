// Ported from the 2.1 arm64 IL2CPP code (Game.Config.versionReader: get_DataInFile, Init, GetVersion, .ctor). All
// ported. Not a generated reader: rows go into a list, each row's value is the version string itself.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public class versionReader : CfgFileBase
	{
		private List<Cfg_Version_JsonData> mDataInFile;

		public List<Cfg_Version_JsonData> DataInFile
		{
			get
			{
				return mDataInFile;
			}
		}

		public override bool Init(JsonValue jsonObj)
		{
			if (jsonObj == null)
			{
				return false;
			}
			mDataInFile = new List<Cfg_Version_JsonData>();
			foreach (KeyValuePair<string, JsonValue> item in jsonObj.AsObject())
			{
				Cfg_Version_JsonData data = new Cfg_Version_JsonData();
				if (item.Value != null)
				{
					data.time = item.Value.AsString();
				}
				mDataInFile.Add(data);
			}
			if (finishInitCallback != null)
			{
				finishInitCallback();
			}
			return true;
		}

		public string GetVersion()
		{
			if (mDataInFile.Count >= 1)
			{
				return mDataInFile[0].time;
			}
			return "";
		}
	}
}
