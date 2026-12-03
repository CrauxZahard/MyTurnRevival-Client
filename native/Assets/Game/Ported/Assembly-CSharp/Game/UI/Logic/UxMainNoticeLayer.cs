// Ported from the 2.1 arm64 build (Game.UI.Logic.UxMainNoticeLayer). All methods ported.
using System;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;

namespace Game.UI.Logic
{
	public class UxMainNoticeLayer : BaseDialogLayer
	{
		public const string CloseLayerKey = "CloseLayerKey";

		public LoopListView ScrollView;

		private Action _closeLayerCallback;

		private NoticeModel _noticeModel;

		private void Awake()
		{
			_noticeModel = Singleton<NoticeModel>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_closeLayerCallback = extras.GetObject("CloseLayerKey") as Action;
			}
			Singleton<NoticeController>.Ref().GetNotice(this, CreateListView);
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
			ScrollView.ClearSnapData();
			ScrollView.InitListView(_noticeModel.notices.Count, OnGetItemByIndex, null);
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int i)
		{
			LoopListViewItem loopListViewItem = listView.NewListViewItem("Item");
			loopListViewItem.GetComponent<UIMainNoticeItem>().Init(_noticeModel.notices[i]);
			return loopListViewItem;
		}
	}
}
