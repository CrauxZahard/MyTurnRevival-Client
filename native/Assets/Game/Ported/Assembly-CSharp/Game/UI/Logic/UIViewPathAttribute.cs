// Ported (trivial: the constructor stores the URL, the getter returns it). The attribute's uses on the view classes are
// recovered by tools/native_eventmethods.py (native/UIViewPaths.json): the rip dropped their arguments.
using System;

namespace Game.UI.Logic
{
	public class UIViewPathAttribute : Attribute
	{
		private string url;

		public string URL
		{
			get
			{
				return url;
			}
		}

		public UIViewPathAttribute(string url)
		{
			this.url = url;
		}
	}
}
