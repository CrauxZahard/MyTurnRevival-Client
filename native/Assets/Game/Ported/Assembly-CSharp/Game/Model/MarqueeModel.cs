// Ported from the 2.1 arm64 build (Game.Model.MarqueeModel incl. <>c and <>c__DisplayClass2/4/5_0).
// All methods ported. Revival: none.
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model
{
	public class MarqueeModel : BaseModel
	{
		private List<Marquee> _messageList = new List<Marquee>();

		public Marquee GetFirstValidMarquee()
		{
			if (_messageList.Count < 1)
			{
				return null;
			}
			return _messageList.Find((Marquee m) => Singleton<TimeTools>.Ref().IsDuringPeriod(m.St, m.Et));
		}

		public void GetUpcomingMarquee(out Marquee marquee, out long delayTime)
		{
			marquee = null;
			delayTime = 0L;
			if (_messageList.Count >= 1)
			{
				long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
				marquee = _messageList.Find((Marquee m) => serverTime < m.St);
				if (marquee != null)
				{
					delayTime = marquee.St - serverTime;
				}
			}
		}

		public static bool IsValid(Marquee marquee)
		{
			if (marquee == null)
			{
				return false;
			}
			return Singleton<TimeTools>.Ref().IsDuringPeriod(marquee.St, marquee.Et);
		}

		public void Update(Marquee marquee)
		{
			if (marquee == null)
			{
				return;
			}
			Marquee existing = _messageList.Find((Marquee m) => !string.IsNullOrEmpty(m.MId) && m.MId.Equals(marquee.MId));
			if (existing != null)
			{
				existing.St = marquee.St;
				existing.Et = marquee.Et;
				existing.Interval = marquee.Interval;
				existing.Msg = marquee.Msg;
				existing.Priority = marquee.Priority;
				existing.Repeat = marquee.Repeat;
			}
			else
			{
				_messageList.Add(marquee);
			}
			Sort();
		}

		public void Remove(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			int index = _messageList.FindIndex((Marquee m) => id.Equals(m.MId));
			if (index != -1)
			{
				_messageList.RemoveAt(index);
			}
			Sort();
		}

		private void Sort()
		{
			// <>c.<Sort>b__6_0: higher priority first, then earlier start
			_messageList.Sort((Marquee a, Marquee b) => a.St.CompareTo(b.St) - a.Priority.CompareTo(b.Priority) * 2);
		}

		public void Parse(RepeatedField<Marquee> marquees)
		{
			_messageList.Clear();
			_messageList.AddRange(marquees);
			Sort();
		}

		public void Clear()
		{
			_messageList.Clear();
		}
	}
}
