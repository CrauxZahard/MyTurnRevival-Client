// Ported from the 2.1 arm64 build (Game.UI.Logic.UISocialLayer). All methods ported (incl. ctor field initializers,
// <LoadBackgroundAsync>b__13_0, <InitHighlightBar>d__22 as a yield iterator).
using Tools;
using System.Collections;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UISocialLayer : UIGeneralTabBarsLayer
	{
		public enum TabType
		{
			Followers = 0,
			Fans = 1,
			Challengers = 2,
			Visitors = 3
		}

		public Image BackgroundImg;

		public RectTransform HighlightTrans;

		public RectTransform TabGroupLayout;

		public Color NormalColor = Color.cyan;

		public Color DisabledColor = Color.gray;

		public CommonRedPoint[] redPoints;

		private const string BACKGROUND_ASSET_PATH = "SglPic_Friends_BgImg";

		private UISocialSearch _socialSearch;

		protected bool _initialized;

		protected override string TopBarTitle
		{
			get
			{
				return LanguageMgr.LanguageUI("UI_Lobby_MainLayer_Prefab_7");
			}
		}

		protected override UIMainUITopBars.StateMask TopBarStateMask
		{
			get
			{
				return UIMainUITopBars.StateMask.BtnBack | UIMainUITopBars.StateMask.AllResources;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			StartCoroutine("InitHighlightBar");
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Friend, null);
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Friend, null);
		}

		protected override void InitUI()
		{
			base.InitUI();
			LoadBackgroundAsync();
		}

		private void LoadBackgroundAsync()
		{
			AssetBundleManager.Instance.LoadAssetAsync(LoadConfigMgr.GetResourceCode("SglPic_Friends_BgImg"), delegate(Sprite sprite)
			{
				if (sprite != null)
				{
					BackgroundImg.sprite = sprite;
				}
			});
		}

		public override IUIView InitTabView(int tabIndex)
		{
			switch ((TabType)tabIndex)
			{
			case TabType.Followers:
				return UIView<UIFollowersView>.Load(ContentTrans);
			case TabType.Fans:
				return UIView<UIFansView>.Load(ContentTrans);
			case TabType.Challengers:
				return UIView<UIChallengersView>.Load(ContentTrans);
			case TabType.Visitors:
				return UIView<UIVisitorsView>.Load(ContentTrans);
			default:
				return null;
			}
		}

		public override bool OnTabBarPreSelected(UITabEntry entry)
		{
			return false;
		}

		protected override void OnTabSelected(UITabEntry entry)
		{
			base.OnTabSelected(entry);
			OnTabEntryHighlight(_initialized);
		}

		protected virtual void OnTabEntryHighlight(bool animated = true)
		{
			if (UITabGroup == null)
			{
				return;
			}
			UITabEntry entry = UITabGroup.GetEntry(_curTabIndex);
			if (entry == null)
			{
				return;
			}
			RectTransform component = entry.GetComponent<RectTransform>();
			if (HighlightTrans != null)
			{
				if (animated)
				{
					HighlightTrans.DOAnchorPosY(component.anchoredPosition.y, 0.4f, false).SetEase(Ease.OutQuad);
					return;
				}
				if (TabGroupLayout != null)
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate(TabGroupLayout);
				}
				HighlightTrans.anchoredPosition = component.anchoredPosition;
			}
		}

		protected IEnumerator InitHighlightBar()
		{
			yield return new WaitForEndOfFrame();
			OnTabEntryHighlight(false);
			_initialized = true;
		}

		public void OnFightClicked()
		{
			Singleton<FriendController>.Ref().ShowFriendPassWordMatch();
		}

		public void OnSearchClicked()
		{
			if (_socialSearch == null)
			{
				_socialSearch = UIView<UISocialSearch>.Load(ContentTrans);
			}
			_socialSearch.gameObject.SetActive(true);
			_socialSearch.OnEnter(null);
		}

		public void OnCopyClicked()
		{
			UniClipboard.SetText(Singleton<PlayerModel>.Ref().AccountInfo.userId.ToString());
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_64"));
		}
	}
}
