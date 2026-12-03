// Ported from the 2.1 arm64 build (Game.UI.Logic.UIAwardConvertOverviewLayer). All methods ported.
using System;
using System.Collections.Generic;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIAwardConvertOverviewLayer : BaseDialogLayer
	{
		public const string ConvertMsgsKey = "ConvertMsgs";

		public const string CallbackKey = "Callback";

		private const int MAX_ITEM = 5;

		public Transform FromTrans;

		public Transform ToTrans;

		private RepeatedField<ConvertMsg> _convertMsgs;

		private List<BagItem> _fromItems = new List<BagItem>();

		private List<BagItem> _toItems = new List<BagItem>();

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				RepeatedField<ConvertMsg> convertMsgs = extras.GetObject<RepeatedField<ConvertMsg>>(ConvertMsgsKey);
				_callback = extras.GetObject<Action>(CallbackKey);
				Init(convertMsgs);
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

		public void OnOKClicked()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_AwardConvert_Overview_Prefab), true);
		}

		private void InitUI()
		{
			if (_fromItems.Count > 0)
			{
				_fromItems.ForEach(delegate(BagItem item)
				{
					CreateAwardItem(item.Itemid, item.Itemnum, FromTrans, false);
				});
			}
			if (_toItems.Count > 0)
			{
				_toItems.ForEach(delegate(BagItem item)
				{
					CreateAwardItem(item.Itemid, item.Itemnum, ToTrans, true);
				});
			}
		}

		private void Init(RepeatedField<ConvertMsg> convertMsgs)
		{
			if (convertMsgs == null || convertMsgs.Count < 1)
			{
				return;
			}
			int count = 0;
			foreach (ConvertMsg convertMsg in convertMsgs)
			{
				if (count < MAX_ITEM && convertMsg.OriginAward != null && convertMsg.OriginAward.Bagitem != null)
				{
					BagItem newItem = convertMsg.OriginAward.Bagitem;
					BagItem found = _fromItems.Find((BagItem x) => x.Itemid == newItem.Itemid);
					if (found != null)
					{
						found.Itemnum = found.Itemnum + newItem.Itemnum;
					}
					else
					{
						_fromItems.Add(newItem);
						count++;
					}
				}
				if (convertMsg.ToOriginAward != null && convertMsg.ToOriginAward.Bagitem != null)
				{
					BagItem newItem2 = convertMsg.ToOriginAward.Bagitem;
					BagItem found2 = _toItems.Find((BagItem x) => x.Itemid == newItem2.Itemid);
					if (found2 != null)
					{
						found2.Itemnum = found2.Itemnum + newItem2.Itemnum;
					}
					else
					{
						_toItems.Add(newItem2);
					}
				}
			}
		}

		private bool CreateAwardItem(int itemID, int itemNum, Transform parent, bool tipsWhenClicked = false)
		{
			GameObject award = UxShareManager.CreateAward(itemID, Mathf.Abs(itemNum), parent, false, false, false);
			if (award == null)
			{
				return false;
			}
			if (tipsWhenClicked)
			{
				CommonCardItem cardItem = award.GetComponent<CommonCardItem>();
				if (cardItem != null)
				{
					cardItem.SetClickAction(OnClickAward);
				}
				CommonAwardItem awardItem = award.GetComponent<CommonAwardItem>();
				if (awardItem != null)
				{
					awardItem.SetClickAction(OnClickAward);
				}
			}
			return true;
		}

		private void OnClickAward(CommonCardItem cardItem)
		{
		}

		private void OnClickAward(CommonAwardItem awardItem)
		{
			if (awardItem != null)
			{
				awardItem.ShowItemTips();
			}
		}
	}
}
