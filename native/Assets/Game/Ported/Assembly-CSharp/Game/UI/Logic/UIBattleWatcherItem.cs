// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleWatcherItem). All methods ported.
using System.Collections.Generic;
using Game.Model.PVP;
using Mosframe;
using Tools;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleWatcherItem : IDynamicScrollViewItem
	{
		public Text TextName;

		public override void OnUpdateItem(int index)
		{
			base.OnUpdateItem(index);
			List<Watcher> watcherRequser = Singleton<PvpSceneModel>.Ref().GetWatcherRequser();
			if (watcherRequser.Count > index)
			{
				TextName.text = watcherRequser[index].uaerName;
			}
		}
	}
}
