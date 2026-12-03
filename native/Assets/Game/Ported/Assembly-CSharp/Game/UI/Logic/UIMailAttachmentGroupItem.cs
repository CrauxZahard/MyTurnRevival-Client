// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMailAttachmentGroupItem). All methods ported.
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMailAttachmentGroupItem : LoopListViewItem
	{
		public const int MAX_ITEMS_PER_GROUP = 6;

		public UIMailAttachment[] Items;

		public HorizontalLayoutGroup Layout;

		[HideInInspector]
		public bool ReceiveAwardState;

		public void Init(int startIndex, int length, in List<MailModel.Attachment> attachmentList, bool layoutImmediate = false)
		{
			for (int i = 0; i < MAX_ITEMS_PER_GROUP; i++)
			{
				Items[i].gameObject.SetActive(i < length);
				if (i < length)
				{
					Items[i].receiveAwardState = ReceiveAwardState;
					Items[i].attachment = attachmentList[startIndex + i];
				}
			}
			Layout.enabled = layoutImmediate;
			if (layoutImmediate)
			{
				UITools.ForceRebuildLayoutImmediate(Layout.GetComponent<RectTransform>());
			}
		}
	}
}
