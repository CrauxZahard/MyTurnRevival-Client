// Ported: the members of Cfg_NameRandom_JsonReader outside the generated config pattern (constructor, BuildNameList,
// CreateRandomName). tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;
using UnityEngine;

namespace Game.Config
{
	public partial class Cfg_NameRandom_JsonReader
	{
		private List<string> FamilyNameList = new List<string>();

		private List<string> FirstNameList = new List<string>();

		public Cfg_NameRandom_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildNameList));
		}

		private void BuildNameList()
		{
			foreach (Cfg_NameRandom_JsonData value in mDataInFile.Values)
			{
				if (!string.IsNullOrEmpty(value.familyName))
				{
					FamilyNameList.Add(value.familyName);
				}
				if (!string.IsNullOrEmpty(value.firstName))
				{
					FirstNameList.Add(value.firstName);
				}
			}
		}

		public string CreateRandomName()
		{
			int family = Random.Range(0, FamilyNameList.Count);
			int first = Random.Range(0, FirstNameList.Count);
			if (FamilyNameList.Count >= 1 && FirstNameList.Count >= 1)
			{
				return FamilyNameList[family] + FirstNameList[first];
			}
			if (FamilyNameList.Count >= 1)
			{
				return FamilyNameList[family];
			}
			if (FirstNameList.Count >= 1)
			{
				return FirstNameList[first];
			}
			return new System.Random().Next(1000000).ToString();
		}
	}
}
