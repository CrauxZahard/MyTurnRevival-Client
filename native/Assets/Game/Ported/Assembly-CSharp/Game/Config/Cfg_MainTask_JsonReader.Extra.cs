// Ported from the 2.1 arm64 build (Game.Config.Cfg_MainTask_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_MainTask_JsonReader
	{
		// Ported (2.1 arm64): field initializers, .ctor, BuildLists (+ its lambda), GetConfig, GetCount.
		private List<Cfg_MainTask_JsonData> _mainConfigs = new List<Cfg_MainTask_JsonData>();

		private List<Cfg_MainTask_JsonData> _weeklyConfigs = new List<Cfg_MainTask_JsonData>();

		private int _maxWeeklyPosition;

		public Cfg_MainTask_JsonReader()
		{
			finishInitCallback = (OnFinishInitCallback)System.Delegate.Combine(finishInitCallback, new OnFinishInitCallback(BuildLists));
		}

		public void BuildLists()
		{
			foreach (Cfg_MainTask_JsonData value in mDataInFile.Values)
			{
				if (value.position != 0)
				{
					_weeklyConfigs.Add(value);
				}
				else
				{
					_mainConfigs.Add(value);
				}
			}
			_weeklyConfigs.ForEach(delegate(Cfg_MainTask_JsonData c)
			{
				if (c.position > _maxWeeklyPosition)
				{
					_maxWeeklyPosition = c.position;
				}
			});
		}

		public List<Cfg_MainTask_JsonData> GetConfig(bool isWeekly)
		{
			if (isWeekly)
			{
				return _weeklyConfigs;
			}
			return _mainConfigs;
		}

		public int GetCount(bool isWeekly)
		{
			if (isWeekly)
			{
				return _maxWeeklyPosition;
			}
			return _mainConfigs.Count;
		}
	}
}
