// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonAward). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonAward : MonoBehaviour
	{
		public delegate void OnClickAwardFunc(CommonAward award);

		[Header("UI Bind Object")]
		public RectTransform AwardObjRoot;

		public Text TextItemNum;

		public GameObject BgItemName;

		public Button ClickButton;

		public LongClickEvent LongClickEventButton;

		public object ExtraData;

		private OnClickAwardFunc m_OnClickAwardFunc;

		private RectTransform m_ObjTransform;

		private Component m_ObjRootComponent;

		private bool m_IsDefaultType;

		private ItemType m_ItemType = ItemType.Normal;

		private int m_ItemId;

		private int m_Num;

		public Component ObjRootComponent
		{
			get
			{
				return m_ObjRootComponent;
			}
		}

		public ItemType _ItemType
		{
			get
			{
				return m_ItemType;
			}
		}

		public int ItemId
		{
			get
			{
				return m_ItemId;
			}
		}

		public int Num
		{
			get
			{
				return m_Num;
			}
		}

		public void Awake()
		{
			if (ClickButton != null)
			{
				ClickButton.onClick.AddListener(OnClickBtn);
			}
			if (LongClickEventButton != null)
			{
				LongClickEventButton.onLongPress.AddListener(ShowItemDesc);
				LongClickEventButton.enabled = false;
			}
		}

		public void Init(int itemId, int num = 1, OnClickAwardFunc awardFunc = null)
		{
			Singleton<ItemModel>.Ref(); // unused in the original too
			Cfg_Item_JsonData value = null;
			Dictionary<int, Cfg_Item_JsonData> dataInFile = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile;
			if (!dataInFile.TryGetValue(itemId, out value))
			{
				return;
			}
			m_ItemType = value.GetItemType();
			if (m_ObjTransform != null)
			{
				Object.Destroy(m_ObjTransform.gameObject);
			}
			m_IsDefaultType = false;
			ItemType itemType = m_ItemType;
			if (itemType == ItemType.Hero || itemType == ItemType.Equip || itemType == ItemType.Battle)
			{
				CommonCardItem commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", AwardObjRoot);
				commonCardItem.Init(value.para1, 1, -1, -1, -1);
				m_ObjTransform = commonCardItem.transform as RectTransform;
				m_ObjRootComponent = commonCardItem;
			}
			else
			{
				ItemIconBig itemIconBig = UxShareManager.CreateShareUI<ItemIconBig>("ItemIconBig", AwardObjRoot);
				itemIconBig.Init(itemId, num);
				itemIconBig.ShowAwardNum(false);
				m_ObjTransform = itemIconBig.transform as RectTransform;
				m_ObjRootComponent = itemIconBig;
				m_IsDefaultType = true;
			}
			if (m_ObjTransform != null)
			{
				m_ObjTransform.localPosition = Vector3.zero;
			}
			m_ItemId = itemId;
			m_OnClickAwardFunc = awardFunc;
			if (ClickButton != null)
			{
				ClickButton.interactable = m_OnClickAwardFunc != null;
				if (m_ObjTransform != null)
				{
					(ClickButton.transform as RectTransform).sizeDelta = m_ObjTransform.sizeDelta;
				}
			}
			if (TextItemNum != null)
			{
				TextItemNum.text = string.Format("x{0}", num);
			}
			if (BgItemName != null)
			{
				BgItemName.SetActive(!m_IsDefaultType);
			}
		}

		public void ShowAwardName(bool flag)
		{
			if (TextItemNum != null)
			{
				TextItemNum.gameObject.SetActive(flag);
			}
		}

		private void OnClickBtn()
		{
			if (m_OnClickAwardFunc != null)
			{
				m_OnClickAwardFunc(this);
			}
		}

		public void ShowItemDesc()
		{
			switch (m_ItemType)
			{
			case ItemType.Battle:
			{
				if ((object)m_ObjRootComponent != null && (m_ObjRootComponent as CommonCardItem).GetBaseCard() is CardModel.ItemCard itemCard)
				{
					UITools.ShowItemTips(itemCard.cfg.itemName, itemCard.cfg.itemDesc, 1);
				}
				break;
			}
			case ItemType.Equip:
				UITools.ShowEquipTips((m_ObjRootComponent as CommonCardItem).GetBaseCard() as CardModel.EquipCard);
				break;
			case ItemType.Hero:
				UITools.ShowNpcTips((m_ObjRootComponent as CommonCardItem).GetBaseCard() as CardModel.HeroCard);
				break;
			default:
				if (m_ObjRootComponent is ItemIconBig itemIconBig)
				{
					UITools.ShowItemTips(itemIconBig.ItemData.itemName, itemIconBig.ItemData.itemDesc, 1);
				}
				break;
			}
		}
	}
}
