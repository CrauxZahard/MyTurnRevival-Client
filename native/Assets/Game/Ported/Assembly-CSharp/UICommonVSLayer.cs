// Ported from the 2.1 arm64 build (UICommonVSLayer). All methods ported.
// PlayerVsSound goes through FmodComponent as in the original (FMOD is a no-op in the revival).
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class UICommonVSLayer : BaseDialogLayer
{
	public Image bg;

	public RectTransform TranMyRole;

	public Text txtMyRoleName;

	public Text txtMyContent;

	public RectTransform TranEnemyRole;

	public Text txtEnemyRoletName;

	public Text txtEnemyContent;

	public Image ImgMyRoleRank;

	public Image ImgEnemyRoleRank;

	public Text TextMyRoleStar;

	public Text TextEnemyRoleStar;

	public GameObject[] RankObj;

	public Text[] RankNames;

	public Image[] RankIcons;

	public UICommonVSItem[] MyItemArr;

	public UICommonVSItem[] EnemyItemArr;

	public Transform PlayerNameRoot;

	public Transform EnemyPlayerNameRoot;

	public const string assetKey = "vsLayer";

	private PlayerNameBase _playerNameBase;

	private PlayerNameBase _otherPlayerNameBase;

	private PvpSceneModel pvpSceneModel
	{
		get
		{
			return Singleton<PvpSceneModel>.Ref();
		}
	}

	public void Start()
	{
		Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("UI_Common_VS_BGImg"));
		if (sprite != null)
		{
			bg.sprite = sprite;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (AssetBundleManager.Instance != null)
		{
			AssetBundleManager.Instance.ReleaseManualReleaseAb();
		}
		OnReleasePlayerName();
	}

	public override void OnEnter(Intent intent)
	{
		base.OnEnter(intent);
		OnReqProtoPlayerNameList();
		PlayerVsSound();
		RefreshUI();
		SetRankInfo();
		CreatePlayerName();
	}

	private void PlayerVsSound()
	{
		FmodComponent.Instance.PlayBGMByKey(UIPlaySound.CommonSoundType.MatchSucceed.ToString(), null);
	}

	private void SetRankInfo()
	{
		PvpSceneModel model = Singleton<PvpSceneModel>.Ref();
		bool isRank = model.battleType == BattleType.Standard || model.battleType == BattleType.Ranking;
		if (RankObj[0].activeSelf != isRank)
		{
			RankObj[0].SetActive(isRank);
			RankObj[1].SetActive(isRank);
		}
		RankObj[0].SetActive(isRank);
		RankObj[1].SetActive(isRank);
		if (isRank)
		{
			Cfg_Rank_JsonData myRank = GetRankCfgData(model.GetMyTeam().rank, (int)model.battleType);
			Cfg_Rank_JsonData otherRank = GetRankCfgData(model.GetOtherTeam().rank, (int)model.battleType);
			CreateRankImg(myRank?.rankIcon, RankIcons[0]);
			CreateRankImg(otherRank?.rankIcon, RankIcons[1]);
			RankNames[0].text = myRank?.rankName;
			RankNames[1].text = otherRank?.rankName;
		}
	}

	private Cfg_Rank_JsonData GetRankCfgData(int rankID, int battleType)
	{
		Cfg_Rank_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader;
		return reader.GetRankJsonDataFromRank(rankID, battleType);
	}

	private void CreateRankImg(string sprPath, Image img)
	{
		if (!string.IsNullOrEmpty(sprPath))
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(sprPath);
			if (sprite != null)
			{
				img.sprite = sprite;
			}
		}
	}

	public void RefreshUI()
	{
		PvpSceneModel model = Singleton<PvpSceneModel>.Ref();
		txtMyRoleName.text = model.GetMyTeam().Nickname;
		txtEnemyRoletName.text = model.GetOtherTeam().Nickname;
		txtMyContent.text = LanguageMgr.Language("UI_Common_VsLayer_Prefab_1", LanguageMgr.LanguageType.UI) + model.GetMyTeam().signature;
		txtEnemyContent.text = LanguageMgr.Language("UI_Common_VsLayer_Prefab_1", LanguageMgr.LanguageType.UI) + model.GetOtherTeam().signature;
		Team myTeam = model.GetMyTeam();
		if (myTeam != null)
		{
			UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", TranMyRole).Init(myTeam.avatarID, myTeam.avatarFrameID);
		}
		Team otherTeam = model.GetOtherTeam();
		if (otherTeam != null)
		{
			UxShareManager.CreateShareUI<PlayerAvatar>("Avatar", TranEnemyRole).Init(otherTeam.avatarID, otherTeam.avatarFrameID);
		}
		Role[] myRoles = model.GetMyTeam().Roles;
		for (int i = 0; i < MyItemArr.Length; i++)
		{
			MyItemArr[i].gameObject.SetActive(i < myRoles.Length);
			if (i < myRoles.Length)
			{
				MyItemArr[i].RefreshUI(myRoles[i]);
			}
		}
		Role[] otherRoles = model.GetOtherTeam().Roles;
		for (int j = 0; j < EnemyItemArr.Length; j++)
		{
			EnemyItemArr[j].gameObject.SetActive(j < otherRoles.Length);
			if (j < otherRoles.Length)
			{
				EnemyItemArr[j].RefreshUI(otherRoles[j]);
			}
		}
	}

	private void OnReqProtoPlayerNameList()
	{
		if (pvpSceneModel.GetMyTeam() != null && pvpSceneModel.GetOtherTeam() != null)
		{
			List<int> userIds = new List<int>();
			userIds.Add(int.Parse(pvpSceneModel.GetMyTeam().TeamId));
			userIds.Add(int.Parse(pvpSceneModel.GetOtherTeam().TeamId));
			PlayerNameFactory.OnReqProtePlayerName(userIds);
		}
	}

	private void CreatePlayerName()
	{
		if (pvpSceneModel.GetMyTeam() != null && pvpSceneModel.GetOtherTeam() != null)
		{
			int myUserId = int.Parse(pvpSceneModel.GetMyTeam().TeamId);
			int otherUserId = int.Parse(pvpSceneModel.GetOtherTeam().TeamId);
			PlayerNameFactory.OnCreatePlayerName(ref _playerNameBase, PlayerNameRoot, pvpSceneModel.GetMyTeam().Nickname, myUserId, 22, "#709BD6");
			PlayerNameFactory.OnCreatePlayerName(ref _otherPlayerNameBase, EnemyPlayerNameRoot, pvpSceneModel.GetOtherTeam().Nickname, otherUserId, 22, "#D37760");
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
