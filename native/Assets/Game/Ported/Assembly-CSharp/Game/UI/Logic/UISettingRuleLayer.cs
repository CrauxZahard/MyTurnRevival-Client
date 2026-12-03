// Ported from the 2.1 arm64 build (Game.UI.Logic.UISettingRuleLayer). All methods ported.
using System;
using Game.Controller;
using Game.Manager;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;

namespace Game.UI.Logic
{
	public class UISettingRuleLayer : BaseDialogLayer
	{
		public const string CloseLayerKey = "CloseLayerKey";

		public LoopListView ScrollView;

		private Action _closeLayerCallback;

		private string[] _ruleTaplist;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_closeLayerCallback = extras.GetObject(CloseLayerKey) as Action;
			}
			CreateListView();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_closeLayerCallback != null)
			{
				_closeLayerCallback();
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		private void CreateListView()
		{
			_ruleTaplist = LanguageMgr.LanguageUI("UI_Lobby_Rules").Split(new char[] { '|' });
			ScrollView.ClearSnapData();
			if (_ruleTaplist != null)
			{
				Singleton<SettingsController>.Ref().SetSettingRulesData(_ruleTaplist.Length);
				ScrollView.InitListView(_ruleTaplist.Length, OnGetItemByIndex);
			}
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int i)
		{
			LoopListViewItem item = listView.NewListViewItem("Item");
			item.GetComponent<UISettingRuleItem>().Init(i, _ruleTaplist[i]);
			return item;
		}
	}
}
