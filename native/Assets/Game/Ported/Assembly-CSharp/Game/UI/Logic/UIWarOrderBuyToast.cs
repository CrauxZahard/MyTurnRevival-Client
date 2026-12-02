// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIWarOrderBuyToast). All ported.
// Payment goes ActiveTaskModel.ProductDoPayData -> SDKManager (Revival.Game.RevivalSdk); AddSDKEvents is a no-op without SDKs.
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIWarOrderBuyToast : BaseDialogLayer
	{
		public Text GoldTitleTxt;

		public Text GoldawardDesTxt;

		public Text GoldawardCostTxt;

		public Text CollectTitleTxt;

		public Text CollectawardDesTxt;

		public Text CollectawardCostTxt;

		public const string WarOrderSeasonID = "WarOrderSeasonID";

		private Cfg_ActiveSeason_JsonData _activeSeasonData;

		private int _seasonID;

		private float _lastTime;

		private int goldBattlePassRechargeId
		{
			get
			{
				if (_activeSeasonData == null)
				{
					return 0;
				}
				return ShopModel.RechargeID(_activeSeasonData.goldBattlePassRechargeTag);
			}
		}

		private int spBattlePassRechargeId
		{
			get
			{
				if (_activeSeasonData == null)
				{
					return 0;
				}
				return ShopModel.RechargeID(_activeSeasonData.spBattlePassRechargeTag);
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			if (intent.GetExtras() != null)
			{
				_seasonID = intent.GetExtras().GetInt("WarOrderSeasonID");
			}
			Cfg_ActiveSeason_JsonReader cfg_ActiveSeason_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveSeason_Json.json") as Cfg_ActiveSeason_JsonReader;
			if (cfg_ActiveSeason_JsonReader != null && !cfg_ActiveSeason_JsonReader.DataInFile.TryGetValue(_seasonID, out _activeSeasonData))
			{
				Debug.LogError("WarOrderBuyToast is null Data; _seasonID:" + _seasonID);
			}
			else
			{
				InitUI();
			}
		}

		private void InitUI()
		{
			SetBackgroundAndDes();
			SetGoldRechargeData();
			SetCollectRechargeData();
		}

		private void SetBackgroundAndDes()
		{
			GoldawardDesTxt.text = _activeSeasonData.goldBattlePassDesc;
			CollectawardDesTxt.text = _activeSeasonData.spBattlePassDesc;
		}

		private void SetGoldRechargeData()
		{
			SetRechargeData(goldBattlePassRechargeId, GoldTitleTxt, GoldawardCostTxt);
		}

		private void SetCollectRechargeData()
		{
			SetRechargeData(spBattlePassRechargeId, CollectTitleTxt, CollectawardCostTxt);
		}

		private void SetRechargeData(int chargeID, Text titleTxt, Text costTxt)
		{
			Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(chargeID);
			if (rechargeConfig != null && rechargeConfig.status == 0)
			{
				titleTxt.text = rechargeConfig.name;
				costTxt.text = Cfg_Recharge_JsonReader.GetRechargeAmountText(rechargeConfig.id);
			}
		}

		private void DoPayment(Cfg_Recharge_JsonData cfg)
		{
			if (cfg != null && Time.time - _lastTime > 3f)
			{
				_lastTime = Time.time;
				Singleton<ActiveTaskModel>.Ref().ProductDoPayData(cfg);
				UITools.ShowCommonLoadingIcon(60, PBNetMgr.EnumLoadingStyle.CommonLoading, OnPaymentTimeout);
			}
		}

		private void OnPaymentTimeout()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_14"), null, null, null, "");
		}

		private void SetBuyWarOrderData(int chargeId)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn003.ToString(), null, false, true);
			Cfg_Recharge_JsonData rechargeConfig = Cfg_Recharge_JsonReader.GetRechargeConfig(chargeId);
			if (rechargeConfig != null && rechargeConfig.status == 0)
			{
				OnClickClose();
				DoPayment(rechargeConfig);
				SDKManager.AddSDKEvents((goldBattlePassRechargeId == rechargeConfig.id) ? "reportPassGolden" : "reportPassPlus", 0f, "");
			}
		}

		public void OnClickLeftBuyWarOrder()
		{
			SetBuyWarOrderData(goldBattlePassRechargeId);
		}

		public void OnClickRightBuyWarOrder()
		{
			SetBuyWarOrderData(spBattlePassRechargeId);
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}
	}
}
