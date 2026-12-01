// Ported from the 2.1 arm64 build (Game.UI.Logic.RedPointStatic). All methods ported, incl. the .ctor field initializers.
using System;
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class RedPointStatic : MonoBehaviour
	{
		[Serializable]
		public enum RedPointType
		{
			Img = 0,
			RedImgAndNum = 1,
			GreenImgAndNum = 2,
			RedImgAndNewFont = 3,
			GreenImgAndFreeFont = 4
		}

		private readonly string GreenImagePath = "UI_Common_BadgeNum_Green";

		private readonly string RedImagePath = "UI_Common_BadgeNum";

		private const int MAX_NUM = 99;

		private const string MORE_SYMBOL = "...";

		public Text TextNum;

		public Image ImgBg;

		public RedPointType RedPointTy;

		private void Start()
		{
			RefreshUI();
		}

		public void RefreshUI()
		{
			if (RedPointTy == RedPointType.Img)
			{
				return;
			}
			TextNum.gameObject.SetActive(true);
			string path = LoadConfigMgr.GetResourceCode(RedImagePath);
			if (RedPointTy == RedPointType.GreenImgAndFreeFont || RedPointTy == RedPointType.GreenImgAndNum)
			{
				path = LoadConfigMgr.GetResourceCode(GreenImagePath);
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			if (sprite != null)
			{
				ImgBg.sprite = sprite;
				ImgBg.SetNativeSize();
			}
		}

		public void SetNum(int num)
		{
			TextNum.text = (num > MAX_NUM) ? MORE_SYMBOL : num.ToString();
		}

		public void SetString(string des)
		{
			TextNum.text = des;
		}
	}
}
