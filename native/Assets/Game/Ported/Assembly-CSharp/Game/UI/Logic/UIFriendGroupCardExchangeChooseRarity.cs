// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupCardExchangeChooseRarity). All methods ported (incl. ctor
// field initializers).
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIFriendGroupCardExchangeChooseRarity : BaseDialogLayer
	{
		public UIFriendGroupCardExchangeRarityItem[] RarityItems;

		private Constant.CardRarity _rarity = Constant.CardRarity.Gold;

		private void Awake()
		{
			InitUI();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.CardExchange);
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Moments);
		}

		private void InitUI()
		{
			string[] array = null;
			Cfg_GlobalConfig_JsonData globalConfig = LoadConfigMgr.GetGlobalConfig("friendCardChangeNum");
			if (globalConfig != null && !string.IsNullOrEmpty(globalConfig.value))
			{
				array = globalConfig.value.Split(';');
			}
			for (int i = 1; i - 1 < RarityItems.Length; i++)
			{
				int index = i - 1;
				int result = 0;
				if (array != null && index < array.Length)
				{
					int.TryParse(array[index], out result);
				}
				int cardExchangeLeftCount = Singleton<MomentModel>.Ref().CardExchangeModel.GetCardExchangeLeftCount(i);
				int cardExchangeLimitCount = Singleton<MomentModel>.Ref().CardExchangeModel.GetCardExchangeLimitCount(i);
				if (cardExchangeLeftCount >= 1)
				{
					_rarity = (Constant.CardRarity)i;
				}
				RarityItems[index].Init(result, cardExchangeLeftCount, cardExchangeLimitCount, cardExchangeLeftCount > 0, OnItemSelected);
			}
		}

		private bool CheckExistExchange(Constant.CardRarity rarity, bool withTips = true)
		{
			bool flag = Singleton<MomentModel>.Ref().CardExchangeModel.HasOngoingExchange((int)rarity);
			if (flag && withTips)
			{
				string key;
				switch (rarity)
				{
				case Constant.CardRarity.Copper:
					key = "UI_Lobby_FriendGroup_CardExchange_Prefab_17";
					break;
				case Constant.CardRarity.Silver:
					key = "UI_Lobby_FriendGroup_CardExchange_Prefab_16";
					break;
				case Constant.CardRarity.Gold:
					key = "UI_Lobby_FriendGroup_CardExchange_Prefab_15";
					break;
				default:
					key = string.Empty;
					break;
				}
				ToastManage.MakeUIText(LanguageMgr.LanguageUI(key));
			}
			return flag;
		}

		private static void ShowCardExchangeLayer(int filterRarity)
		{
			Intent intent = new Intent(LayerType.FriendGroupCardExchangeLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutInt("FilterRarity", filterRarity);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private void OnItemSelected(Constant.CardRarity rarity)
		{
			_rarity = rarity;
		}

		public void OnClickTips()
		{
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI("UIFriendGroupCardExchangeChooseRarity_1"), LanguageMgr.LanguageUI("UIFriendGroupCardExchangeChooseRarity_2"), null, "", TextAnchor.UpperLeft);
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.FriendGroupCardExchangeChooseRarityLayer), true);
		}

		public void OnNextClicked()
		{
			if (!CheckExistExchange(_rarity))
			{
				OnClose();
				ShowCardExchangeLayer((int)_rarity);
			}
		}
	}
}
