// Ported: all. Nothing left PORT?.
using System;

namespace Tools
{
	public class EventMethodAttribute : Attribute
	{
		private string _events = string.Empty;

		public string Events
		{
			get
			{
				return _events;
			}
		}

		public EventMethodAttribute(params string[] events)
		{
			_events = string.Join(",", events);
		}
	}
}
