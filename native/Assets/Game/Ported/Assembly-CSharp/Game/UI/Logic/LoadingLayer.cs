// Ported from the 2.1 arm64 build (Game.UI.Logic.LoadingLayer). All methods ported.
using Game.Manager;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class LoadingLayer : BaseLayer
	{
		public Image ImgBg;

		private const string BACKGROUND_PATH = "SglPic_Loading_BgImg";

		public void Start()
		{
			if (ImgBg != null)
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(BACKGROUND_PATH));
				if (sprite != null)
				{
					ImgBg.sprite = sprite;
				}
			}
		}
	}
}
