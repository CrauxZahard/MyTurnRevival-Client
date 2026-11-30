// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.RecycleAsset). All methods ported, nothing left PORT?.
using Tools;
using UnityEngine;

namespace Game.Manager
{
	public class RecycleAsset : MonoBehaviour
	{
		private string mAssetKey = "";

		public void SetAssetKey(string assetKey)
		{
			mAssetKey = assetKey;
		}

		public string GetAssetKey()
		{
			return mAssetKey;
		}

		public void DoRecycle()
		{
			Singleton<AssetBundleModel>.Ref().RecycleAsset(this);
		}

		public virtual void OnReset()
		{
		}

		public virtual void OnRecycle()
		{
		}
	}
}
