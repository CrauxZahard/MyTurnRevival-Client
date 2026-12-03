// Ported from the 2.1 arm64 build (Game.Model.BattleEventModel). All methods ported, incl. the .ctor initializers.
using System.Collections.Generic;
using Protocol;

namespace Game.Model
{
	public class BattleEventModel : BaseModel
	{
		private Dictionary<string, List<object>> _mEventDict = new Dictionary<string, List<object>>();

		private List<object> _mEventList = new List<object>();

		private Queue<List<object>> _mEventQueue = new Queue<List<object>>();

		public List<object> GetEvents(string key)
		{
			List<object> value = null;
			_mEventDict.TryGetValue(key, out value);
			return value;
		}

		public List<object> GetEvents()
		{
			return _mEventList;
		}

		public List<object> GetEventsQueue()
		{
			return _mEventQueue.Dequeue();
		}

		public void CleanEvents()
		{
			_mEventDict.Clear();
			_mEventList.Clear();
		}

		private void AddEvent<T>(T eventT, string key)
		{
			List<object> value = null;
			_mEventDict.TryGetValue(key, out value);
			if (value == null)
			{
				// As in the original: the new list is not stored in _mEventDict.
				value = new List<object>();
			}
			value.Add(eventT);
		}

		public void AddAttributeEvent(AttributeEvent eventData, bool isClean = false)
		{
			if (isClean)
			{
				CleanEvents();
				// As in the original: enqueues the (just cleared) live event list itself.
				_mEventQueue.Enqueue(_mEventList);
			}
			_mEventList.Add(eventData);
			AddEvent(eventData, eventData.Skillid);
		}

		public void AddStateEvent(StateEvent eventData, bool isClean = false)
		{
			if (isClean)
			{
				CleanEvents();
				_mEventQueue.Enqueue(_mEventList);
			}
			_mEventList.Add(eventData);
			AddEvent(eventData, eventData.Skillid);
		}
	}
}
