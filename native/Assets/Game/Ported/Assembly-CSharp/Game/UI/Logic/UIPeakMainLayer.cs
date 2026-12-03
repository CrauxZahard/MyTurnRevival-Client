// Ported from the 2.1 arm64 build (Game.UI.Logic.UIPeakMainLayer). All methods ported, incl. the .ctor field
// initializers (_scaleVector / _scaleVectorFlip), the lambda <InitTopPanel>b__60_0 and the coroutine
// <DelayRefreshStageViewCo>d__49. [Header("PlayerName")] read from the attribute generator's C string in the .so.
// Float literals read from the .so: -80 / 0.6 / 0.56 / 0.04 (= MOVE_ANIM_TIME - DELAY_TIME_TO_SHOW_PLAYERS, folded),
// 0.55 / -0.55 (scales), 1.2 (talent offset scale). RefreshStageView's Stage switch: compare chain (1/2), no jump table.
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIPeakMainLayer : BaseLayer
	{
		private const float OFFSET_Y = -80f;

		private const float MOVE_ANIM_TIME = 0.6f;

		private const float DELAY_TIME_TO_SHOW_PLAYERS = 0.56f;

		private const float DELAY_TIME_TO_SHOW_STAGE = 1.2f;

		public Transform TopTrans;

		public RectTransform PanelContent;

		public Image ImgBg;

		public CanvasGroup LeftPlayerCanvasGrp;

		public RectTransform PanelLeftHead;

		public Text TextLeftName;

		public Text TextLeftFrist;

		public Image ImgLeftFrist;

		public CanvasGroup RightPlayerCanvasGrp;

		public RectTransform PanelRightHead;

		public Text TextRightName;

		public Text TextRightFrist;

		public Image ImgRightFrist;

		public GameObject FirstHandEffect;

		public RectTransform[] LeftHeros;

		public RectTransform[] LeftEquips;

		public RectTransform[] LeftItems;

		public RectTransform[] RightHeros;

		public RectTransform[] RightEquips;

		public RectTransform[] RightItems;

		[Header("PlayerName")]
		public Transform MyPlayerNameRoot;

		public Transform EnemyPlayerNameRoot;

		private PlayerNameBase _playerNameBase;

		private PlayerNameBase _otherPlayerNameBase;

		private PeakModel _peakModel;

		private PeakController _peakController;

		private const string BgPath = "SglPic_PVPDuel_BgImage";

		private const string Img_ChangeCar1st = "UI_Common_ChangeCar1st";

		private const string Img_ChangeCar2st = "UI_Common_ChangeCar2nd";

		private Vector3 _scaleVector = new Vector3(0.55f, 0.55f, 0.55f);

		private Vector3 _scaleVectorFlip = new Vector3(-0.55f, 0.55f, 0.55f);

		private Coroutine _delayCo;

		private void Awake()
		{
			_peakModel = Singleton<PeakModel>.Ref();
			_peakController = Singleton<PeakController>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.RankChoose);
			FullUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			_peakModel.Clear();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage(PeakController.ProtRsp1470, OnRsp1470);
			UITools.ReceiveMessage(PeakController.ProtRsp1480, OnRsp1480);
			UITools.ReceiveMessage(PeakController.ProtRsp1471, OnRsp1471);
		}

		public void UnRegisterEvent()
		{
			UITools.RemoveMessage(PeakController.ProtRsp1470, OnRsp1470);
			UITools.RemoveMessage(PeakController.ProtRsp1480, OnRsp1480);
			UITools.RemoveMessage(PeakController.ProtRsp1471, OnRsp1471);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			OnReleasePlayerName();
			UnRegisterEvent();
			Clear();
		}

		private void Clear()
		{
			_peakController.ClearForCardRecycle<CommonCardSimple>(LeftHeros);
			_peakController.ClearForCardRecycle<CommonCardSimple>(LeftEquips);
			_peakController.ClearForCardRecycle<CommonCardSimple>(LeftItems);
			_peakController.ClearForCardRecycle<CommonCardSimple>(RightHeros);
			_peakController.ClearForCardRecycle<CommonCardSimple>(RightEquips);
			_peakController.ClearForCardRecycle<CommonCardSimple>(RightItems);
			LeftHeros = null;
			LeftEquips = null;
			LeftItems = null;
			RightHeros = null;
			RightEquips = null;
			RightItems = null;
		}

		private void FullUI()
		{
			PeakStage peakStage = _peakModel.peakStageObj.peakStage;
			TextLeftName.text = peakStage.Left.NickName;
			TextRightName.text = peakStage.Right.NickName;
			OnReqProtoPlayerNameList();
			LoadBg();
			InitAcatar();
			InitFristHand();
			RefreshTeams();
			InitTopPanel();
			CreatePlayerName();
			RefreshStageView();
		}

		private void LoadBg()
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(BgPath));
			if (sprite != null)
			{
				ImgBg.sprite = sprite;
			}
		}

		private void InitAcatar()
		{
			int avatarID = 0;
			int avatarFrameID = 0;
			PeakStage peakStage = _peakModel.peakStageObj.peakStage;
			CollectingModel.ParseAvatar(peakStage.Left.Avatar, ref avatarID, ref avatarFrameID);
			UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", PanelLeftHead).Init(avatarID, avatarFrameID);
			int avatarID2 = 0;
			int avatarFrameID2 = 0;
			CollectingModel.ParseAvatar(peakStage.Right.Avatar, ref avatarID2, ref avatarFrameID2);
			UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", PanelRightHead).Init(avatarID2, avatarFrameID2);
		}

		private void InitFristHand()
		{
			bool isMyFirst = PlayerModel.IsMyTeam(_peakModel.peakStageObj.peakStage.FirstUserId);
			TextLeftFrist.text = LanguageMgr.LanguageUI(isMyFirst ? "ui_lobby_peak_first_hand" : "ui_lobby_peak_second_hand");
			TextRightFrist.text = LanguageMgr.LanguageUI(isMyFirst ? "ui_lobby_peak_second_hand" : "ui_lobby_peak_first_hand");
			ImgLeftFrist.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(isMyFirst ? Img_ChangeCar1st : Img_ChangeCar2st));
			ImgRightFrist.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(isMyFirst ? Img_ChangeCar2st : Img_ChangeCar1st));
			UITools.AddChildToParent((isMyFirst ? ImgLeftFrist : ImgRightFrist).transform, FirstHandEffect.transform);
		}

		private void ClearDelayCo()
		{
			if (_delayCo != null)
			{
				StopCoroutine(_delayCo);
				_delayCo = null;
			}
		}

		private void DelayRefreshStageView(int time = 1)
		{
			ClearDelayCo();
			_delayCo = StartCoroutine(DelayRefreshStageViewCo(time));
		}

		private IEnumerator DelayRefreshStageViewCo(int time)
		{
			yield return new WaitForSeconds(time);
			RefreshStageView();
		}

		private void RefreshStageView()
		{
			ClearStageView();
			PeakStage peakStage = _peakModel.peakStageObj.peakStage;
			string assetName = string.Empty;
			switch (peakStage.Stage)
			{
			case 1:
				assetName = LoadConfigMgr.GetResourceCode(PeakModel.Path_PeakStage1_Prefab);
				break;
			case 2:
				assetName = LoadConfigMgr.GetResourceCode(PeakModel.Path_PeakStage3_Prefab);
				break;
			}
			AssetBundleManager.Instance.LoadPrefabAsync<RecycleAsset>(assetName, InitStageView);
		}

		private void InitStageView(RecycleAsset go)
		{
			if (go == null)
			{
				return;
			}
			go.transform.SetParent(PanelContent, false);
			(go.transform as RectTransform).anchoredPosition = Vector2.zero;
			go.transform.localScale = Vector3.one;
			go.transform.localEulerAngles = Vector3.zero;
			Singleton<PvpSceneModel>.Ref().ResetWatchStatus();
			Singleton<PvpSceneModel>.Ref().ResetTvStatus();
		}

		private void ClearStageView()
		{
			if (PanelContent.childCount == 0)
			{
				return;
			}
			RecycleAsset[] componentsInChildren = PanelContent.GetComponentsInChildren<RecycleAsset>();
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				RecycleAsset recycleAsset = componentsInChildren[i];
				if (recycleAsset != null)
				{
					GameObjectExpand.Destroy(recycleAsset.gameObject);
				}
			}
		}

		private void RefreshTeams()
		{
			PeakStage peakStage = _peakModel.peakStageObj.peakStage;
			RefreshTeam(peakStage.Left, LeftHeros, LeftEquips, LeftItems, false);
			RefreshTeam(peakStage.Right, RightHeros, RightEquips, RightItems, false);
		}

		private void RefreshTeam(Peak peakCell, Transform[] tranHeros, Transform[] tranEquips, Transform[] tranItems, bool flip)
		{
			for (int i = 0; i < tranHeros.Length; i++)
			{
				if (peakCell.Roles.Count <= i || tranHeros[i].childCount != 0)
				{
					continue;
				}
				CommonCardSimple commonCardSimple = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", tranHeros[i]);
				global::Protocol.Talent talent = null;
				if (peakCell.Roles[i].Talents != null && peakCell.Roles[i].Talents.Count > 0)
				{
					talent = peakCell.Roles[i].Talents[0];
				}
				int rolecfgid = peakCell.Roles[i].Rolecfgid;
				int skin = peakCell.Roles[i].Skin;
				int talentID = 0;
				if (talent != null)
				{
					talentID = talent.TalentId;
				}
				commonCardSimple.Init(rolecfgid, -1, skin, -1, talentID);
				commonCardSimple.HideLv(true);
				commonCardSimple.HideRarity(true);
				commonCardSimple.HideTalentIcon();
				commonCardSimple.SetTalentPositionOffset(new Vector2(5f, 0f), 1.2f);
				commonCardSimple.transform.localScale = (flip ? _scaleVectorFlip : _scaleVector);
			}
			for (int j = 0; j < tranEquips.Length; j++)
			{
				if (peakCell.Equips.Count > j && tranEquips[j].childCount == 0)
				{
					CommonCardSimple commonCardSimple2 = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", tranEquips[j]);
					commonCardSimple2.Init(peakCell.Equips[j].EquipId, -1, -1, 0, -1);
					commonCardSimple2.HideLv(true);
					commonCardSimple2.HideRarity(true);
					commonCardSimple2.transform.localScale = _scaleVector;
				}
			}
			for (int k = 0; k < tranItems.Length; k++)
			{
				if (peakCell.Items.Count > k && tranItems[k].childCount == 0)
				{
					CommonCardSimple commonCardSimple3 = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", tranItems[k]);
					commonCardSimple3.Init(peakCell.Items[k], -1, -1, 0, -1);
					commonCardSimple3.HideLv(true);
					commonCardSimple3.HideRarity(true);
					commonCardSimple3.transform.localScale = _scaleVector;
				}
			}
		}

		private void OnRsp1470(object[] param)
		{
			RefreshStageView();
		}

		private void OnRsp1426(object[] param)
		{
			DelayRefreshStageView(1);
		}

		private void OnRsp1480(object[] param)
		{
			DelayRefreshStageView(1);
		}

		private void OnRsp1471(object[] param)
		{
			RefreshTeams();
		}

		private void OnRsp1451(object[] param)
		{
		}

		private void InitTopPanel()
		{
			FirstHandEffect.SetActive(false);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(UITools.DOLocalMoveY(TopTrans, OFFSET_Y, MOVE_ANIM_TIME));
			sequence.Insert(DELAY_TIME_TO_SHOW_PLAYERS, LeftPlayerCanvasGrp.DOFade(1f, MOVE_ANIM_TIME - DELAY_TIME_TO_SHOW_PLAYERS));
			sequence.Insert(DELAY_TIME_TO_SHOW_PLAYERS, RightPlayerCanvasGrp.DOFade(1f, MOVE_ANIM_TIME - DELAY_TIME_TO_SHOW_PLAYERS).OnComplete(delegate
			{
				FirstHandEffect.SetActive(true);
			}));
		}

		private void OnReqProtoPlayerNameList()
		{
			PeakStage peakStage = _peakModel.peakStageObj.peakStage;
			if (peakStage != null)
			{
				List<int> list = new List<int>();
				list.Add(peakStage.Left.UserId);
				list.Add(peakStage.Right.UserId);
				PlayerNameFactory.OnReqProtePlayerName(list);
			}
		}

		private void CreatePlayerName()
		{
			PeakStage peakStage = _peakModel.peakStageObj.peakStage;
			if (peakStage != null)
			{
				PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, MyPlayerNameRoot, peakStage.Left.NickName, peakStage.Left.UserId, 22, "#C6CEEB");
				PlayerNameFactory.OnCreatePlayerName(ref _otherPlayerNameBase, EnemyPlayerNameRoot, peakStage.Right.NickName, peakStage.Right.UserId, 22, "#E8998D");
			}
		}

		private void OnReleasePlayerName()
		{
			PlayerNameFactory.OnReleasePlayerName(ref _playerNameBase);
			PlayerNameFactory.OnReleasePlayerName(ref _otherPlayerNameBase);
			_playerNameBase = null;
			_otherPlayerNameBase = null;
		}
	}
}
