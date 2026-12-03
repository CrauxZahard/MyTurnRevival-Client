// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBackAwardLayer). All methods ported. Revival: none needed.
using System;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBackAwardLayer : BaseDialogLayer
	{
		[SerializeField]
		private Image ImgIcon;

		[SerializeField]
		private Text AwardNum;

		private Action callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			callback = intent.GetExtras().GetObject<Action>("callback");
			ShowAwardIcon();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (callback != null)
			{
				callback();
			}
		}

		private void ShowAwardIcon()
		{
			int result = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("returnLoginReward").value, out result);
			AchieveTaskModel.AwardData awardData = Singleton<AchieveTaskModel>.Ref().GetAwardDataFromAwardID(result);
			if (awardData != null)
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(awardData.IconPath);
				if (sprite != null)
				{
					ImgIcon.sprite = sprite;
				}
			}
			// The original reads awardData.Num here even when it is null (would throw), kept as is.
			AwardNum.gameObject.SetActive(awardData.Num > 1);
			AwardNum.text = string.Format("{0}", awardData.Num);
		}

		public void OnClickAwardTips()
		{
			int result = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("returnLoginReward").value, out result);
			Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(result);
			if (config != null && config.itemId1 >= 1)
			{
				Cfg_Item_JsonData itemConfig = Cfg_Item_JsonReader.GetConfig(config.itemId1);
				UITools.ShowItemTips(itemConfig.itemName, itemConfig.itemDesc);
			}
		}

		public void OnClickAward()
		{
			Singleton<ActiveTaskController>.Ref().OnReq2510();
		}
	}
}
