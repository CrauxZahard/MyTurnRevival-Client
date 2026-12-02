// Ported from the 2.1 arm64 code: the constructor stores LoadConfigMgr.GetResourceCode(name) (the prefab's bundle path
// from Cfg_ResourceCode), the getter returns it. The attribute's uses on the view classes are recovered by
// tools/native_eventmethods.py (native/UIViewPaths.json): the rip dropped their arguments.
using System;
using Game.Manager;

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
			this.url = LoadConfigMgr.GetResourceCode(url);
		}
	}
}
