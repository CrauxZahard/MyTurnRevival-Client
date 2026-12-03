// Ported from the 2.1 arm64 build (Game.UI.Logic.ItemIconBig). All methods ported.
using System;
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class ItemIconBig : MonoBehaviour
	{
		public Image ImageFrameBg;

		public Image ImageIcon;

		public Text textItemNameAndNum;

		public Text textItemName;

		public Text textItemNum;

		private Action<Cfg_Item_JsonData> _clickAction;

		public Cfg_Item_JsonData ItemData;

		public void Init(int id, int Num)
		{
			Cfg_Item_JsonData value = null;
			if ((Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader).DataInFile.TryGetValue(id, out value))
			{
				ItemData = value;
				if (ImageIcon != null)
				{
					ImageIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(value.icon);
				}
				if (textItemNum != null)
				{
					textItemNum.text = string.Format("x{0}", Num);
				}
			}
			else
			{
				Debug.LogWarningFormat("ItemIcon.Init Failed! {0} is not exist in item table.", id);
			}
		}

		public void ShowAwardNum(bool flag)
		{
			if (textItemNum != null)
			{
				textItemNum.gameObject.SetActive(flag);
			}
		}

		public void HideFrameBg()
		{
			ImageFrameBg.color = Color.clear;
		}

		public void SetClickAction(Action<Cfg_Item_JsonData> click)
		{
			_clickAction = click;
		}

		public void OnClick()
		{
			if (_clickAction != null)
			{
				_clickAction(ItemData);
			}
		}
	}
}
