// Ported from the 2.1 arm64 build (Game.UI.Logic.PvpEnemyCardControlLayer). All methods ported, incl. the ctor
// (_lastCardLibNum = -1, _scaleNum = 1.2). Floats read from the .so: card anim end offset y -80, card lib/num scale 2.1,
// text anim times 0.22 / 0.1.
using Game.Controller;
using Game.Model;
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class PvpEnemyCardControlLayer : MonoBehaviour
	{
		public RectTransform cardStartArea;

		public RectTransform cardShowPos;

		public RectTransform myCardArea;

		public RectTransform myCardAreaEffect;

		public RectTransform ImgEnemyHead;

		public Text TxtEnmeyName;

		public Text TxtEnmeyPowerNow;

		public Text TxtEnmeyPowerMax;

		public Image CardLibIcon;

		public Text TxtEnmeyCardLibNum;

		public Text TxtEnmeyCurCardNum;

		public RectTransform EnmeyHead;

		[Header("PlayerName")]
		public Transform PlayerNameRoot;

		private PvpSceneModel mPvpSceneModel;

		private FightController mFightController;

		public GameObject Fx_CardLibResetEffect;

		public RectTransform RectTranEnemyCardLib;

		private PlayerNameBase _playerNameBase;

		private int _lastCardLibNum = -1;

		private Vector3 _scaleNum = new Vector3(1.2f, 1.2f, 1.2f);

		private void Start()
		{
			mPvpSceneModel = Singleton<PvpSceneModel>.Ref();
			mFightController = Singleton<FightController>.Ref();
			OnRegisterEvent();
			CleanCardArea();
			FillUI();
			Vector3 position = cardStartArea.transform.position;
			Vector3 enemyCardEndPos = new Vector3(0f, -80f, 0f);
			Singleton<PvpNCardController>.Ref().InitEnemyCardAnimPos(myCardArea, myCardAreaEffect, position, enemyCardEndPos, cardShowPos.transform.position);
			Singleton<PvpNCardController>.Ref().Start();
			InitCards();
			PvpScene.Instance.LoadUILayerFinish();
		}

		private void OnDestroy()
		{
			UnRegisterEvent();
			OnReleasePlayerName();
		}

		private void OnRegisterEvent()
		{
			UITools.ReceiveMessage("RoleEvent.UpdateUIState", RefreshUI);
			UITools.ReceiveMessage("RoleEvent.UpdateMp", RefreshUI);
			UITools.ReceiveMessage("RoleEvent.UpdateTeamBuffEvent", RefreshUI);
			UITools.ReceiveMessage("RoleEvent.OnReConnectInitTurn", RefreshUI);
			UITools.ReceiveMessage("CardEvent.EventRefreshCurCardNum", OnRefreshCurCardNum);
			UITools.ReceiveMessage("ShowBattleUIChange", OnShowBattleUIChange);
			UITools.ReceiveMessage("CardEvent.TurnEvent", RefreshUI);
		}

		private void UnRegisterEvent()
		{
			UITools.RemoveMessage("RoleEvent.UpdateUIState", RefreshUI);
			UITools.RemoveMessage("RoleEvent.UpdateMp", RefreshUI);
			UITools.RemoveMessage("RoleEvent.UpdateTeamBuffEvent", RefreshUI);
			UITools.RemoveMessage("RoleEvent.OnReConnectInitTurn", RefreshUI);
			UITools.RemoveMessage("CardEvent.EventRefreshCurCardNum", OnRefreshCurCardNum);
			UITools.RemoveMessage("CardEvent.TurnEvent", RefreshUI);
		}

		private void FillUI()
		{
			Team otherTeam = mPvpSceneModel.GetOtherTeam();
			TxtEnmeyPowerNow.text = otherTeam.Mananow.ToString();
			TxtEnmeyPowerMax.text = otherTeam.Manamax.ToString();
			CardLibIcon.sprite = UITools.LoadObject<Sprite>(otherTeam.cardLibraryPath);
			TxtEnmeyCardLibNum.text = otherTeam.CardNum.ToString();
			TxtEnmeyCurCardNum.text = Singleton<PvpCardModel>.Ref().GetCards(TeamType.Other).Count.ToString();
			PlayerAvatar playerAvatar = UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", EnmeyHead);
			playerAvatar.RemoveClick();
			playerAvatar.Init(otherTeam.avatarID, otherTeam.avatarFrameID);
			OnShowBattleUIChange();
			CreatePlayerName();
		}

		private void RefreshUI(params object[] param)
		{
			Team otherTeam = mPvpSceneModel.GetOtherTeam();
			UITools.PlayTextChangeScaleAnim(TxtEnmeyPowerNow, otherTeam.Mananow, _scaleNum, Vector3.one);
			UITools.PlayTextChangeScaleAnim(TxtEnmeyPowerMax, otherTeam.Manamax, _scaleNum, Vector3.one);
			UITools.PlayTextChangeScaleAnim(TxtEnmeyCardLibNum, otherTeam.CardNum, new Vector3(2.1f, 2.1f, 2.1f), Vector3.one, 0.22f, 0.1f);
			UITools.PlayTextChangeScaleAnim(TxtEnmeyCurCardNum, Singleton<PvpCardModel>.Ref().GetCards(TeamType.Other).Count, new Vector3(2.1f, 2.1f, 2.1f), Vector3.one, 0.22f, 0.1f);
			if (otherTeam.CardNum != 0)
			{
				if (TxtEnmeyCardLibNum.color != Color.white)
				{
					TxtEnmeyCardLibNum.color = Color.white;
					DoFxCardLibResetEffect();
				}
			}
			else
			{
				TxtEnmeyCardLibNum.color = Color.red;
				_lastCardLibNum = 0;
			}
		}

		private void OnShowBattleUIChange(params object[] param)
		{
			bool isShowBattleUI = Singleton<DebugModel>.Ref().IsShowBattleUI;
			if (cardStartArea != null)
			{
				cardStartArea.gameObject.SetActive(isShowBattleUI);
			}
			if (ImgEnemyHead != null)
			{
				ImgEnemyHead.gameObject.SetActive(isShowBattleUI);
			}
		}

		private void OnRefreshCurCardNum(object[] param)
		{
			UITools.PlayTextChangeScaleAnim(TxtEnmeyCurCardNum, Singleton<PvpCardModel>.Ref().GetCards(TeamType.Other).Count, new Vector3(2.1f, 2.1f, 2.1f), Vector3.one, 0.22f, 0.1f);
		}

		private void CleanCardArea()
		{
			foreach (Transform item in myCardArea)
			{
				Object.Destroy(item.gameObject);
			}
		}

		private void InitCards()
		{
			UITools.DispatchMessage("RoleEvent.OnReConnectInitCard");
		}

		private void DoFxCardLibResetEffect()
		{
			if (_lastCardLibNum == 0)
			{
				_lastCardLibNum = -1;
				Fx_CardLibResetEffect.gameObject.SetActive(false);
				Fx_CardLibResetEffect.gameObject.transform.SetParent(RectTranEnemyCardLib, false);
				Fx_CardLibResetEffect.gameObject.transform.localScale = Vector3.one * 0.5f;
				Fx_CardLibResetEffect.gameObject.transform.localPosition = Vector3.zero;
				Fx_CardLibResetEffect.gameObject.SetActive(true);
			}
		}

		private void CreatePlayerName()
		{
			Team otherTeam = mPvpSceneModel.GetOtherTeam();
			if (otherTeam != null)
			{
				PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, otherTeam.Nickname, int.Parse(otherTeam.TeamId), 20, "#B2927B");
				_playerNameBase.PlayerNameData = new PlayerNameModel.PlayerNickName
				{
					name = otherTeam.Nickname,
					playerId = int.Parse(otherTeam.TeamId),
					battlePassFlag = false,
					attentionFlag = false
				};
			}
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			_playerNameBase = null;
		}
	}
}
