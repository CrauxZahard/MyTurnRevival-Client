// Ported: all. Nothing left PORT?.
using Tools;
using UnityEngine;

namespace Game.UI.UIMgr
{
	public class UiBind : MonoBehaviour
	{
		private static bool isBind;

		public static void Bind()
		{
			if (isBind)
			{
				return;
			}
			isBind = true;
			LayerManager.delegateSyncLoadUI = LoadPrefab;
		}

		private static GameObject LoadPrefab(string prefab)
		{
			return UITools.LoadPrefab(prefab, null, true);
		}
	}
}
