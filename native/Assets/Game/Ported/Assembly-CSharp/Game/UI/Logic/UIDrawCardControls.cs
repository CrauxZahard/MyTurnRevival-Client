// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardControls). All methods ported.
using System;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIDrawCardControls : MonoBehaviour
	{
		public CanvasGroup CanvasGroup;

		public GameObject LeftCountObj;

		public Text LeftCount;

		public Text LeftTime;

		public GameObject TipsObj;

		public GameObject FreeObj;

		public GameObject SingleDrawObj;

		public Image SingleDrawIcon;

		public Text SingleDrawNum;

		public GameObject MultiDrawObj;

		public Image MultiDrawIcon;

		public Text MultiDrawNum;

		public Ease EaseType = Ease.Linear;

		public RectTransform SingleDrawRedRect;

		public RectTransform MultiDrawRedRect;

		public float FADE_TIME = 0.2f;

		public float SCALE_TIME = 0.3f;

		public float SCALE_DELAY_TIME = 0.1f;

		private const float SCALE_FROM = 0f;

		private const string TWEEN_ANIM_ID = "UIDrawCardControl.TweenAnimID";

		private ShopModel.DrawItem _drawItem;

		public void Init(int index)
		{
			_drawItem = Singleton<ShopModel>.Ref().GetDrawItemAtIndex(index);
			ResetUI();
			InitUI();
		}

		public void Fade(bool fadeIn = true, bool animated = true)
		{
			if (CanvasGroup == null || _drawItem == null)
			{
				return;
			}
			DOTween.Kill("UIDrawCardControl.TweenAnimID");
			float num = fadeIn ? 0f : 1f;
			CanvasGroup.alpha = num;
			FreeObj.transform.localScale = Vector3.one * num;
			SingleDrawObj.transform.localScale = Vector3.one * num;
			MultiDrawObj.transform.localScale = Vector3.one * num;
			if (_drawItem.ConsumeItemID > 0)
			{
				DOTween.Sequence().Append(CanvasGroup.DOFade(fadeIn ? 1f : 0f, animated ? FADE_TIME : 0f)).Append(SingleDrawObj.transform.DOScale(1f, animated ? SCALE_TIME : 0f).SetEase(EaseType)).Join(MultiDrawObj.transform.DOScale(1f, animated ? SCALE_TIME : 0f).SetEase(EaseType).SetDelay(SCALE_DELAY_TIME))
					.SetId("UIDrawCardControl.TweenAnimID");
			}
			else
			{
				DOTween.Sequence().Append(CanvasGroup.DOFade(fadeIn ? 1f : 0f, animated ? FADE_TIME : 0f)).Append(FreeObj.transform.DOScale(1f, animated ? SCALE_TIME : 0f).SetEase(EaseType).SetId("UIDrawCardControl.TweenAnimID"));
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("PlayerController.RefreshPlayerInfo", OnRefreshPlayerInfoEvent);
			UITools.ReceiveMessage("ShopController.DrawCardEvent", OnDrawCardEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("PlayerController.RefreshPlayerInfo", OnRefreshPlayerInfoEvent);
			UITools.RemoveMessage("ShopController.DrawCardEvent", OnDrawCardEvent);
			DOTween.Kill("UIDrawCardControl.TweenAnimID");
		}

		private void InitUI()
		{
			if (_drawItem == null)
			{
				return;
			}
			if (_drawItem.ConsumeItemID > 0)
			{
				if (SingleDrawObj != null)
				{
					SingleDrawObj.SetActive(true);
				}
				if (TipsObj != null)
				{
					TipsObj.SetActive(true);
				}
			}
			else if (FreeObj != null)
			{
				FreeObj.SetActive(true);
			}
			if (_drawItem.IsTutorial)
			{
				if (LeftCountObj != null)
				{
					LeftCountObj.SetActive(true);
				}
				RefreshLeftCount();
			}
			RefreshLeftTime();
			RefreshConsume();
			OnRefreshDrawButtonRedPoint();
		}

		private void ResetUI()
		{
			DOTween.Kill("UIDrawCardControl.TweenAnimID");
			if (CanvasGroup != null)
			{
				CanvasGroup.alpha = 1f;
			}
			if (TipsObj != null)
			{
				TipsObj.SetActive(false);
			}
			if (LeftCountObj != null)
			{
				LeftCountObj.SetActive(false);
			}
			if (LeftCount != null)
			{
				LeftCount.text = string.Empty;
			}
			if (LeftTime != null)
			{
				LeftTime.text = string.Empty;
			}
			if (FreeObj != null)
			{
				FreeObj.SetActive(false);
				FreeObj.transform.localScale = Vector3.one;
			}
			if (SingleDrawObj != null)
			{
				SingleDrawObj.SetActive(false);
				SingleDrawObj.transform.localScale = Vector3.one;
			}
			if (MultiDrawObj != null)
			{
				MultiDrawObj.SetActive(false);
				MultiDrawObj.transform.localScale = Vector3.one;
			}
		}

		private void RefreshLeftCount()
		{
			if (_drawItem != null && LeftCount != null)
			{
				LeftCount.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_2"), _drawItem.BuyLimit - _drawItem.BuyCount);
			}
		}

		private void RefreshLeftTime()
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (_drawItem == null || _drawItem.EndTime < 1 || LeftTime == null)
			{
				return;
			}
			LeftTime.gameObject.SetActive(true);
			if (TimeTools.Convert(_drawItem.EndTime, out days, out hours, out minutes))
			{
				LeftTime.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_1"), days, hours);
			}
			else
			{
				LeftTime.text = string.Empty;
				UITools.DispatchMessage("UILobbyDrawItem.InvalidEvent");
			}
			LeftTime.fontSize = _drawItem.IsTutorial ? 20 : 22;
		}

		private void RefreshConsume()
		{
			if (_drawItem == null)
			{
				return;
			}
			if (SingleDrawIcon != null)
			{
				SingleDrawIcon.sprite = UITools.LoadObject<Sprite>(_drawItem.ConsumeItemIconPath);
			}
			if (SingleDrawNum != null)
			{
				SingleDrawNum.text = _drawItem.ConsumeItemNum.ToString();
			}
			if (_drawItem.MultiConsumeItemID >= 1)
			{
				if (MultiDrawObj != null)
				{
					MultiDrawObj.SetActive(_drawItem.Available((DrawType)2));
				}
				if (MultiDrawIcon != null)
				{
					MultiDrawIcon.sprite = UITools.LoadObject<Sprite>(_drawItem.MultiConsumeItemIconPath);
				}
				if (MultiDrawNum != null)
				{
					MultiDrawNum.text = _drawItem.MultiConsumeItemNum.ToString();
				}
			}
		}

		private void IsEnough(DrawType drawType, Action<bool> outVerifyResult)
		{
			if (_drawItem == null)
			{
				if (outVerifyResult != null)
				{
					outVerifyResult(false);
				}
				return;
			}
			int consumeId = (drawType == (DrawType)1) ? _drawItem.ConsumeItemID : _drawItem.MultiConsumeItemID;
			int num = (drawType == (DrawType)1) ? _drawItem.ConsumeItemNum : _drawItem.MultiConsumeItemNum;
			bool isEnough = Singleton<ItemModel>.Ref().IsEnough(consumeId, num);
			if (isEnough)
			{
				if (outVerifyResult != null)
				{
					outVerifyResult(true);
				}
				return;
			}
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(consumeId);
			int num2 = (item != null) ? item.num : 0;
			int buyItemId = _drawItem.BuyItemId;
			int buyItemPrice = _drawItem.BuyItemPrice;
			int num3 = num - num2;
			int num4 = buyItemPrice * num3;
			isEnough = Singleton<ItemModel>.Ref().IsEnough(buyItemId, num4);
			ShopController.ShowDrawCardBuyConfirmLayer(CreateBuyInfoModel(consumeId, num3, buyItemId, num4), (bool result) =>
			{
				if (outVerifyResult != null)
				{
					outVerifyResult(isEnough && result);
				}
				if (!result)
				{
					return;
				}
				if (isEnough)
				{
					SDKManager.AddSDKEvents("reportDraw", (float)drawType, "");
					return;
				}
				// PORT?: the closure compares the consumed item id (closure field 0x1c) with 120600.
				int currencyType = (consumeId != 120600) ? 1 : 0;
				UITools.ShowConfirm(LanguageMgr.LanguageUI((consumeId == 120600) ? "common_go_to_buy_coins" : "common_go_to_recharge"), () =>
				{
					UITools.ShowBuyCurrencyDialog((CurrencyType)currencyType);
				}, null, null, "");
			});
		}

		private void CheckCondition(DrawType drawType, Action<bool> outVerifyResult)
		{
			if (_drawItem == null)
			{
				if (outVerifyResult != null)
				{
					outVerifyResult(false);
				}
				return;
			}
			bool sellOut = _drawItem.SellOut;
			bool flag = _drawItem.BuyLimit - _drawItem.BuyCount < (int)drawType;
			if (sellOut || flag)
			{
				if (flag)
				{
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_10"));
				}
				if (sellOut)
				{
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_5"));
				}
				if (outVerifyResult != null)
				{
					outVerifyResult(false);
				}
			}
			else
			{
				IsEnough(drawType, (bool result) =>
				{
					if (outVerifyResult != null)
					{
						outVerifyResult(result);
					}
				});
			}
		}

		private BuyInfoModel CreateBuyInfoModel(int itemId, int itemNum, int currencyId, int currencyNum)
		{
			if (itemId < 1)
			{
				return null;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemId);
			if (config == null)
			{
				return null;
			}
			string name = string.Format(LanguageMgr.LanguageUI("common_item_not_enough"), config.itemName);
			string subTitle = string.Format(LanguageMgr.LanguageUI("UI_Lobby_DrawCard_Buy_Confirm_Prefab_2"), config.itemName, itemNum);
			string description = string.Format(LanguageMgr.LanguageUI("UI_Lobby_DrawCard_Buy_Confirm_Prefab_1"), config.itemName);
			Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(currencyId);
			return new BuyInfoModel(ItemType.Coin, itemId, 0, name, subTitle, description, config.icon2, currencyId, currencyNum, (config2 != null) ? config2.icon2 : null, string.Empty);
		}

		public void OnTipsClicked()
		{
			if (_drawItem == null)
			{
				return;
			}
			string title;
			string body;
			if (Singleton<ShopModel>.Ref().DrawCardTimes >= 2)
			{
				title = LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_4");
				body = string.Format(_drawItem.Tips, _drawItem.BuyLimit - _drawItem.BuyCount);
			}
			else
			{
				title = LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_4");
				body = LanguageMgr.LanguageUI("UI_Lobby_Basic_DrawCards_Prefab_4") + string.Format(_drawItem.Tips, _drawItem.BuyLimit - _drawItem.BuyCount);
			}
			UITools.ShowScrollDialog(title, body, null, "", TextAnchor.UpperLeft);
		}

		public void OnDrawClicked(int type)
		{
			if (_drawItem == null)
			{
				return;
			}
			if (_drawItem.IsTutorial)
			{
				Singleton<PlayerController>.Ref().OnReq1618(303);
			}
			else
			{
				Singleton<PlayerController>.Ref().OnReq1618((type == 1) ? 301 : 302);
			}
			CheckCondition((DrawType)type, (bool result) =>
			{
				if (result)
				{
					Singleton<ResourceAnimController>.Ref().Clear();
					Singleton<ShopController>.Ref().OnReq1713(_drawItem.ID, type);
				}
			});
		}

		public void OnDrawCardRecordsClicked()
		{
			Intent intent = new Intent(LayerType.DrawCardRecordsLayer);
			intent.SetAction(1034);
			Bundle bundle = new Bundle();
			bundle.PutInt("CardPoolType", (_drawItem != null) ? _drawItem.CardPoolType : 2);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		private void OnRefreshDrawButtonRedPoint()
		{
			int redPointNum = 0;
			int redPointNum2 = 0;
			if (_drawItem != null && !_drawItem.IsTutorial)
			{
				ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(_drawItem.ConsumeItemID);
				if (item != null)
				{
					redPointNum = (item.num >= _drawItem.ConsumeItemNum) ? item.num : 0;
				}
				ItemModel.Item item2 = Singleton<ItemModel>.Ref().GetItem(_drawItem.MultiConsumeItemID);
				if (item2 != null)
				{
					redPointNum2 = (item2.num >= _drawItem.MultiConsumeItemNum) ? item2.num : 0;
				}
			}
			Singleton<RedPointController>.Ref().CreateRedPoint(SingleDrawRedRect, RedPointType.GreenImgAndNum, redPointNum);
			Singleton<RedPointController>.Ref().CreateRedPoint(MultiDrawRedRect, RedPointType.GreenImgAndNum, redPointNum2);
		}

		private void OnDrawCardEvent(params object[] param)
		{
			int num = (int)param[0];
			if (_drawItem != null && _drawItem.ID == num)
			{
				_drawItem = Singleton<ShopModel>.Ref().GetDrawItemById(num);
				if (_drawItem != null)
				{
					RefreshLeftCount();
					RefreshConsume();
					OnRefreshDrawButtonRedPoint();
				}
			}
		}

		private void OnRefreshPlayerInfoEvent(params object[] param)
		{
			if (param != null && param.Length >= 2)
			{
				int num = (int)param[0];
				if (_drawItem != null && (_drawItem.ConsumeItemID == num || _drawItem.MultiConsumeItemID == num))
				{
					RefreshConsume();
					OnRefreshDrawButtonRedPoint();
				}
			}
		}

		private void OnDrawCardAgainEvent(params object[] param)
		{
			if (param != null && param.Length >= 2)
			{
				int num = (int)param[0];
				if (_drawItem != null && _drawItem.ID == num)
				{
					OnDrawClicked((int)param[1]);
				}
			}
		}
	}
}
