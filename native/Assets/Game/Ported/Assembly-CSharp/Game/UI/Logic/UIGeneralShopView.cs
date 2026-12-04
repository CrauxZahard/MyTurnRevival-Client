// Ported from the 2.1 arm64 build (Game.UI.Logic.UIGeneralShopView incl. <>c, <>c__DisplayClass82/83/92/93/102/128/132_0,
// <RefreshUICo>d__77, <DeferredToCurrencyCo>d__78, <DeferredScrollToCurrency>d__98). All methods ported; field initializers
// (colors, font sizes, item lists) from the .ctor; SendServerRedState's RedPosType[] from global-metadata
// (<PrivateImplementationDetails>.7FD4F8EC...: 3, 0, 1, 13, 12).
// Revival: InitRechargeItem hides the real-money crystal packs (UIRechargeItem tiles) and closes the gap they leave in the
// "Resources" row (the APK did this with the bundle patch tools/ui_hide_recharge.py).
using Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIGeneralShopView : BaseLayer
	{
		public enum NavigationType
		{
			Discount = 0,
			Card = 1,
			Collection = 2,
			Exchange = 3,
			Currency = 4,
			Count = 5
		}

		public enum NavigationBarState
		{
			Normal = 0,
			Highlight = 1,
			Disabled = 2
		}

		public const string ScrollToCurrencyItemIDKey = "ScrollToCurrencyItemIDKey";

		public const string CallBackKey = "CallBack";

		public RectTransform TopRoot;

		public ScrollRectEx ScrollRectEx;

		public HorizontalLayoutGroup ContentLayout;

		public UIShopGiftItem UIShopGiftItem;

		public RectTransform DiscountGroup;

		public GameObject GiftGroup;

		public Text CardRefreshCountDownTxt;

		public RectTransform CardGrid;

		public GameObject CardGroup;

		public Text TimeLimitedAppearanceRefreshCountDownTxt;

		public RectTransform TimeLimitedAppearanceTrans;

		public GameObject NewTimeLimitedAppearanceObj;

		public GameObject TimeLimitedAppearanceGroup;

		public Text CollectionRefreshCountDownTxt;

		public RectTransform CollectionTrans;

		public GameObject NewCollectObj;

		public GameObject CollectionGroup;

		public Text ExchangeRefreshCountDownTxt;

		public RectTransform ExchangeGrid;

		public GameObject NewExchangeObj;

		public GameObject ExchangeGroup;

		public UIShopCheeseItem UIShopCheeseItem;

		public GameObject NewCurrencyObj;

		public UIRechargeItem[] RechargeItems;

		public GameObject CurrencyItems;

		public UICoinsItem[] UICoinsItems;

		public GameObject RightBounds;

		public RectTransform[] NavigationAreas;

		public GameObject[] NavigationBars;

		public GameObject NavigationBarTag;

		public GameObject NavigationBarFreeTag;

		public GameObject[] NavigationBarNewTags;

		public GameObject[] NavigationHighlights;

		public Text[] NavigationLabels;

		public Color NormalColor = Color.white;

		public Color HighlightColor = Color.yellow;

		public int NormalFontSize = 24;

		public int HighlightFontSize = 28;

		public GameObject NavigationBar;

		public GameObject[] UniqueTags;

		public GameObject[] FreeTags;

		public GameObject AgreementObj;

		private const string DISCOUNT_ITEM_PATH = "UI_Lobby_Shop_DiscountItem";

		private const string CARD_ITEM_PATH = "UI_Lobby_Shop_Card_Item";

		private const string EXCHANGE_ITEM_PATH = "UI_Lobby_Shop_ExchangeItem";

		private const string COLLECTING_ITEM_PATH = "UI_Lobby_Shop_CollectingItem";

		private const float COUNT_DOWN_REFRESH_INTERVAL = 60f;

		private const float SCROLL_VELOCITY_THRESHOLD = 50f;

		private const string SCROLL_TO_AREA_ANIM_ID = "UIShopView.ScrollToAreaAnimID";

		private CommonHeroVoice _heroVoice;

		private UIMainUITopBars _topBars;

		private ShopModel.GeneralShop _generalShop;

		private List<UIGeneralShopDiscountItem> _discountItemList = new List<UIGeneralShopDiscountItem>();

		private List<UIShopCollectingItem> _timeLimitedAppearanceItemList = new List<UIShopCollectingItem>();

		private List<UIShopCardItem> _cardItemList = new List<UIShopCardItem>();

		private List<UIShopExchangeItem> _exchangeItemList = new List<UIShopExchangeItem>();

		private List<UIShopCollectingItem> _collectingItemList = new List<UIShopCollectingItem>();

		private Action _callback;

		private bool _scrollStopped;

		private int currencyItemId;

		private bool isRequestToRefresh;

		private void Awake()
		{
			_generalShop = Singleton<ShopModel>.Ref().generalShop;
			if (_generalShop == null || _generalShop.CardExpired)
			{
				isRequestToRefresh = true;
				RequestToRefresh();
			}
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			CancelInvoke("RefreshDiscountCountDown");
			CancelInvoke("RefreshTimeLimitedAppearanceCountDown");
			CancelInvoke("RefreshCountDown");
			CancelInvoke("RefreshExchangeCountDown");
			CancelInvoke("CollectionRefreshCountDown");
			StopAllCoroutines();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			if (_callback != null)
			{
				_callback();
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			currencyItemId = (extras != null) ? extras.GetInt(ScrollToCurrencyItemIDKey) : 0;
			if (!isRequestToRefresh && _generalShop != null)
			{
				RefreshUIAsync();
			}
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Shop, null);
			PlayerHeroVoice(GetShopFreeAwardState());
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Shop, null);
		}

		public override void OnExit()
		{
			base.OnExit();
			SendServerRedState();
		}

		private VoiceModel.ConditionType GetShopFreeAwardState()
		{
			return Singleton<ShopModel>.Ref().IsDayFreeDiscount() ? VoiceModel.ConditionType.Condtn_1002 : VoiceModel.ConditionType.Condtn_1001;
		}

		private void PlayerHeroVoice(VoiceModel.ConditionType condition)
		{
			if (_heroVoice != null && condition != VoiceModel.ConditionType.None)
			{
				_heroVoice.PlayHeroVoice(-1, condition);
			}
		}

		private void SendServerRedState()
		{
			RedPosType[] array = new RedPosType[5]
			{
				RedPosType.DiscountShop,
				RedPosType.CardShop,
				RedPosType.CollectionShop,
				RedPosType.LimitTime,
				RedPosType.Radinbow
			};
			for (int i = 0; i < array.Length; i++)
			{
				RedPosType redPosType = array[i];
				List<int> redPosListFromType = Singleton<RedPointModel>.Ref().GetRedPosListFromType((int)redPosType);
				if (redPosListFromType != null)
				{
					Singleton<RedPointController>.Ref().OnSyncStateRedPosProto(redPosType, redPosListFromType, 1, null);
				}
			}
		}

		private void InitUI()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_1"), UIMainUITopBars.StateMask.BtnBack | UIMainUITopBars.StateMask.AllResources, OnViewWillDismiss, null, null);
			}
			_heroVoice = UxShareManager.CreateShareUI<CommonHeroVoice>("HeroVoice", TopRoot);
			UIShopCheeseItem.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
			Array.ForEach(UICoinsItems, delegate(UICoinsItem item)
			{
				item.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
			});
			ScrollRectEx.BeginAction = OnBeginDrag;
			ScrollRectEx.OnValueChanged = OnScrollValueChanged;
			ResetNavigationBars(true);
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(211, null);
			return false;
		}

		private void RefreshUI()
		{
			if (_generalShop != null)
			{
				RefreshUIAsync();
			}
		}

		private void RefreshUIAsync()
		{
			StartCoroutine((currencyItemId > 0) ? "DeferredToCurrencyCo" : "RefreshUICo");
		}

		private IEnumerator RefreshUICo()
		{
			RefreshDiscountGroup();
			RefreshTimeLimitedAppearanceGroup();
			RefreshCardGroup();
			RefreshExchangeGroup();
			RefreshCollectionGroup();
			yield return Constant.WaitForEndOfFrame;
			InitRechargeItem();
			yield return Constant.WaitForEndOfFrame;
			OnNavigationChanged();
			yield return Constant.WaitForEndOfFrame;
			OnShowAgreement();
			ResetScrollContent();
			ForceRebuildLayoutImmediate(ContentLayout.GetComponent<RectTransform>());
			if (currencyItemId >= 1)
			{
				yield return DeferredScrollToCurrency();
			}
			yield return 0;
		}

		private IEnumerator DeferredToCurrencyCo()
		{
			InitRechargeItem();
			RefreshDiscountGroup();
			RefreshTimeLimitedAppearanceGroup();
			RefreshCardGroup();
			RefreshExchangeGroup();
			RefreshCollectionGroup();
			ForceRebuildLayoutImmediate(ContentLayout.GetComponent<RectTransform>());
			ScrollToCurrencyArea(false, delegate
			{
				SetNavigationBar(NavigationType.Currency, NavigationBarState.Highlight);
			});
			yield return Constant.WaitForEndOfFrame;
			OnNavigationChanged();
			OnShowAgreement();
		}

		private void InitRechargeItem()
		{
			CurrencyItems.SetActive(true);
			for (int i = 0; i < RechargeItems.Length; i++)
			{
				UIRechargeItem rechargeItem = RechargeItems[i];
				RechargeItems[i].firstRecharge = !_generalShop.ContainsFirstRecharge(rechargeItem.ID);
				// REVIVAL: no real money: the crystal packs (Cfg_Recharge, 1.99-99.99 USD) are not sold
				rechargeItem.gameObject.SetActive(false);
			}
			NewCurrencyObj.SetActive(false);
			RevivalCloseRechargeGap();
		}

		// REVIVAL: the "Resources" row is laid out by hand (OtherGroup | RechargeGroup | CoinsGroup): with the crystal packs
		// gone, CoinsGroup moves into RechargeGroup's place and the row shrinks by the same amount, so the layout closes up.
		private bool _revivalGapClosed;

		private void RevivalCloseRechargeGap()
		{
			if (_revivalGapClosed || CurrencyItems == null)
			{
				return;
			}
			RectTransform row = CurrencyItems.transform as RectTransform;
			RectTransform recharge = CurrencyItems.transform.Find("RechargeGroup") as RectTransform;
			RectTransform coins = CurrencyItems.transform.Find("CoinsGroup") as RectTransform;
			if (row == null || recharge == null || coins == null)
			{
				return;
			}
			float shift = coins.anchoredPosition.x - recharge.anchoredPosition.x;
			if (shift <= 0f)
			{
				return;
			}
			coins.anchoredPosition = new Vector2(coins.anchoredPosition.x - shift, coins.anchoredPosition.y);
			recharge.sizeDelta = new Vector2(0f, recharge.sizeDelta.y);
			row.sizeDelta = new Vector2(row.sizeDelta.x - shift, row.sizeDelta.y);
			_revivalGapClosed = true;
		}

		private RectTransform GetAreaTrans(NavigationType navigationType)
		{
			if (NavigationAreas == null || NavigationAreas.Length < 5)
			{
				return null;
			}
			return NavigationAreas[(int)navigationType];
		}

		private void SetAreaActive(NavigationType navigationType, bool active = true)
		{
			RectTransform areaTrans = GetAreaTrans(navigationType);
			if (areaTrans != null && areaTrans.gameObject.activeSelf != active)
			{
				areaTrans.gameObject.SetActive(active);
			}
		}

		private void SetUniqueTagActive(bool active)
		{
			if (UniqueTags != null && UniqueTags.Length != 0)
			{
				Array.ForEach(UniqueTags, delegate(GameObject obj)
				{
					obj.SetActive(active);
				});
			}
		}

		private void SetFreeTag(bool free)
		{
			if (FreeTags != null && FreeTags.Length != 0)
			{
				Array.ForEach(FreeTags, delegate(GameObject obj)
				{
					obj.SetActive(free);
				});
			}
		}

		private void SetNavigationBar(NavigationType type, NavigationBarState barState)
		{
			if (NavigationBars == null || NavigationBars.Length < 5 || NavigationLabels == null || NavigationLabels.Length < 5)
			{
				return;
			}
			switch (barState)
			{
			case NavigationBarState.Disabled:
				NavigationBars[(int)type].SetActive(false);
				break;
			case NavigationBarState.Highlight:
				NavigationBars[(int)type].SetActive(true);
				NavigationHighlights[(int)type].SetActive(true);
				NavigationLabels[(int)type].color = HighlightColor;
				NavigationLabels[(int)type].fontSize = HighlightFontSize;
				break;
			case NavigationBarState.Normal:
				NavigationBars[(int)type].SetActive(true);
				NavigationHighlights[(int)type].SetActive(false);
				NavigationLabels[(int)type].color = NormalColor;
				NavigationLabels[(int)type].fontSize = NormalFontSize;
				break;
			}
		}

		private void OnNavigationBarNewTagChanged()
		{
			bool discountNew = (_discountItemList != null && _discountItemList.Exists((UIGeneralShopDiscountItem s) => s != null && s.gameObject.activeSelf && s.IsNew)) || (_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
			SetNavigationBarNewTag(NavigationType.Discount, discountNew);
			bool freeCard = _generalShop != null && _generalShop.ExistsFreeCard();
			SetNavigationBarFreeTag(freeCard);
			bool cardNew = _cardItemList != null && _cardItemList.Exists((UIShopCardItem s) => s != null && s.gameObject.activeSelf && s.IsNew);
			SetNavigationBarUniqueTagActive(cardNew | freeCard);
			// PORT?: the original evaluates this Exists and discards the result; the Exchange tag follows NewExchangeObj.
			bool exchangeNew = _exchangeItemList != null && _exchangeItemList.Exists((UIShopExchangeItem s) => s != null && s.gameObject.activeSelf && s.IsNew);
			SetNavigationBarNewTag(NavigationType.Exchange, NewExchangeObj != null && NewExchangeObj.activeSelf);
			SetNavigationBarNewTag(NavigationType.Collection, NewCollectObj != null && NewCollectObj.activeSelf);
		}

		private void SetNavigationBarUniqueTagActive(bool active)
		{
			if (NavigationBarTag != null && NavigationBarTag.activeSelf != active)
			{
				NavigationBarTag.SetActive(active);
			}
		}

		private void SetNavigationBarFreeTag(bool free)
		{
			if (!(NavigationBarFreeTag == null) && NavigationBarFreeTag.activeSelf != free)
			{
				NavigationBarFreeTag.SetActive(free);
			}
		}

		private void SetNavigationBarNewTag(NavigationType type, bool isNew)
		{
			if (NavigationBarNewTags != null && NavigationBarNewTags.Length >= 5)
			{
				GameObject gameObject = NavigationBarNewTags[(int)type];
				if (gameObject.activeSelf != isNew)
				{
					gameObject.SetActive(isNew);
				}
			}
		}

		private void SetNavigationBarHighlight(NavigationType navigationType)
		{
			ResetNavigationBars(false);
			SetNavigationBar(navigationType, NavigationBarState.Highlight);
		}

		private void ResetNavigationBars(bool includeUnActive = true)
		{
			if (NavigationBars == null || NavigationBars.Length < 5)
			{
				return;
			}
			for (int i = 0; i < NavigationBars.Length; i++)
			{
				if (includeUnActive || NavigationBars[i].gameObject.activeSelf)
				{
					SetNavigationBar((NavigationType)i, NavigationBarState.Normal);
				}
			}
			Array.ForEach(NavigationHighlights, delegate(GameObject obj)
			{
				obj.SetActive(false);
			});
		}

		private void OnCurrencyNotEnoughEvent(int itemId)
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI((itemId == 120600) ? "common_go_to_buy_coins" : "common_go_to_recharge"), delegate
			{
				ScrollToCurrencyArea(true, delegate
				{
					ResetNavigationBars(false);
					SetNavigationBar(NavigationType.Currency, NavigationBarState.Highlight);
				});
			}, null, null, "");
		}

		private void ScrollToCurrencyArea(bool animated = true, Action callback = null)
		{
			if (!(ScrollRectEx == null))
			{
				ScrollRectEx.StopMovement();
				RectTransform content = ScrollRectEx.content;
				DOTween.Kill(SCROLL_TO_AREA_ANIM_ID, false);
				float width = NavigationAreas[4].rect.width;
				float width2 = content.rect.width;
				content.DOAnchorPosX(Mathf.Min(width - width2, 0f), animated ? 0.4f : 0f, false).SetEase(Ease.OutQuad).OnComplete(delegate
				{
					if (callback != null)
					{
						callback();
					}
				})
					.SetId(SCROLL_TO_AREA_ANIM_ID);
			}
		}

		private void ScrollToArea(RectTransform rectTrans, bool animated = true, Action callback = null)
		{
			if (!(ScrollRectEx == null) && !(rectTrans == null))
			{
				ScrollRectEx.StopMovement();
				RectTransform content = ScrollRectEx.content;
				DOTween.Kill(SCROLL_TO_AREA_ANIM_ID, false);
				content.DOAnchorPosX(0f - rectTrans.anchoredPosition.x, animated ? 0.4f : 0f, false).SetEase(Ease.OutQuad).OnComplete(delegate
				{
					if (callback != null)
					{
						callback();
					}
				})
					.SetId(SCROLL_TO_AREA_ANIM_ID);
			}
		}

		private void OnNavigationChanged()
		{
			if (ScrollRectEx == null)
			{
				return;
			}
			NavigationBar.SetActive(true);
			float x = ScrollRectEx.content.anchoredPosition.x;
			if (NavigationAreas == null || NavigationAreas.Length < 5)
			{
				return;
			}
			float num = Mathf.Abs(x + NavigationAreas[4].anchoredPosition.x);
			int type = 4;
			for (int i = 0; i < 4; i++)
			{
				RectTransform rectTransform = NavigationAreas[i];
				if (rectTransform.gameObject.activeSelf)
				{
					float num2 = Mathf.Abs(x + rectTransform.anchoredPosition.x);
					if (num2 < num)
					{
						num = num2;
						type = i;
					}
				}
			}
			ResetNavigationBars(false);
			SetNavigationBar((NavigationType)type, NavigationBarState.Highlight);
		}

		private void OnShowAgreement()
		{
			SetGameObjectActive(AgreementObj, false);
		}

		private void SetGameObjectActive(GameObject obj, bool show)
		{
			if (obj != null && obj.activeSelf != show)
			{
				obj.SetActive(show);
			}
		}

		private void ResetScrollContent()
		{
			ScrollRectEx.content.DOAnchorPosX(0f, 0f, false);
		}

		private IEnumerator DeferredScrollToCurrency()
		{
			yield return new WaitForEndOfFrame();
			ScrollToCurrencyArea(false, delegate
			{
				SetNavigationBar(NavigationType.Currency, NavigationBarState.Highlight);
			});
		}

		private void OnBeginDrag()
		{
			_scrollStopped = false;
		}

		private void OnScrollValueChanged(Vector2 vector2)
		{
			if (!ScrollRectEx.dragging && !_scrollStopped)
			{
				OnNavigationChanged();
				if (Mathf.Abs(ScrollRectEx.velocity.x) < SCROLL_VELOCITY_THRESHOLD)
				{
					_scrollStopped = true;
					OnNavigationBarNewTagChanged();
				}
			}
		}

		private void RefreshDiscountGroup()
		{
			if (_generalShop == null)
			{
				return;
			}
			GiftGroup.SetActive(true);
			ShopModel.DiscountItem freeItem = _generalShop.FreeItem;
			if (UIShopGiftItem != null)
			{
				UIShopGiftItem.discount = freeItem;
				UIShopGiftItem.gameObject.SetActive(freeItem != null && !freeItem.SellOut);
			}
			CancelInvoke("RefreshDiscountCountDown");
			if (_generalShop == null || !_generalShop.DiscountExpired)
			{
				InvokeRepeating("RefreshDiscountCountDown", COUNT_DOWN_REFRESH_INTERVAL, COUNT_DOWN_REFRESH_INTERVAL);
			}
			int offset = (freeItem != null) ? 1 : 0;
			int count = Mathf.Max(0, _generalShop.DiscountItems.Count - offset);
			if (DiscountGroup != null)
			{
				DiscountGroup.gameObject.SetActive(count > 0);
				if (_discountItemList.Count < count)
				{
					for (int num = count - _discountItemList.Count; num > 0; num--)
					{
						GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(DISCOUNT_ITEM_PATH), DiscountGroup, false);
						if (gameObject != null)
						{
							UIGeneralShopDiscountItem component = gameObject.GetComponent<UIGeneralShopDiscountItem>();
							component.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
							_discountItemList.Add(component);
						}
					}
				}
				for (int i = 0; i < _discountItemList.Count; i++)
				{
					_discountItemList[i].discount = (i < count) ? _generalShop.DiscountItems[offset + i] : null;
					_discountItemList[i].gameObject.SetActive(i < count);
				}
				ForceRebuildLayoutImmediate(DiscountGroup);
			}
			bool exists = _generalShop.Exists(ShopModel.ShopType.Discount);
			SetAreaActive(NavigationType.Discount, exists);
			SetNavigationBar(NavigationType.Discount, exists ? NavigationBarState.Normal : NavigationBarState.Disabled);
			SetNavigationBarNewTag(NavigationType.Discount, _discountItemList != null && _discountItemList.Exists((UIGeneralShopDiscountItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
			ForceRebuildLayoutImmediate(ContentLayout.GetComponent<RectTransform>());
		}

		private void UpdateDiscountItem(int shopId)
		{
			if (shopId < 1 || _generalShop == null)
			{
				return;
			}
			ShopModel.DiscountItem discountItem = _generalShop.DiscountItems.Find((ShopModel.DiscountItem s) => s.ID == shopId);
			if (UIShopGiftItem != null && UIShopGiftItem.discount != null && UIShopGiftItem.discount.ID == shopId)
			{
				UIShopGiftItem.discount = discountItem;
				UIShopGiftItem.gameObject.SetActive(false);
			}
			if (_discountItemList != null)
			{
				UIGeneralShopDiscountItem uIGeneralShopDiscountItem = _discountItemList.Find((UIGeneralShopDiscountItem s) => s != null && s.discount != null && s.discount.ID == shopId);
				if (uIGeneralShopDiscountItem != null)
				{
					uIGeneralShopDiscountItem.discount = discountItem;
					uIGeneralShopDiscountItem.gameObject.SetActive(discountItem != null && !discountItem.SellOut && !discountItem.Invalid);
				}
			}
			bool exists = _generalShop.Exists(ShopModel.ShopType.Discount);
			SetAreaActive(NavigationType.Discount, exists);
			SetNavigationBar(NavigationType.Discount, exists ? NavigationBarState.Normal : NavigationBarState.Disabled);
			SetNavigationBarNewTag(NavigationType.Discount, _discountItemList != null && _discountItemList.Exists((UIGeneralShopDiscountItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
			if (!exists)
			{
				OnNavigationChanged();
			}
			ForceRebuildLayoutImmediate(ContentLayout.GetComponent<RectTransform>());
		}

		private void RefreshDiscountCountDown()
		{
			if (_generalShop == null || _generalShop.DiscountExpired)
			{
				CancelInvoke("RefreshDiscountCountDown");
				RequestToRefresh();
			}
			else
			{
				_discountItemList.ForEach(delegate(UIGeneralShopDiscountItem s)
				{
					s.DoCountDown();
				});
			}
		}

		private void RefreshTimeLimitedAppearanceGroup()
		{
			CancelInvoke("RefreshTimeLimitedAppearanceCountDown");
			bool expired = SetTimeLimitedAppearanceCountDownTxt((_generalShop != null) ? _generalShop.TimeLimitedNextFreshTime : 0);
			if (_generalShop == null)
			{
				NewTimeLimitedAppearanceObj.SetActive(false);
				SetNavigationBarNewTag(NavigationType.Collection, false);
				return;
			}
			if (!expired)
			{
				InvokeRepeating("RefreshTimeLimitedAppearanceCountDown", COUNT_DOWN_REFRESH_INTERVAL, COUNT_DOWN_REFRESH_INTERVAL);
			}
			TimeLimitedAppearanceGroup.SetActive(_generalShop.Exists(ShopModel.ShopType.TimeLimitedAppearance));
			if (_timeLimitedAppearanceItemList.Count < _generalShop.TimeLimitedAppearanceItems.Count)
			{
				for (int num = _generalShop.TimeLimitedAppearanceItems.Count - _timeLimitedAppearanceItemList.Count; num > 0; num--)
				{
					GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(COLLECTING_ITEM_PATH), TimeLimitedAppearanceTrans, false);
					if (gameObject != null)
					{
						UIShopCollectingItem component = gameObject.GetComponent<UIShopCollectingItem>();
						component.Type = ShopModel.ShopType.TimeLimitedAppearance;
						component.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
						component.OnBuyConfirmedEvent = OnBuyTimeLimitedAppearanceItemConfirmedEvent;
						_timeLimitedAppearanceItemList.Add(component);
					}
				}
			}
			for (int i = 0; i < _timeLimitedAppearanceItemList.Count; i++)
			{
				ShopModel.CollectingItem collectingItem = (i < _generalShop.TimeLimitedAppearanceItems.Count) ? _generalShop.TimeLimitedAppearanceItems[i] : null;
				_timeLimitedAppearanceItemList[i].Item = collectingItem;
				_timeLimitedAppearanceItemList[i].gameObject.SetActive(collectingItem != null && !collectingItem.Sellout && !collectingItem.OwnItem);
			}
			bool show = _generalShop.Exists(ShopModel.ShopType.TimeLimitedAppearance) || _generalShop.Exists(ShopModel.ShopType.Collection);
			SetAreaActive(NavigationType.Collection, show);
			SetNavigationBar(NavigationType.Collection, show ? NavigationBarState.Normal : NavigationBarState.Disabled);
			NewTimeLimitedAppearanceObj.SetActive(_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
			SetNavigationBarNewTag(NavigationType.Collection, (_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)) || (_collectingItemList != null && _collectingItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)));
			ForceRebuildLayoutImmediate(GetAreaTrans(NavigationType.Collection));
		}

		private void RefreshTimeLimitedAppearanceCountDown()
		{
			if (_generalShop == null || _generalShop.TimeLimitedAppearanceExpired)
			{
				CancelInvoke("RefreshTimeLimitedAppearanceCountDown");
			}
			else
			{
				SetTimeLimitedAppearanceCountDownTxt(_generalShop.TimeLimitedNextFreshTime);
			}
		}

		private bool SetTimeLimitedAppearanceCountDownTxt(long endTime)
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (TimeLimitedAppearanceRefreshCountDownTxt == null)
			{
				return true;
			}
			bool result = endTime < 1 || !TimeTools.Convert(endTime, out days, out hours, out minutes);
			TimeLimitedAppearanceRefreshCountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_7"), days, hours);
			return result;
		}

		private void RefreshCardGroup()
		{
			CardGroup.SetActive(true);
			CancelInvoke("RefreshCountDown");
			bool expired = SetCountDownTxt((_generalShop != null) ? _generalShop.NextFreshTime : 0);
			if (_generalShop == null)
			{
				SetUniqueTagActive(false);
				return;
			}
			if (!expired)
			{
				InvokeRepeating("RefreshCountDown", COUNT_DOWN_REFRESH_INTERVAL, COUNT_DOWN_REFRESH_INTERVAL);
			}
			if (_cardItemList.Count < _generalShop.CardItems.Count)
			{
				for (int num = _generalShop.CardItems.Count - _cardItemList.Count; num > 0; num--)
				{
					GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(CARD_ITEM_PATH), CardGrid, false);
					if (gameObject != null)
					{
						UIShopCardItem component = gameObject.GetComponent<UIShopCardItem>();
						component.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
						_cardItemList.Add(component);
					}
				}
			}
			for (int i = 0; i < _cardItemList.Count; i++)
			{
				int count = _generalShop.CardItems.Count;
				UIShopCardItem uIShopCardItem = _cardItemList[i];
				uIShopCardItem.Item = (i < count) ? _generalShop.CardItems[i] : null;
				_cardItemList[i].gameObject.SetActive(i < count);
			}
			bool exists = _generalShop.Exists(ShopModel.ShopType.Card);
			SetAreaActive(NavigationType.Card, exists);
			SetNavigationBar(NavigationType.Card, exists ? NavigationBarState.Normal : NavigationBarState.Disabled);
			bool freeCard = _generalShop.ExistsFreeCard();
			SetFreeTag(freeCard);
			SetUniqueTagActive((_cardItemList != null && _cardItemList.Exists((UIShopCardItem s) => s != null && s.gameObject.activeSelf && s.IsNew)) | freeCard);
			ForceRebuildLayoutImmediate(GetAreaTrans(NavigationType.Card));
		}

		private void RefreshCountDown()
		{
			if (_generalShop == null || _generalShop.CardExpired)
			{
				CancelInvoke("RefreshCountDown");
			}
			else
			{
				SetCountDownTxt(_generalShop.NextFreshTime);
			}
		}

		private bool SetCountDownTxt(long endTime)
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (CardRefreshCountDownTxt == null)
			{
				return true;
			}
			bool result = endTime < 1 || !TimeTools.Convert(endTime, out days, out hours, out minutes);
			CardRefreshCountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_3"), hours, minutes);
			return result;
		}

		private void RefreshExchangeGroup()
		{
			CancelInvoke("RefreshExchangeCountDown");
			bool expired = SetExchangeCountDownTxt((_generalShop != null) ? _generalShop.ExchangeNextFreshTime : 0);
			if (_generalShop == null)
			{
				NewExchangeObj.SetActive(false);
				SetNavigationBarNewTag(NavigationType.Exchange, false);
				return;
			}
			if (!expired)
			{
				InvokeRepeating("RefreshExchangeCountDown", COUNT_DOWN_REFRESH_INTERVAL, COUNT_DOWN_REFRESH_INTERVAL);
			}
			if (_exchangeItemList.Count < _generalShop.ExchangeItems.Count)
			{
				for (int num = _generalShop.ExchangeItems.Count - _exchangeItemList.Count; num > 0; num--)
				{
					GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(EXCHANGE_ITEM_PATH), ExchangeGrid, false);
					if (gameObject != null)
					{
						UIShopExchangeItem component = gameObject.GetComponent<UIShopExchangeItem>();
						component.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
						_exchangeItemList.Add(component);
					}
				}
			}
			for (int i = 0; i < _exchangeItemList.Count; i++)
			{
				int count = _generalShop.ExchangeItems.Count;
				UIShopExchangeItem uIShopExchangeItem = _exchangeItemList[i];
				uIShopExchangeItem.Item = (i < count) ? _generalShop.ExchangeItems[i] : null;
				_exchangeItemList[i].gameObject.SetActive(i < count);
			}
			bool exists = _generalShop.Exists(ShopModel.ShopType.Exchange);
			SetAreaActive(NavigationType.Exchange, exists);
			SetNavigationBar(NavigationType.Exchange, exists ? NavigationBarState.Normal : NavigationBarState.Disabled);
			bool isNew = _exchangeItemList != null && _exchangeItemList.Exists((UIShopExchangeItem s) => s != null && s.gameObject.activeSelf && s.IsNew);
			NewExchangeObj.SetActive(isNew);
			SetNavigationBarNewTag(NavigationType.Exchange, isNew);
			ForceRebuildLayoutImmediate(GetAreaTrans(NavigationType.Exchange));
		}

		private void RefreshExchangeCountDown()
		{
			if (_generalShop == null || _generalShop.ExchangeExpired)
			{
				CancelInvoke("RefreshExchangeCountDown");
			}
			else
			{
				SetExchangeCountDownTxt(_generalShop.ExchangeNextFreshTime);
			}
		}

		private bool SetExchangeCountDownTxt(long endTime)
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (ExchangeRefreshCountDownTxt == null)
			{
				return true;
			}
			bool result = endTime < 1 || !TimeTools.Convert(endTime, out days, out hours, out minutes);
			ExchangeRefreshCountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_7"), days, hours);
			return result;
		}

		private void RefreshCollectionGroup()
		{
			CancelInvoke("CollectionRefreshCountDown");
			bool expired = SetCollectionCountDownTxt((_generalShop != null) ? _generalShop.CollectionNextFreshTime : 0);
			if (_generalShop == null)
			{
				NewCollectObj.SetActive(false);
				SetNavigationBarNewTag(NavigationType.Collection, false);
				return;
			}
			if (!expired)
			{
				InvokeRepeating("CollectionRefreshCountDown", COUNT_DOWN_REFRESH_INTERVAL, COUNT_DOWN_REFRESH_INTERVAL);
			}
			CollectionGroup.SetActive(_generalShop.Exists(ShopModel.ShopType.Collection));
			if (_collectingItemList.Count < _generalShop.CollectingItems.Count)
			{
				for (int num = _generalShop.CollectingItems.Count - _collectingItemList.Count; num > 0; num--)
				{
					GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(COLLECTING_ITEM_PATH), CollectionTrans, false);
					if (gameObject != null)
					{
						UIShopCollectingItem component = gameObject.GetComponent<UIShopCollectingItem>();
						component.Type = ShopModel.ShopType.Collection;
						component.CurrencyNotEnoughEvent = OnCurrencyNotEnoughEvent;
						component.OnBuyConfirmedEvent = OnBuyCollectionItemConfirmedEvent;
						_collectingItemList.Add(component);
					}
				}
			}
			for (int i = 0; i < _collectingItemList.Count; i++)
			{
				ShopModel.CollectingItem collectingItem = (i < _generalShop.CollectingItems.Count) ? _generalShop.CollectingItems[i] : null;
				_collectingItemList[i].Item = collectingItem;
				_collectingItemList[i].gameObject.SetActive(collectingItem != null && !collectingItem.Sellout);
			}
			bool show = _generalShop.Exists(ShopModel.ShopType.TimeLimitedAppearance) || _generalShop.Exists(ShopModel.ShopType.Collection);
			SetAreaActive(NavigationType.Collection, show);
			SetNavigationBar(NavigationType.Collection, show ? NavigationBarState.Normal : NavigationBarState.Disabled);
			NewCollectObj.SetActive(_collectingItemList != null && _collectingItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
			SetNavigationBarNewTag(NavigationType.Collection, (_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)) || (_collectingItemList != null && _collectingItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)));
			ForceRebuildLayoutImmediate(GetAreaTrans(NavigationType.Collection));
		}

		private void CollectionRefreshCountDown()
		{
			if (_generalShop == null || _generalShop.CollectionExpired)
			{
				CancelInvoke("CollectionRefreshCountDown");
			}
			else
			{
				SetCollectionCountDownTxt(_generalShop.CollectionNextFreshTime);
			}
		}

		private bool SetCollectionCountDownTxt(long endTime)
		{
			int days = 0;
			int hours = 0;
			int minutes = 0;
			if (CollectionRefreshCountDownTxt == null)
			{
				return true;
			}
			bool result = endTime < 1 || !TimeTools.Convert(endTime, out days, out hours, out minutes);
			CollectionRefreshCountDownTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_3"), hours, minutes);
			return result;
		}

		private void RequestToRefresh()
		{
			Singleton<ShopController>.Ref().OnReq1741(null);
		}

		private void ForceRebuildLayoutImmediate(RectTransform rectTrans)
		{
			if (!(rectTrans == null))
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTrans);
			}
		}

		private void ForceRebuildCollectGroup()
		{
			if (_collectingItemList.Exists((UIShopCollectingItem s) => s.Item != null && !s.Item.Sellout && !s.gameObject.activeSelf))
			{
				RefreshCollectionGroup();
			}
		}

		public void OnNavigationTo(int type)
		{
			_scrollStopped = true;
			ResetNavigationBars(false);
			SetNavigationBar((NavigationType)type, NavigationBarState.Highlight);
			if (type == 4)
			{
				ScrollToCurrencyArea(true, null);
				return;
			}
			RectTransform areaTrans = GetAreaTrans((NavigationType)type);
			if (areaTrans != null)
			{
				ScrollToArea(areaTrans, true, null);
			}
		}

		public void OnClickAgreement(int index)
		{
			string key = string.Format("UI_Shop_AgreementTips0{0}", index + 1);
			string key2 = string.Format("UI_Shop_AgreementTips0{0}", index + 3);
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI(key), LanguageMgr.LanguageUI(key2), null, "", TextAnchor.UpperLeft);
		}

		public void OnPurchaseBattlePassClicked()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), LanguageMgr.LanguageUI("UI_Lobby_General_Shop_Prefab_24"), LanguageMgr.LanguageUI("system_11"), delegate
			{
				Singleton<ActiveTaskController>.Ref().ShowBattlePassBuyToast();
				Singleton<PlayerController>.Ref().OnReq1618(213, null);
			}, null, null, "");
		}

		private void OnBuyCollectionItemConfirmedEvent(int id)
		{
			Singleton<ShopController>.Ref().OnReq1742(id, 0, Constant.EnumAnimType.None, null);
		}

		private void OnBuyTimeLimitedAppearanceItemConfirmedEvent(int id)
		{
			Singleton<ShopController>.Ref().OnReq1715(id, null);
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			RequestToRefresh();
		}

		[EventMethod("ShopController.RefreshGeneralShopEvent")]
		private void OnRefreshEvent(params object[] param)
		{
			ResetScrollContent();
			if (_generalShop != null)
			{
				RefreshUIAsync();
			}
		}

		[EventMethod("ShopController.UpdateShopItemEvent")]
		private void OnUpdateShopItemEvent(params object[] param)
		{
			if (param != null && param.Length >= 2 && (ShopModel.Type)param[0] == ShopModel.Type.Discount)
			{
				UpdateDiscountItem((int)param[1]);
			}
		}

		[EventMethod("ShopController.RechargeSuccessEvent")]
		private void OnRechargeSuccessEvent(params object[] param)
		{
			int num = (param != null && param.Length != 0) ? ((int)param[0]) : 0;
			if (RechargeItems != null && num >= 1 && RechargeItems.Length != 0 && num <= RechargeItems.Length)
			{
				UIRechargeItem uIRechargeItem = RechargeItems[num - 1];
				if (uIRechargeItem != null)
				{
					uIRechargeItem.firstRecharge = false;
				}
			}
		}

		[EventMethod("ShopController.BuyCollectItemSuccessEvent")]
		private void OnCollectItemSuccessEvent(params object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			int id = (int)param[0];
			int buyCount = (int)param[1];
			if (_cardItemList != null && _cardItemList.Count >= 1)
			{
				UIShopCardItem uIShopCardItem = _cardItemList.Find((UIShopCardItem s) => s.Item != null && s.Item.Id == id);
				if (uIShopCardItem != null)
				{
					uIShopCardItem.OnBuySucceeded();
					if (uIShopCardItem.Item.Price == 0)
					{
						SetFreeTag(false);
					}
					SetUniqueTagActive(_cardItemList != null && _cardItemList.Exists((UIShopCardItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
				}
			}
			if (_collectingItemList != null && _collectingItemList.Count >= 1)
			{
				UIShopCollectingItem uIShopCollectingItem = _collectingItemList.Find((UIShopCollectingItem s) => s.Item != null && s.Item.Id == id);
				if (uIShopCollectingItem != null)
				{
					uIShopCollectingItem.gameObject.SetActive(false);
					CollectionGroup.SetActive(_generalShop != null && _generalShop.Exists(ShopModel.ShopType.Collection));
					bool show = _generalShop != null && (_generalShop.Exists(ShopModel.ShopType.TimeLimitedAppearance) || _generalShop.Exists(ShopModel.ShopType.Collection));
					SetAreaActive(NavigationType.Collection, show);
					SetNavigationBar(NavigationType.Collection, show ? NavigationBarState.Normal : NavigationBarState.Disabled);
					NewCollectObj.SetActive(_collectingItemList != null && _collectingItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
					SetNavigationBarNewTag(NavigationType.Collection, (_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)) || (_collectingItemList != null && _collectingItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)));
					OnNavigationChanged();
					ForceRebuildLayoutImmediate(ContentLayout.GetComponent<RectTransform>());
				}
			}
			if (_exchangeItemList != null && _exchangeItemList.Count >= 1)
			{
				UIShopExchangeItem uIShopExchangeItem = _exchangeItemList.Find((UIShopExchangeItem s) => s.Item != null && s.Item.Id == id);
				if (uIShopExchangeItem != null)
				{
					uIShopExchangeItem.OnBuySucceeded(buyCount);
				}
			}
		}

		[EventMethod("ShopController.DrawCardEvent")]
		private void OnDrawCardEvent(params object[] param)
		{
			int shopId = (int)param[0];
			RepeatedField<AwardResult> repeatedField = param[1] as RepeatedField<AwardResult>;
			if (repeatedField != null && repeatedField.Count >= 1)
			{
				AwardController.ShowDrawCardsLayer(repeatedField, true, true, null);
				UpdateDiscountItem(shopId);
			}
		}

		[EventMethod("PlayerController.RefreshPlayerAppearance")]
		private void OnRefreshPlayerInfo(params object[] param)
		{
		}

		[EventMethod("ShopController.BuyMiniDrawBoxSuccessEvent")]
		private void OnBuyMiniDrawBoxEvent(params object[] param)
		{
			if (param != null && param.Length != 0)
			{
				PlayerHeroVoice((VoiceModel.ConditionType)param[0]);
			}
		}

		[EventMethod("ShopController.BuyTimeLimitedAppearanceSuccessEvent")]
		private void OnBuyTimeLimitedAppearanceSuccessEvent(params object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			int id = (int)param[0];
			if (_timeLimitedAppearanceItemList == null || _timeLimitedAppearanceItemList.Count < 1)
			{
				return;
			}
			UIShopCollectingItem uIShopCollectingItem = _timeLimitedAppearanceItemList.Find((UIShopCollectingItem s) => s.Item != null && s.Item.Id == id);
			if (uIShopCollectingItem != null)
			{
				uIShopCollectingItem.gameObject.SetActive(false);
				bool exists = _generalShop != null && _generalShop.Exists(ShopModel.ShopType.TimeLimitedAppearance);
				TimeLimitedAppearanceGroup.SetActive(exists);
				bool show = _generalShop != null && (_generalShop.Exists(ShopModel.ShopType.TimeLimitedAppearance) || _generalShop.Exists(ShopModel.ShopType.Collection));
				SetAreaActive(NavigationType.Collection, show);
				SetNavigationBar(NavigationType.Collection, show ? NavigationBarState.Normal : NavigationBarState.Disabled);
				NewTimeLimitedAppearanceObj.SetActive(_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew));
				SetNavigationBarNewTag(NavigationType.Collection, (_timeLimitedAppearanceItemList != null && _timeLimitedAppearanceItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)) || (_collectingItemList != null && _collectingItemList.Exists((UIShopCollectingItem s) => s != null && s.gameObject.activeSelf && s.IsNew)));
				if (!show)
				{
					OnNavigationChanged();
				}
				ForceRebuildLayoutImmediate(ContentLayout.GetComponent<RectTransform>());
			}
		}
	}
}
