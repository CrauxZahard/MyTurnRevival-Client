// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardItem). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UICardItem : MonoBehaviour
	{
		public RectTransform[] Boxes;

		private Dictionary<int, CommonCardItem> _commonCardItems;

		private Dictionary<int, PlayerAvatar> _playerAvatars;

		private Dictionary<int, UICommonItemIcon> _itemIcons;

		private int _listItemLength;

		private int _maxBagItemNum;

		private CardModel _cardModel;

		private void Awake()
		{
			List<CardModel.BaseCard> value = null;
			UITools.ReceiveMessage("CardController.OnRefreshCard", OnRefreshCardEvent);
			UITools.ReceiveMessage("CollectingController.CollectionItemActivetedEvent", OnCollectionItemActivetedEvent);
			UITools.ReceiveMessage("CardController.RefreshSkinRedPoint", OnRefreshSkinRedPoint);
			UITools.ReceiveMessage("CollectingController.RefreshVoiceRedPoint", OnRefreshVoiceRedPoint);
			// PORT?: the original registers OnRefreshIllustrationRedPoint with the same string literal as the voice event
			// (the register holding 'CollectingController.RefreshVoiceRedPoint' is reused).
			UITools.ReceiveMessage("CollectingController.RefreshVoiceRedPoint", OnRefreshIllustrationRedPoint);
			_cardModel = Singleton<CardModel>.Ref();
			_listItemLength = Boxes.Length;
			_commonCardItems = new Dictionary<int, CommonCardItem>();
			_playerAvatars = new Dictionary<int, PlayerAvatar>();
			_itemIcons = new Dictionary<int, UICommonItemIcon>();
			if (_cardModel.QueryResultCards.TryGetValue("UICardMainLayerQuery", out value))
			{
				_maxBagItemNum = value.Count;
			}
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("CardController.OnRefreshCard", OnRefreshCardEvent);
			UITools.RemoveMessage("CollectingController.CollectionItemActivetedEvent", OnCollectionItemActivetedEvent);
			UITools.RemoveMessage("CardController.RefreshSkinRedPoint", OnRefreshSkinRedPoint);
			UITools.RemoveMessage("CollectingController.RefreshVoiceRedPoint", OnRefreshVoiceRedPoint);
			UITools.RemoveMessage("CollectingController.RefreshVoiceRedPoint", OnRefreshIllustrationRedPoint);
			foreach (KeyValuePair<int, CommonCardItem> commonCardItem in _commonCardItems)
			{
				if (commonCardItem.Value != null)
				{
					commonCardItem.Value.DoRecycle();
				}
			}
			_commonCardItems.Clear();
			foreach (KeyValuePair<int, PlayerAvatar> playerAvatar in _playerAvatars)
			{
				if (playerAvatar.Value != null)
				{
					playerAvatar.Value.DoRecycle();
				}
			}
			_playerAvatars.Clear();
			foreach (KeyValuePair<int, UICommonItemIcon> itemIcon in _itemIcons)
			{
				if (itemIcon.Value != null)
				{
					itemIcon.Value.DoRecycle();
				}
			}
			_itemIcons.Clear();
			Boxes = null;
		}

		public void OnUpdateItem(int index)
		{
			List<CardModel.BaseCard> value = null;
			CommonCardItem value2 = null;
			if (_cardModel.QueryResultCards.TryGetValue("UICardMainLayerQuery", out value))
			{
				_maxBagItemNum = value.Count;
			}
			int num = _listItemLength * index;
			for (int i = 0; i < _listItemLength; i++)
			{
				int num2 = num + i;
				if (!_commonCardItems.TryGetValue(i, out value2))
				{
					value2 = Boxes[i].GetComponentInChildren<CommonCardItem>(true);
				}
				if (num2 < _maxBagItemNum)
				{
					if (value2 != null && !value2.gameObject.activeSelf)
					{
						value2.gameObject.SetActive(true);
					}
					if (value2 == null)
					{
						value2 = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", Boxes[i]);
						value2.transform.localScale = Vector3.one;
						value2.transform.localPosition = Vector3.zero;
						value2.SetClickAction(OnClick);
						_commonCardItems.Add(i, value2);
					}
					// PORT?: SetAttr ignores indexKey and the original does not load it; i is the plausible argument.
					SetAttr(i, num2, value2);
				}
				else if (value2 != null && value2.gameObject.activeSelf)
				{
					value2.gameObject.SetActive(false);
				}
			}
		}

		private void SetAttr(int indexKey, int i, CommonCardItem cardIcon)
		{
			CardModel.BaseCard baseCard = _cardModel.QueryResultCards["UICardMainLayerQuery"][i];
			cardIcon.SetUnActive(!baseCard.active);
			cardIcon.Init(baseCard.id, -1, -1, -1, -1);
			cardIcon.ShowProgress(true);
			cardIcon.ShowTalentProgress(true);
			cardIcon.ShowTaskImg();
			cardIcon.IgnoreRedPoint(false);
			cardIcon.RefreshRedPoint();
		}

		private void CreateStartReward(int indexKey, CardModel.BaseCard baseCard, CommonCardItem cardIcon)
		{
			if (baseCard.ty == CardModel.CardItemType.HeroCard)
			{
				switch (baseCard.starStatus)
				{
				case CardModel.CardStarStatus.StarFull:
					RemoveOverflowReward(indexKey);
					CreateAvatar(indexKey, baseCard, cardIcon);
					return;
				case CardModel.CardStarStatus.StarOverflow:
					RemoveAvatar(indexKey);
					CreateOverflowReward(indexKey, baseCard, cardIcon);
					return;
				case CardModel.CardStarStatus.Get:
				case CardModel.CardStarStatus.None:
					break;
				default:
					return;
				}
			}
			RemoveAvatar(indexKey);
			RemoveOverflowReward(indexKey);
		}

		private void CreateAvatar(int indexKey, CardModel.BaseCard baseCard, CommonCardItem cardIcon)
		{
			PlayerAvatar value = null;
			_playerAvatars.TryGetValue(indexKey, out value);
			if (value == null)
			{
				value = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", cardIcon.transform);
				value.RemoveClick();
				value.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
				_playerAvatars.Add(indexKey, value);
			}
			if (!value.gameObject.activeSelf)
			{
				value.gameObject.SetActive(true);
			}
			value.Init((baseCard as CardModel.HeroCard).cfg.graduationAward, 0);
		}

		private void RemoveAvatar(int indexKey)
		{
			PlayerAvatar value = null;
			_playerAvatars.TryGetValue(indexKey, out value);
			if (value != null && value.gameObject.activeSelf)
			{
				value.gameObject.SetActive(false);
			}
		}

		private void CreateOverflowReward(int indexKey, CardModel.BaseCard baseCard, CommonCardItem cardIcon)
		{
			UICommonItemIcon value = null;
			_itemIcons.TryGetValue(indexKey, out value);
			if (value == null)
			{
				value = UxShareManager.CreateShareUI<UICommonItemIcon>("ItemIcon", cardIcon.transform);
				value.RemoveClick();
				RectTransform component = value.GetComponent<RectTransform>();
				component.anchorMin = new Vector2(0.5f, 0.5f);
				component.anchorMax = new Vector2(0.5f, 0.5f);
				component.anchoredPosition = Vector2.zero;
				_itemIcons.Add(indexKey, value);
			}
			if (!value.gameObject.activeSelf)
			{
				value.gameObject.SetActive(true);
			}
			value.Init(120607, 1);
			value.SetShowTips(false);
		}

		private void RemoveOverflowReward(int indexKey)
		{
			UICommonItemIcon value = null;
			_itemIcons.TryGetValue(indexKey, out value);
			if (value != null && value.gameObject.activeSelf)
			{
				value.gameObject.SetActive(false);
			}
		}

		private void OnClick(CommonCardItem commonCardItem)
		{
			Debug.LogFormat("UICard OnClick:{0}", commonCardItem.name);
			Singleton<CardController>.Ref().ShowCardDetailInfoLayer(commonCardItem.GetBaseCard());
			Singleton<PlayerController>.Ref().OnReq1618(401);
		}

		private void ResourceAnimEvent(CardModel.CardStarStatus status, Transform awardImg)
		{
			if (status == CardModel.CardStarStatus.StarOverflow)
			{
				ResourceAnimController.ResourceEvent resourceEvent = Singleton<ResourceAnimController>.Ref().CreateResourceEvent(23, awardImg.position);
				Singleton<ResourceAnimController>.Ref().AddEvent(resourceEvent, true);
			}
		}

		public static int IsNew(CardModel.BaseCard baseCard)
		{
			if (baseCard == null)
			{
				return -1;
			}
			if (IsNew(baseCard.id, RedPosType.Collection))
			{
				return 0;
			}
			if (baseCard.ty != CardModel.CardItemType.HeroCard)
			{
				return -1;
			}
			if (IsNew(baseCard.id, RedPosType.Skin) || IsNew(baseCard.id, RedPosType.Voice) || IsNew(baseCard.id, RedPosType.Picture))
			{
				return 1;
			}
			return -1;
		}

		private static bool HasNewFlashCard(int cardID)
		{
			List<int> redPosListFromType = Singleton<RedPointModel>.Ref().GetRedPosListFromType(16);
			if (redPosListFromType != null && redPosListFromType.Count >= 1)
			{
				for (int i = 0; i < redPosListFromType.Count; i++)
				{
					Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(redPosListFromType[i]);
					if (config != null)
					{
						Cfg_FlashCard_JsonData config2 = Cfg_FlashCard_JsonReader.GetConfig(config.para1);
						if (config2 != null && config2.cardId == cardID)
						{
							return true;
						}
					}
				}
			}
			return Singleton<ItemModel>.Ref().GetNewAddItemNum(ItemType.FlashCard, cardID) > 0;
		}

		private static bool IsNew(int cardID, RedPosType redPosType)
		{
			switch (redPosType)
			{
			case RedPosType.Collection:
			{
				int redPosDataTypeFromID = Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID(4, cardID);
				if (redPosDataTypeFromID == -1)
				{
					return Singleton<CardModel>.Ref().GetAddNewCard(cardID) != null;
				}
				return redPosDataTypeFromID > 0;
			}
			case RedPosType.Skin:
				if (Singleton<RedPointModel>.Ref().GetRedPossNumFromID(17, cardID) > 0)
				{
					return true;
				}
				return Singleton<RedPointModel>.Ref().GetRedPointNumFromLocal(RedPosType.Skin, cardID) > 0;
			case RedPosType.Voice:
				if (Singleton<RedPointModel>.Ref().GetRedPossNumFromID(18, cardID) > 0)
				{
					return true;
				}
				return Singleton<RedPointModel>.Ref().GetRedPointNumFromLocal(RedPosType.Voice, cardID) > 0;
			case RedPosType.Picture:
				if (Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID(19, cardID) > 0)
				{
					return true;
				}
				return Singleton<RedPointModel>.Ref().GetRedPointNumFromLocal(RedPosType.Picture, cardID) > 0;
			default:
				return false;
			}
		}

		private void RefreshRedPoint()
		{
			if (_commonCardItems == null || _commonCardItems.Count < 1)
			{
				return;
			}
			foreach (CommonCardItem value in _commonCardItems.Values)
			{
				value.RefreshRedPoint();
			}
		}

		private void OnRefreshCardEvent(params object[] param)
		{
			RefreshRedPoint();
		}

		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && (CollectingType)param[0] == CollectingType.FlashCard)
			{
				RefreshRedPoint();
			}
		}

		private void OnRefreshFlashRedPoint(params object[] param)
		{
			RefreshRedPoint();
		}

		private void OnRefreshSkinRedPoint(params object[] param)
		{
			RefreshRedPoint();
		}

		private void OnRefreshVoiceRedPoint(params object[] param)
		{
			RefreshRedPoint();
		}

		private void OnRefreshIllustrationRedPoint(params object[] param)
		{
			RefreshRedPoint();
		}
	}
}
