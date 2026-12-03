// Ported from the 2.1 arm64 build (Mosframe.GameObjectEx). All methods ported.
using UnityEngine;

namespace Mosframe
{
	public static class GameObjectEx
	{
		public static void setLayer(this GameObject self, int layer, bool includeChildren = true)
		{
			self.layer = layer;
			if (includeChildren)
			{
				Transform[] children = self.transform.GetComponentsInChildren<Transform>(true);
				for (int i = 0; i < children.Length; i++)
				{
					children[i].gameObject.layer = layer;
				}
			}
		}
	}
}
