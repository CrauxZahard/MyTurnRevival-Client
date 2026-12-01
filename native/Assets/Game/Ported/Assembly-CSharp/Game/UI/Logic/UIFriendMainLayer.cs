// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendMainLayer). All methods ported (incl. closures).
using System;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Tools;
using Game.UI.UIMgr;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendMainLayer : UITabBarsLayer
	{
		public enum TabType
		{
			Moments = 0,
			Friends = 1
		}

		public RedPointStatic[] redPoints;

		public Text TxtFriendInfo;

		protected override string TopBarTitle
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_7");
			}
		}

		private void RefreshFriendInfo()
		{
			if (!(TxtFriendInfo == null))
			{
				int onlineFriendNum = Singleton<FriendModel>.Ref().GetOnlineFriendNum();
				int allFriendNum = Singleton<FriendModel>.Ref().GetAllFriendNum();
				TxtFriendInfo.text = string.Format("<color=#FFB26E>{0}</color><color=#D6885A>/{1}</color>", onlineFriendNum, allFriendNum);
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			OnFriendRedPointRefreshEvent(Array.Empty<object>());
			RefreshFriendInfo();
		}

		protected override bool OnViewWillDismiss()
		{
			if (_curTabIndex != 0)
			{
				return false;
			}
			if (Singleton<MomentModel>.Ref().FightingOneDuel.TimeTicks < 1)
			{
				return false;
			}
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Moments_Prefab_26"), LanguageMgr.LanguageUI("system_11"), delegate
			{
				Singleton<FriendController>.Ref().CancelMomentsFighting();
				_topBars.PopView();
			}, null, null, "");
			return true;
		}

		public override IUIView InitTabView(int tabIndex)
		{
			return null;
		}

		public override bool OnTabBarPreSelected(UITabEntry entry)
		{
			if (entry.TabIndex != 1 || Singleton<MomentModel>.Ref().FightingOneDuel.TimeTicks < 1)
			{
				return false;
			}
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_Moments_Prefab_26"), LanguageMgr.LanguageUI("system_11"), delegate
			{
				if (entry.Callback != null)
				{
					entry.Callback(entry);
				}
			}, null, null, "");
			return true;
		}

		protected override void OnTabSelected(UITabEntry entry)
		{
			base.OnTabSelected(entry);
			int tabIndex = entry.TabIndex;
			UIMainUITopBars.StateMask state = (tabIndex == 0) ? (UIMainUITopBars.StateMask.BtnBack | UIMainUITopBars.StateMask.CardExchangeInfo) : (UIMainUITopBars.StateMask.BtnBack | UIMainUITopBars.StateMask.AllResources);
			if (_topBars != null)
			{
				_topBars.SetState(state);
			}
			Singleton<PlayerController>.Ref().OnReq1605((tabIndex == 1) ? Constant.EnumGameModelType.Friend : Constant.EnumGameModelType.Moments, null);
		}

		[EventMethod("FriendController.FriendRedPointRefreshEvent")]
		private void OnFriendRedPointRefreshEvent(params object[] param)
		{
			if (redPoints != null)
			{
				List<FriendModel.Friend> applyList = Singleton<FriendModel>.Ref().FindByTy(FriendModel.EnumFriendType.Apply);
				int num = (applyList != null) ? applyList.Count : 0;
				redPoints[1].SetNum(num);
				redPoints[1].gameObject.SetActive(num > 0);
			}
		}

		[EventMethod("FriendController.RefreshFriendOnlineEvent")]
		private void OnRefreshFriendEvent(params object[] param)
		{
			RefreshFriendInfo();
		}
	}
}
