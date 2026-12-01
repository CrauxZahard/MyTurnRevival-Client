// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBuyCoinsLayer). All methods ported.
// Revival: none.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class UIBuyCoinsLayer : BaseDialogLayer
	{
		public const string CallbackKey = "CallBack";

		public UICoinsItem[] UICoinsItems;

		private const string COINS_NUM_CONFIG_FIELD = "buyGoldNums";

		private const string COINS_EXTRA_BONUS_CONFIG_FIELD = "goldBonus";

		private const string COINS_PRICE_CONFIG_FIELD = "goldPrices";

		private Action _callback;

		private void Awake()
		{
			InitUI();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("ShopController.BuyCoinsSuccessEvent", OnBuyCoinsSuccessEvent);
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_callback = extras.GetObject<Action>(CallbackKey);
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_callback != null)
			{
				_callback();
			}
		}

		public void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_BuyCoins_Prefab), true);
		}

		private void InitUI()
		{
			string[] nums = LoadConfigMgr.GetGlobalConfig(COINS_NUM_CONFIG_FIELD).value.Split(';');
			string[] bonuses = LoadConfigMgr.GetGlobalConfig(COINS_EXTRA_BONUS_CONFIG_FIELD).value.Split(';');
			string[] prices = LoadConfigMgr.GetGlobalConfig(COINS_PRICE_CONFIG_FIELD).value.Split(';');
			int num = 0;
			int bonus = 0;
			int price = 0;
			for (int i = 0; i < UICoinsItems.Length; i++)
			{
				if (i < nums.Length)
				{
					int.TryParse(nums[i], out num);
				}
				if (i < bonuses.Length)
				{
					int.TryParse(bonuses[i], out bonus);
				}
				if (i < prices.Length)
				{
					int.TryParse(prices[i], out price);
				}
				UICoinsItems[i].Init(num, bonus, price);
			}
		}

		private void OnBuyCoinsSuccessEvent(params object[] param)
		{
			OnClose();
		}
	}
}
