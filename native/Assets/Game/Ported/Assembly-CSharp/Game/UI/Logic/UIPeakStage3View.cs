// Ported from the 2.1 arm64 build (Game.UI.Logic.UIPeakStage3View). All methods ported, incl. the lambda
// <SetHeroCardTalentAction>b__42_0, <>c__DisplayClass43_0 (ShowTalentDialog's Find predicate) and
// <>c__DisplayClass45_0 (OnRsp1482's Find predicate). No jump tables. Float literals read from the .so:
// 0.2 / 0.8 (TIMER_ANIM_TIME / TIMER_INIT_SCALE), 0.75 (card scale), (10.5, -9) and 1.08 (hero talent icon offset).
// The vtable calls are Graphic.color (slot 23), Graphic.raycastTarget (slot 25) and CommonCardItem.GetBaseCard (slot 6).
using System;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIPeakStage3View : RecycleAsset
	{
		private const float TIMER_ANIM_TIME = 0.2f;

		private const float TIMER_INIT_ALPHA = 0.5f;

		private const float TIMER_INIT_SCALE = 0.8f;

		public CanvasGroup TimerCanvasGrp;

		public RectTransform TranTimer;

		public Text TextTimerTitle;

		public Color DefaultColor;

		public Color CustomColor;

		public UIPeakTimerogerss PeakTimerogerss;

		public RectTransform TranReadyLeft;

		public RectTransform TranReadyRight;

		public Image PanelSelectCard;

		public GameObject[] tips;

		public Transform[] BoxHeros;

		public Transform[] BoxEquips;

		public Transform[] BoxItems;

		public Button BtnOk;

		private CardModel _cardModel;

		private PeakModel _peakModel;

		private TeamLineupModel _teamLineupModel;

		private PeakController _peakController;

		private TeamLineupModel.TeamLineup _teamLineup;

		private bool _isEnenyReady;

		private void Awake()
		{
			_cardModel = Singleton<CardModel>.Ref();
			_peakModel = Singleton<PeakModel>.Ref();
			_peakController = Singleton<PeakController>.Ref();
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
		}

		private void Start()
		{
			OnRegisterEvent();
			Init();
		}

		private void OnDestroy()
		{
			LayerManager.CloseLayerData(new Intent(LayerType.UI_Common_Hero_Talent_Layer));
			UnRegisterEvent();
		}

		public void OnRegisterEvent()
		{
			UITools.ReceiveMessage(PeakController.ProtRsp1481, OnRsp1481);
			UITools.ReceiveMessage(PeakController.ProtRsp1482, OnRsp1482);
			UITools.ReceiveMessage("TeamLineupModel.OnRefreshTeamLineupCardColor", OnRefreshEquipCardColor);
		}

		public void UnRegisterEvent()
		{
			UITools.RemoveMessage(PeakController.ProtRsp1481, OnRsp1481);
			UITools.RemoveMessage(PeakController.ProtRsp1482, OnRsp1482);
			UITools.RemoveMessage("TeamLineupModel.OnRefreshTeamLineupCardColor", OnRefreshEquipCardColor);
		}

		private void Init()
		{
			TextTimerTitle.text = LanguageMgr.LanguageUI("UI_Lobby_PeakStage_3_Prefab_4");
			_teamLineup = _peakModel.ChangeTeamLineupData();
			_teamLineupModel.SetPeakTeamLineup(_teamLineup);
			InitLineup(_teamLineup);
			InitReadyUser();
			InitTimerCanvasGrp();
			RefreshTimer();
			DoTimerProgressAnim();
			InitTips();
		}

		private void RefreshTimer()
		{
			TextTimerTitle.color = DefaultColor;
			PeakTimerogerss.Init(_peakModel.peakStageObj.cdTime, _peakModel.peakStageObj.endTime, true);
		}

		private void InitTips()
		{
			tips[0].SetActive(PeakController.IsRandomCardPool() || PeakController.CheckIsArenaVs());
		}

		private void InitReadyUser()
		{
			foreach (int readyUser in _peakModel.GetReadyUsers())
			{
				bool flag = PlayerModel.IsMyTeam(readyUser);
				if (flag)
				{
					TranReadyLeft.gameObject.SetActive(true);
					PanelSelectCard.raycastTarget = true;
				}
				else
				{
					_isEnenyReady = true;
					TranReadyRight.gameObject.SetActive(true);
				}
				RefreshTitle(flag);
			}
		}

		private void RefreshTitle(bool isMyReady)
		{
			if (!_isEnenyReady && isMyReady)
			{
				TextTimerTitle.text = LanguageMgr.LanguageUI("ui_lobby_peak_waiting_for_the_other");
				TextTimerTitle.color = CustomColor;
				PeakTimerogerss.Init(_peakModel.peakStageObj.cdTime, _peakModel.peakStageObj.endTime, false);
			}
		}

		private void InitLineup(TeamLineupModel.TeamLineup teamLineup)
		{
			for (int i = 0; i < teamLineup.itemIDs.Count; i++)
			{
				if (teamLineup.itemIDs[i] != 0)
				{
					CommonCardItem commonCardItem = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", BoxItems[i]);
					commonCardItem.transform.localScale = 0.75f * Vector3.one;
					commonCardItem.Init(teamLineup.itemIDs[i], -1, -1, 0, -1);
					commonCardItem.HideStar();
				}
			}
			for (int j = 0; j < teamLineup.teamLineupMembers.Count; j++)
			{
				if (teamLineup.teamLineupMembers[j].roleID != 0)
				{
					CommonCardItem commonCardItem2 = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", BoxHeros[j]);
					commonCardItem2.transform.localScale = 0.75f * Vector3.one;
					commonCardItem2.Init(teamLineup.teamLineupMembers[j].roleID, teamLineup.teamLineupMembers[j].roleLv, teamLineup.teamLineupMembers[j].skinID, -1, teamLineup.teamLineupMembers[j].talentID);
					commonCardItem2.SetTalentPositionOffset(new Vector2(10.5f, -9f), 1.08f);
					commonCardItem2.HideRarity();
					commonCardItem2.HideStar();
					if (!PeakController.IsRandomCardPool() && !PeakController.CheckIsArenaVs())
					{
						commonCardItem2.SetTalentActive(false);
					}
					SetHeroCardTalentAction(commonCardItem2, teamLineup.teamLineupMembers[j].talentID);
				}
				if (teamLineup.teamLineupMembers[j].equipID != 0)
				{
					CommonCardItem commonCardItem3 = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", BoxEquips[j]);
					commonCardItem3.transform.localScale = 0.75f * Vector3.one;
					commonCardItem3.Init(teamLineup.teamLineupMembers[j].equipID, teamLineup.teamLineupMembers[j].equipLv, -1, 0, -1);
					commonCardItem3.HideRarity();
					commonCardItem3.HideStar();
					if (teamLineup.teamLineupMembers[j].roleID != 0)
					{
						commonCardItem3.RefreshImgFrameBg((_cardModel.GetBaseCard(teamLineup.teamLineupMembers[j].roleID) as CardModel.HeroCard).colorTy);
					}
				}
			}
		}

		private void CanDragCard(bool can)
		{
			PanelSelectCard.raycastTarget = !can;
		}

		private void OnRefreshEquipCardColor(object[] param)
		{
			if (BoxEquips == null)
			{
				return;
			}
			for (int i = 0; i < BoxEquips.Length; i++)
			{
				CommonCardItem componentInChildren = BoxEquips[i].GetComponentInChildren<CommonCardItem>();
				if (!(componentInChildren != null))
				{
					continue;
				}
				CommonCardItem componentInChildren2 = BoxHeros[i].GetComponentInChildren<CommonCardItem>();
				if (componentInChildren2 != null)
				{
					CardModel.HeroCard heroCard = componentInChildren2.GetBaseCard() as CardModel.HeroCard;
					if (heroCard != null)
					{
						componentInChildren.RefreshImgFrameBg(heroCard.colorTy);
					}
				}
				else
				{
					componentInChildren.RefreshImgFrameBg(0);
				}
			}
			SendTeamlineupData(1);
		}

		private void SendTeamlineupData(int ty)
		{
			var lineup = _teamLineupModel.ChangeTeamLineup2Protocol(_teamLineupModel.GetPeakTeamLineup());
			_peakController.OnReq1481(lineup, ty);
		}

		private void OnRsp1481(object[] param)
		{
			bool flag = PlayerModel.IsMyTeam((int)param[0]);
			if (flag)
			{
				TranReadyLeft.gameObject.SetActive(true);
				PanelSelectCard.raycastTarget = true;
			}
			else
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.PeakReady.ToString(), null, false, true);
				_isEnenyReady = true;
				TranReadyRight.gameObject.SetActive(true);
			}
			RefreshTitle(flag);
			CheckAllReady();
		}

		public void OnClickOK()
		{
			SendTeamlineupData(2);
			BtnOk.interactable = false;
		}

		private void CheckAllReady()
		{
			if (TranReadyRight.gameObject.activeSelf && TranReadyLeft.gameObject.activeSelf)
			{
				PeakTimerogerss.Stop();
			}
		}

		private void InitTimerCanvasGrp()
		{
			TimerCanvasGrp.alpha = 0f;
		}

		private void DoTimerProgressAnim()
		{
			// The original fades twice (two identical DOFade calls).
			TimerCanvasGrp.DOFade(1f, TIMER_ANIM_TIME);
			TimerCanvasGrp.DOFade(1f, TIMER_ANIM_TIME);
			TimerCanvasGrp.transform.localScale = TIMER_INIT_SCALE * Vector3.one;
			TimerCanvasGrp.transform.DOScale(1f, TIMER_ANIM_TIME);
		}

		private void SetHeroCardTalentAction(CommonCardItem heroIcon, int talentID)
		{
			if (PeakController.IsRandomCardPool() || PeakController.CheckIsArenaVs())
			{
				heroIcon.SetClickAction(delegate(CommonCardItem card)
				{
					ShowTalentDialog(card.GetID());
				});
				heroIcon.SetTalentIcon(talentID);
			}
		}

		private void ShowTalentDialog(int heorID)
		{
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(heorID);
			if (baseCard != null)
			{
				TeamLineupModel.TeamLineupMember teamLineupMember = _teamLineup.teamLineupMembers.Find((TeamLineupModel.TeamLineupMember m) => m.roleID == heorID);
				int val = ((teamLineupMember != null) ? teamLineupMember.talentID : 0);
				Intent intent = new Intent(LayerType.UI_Common_Hero_Talent_Layer);
				intent.SetAction(148);
				Bundle bundle = new Bundle();
				bundle.PutObject("UICollectionOverviewLayer.BaseCard", baseCard);
				bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UseItemCallback", OnUseTalent);
				bundle.PutBool("UITalentOverviewLayer.TrialMode", true);
				bundle.PutInt("UITalentOverviewLayer.TelentID", val);
				bundle.PutObject("UITalentOverviewLayer.TelentUIMode", TalentModel.TelentUIType.Peak);
				intent.PutExtras(bundle);
				LayerManager.ShowLayer(intent);
			}
		}

		private void OnUseTalent(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.TalentItem talentItem = collectingItem as CardDetailModel.TalentItem;
				_peakController.OnReq1482(Singleton<PlayerModel>.Ref().AccountInfo.userId, talentItem.HeroID, collectingItem.ID);
			}
		}

		private void OnRsp1482(object[] param)
		{
			int heroID = (int)param[1];
			int talentID = (int)param[2];
			if ((int)param[0] != Singleton<PlayerModel>.Ref().AccountInfo.userId || BoxHeros == null)
			{
				return;
			}
			TeamLineupModel.TeamLineupMember teamLineupMember = _teamLineup.teamLineupMembers.Find((TeamLineupModel.TeamLineupMember m) => m.roleID == heroID);
			if (teamLineupMember != null)
			{
				teamLineupMember.talentID = talentID;
			}
			for (int i = 0; i < BoxHeros.Length; i++)
			{
				CommonCardItem componentInChildren = BoxHeros[i].GetComponentInChildren<CommonCardItem>();
				if (componentInChildren != null)
				{
					CardModel.HeroCard heroCard = componentInChildren.GetBaseCard() as CardModel.HeroCard;
					if (heroCard != null && heroCard.id == heroID)
					{
						componentInChildren.SetTalentIcon(talentID);
					}
				}
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Hero_Talent_Layer), true);
		}
	}
}
