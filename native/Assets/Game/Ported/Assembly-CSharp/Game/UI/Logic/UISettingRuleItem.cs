// Ported from the 2.1 arm64 build (Game.UI.Logic.UISettingRuleItem). All methods ported.
using Game.Controller;
using Game.Manager;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UISettingRuleItem : MonoBehaviour
	{
		public GameObject BtnOn;

		public Button BtnOff;

		public Text TextTitleOn;

		public Text TextTitleOff;

		public LoopListView ScrollView;

		public LoopListView ContentScrollView;

		private int _tapIndex;

		private string _tapName;

		private string[] _iconlist;

		private SettingsController.SettingRules _settingRules;

		private void Start()
		{
		}

		public void Init(int index, string tapName)
		{
			_tapIndex = index;
			_tapName = tapName;
			_settingRules = Singleton<SettingsController>.Ref().rules[index];
			RefreshButtonStatus();
			ShowImage();
			RefreshButtonStatus();
		}

		public void OnClickNotice()
		{
			if (!_settingRules.isSelected)
			{
				Singleton<SettingsController>.Ref().RefreshSettingRulesStatus(_tapIndex);
				ScrollView.RefreshAllShownItem();
				ShowImage();
				RefreshButtonStatus();
			}
		}

		public void ShowContentUI()
		{
			ShowImage();
			RefreshButtonStatus();
		}

		private void RefreshButtonStatus()
		{
			BtnOn.SetActive(_settingRules.isSelected);
			BtnOff.gameObject.SetActive(!_settingRules.isSelected);
			TextTitleOn.text = _tapName;
			TextTitleOff.text = _tapName;
		}

		private void ShowImage()
		{
			if (_settingRules.isSelected)
			{
				_iconlist = LanguageMgr.LanguageUI("UI_GameRule_Detail" + (_tapIndex + 1)).Split('|');
				if (_iconlist != null)
				{
					CreateListView(_iconlist.Length);
				}
			}
		}

		private void CreateListView(int num)
		{
			if (ContentScrollView != null)
			{
				ContentScrollView.ClearSnapData();
				ContentScrollView.InitListView(num, OnGetContentItemByIndex);
			}
		}

		private void RefreshList(bool resetPos = true)
		{
			if (ContentScrollView != null && _iconlist != null)
			{
				ContentScrollView.SetListItemCount(_iconlist.Length, resetPos);
				ContentScrollView.RefreshAllShownItem();
				ContentScrollView.MovePanelToItemIndex(0, 0f);
			}
		}

		private LoopListViewItem OnGetContentItemByIndex(LoopListView listView, int i)
		{
			LoopListViewItem loopListViewItem = listView.NewListViewItem("ContentItem");
			Transform transform = loopListViewItem.transform.Find("Image").transform;
			if (transform != null)
			{
				transform.GetComponent<Image>().sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(string.Format(LoadConfigMgr.GetResourceCode("SglPic_Rule"), _iconlist[i]));
			}
			return loopListViewItem;
		}
	}
}
