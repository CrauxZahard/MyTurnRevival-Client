// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyStarReward). All methods ported, incl. the lambdas
// <>c.<GetLatestItemIndex>b__30_0/1 (FindIndex predicates) and <>c__DisplayClass32_0.<ScrollToArea>b__0 (OnComplete).
// Float literals read from the .so: 128f (item height), 0.4f (scroll time), 80f (end offset), -0f (top check),
// 0.01f (SCROLL_VELOCITY_THRESHOLD).
using Tools;
using System;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyStarReward : BaseLayer
	{
		private bool _isLoopListViewInit;

		public Transform TopRoot;

		public Image ImgBg;

		public LoopListView LoopListView;

		public RectTransform ContentTrans;

		public Text TextTotalStar;

		public GameObject TopJumpButton;

		public GameObject BottomJumpButton;

		public Text TextNextLvTips;

		public Image ImgSlice;

		public Text TextStarLv;

		public Text TxtMaxLevel;

		public Image ImgStar;

		public ScrollRect ScrollRect;

		private const string ImgBgPath = "SglPic_PVPStarBGImage";

		private const float SCROLL_VELOCITY_THRESHOLD = 0.01f;

		private UIMainUITopBars _topBars;

		private NewArenaModel _newArenaModel;

		private float _lastAnchoredPosY;

		private float _scrollBarValue;

		public void Awake()
		{
			_newArenaModel = Singleton<NewArenaModel>.Ref();
		}

		public override void OnEnter(Intent bundle)
		{
			base.OnEnter(bundle);
			FullUI();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Idle);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
		}

		private void FullUI()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, LanguageMgr.LanguageUI("ui_lobby_arena_match"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss);
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("SglPic_PVPStarBGImage"));
			if (sprite != null)
			{
				ImgBg.sprite = sprite;
			}
			CreateListView();
			MoveToStartPos(true);
			SetTopJumpButtonActive(false);
			SetBottomJumpButtonActive(false);
			SetStarLv();
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(1102);
			return false;
		}

		private void SetStarLv()
		{
			int starLv = _newArenaModel.newArena.starLv;
			Cfg_ArenaStarTotal_JsonReader cfg_ArenaStarTotal_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ArenaStarTotal_Json.json") as Cfg_ArenaStarTotal_JsonReader;
			Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(starLv);
			Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv2 = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(starLv + 1);
			string text;
			string text2;
			if (arenaStarDataFromLv2 != null)
			{
				ImgSlice.fillAmount = GetFillAmount(arenaStarDataFromLv, arenaStarDataFromLv2);
				text = string.Format(LanguageMgr.LanguageUI("UI_StarRoad_Tips01"), arenaStarDataFromLv2.totalStar - _newArenaModel.newArena.star);
				text2 = "";
			}
			else
			{
				ImgSlice.fillAmount = GetFillAmount(cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(starLv - 1), arenaStarDataFromLv);
				text = "";
				text2 = LanguageMgr.LanguageUI("UI_StarReward_MaxLevelTips");
			}
			TxtMaxLevel.text = text2;
			ImgStar.transform.gameObject.SetActive(arenaStarDataFromLv2 != null);
			TextStarLv.text = (_newArenaModel.newArena.starLv - 1).ToString();
			TextTotalStar.text = (arenaStarDataFromLv2 != null) ? _newArenaModel.newArena.star.ToString() : "";
			TextNextLvTips.text = text;
		}

		private float GetFillAmount(Cfg_ArenaStarTotal_JsonData cfg, Cfg_ArenaStarTotal_JsonData cfg1)
		{
			if (cfg == null || cfg1 == null)
			{
				return 0f;
			}
			float num = ((_newArenaModel.newArena.star - cfg.totalStar >= 0) ? ((float)(_newArenaModel.newArena.star - cfg.totalStar)) : 0f);
			return num / (float)(cfg1.totalStar - cfg.totalStar);
		}

		private void CreateListView()
		{
			LoopListView.ClearSnapData();
			if (_isLoopListViewInit)
			{
				LoopListView.SetListItemCount(_newArenaModel.newArena.starRewards.Count, true);
				return;
			}
			_isLoopListViewInit = true;
			LoopListView.InitListView(_newArenaModel.newArena.starRewards.Count, OnGetItemByIndex);
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int i)
		{
			LoopListViewItem loopListViewItem = listView.NewListViewItem("UI_Lobby_PVPNew_StarRewardItem_Prefab");
			UILobbyStarRewardItem component = loopListViewItem.GetComponent<UILobbyStarRewardItem>();
			component.Init(_newArenaModel.newArena.starRewards[i]);
			return loopListViewItem;
		}

		private void RefreshItem()
		{
			LoopListView.RefreshAllShownItem();
		}

		private int GetLatestItemIndex(bool isStart = false)
		{
			int num = _newArenaModel.newArena.starRewards.FindIndex((NewArenaModel.StarReward s) => s.status == NewArenaModel.StarRewardStatus.Available);
			if (num == -1)
			{
				num = _newArenaModel.newArena.starRewards.FindIndex((NewArenaModel.StarReward s) => s.status == NewArenaModel.StarRewardStatus.None);
				if (num == -1)
				{
					num = _newArenaModel.newArena.starRewards.Count - 1;
				}
			}
			if (isStart)
			{
				num = Mathf.Max(num - 2, 0);
			}
			return num;
		}

		private void MoveToStartPos(bool isStart = false)
		{
			int latestItemIndex = GetLatestItemIndex(isStart);
			if (isStart)
			{
				LoopListView.MovePanelToItemIndex(latestItemIndex, 10f);
			}
			else
			{
				ScrollToArea(latestItemIndex, true);
			}
		}

		private void ScrollToArea(int index, bool animated = true, Action callback = null)
		{
			if (ScrollRect == null || LoopListView == null || LoopListView.ShownItemCount == 0)
			{
				return;
			}
			ScrollRect.StopMovement();
			RectTransform content = ScrollRect.content;
			RectTransform component = LoopListView.ShowItemList[0].transform.GetComponent<RectTransform>();
			int allCount = _newArenaModel.newArena.starRewards.Count;
			index = Mathf.Min(index, allCount - 4);
			float y = component.anchoredPosition.y;
			float endValue = (float)(index - LoopListView.ShowItemList[0].ItemIndex) * 128f - y;
			content.DOAnchorPosY(endValue, animated ? 0.4f : 0f).SetEase(Ease.OutQuad).OnComplete(delegate
			{
				LoopListView.MovePanelToItemIndex(index, (index == allCount - 4) ? 80f : 0f);
				SetTopJumpButtonActive(false);
				SetBottomJumpButtonActive(false);
			});
		}

		private void SetJumpButtonPosition()
		{
			switch (CheckTargetItemPosition())
			{
			case -1:
				SetTopJumpButtonActive(true);
				break;
			case 1:
				SetBottomJumpButtonActive(true);
				break;
			default:
				SetTopJumpButtonActive(false);
				SetBottomJumpButtonActive(false);
				break;
			}
		}

		private int CheckTargetItemPosition()
		{
			int latestItemIndex = GetLatestItemIndex();
			LoopListViewItem shownItemByItemIndex = LoopListView.GetShownItemByItemIndex(latestItemIndex);
			if (shownItemByItemIndex != null)
			{
				RectTransform component = shownItemByItemIndex.GetComponent<RectTransform>();
				float num = component.anchoredPosition.y + ContentTrans.anchoredPosition.y;
				if (num > -0f)
				{
					return -1;
				}
				return (component.rect.height - num > LoopListView.ViewPortSize + 10f) ? 1 : 0;
			}
			LoopListViewItem shownItemByIndex = LoopListView.GetShownItemByIndex(0);
			int num2 = ((shownItemByIndex != null) ? shownItemByIndex.ItemIndex : 0);
			return (latestItemIndex >= num2) ? 1 : (-1);
		}

		private void SetJumpButtonActive(bool active)
		{
			SetTopJumpButtonActive(active);
			SetBottomJumpButtonActive(active);
		}

		private void SetTopJumpButtonActive(bool active)
		{
			if (TopJumpButton != null && TopJumpButton.activeSelf != active)
			{
				TopJumpButton.SetActive(active);
			}
		}

		private void SetBottomJumpButtonActive(bool active)
		{
			if (BottomJumpButton != null && BottomJumpButton.activeSelf != active)
			{
				BottomJumpButton.SetActive(active);
			}
		}

		public void OnClickRank()
		{
			Singleton<NewArenaController>.Ref().ShowNewArenaNormalRankLayer();
		}

		public void OnClickMoveToStartPos()
		{
			ScrollToArea(GetLatestItemIndex());
			SetTopJumpButtonActive(false);
			SetBottomJumpButtonActive(false);
		}

		public void OnScrollValueChanged(Vector2 vector2)
		{
			if (Mathf.Abs(vector2.y - _scrollBarValue) > SCROLL_VELOCITY_THRESHOLD)
			{
				_scrollBarValue = vector2.y;
				SetJumpButtonPosition();
			}
		}

		[EventMethod("Rsp1447")]
		private void OnRsp1447(params object[] param)
		{
			RefreshItem();
		}

		[EventMethod("Rsp1446")]
		private void OnRsp1446(params object[] param)
		{
			RefreshItem();
		}

		[EventMethod("PlayerController.RefreshStarInfo")]
		private void RefreshStarEvent(params object[] param)
		{
			SetStarLv();
		}
	}
}
