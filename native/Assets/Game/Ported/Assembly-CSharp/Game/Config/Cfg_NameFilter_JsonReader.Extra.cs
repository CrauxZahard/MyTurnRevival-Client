// Members of Cfg_NameFilter_JsonReader outside the generated config pattern.
// Ported (2.1 arm64): .ctor, OnFinishReadDataFromFile, CheckName, Replace. All ported.
using System.Collections.Generic;
using System.Text;
using Game.Manager;
using MojoUnity;
using Tools;

namespace Game.Config
{
	public partial class Cfg_NameFilter_JsonReader
	{
		public Cfg_NameFilter_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(OnFinishReadDataFromFile));
		}

		private void OnFinishReadDataFromFile()
		{
			foreach (Cfg_NameFilter_JsonData value in mDataInFile.Values)
			{
				value.filter = value.filter.ToLower();
			}
		}

		public bool CheckName(string Name)
		{
			string text = Name.Replace(" ", "").ToLower();
			foreach (Cfg_NameFilter_JsonData value in mDataInFile.Values)
			{
				if (text.Contains(value.filter))
				{
					return false;
				}
			}
			return true;
		}

		public static bool Replace(string src, out string dest, char newChar = '*')
		{
			dest = src;
			if (string.IsNullOrEmpty(src))
			{
				return false;
			}
			string text = src.ToLower();
			StringBuilder stringBuilder = new StringBuilder(src);
			Cfg_NameFilter_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_NameFilter_Json.json") as Cfg_NameFilter_JsonReader;
			bool result = false;
			foreach (Cfg_NameFilter_JsonData value in reader.mDataInFile.Values)
			{
				if (text.Contains(value.filter))
				{
					stringBuilder.Replace(value.filter, new string(newChar, Utility.CalculatePlaces(value.filter)));
					result = true;
				}
			}
			dest = stringBuilder.ToString();
			return result;
		}
	}
}
