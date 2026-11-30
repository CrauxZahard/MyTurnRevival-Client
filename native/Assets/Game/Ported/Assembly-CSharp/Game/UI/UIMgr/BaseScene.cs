// Ported from the 2.1 arm64 build (Game.UI.UIMgr.BaseScene). All methods ported. Revival: none.
using UnityEngine;

namespace Game.UI.UIMgr
{
	public class BaseScene : MonoBehaviour
	{
		public Transform rootUiCanvas;

		public virtual void Awake()
		{
			LayerManager.Init(rootUiCanvas);
			PreLoadResource();
		}

		protected void PreLoadResource()
		{
			GameSceneManager.Instance.PreLoad();
		}
	}
}
