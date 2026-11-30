// Ported from the 2.1 arm64 build (Game.Model.SystemOpenModel incl. closures). All methods ported (Add is empty in 2.1).
using System;
using System.Collections.Generic;
using Game.Config;

namespace Game.Model
{
	public class SystemOpenModel : BaseModel
	{
		[Serializable]
		public enum EnumSystemID
		{
			Training = 200001,
			LineUp = 200002,
			ArenaAward = 200003,
			Task = 200004,
			Shop = 200005,
			GameLevel = 200006,
			CardShop = 200007
		}

		[Serializable]
		public enum EnumTriggerLayer
		{
			MainLayer = 1,
			ShopLayer = 2,
			BattleLayer = 3,
			BattleResultLayer = 4
		}

		[Serializable]
		public class SystemOpen
		{
			public EnumSystemID id;

			public bool isOpen;

			public Cfg_SystemOpen_JsonData cfg;

			public string openConditionName;
		}

		private List<SystemOpen> _systemOpenList = new List<SystemOpen>();

		public bool IsPlayingSystemOpen;

		public Queue<Tuple<SystemOpen, Action>> SystemOpenAnimList = new Queue<Tuple<SystemOpen, Action>>();

		public void Clear()
		{
			_systemOpenList.Clear();
			SystemOpenAnimList.Clear();
			IsPlayingSystemOpen = false;
		}

		public SystemOpen Get(int id)
		{
			return _systemOpenList.Find((SystemOpen x) => (int)x.id == id);
		}

		public SystemOpen Get(EnumSystemID id)
		{
			return _systemOpenList.Find((SystemOpen x) => x.id == id);
		}

		public List<SystemOpen> Get()
		{
			return _systemOpenList;
		}

		public List<SystemOpen> GetSystemOpen(EnumTriggerLayer triggerLayer, int arenaSegment)
		{
			List<SystemOpen> list = _systemOpenList.FindAll((SystemOpen x) => !x.isOpen && x.cfg.triggerLayer == (int)triggerLayer && x.cfg.openCondition <= arenaSegment);
			if (list != null && list.Count != 1)
			{
				list.Sort((SystemOpen a, SystemOpen b) =>
				{
					int num = a.cfg.openCondition.CompareTo(b.cfg.openCondition);
					if (num != 0)
					{
						return num;
					}
					return a.cfg.order.CompareTo(b.cfg.order);
				});
			}
			return list;
		}

		public SystemOpen Update(int id, bool isOpen)
		{
			SystemOpen systemOpen = Get(id);
			if (systemOpen != null)
			{
				systemOpen.isOpen = isOpen;
			}
			return systemOpen;
		}

		public void Add(int id, bool isOpen, Cfg_SystemOpen_JsonData pcfg = null)
		{
			// The 2.1 build compiled this to an empty method.
		}
	}
}
