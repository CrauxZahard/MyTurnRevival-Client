// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainUILobbyTypeDialog). All methods ported.
using Tools;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMainUILobbyTypeDialog : BaseLayer
	{
		public RectTransform TopRoot;

		public GameObject[] UnOpenObj;

		public GameObject[] UnlockObj;

		public GameObject[] FuncOpenObj;

		public GameObject[] TextTipsObj;

		public GameObject[] PicObj;

		public Text[] TxtNeedStar;

		public Animator anim;

		public Image Background;

		public GameObject RankTips;

		public Text TextRankFreeTimes;

		private const string BACKGROUND_ASSET_PATH = "SglPic_Bg_ModeSelect";

		public GameObject[] BtnTipsObj;

		private UIMainUITopBars _topBars;

		private bool _unLockPreGroup;

		private bool _unLockPeak;

		public Sprite[] RankIcons;

		public Image RankIcon;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			FillUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			_unLockPreGroup = false;
			_unLockPeak = false;
		}

		private void FillUI()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, LanguageMgr.LanguageUI("UI_NewMainUI_ModeSelect"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss);
			}
			InitBackground();
			RefreshUI();
			SetRankFreeTimes();
			SetRankIconBg();
		}

		private void InitBackground()
		{
			if (Background != null)
			{
				Background.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(BACKGROUND_ASSET_PATH));
			}
		}

		private void SetRankIconBg()
		{
			RankIcon.sprite = RankIcons[PeakController.IsRandomCardPool() ? 1 : 0];
		}

		private void SetRankFreeTimes()
		{
			if (Singleton<PlayerModel>.Ref().GetFunctionState(FunctionType.Func_PeakMode) == response1616.Types.state.Used)
			{
				int freeTimes = Singleton<NewArenaModel>.Ref().ranking.FreeTimes;
				RankTips.SetActive(freeTimes > 0);
				TextRankFreeTimes.text = string.Format(LanguageMgr.LanguageUI("UI_NewMainUI_DueCountTips"), freeTimes);
			}
		}

		private bool CheckIsOpen(FunctionType funcType)
		{
			if (funcType == FunctionType.Func_PeakMode && Singleton<RedPointModel>.Ref().GetRedPointNumByRedPosType(RedPosType.Ranking) >= 1)
			{
				anim.enabled = true;
				_unLockPeak = true;
				return true;
			}
			return false;
		}

		private void RefreshUI()
		{
			if (!CheckIsOpen(FunctionType.Func_PeakMode))
			{
				SetGameObjectActive(1, FunctionType.Func_PeakMode);
			}
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(1305);
			return false;
		}

		private void SetGameObjectActive(int index, FunctionType funcType)
		{
			int functionParameter = Singleton<PlayerModel>.Ref().GetFunctionParameter(funcType);
			switch (Singleton<PlayerModel>.Ref().GetFunctionState(funcType))
			{
			case response1616.Types.state.Close:
				SetGameObjectActive(UnOpenObj[index], true);
				SetGameObjectActive(UnlockObj[index], false);
				SetGameObjectActive(FuncOpenObj[index], false);
				SetGameObjectActive(BtnTipsObj[index], false);
				break;
			case response1616.Types.state.Used:
				SetGameObjectActive(UnOpenObj[index], false);
				SetGameObjectActive(UnlockObj[index], true);
				SetGameObjectActive(FuncOpenObj[index], false);
				SetGameObjectActive(BtnTipsObj[index], true);
				SetGameObjectActive(TextTipsObj[index], true);
				SetGameObjectActive(PicObj[index], true);
				RefreshCanClick(true, funcType);
				break;
			case response1616.Types.state.Open:
				SetGameObjectActive(UnOpenObj[index], false);
				SetGameObjectActive(UnlockObj[index], true);
				SetGameObjectActive(FuncOpenObj[index], true);
				SetGameObjectActive(BtnTipsObj[index], true);
				SetGameObjectActive(TextTipsObj[index], false);
				SetGameObjectActive(PicObj[index], false);
				SetNeedCondition(functionParameter, index);
				break;
			}
		}

		private void RefreshCanClick(bool isUsed, FunctionType funcType)
		{
			switch (funcType)
			{
			case FunctionType.Func_DuelMode:
				_unLockPreGroup = isUsed;
				break;
			case FunctionType.Func_PeakMode:
				_unLockPeak = isUsed;
				break;
			}
		}

		private void SetNeedCondition(int need, int index)
		{
			string text = (need >= 1) ? string.Format("{0}/{1}", Singleton<AchieveTaskModel>.Ref().curMaxChapter, need) : "";
			TxtNeedStar[index].text = text;
		}

		private void SetGameObjectActive(GameObject go, bool isActive)
		{
			if (isActive)
			{
				if (!go.activeSelf)
				{
					go.SetActive(true);
				}
			}
			else if (go.activeSelf)
			{
				go.SetActive(false);
			}
		}

		public void OnCloseLayer()
		{
			LayerManager.CloseLayer();
		}

		private void SetCurLobbyType(MainUIModel.PVPType curLobbyType)
		{
			Singleton<MainUIController>.Ref().ShowMainUILayout(curLobbyType);
			OnCloseLayer();
		}

		public void OnClickLobbyNormal()
		{
			SetCurLobbyType(MainUIModel.PVPType.Normal);
		}

		public void OnClickLobbyArena()
		{
			if (_unLockPreGroup)
			{
				SetCurLobbyType(MainUIModel.PVPType.Arena);
			}
		}

		public void OnClickLobbyPvp()
		{
			if (_unLockPeak)
			{
				SetCurLobbyType(MainUIModel.PVPType.Rank);
			}
		}

		public void OnClickTips(int index)
		{
			switch (index)
			{
			case 0:
				Singleton<MainUIController>.Ref().OnShowLobbyTips(MainUIModel.PVPType.Normal);
				break;
			case 1:
				Singleton<MainUIController>.Ref().OnShowLobbyTips(MainUIModel.PVPType.Arena);
				break;
			case 2:
				Singleton<MainUIController>.Ref().OnShowLobbyTips(MainUIModel.PVPType.Rank);
				break;
			}
		}

		[EventMethod("PlayerController.RefreshUnlockFunc")]
		private void OnRefreshUnlockFuncEvent(params object[] param)
		{
			RefreshUI();
		}
	}
}
