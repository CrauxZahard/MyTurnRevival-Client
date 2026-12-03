// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBuyOptionsLayer, incl. <>c__DisplayClass20_0). All methods ported.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBuyOptionsLayer : BaseDialogLayer
	{
		public const string BuyOptionsModelKey = "BuyOptionsModel";

		public const string CallbackKey = "CallBack";

		public GameObject SmallBackground;

		public GameObject BigBackground;

		public GameObject Decorates;

		public Image Icon;

		public Text Name;

		public GameObject Consume1;

		public Image ConsumeIcon1;

		public Text ConsumeNum1;

		public Image ConsumeIcon2;

		public Text ConsumeNum2;

		private BuyOptionsModel _buyOptionsModel;

		private Action _callback;

		private Dictionary<CollectingType, float> _scaleParams = new Dictionary<CollectingType, float>
		{
			{ CollectingType.CardBack, 0.82f },
			{ CollectingType.Emoji, 1f },
			{ CollectingType.Tombstone, 1f },
			{ CollectingType.FlashCard, 0.82f },
			{ CollectingType.Skin, 0.54f },
			{ CollectingType.Avatar, 0.9f },
			{ CollectingType.AvatarFrame, 0.5f }
		};

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("CollectingController.CollectionItemActivetedEvent", OnCollectionItemActivetedEvent);
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_buyOptionsModel = extras.GetObject<BuyOptionsModel>("BuyOptionsModel");
				_callback = extras.GetObject<Action>("CallBack");
			}
			InitUI();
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
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_BuyOptions_Layer), true);
		}

		private void InitUI()
		{
			float scale = 0f;
			if (_buyOptionsModel == null)
			{
				return;
			}
			CollectingType type = _buyOptionsModel.Type;
			Name.text = _buyOptionsModel.Name;
			Icon.sprite = UITools.LoadObject<Sprite>(_buyOptionsModel.IconPath);
			if (type == CollectingType.Avatar)
			{
				Icon.transform.GetComponent<RectTransform>().sizeDelta = new Vector2(128f, 128f);
			}
			else
			{
				Icon.SetNativeSize();
			}
			_scaleParams.TryGetValue(type, out scale);
			Icon.transform.localScale = Vector3.one * scale;
			SmallBackground.SetActive(type == CollectingType.Emoji || type == CollectingType.Tombstone || type == CollectingType.Avatar || type == CollectingType.AvatarFrame);
			BigBackground.SetActive(type == CollectingType.Skin);
			Decorates.SetActive(type == CollectingType.Skin);
			Consume1.SetActive(_buyOptionsModel.ConsumeID1 > 0);
			Cfg_Item_JsonData consumeCfg = Cfg_Item_JsonReader.GetConfig(_buyOptionsModel.ConsumeID1);
			ConsumeIcon1.sprite = UITools.LoadObject<Sprite>(consumeCfg != null ? consumeCfg.icon2 : null);
			ConsumeIcon2.sprite = UITools.LoadObject<Sprite>(_buyOptionsModel.ConsumeIconPath);
			ConsumeNum1.text = _buyOptionsModel.ConsumeNum1.ToString();
			ConsumeNum2.text = _buyOptionsModel.ConsumeNum2.ToString();
		}

		public void OnConsumeOptionClicked(int index)
		{
			if (_buyOptionsModel == null)
			{
				return;
			}
			int consumeID = index == 1 ? _buyOptionsModel.ConsumeID1 : _buyOptionsModel.ConsumeID2;
			int consumeNum = index == 1 ? _buyOptionsModel.ConsumeNum1 : _buyOptionsModel.ConsumeNum2;
			if (Singleton<ItemModel>.Ref().IsEnough(consumeID, consumeNum))
			{
				Singleton<CollectingController>.Ref().OnReq1611(_buyOptionsModel.ItemID, index, (int)_buyOptionsModel.Type + 1);
			}
			else if (consumeID == 120600 || consumeID == 120601)
			{
				OnClose();
				UITools.ShowConfirm(LanguageMgr.LanguageUI(consumeID == 120600 ? "common_go_to_buy_coins" : "common_go_to_recharge"), delegate
				{
					UITools.ShowBuyCurrencyDialog(consumeID != 120600 ? CurrencyType.Diamond : CurrencyType.Coin);
				}, null, null, "");
			}
			else
			{
				Cfg_Item_JsonData cfg = Cfg_Item_JsonReader.GetConfig(consumeID);
				ToastManage.MakeUIText(string.Format(LanguageMgr.LanguageUI("common_item_not_enough"), cfg != null ? cfg.itemName : string.Empty));
			}
		}

		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			OnClose();
		}
	}
}
