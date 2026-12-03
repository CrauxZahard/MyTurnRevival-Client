// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupMainLayer). All methods ported, incl. the lambdas
// <OnClickSwitchBattleType>b__59_0/1, <SaveNextTeamLineup>b__81_0, <>c.<OnClickSaveTeamLineup>b__66_0/1,
// <>c__DisplayClass52_0 (FindTalentID predicates), <>c__DisplayClass80_0 (SaveCurTeamLineup), <>c__DisplayClass82_0
// (SwitchTeamLineup) and the <RefreshUICo>d__34 coroutine (state jump table read from the .so).
// Ctor initializers: Column = 6, _heroTypes / _cardItemTys = new List, _battleType = 1,
// _colorAry = { "#562606", "#A56C47" }, _isAutoTouchToggle = true, _isInitToggle = true.
// Float literal read from the .so: talent icon offset scale 0.8f. OnClickHeroCard and SwitchTeamLineupByBattleType
// are empty in the original; the isEnterLayer parameter of InitLineup is unused there.
using System;
using System.Collections;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class TeamLineupMainLayer : BaseLayer
	{
		public Image ImgBg;

		public RectTransform TopRoot;

		public ToggleButton[] ToggleHeros;

		public ToggleButton ToggleEquip;

		public ToggleButton ToggleItem;

		public RectTransform ToggleMask;

		public Toggle[] Toggles;

		public Transform[] BoxHeros;

		public Transform[] BoxEquips;

		public Transform[] BoxItems;

		public Transform[] ErrorAnims;

		public Image[] TranColorLines;

		public Text TextTeamLineupAvgMp;

		public Text TextTeamLineupAvgLv;

		public Text TextTeamLineupTotalStar;

		public LoopListView ScrollView;

		private readonly int Column = 6;

		private UIMainUITopBars _topBars;

		private List<CardModel.BaseCard> _cardItems;

		private TeamLineupModel _teamLineupModel;

		private CardModel _cardModel;

		private List<HeroType> _heroTypes = new List<HeroType>();

		private List<CardModel.CardItemType> _cardItemTys = new List<CardModel.CardItemType>();

		private UITeamLineupTalent teamLineupTalent;

		private int _battleType = 1;

		private string _title;

		public const string QUERY_KEY = "TeamLineupMainLayerQuery";

		private const string PLACE_DEFAULT_ANIM_STATE = "PanelBoxLeft_VFX";

		private string[] _colorAry = new string[2] { "#562606", "#A56C47" };

		private bool _isAutoTouchToggle = true;

		private int _lastIsOnIndex;

		private bool _isInitToggle = true;

		public void Awake()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			_cardModel = Singleton<CardModel>.Ref();
			teamLineupTalent = new UITeamLineupTalent();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			OnUnRegisterEvent();
			RecycleCardItem(BoxHeros);
			RecycleCardItem(BoxEquips);
			RecycleCardItem(BoxItems);
			ToggleHeros = null;
			Toggles = null;
			BoxHeros = null;
			BoxEquips = null;
			BoxItems = null;
			ErrorAnims = null;
			TranColorLines = null;
		}

		private void RecycleCardItem(Transform[] boxs)
		{
			if (boxs == null || boxs.Length < 1)
			{
				return;
			}
			for (int i = 0; i < boxs.Length; i++)
			{
				CommonCardItem commonCardItem = boxs[i].GetComponentInChildren<CommonCardItem>();
				if (commonCardItem != null)
				{
					commonCardItem.DoRecycle();
				}
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			if (intent.GetExtras() != null)
			{
				_battleType = intent.GetExtras().GetInt("battleType");
				_title = intent.GetExtras().GetString("title");
			}
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ChangeLineup);
			StartCoroutine(RefreshUICo());
		}

		private void RefreshUISync()
		{
			StartCoroutine(RefreshUICo());
		}

		private IEnumerator RefreshUICo()
		{
			yield return Constant.WaitForEndOfFrame;
			FullUI();
			yield return Constant.WaitForEndOfFrame;
			InitLineup(false);
			yield return Constant.WaitForEndOfFrame;
			CreateCardItemList(true);
			yield return 0;
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ChangeLineup);
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
			_cardModel.ClearQueryResult("TeamLineupMainLayerQuery");
			_teamLineupModel.ResetCurTeamLineup();
		}

		protected override void OnLayerResult(int requestCode, int resultCode, Intent data)
		{
			base.OnLayerResult(requestCode, resultCode, data);
			if (requestCode == 1 && resultCode == 1)
			{
				PlayErrorAnim();
			}
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("TeamLineupModel.OnQueryAllCardItem", OnQueryAllCardItem);
			UITools.ReceiveMessage("TeamLineupModel.OnRefreshTeamLineup", OnRefreshTeamLineup);
			UITools.ReceiveMessage("TeamLineupModel.OnRefreshTeamLineMainUI", OnSaveTeamLineup);
			UITools.ReceiveMessage("TeamLineupModel.OnRefreshTeamLineupCardColor", OnRefreshEquipCardColor);
			UITools.ReceiveMessage("CardController.OnRefreshCard", OnRefreshCard);
			UITools.ReceiveMessage("CardController.OnCardUpgrade", OnRefreshCard);
			UITools.ReceiveMessage("CardController.OnRefreshSkin", OnRefreshSkin);
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnRefreshCard);
			UITools.ReceiveMessage("CollectingController.CollectionItemRelockedEvent", OnCollectionItemRelockedEvent);
		}

		public void OnUnRegisterEvent()
		{
			UITools.RemoveMessage("TeamLineupModel.OnQueryAllCardItem", OnQueryAllCardItem);
			UITools.RemoveMessage("TeamLineupModel.OnRefreshTeamLineup", OnRefreshTeamLineup);
			UITools.RemoveMessage("TeamLineupModel.OnRefreshTeamLineMainUI", OnSaveTeamLineup);
			UITools.RemoveMessage("TeamLineupModel.OnRefreshTeamLineupCardColor", OnRefreshEquipCardColor);
			UITools.RemoveMessage("CardController.OnRefreshCard", OnRefreshCard);
			UITools.RemoveMessage("CardController.OnCardUpgrade", OnRefreshCard);
			UITools.RemoveMessage("CardController.OnRefreshSkin", OnRefreshSkin);
			UITools.RemoveMessage("BattleReconnectController.ReconnectEvent", OnRefreshCard);
			UITools.RemoveMessage("CollectingController.CollectionItemRelockedEvent", OnCollectionItemRelockedEvent);
		}

		private void OnCollectionItemRelockedEvent(object[] param)
		{
			if (param != null && param.Length != 0 && (CollectingType)param[0] == CollectingType.Talent)
			{
				ClearLineup();
				InitLineup(false);
			}
		}

		private void OnRefreshCard(params object[] param)
		{
			CreateCardItemList(false);
			OnRefreshTeamLineup(param);
		}

		private void OnRefreshSkin(params object[] param)
		{
			OnRefreshTeamLineup(param);
		}

		private void OnQueryAllCardItem(params object[] param)
		{
			CreateTeamLineup(param[0] as CommonCardItem);
			CreateCardItemList(false);
		}

		private void OnRefreshTeamLineup(params object[] param)
		{
			ClearLineup();
			InitLineup(false);
			CreateCardItemList(false);
			SetTopTitle();
		}

		private void OnSaveTeamLineup(params object[] param)
		{
			OnRefreshTeamLineup(param);
		}

		private void FullUI()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, _title, (UIMainUITopBars.StateMask)72, null, OnClickSaveTeamLineup, OnClickEditTeamLineupName);
			}
		}

		private void SetTopTitle()
		{
			if (_topBars != null)
			{
				_topBars.SetTitle(_teamLineupModel.GetCurTeamLineup().name);
			}
		}

		private void InitLineup(bool isEnterLayer = true)
		{
			ToggleMask.gameObject.SetActive(false);
			TeamLineupModel.TeamLineup curTeamLineup = _teamLineupModel.GetCurTeamLineup();
			_lastIsOnIndex = curTeamLineup.id;
			for (int i = 0; i < curTeamLineup.itemIDs.Count; i++)
			{
				if (curTeamLineup.itemIDs[i] != 0)
				{
					CommonCardSimple item = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", BoxItems[i]);
					item.Init(curTeamLineup.itemIDs[i], -1, -1, -1, -1);
					item.ShowStar();
					item.ShowTaskImg();
					item.SetClickAction(OnClickCardItem);
					item.SetLongClickAction(OnLongClick);
				}
			}
			for (int j = 0; j < curTeamLineup.teamLineupMembers.Count; j++)
			{
				if (!string.IsNullOrEmpty(curTeamLineup.teamLineupMembers[j].roleUid))
				{
					CommonCardSimple hero = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", BoxHeros[j]);
					hero.Init(curTeamLineup.teamLineupMembers[j].roleUid, -1, -1, -1, -1);
					hero.HideLv(true);
					hero.ShowStar();
					hero.ShowTaskImg();
					hero.SetTalentPositionOffset(Vector2.zero, 0.8f);
					hero.SetTalentIcon(curTeamLineup.teamLineupMembers[j].talentID);
					hero.SetClickAction(OnClickCardItem);
					hero.SetLongClickAction(OnLongClick);
					hero.SetAutoRefreshTalent(false);
					curTeamLineup.teamLineupMembers[j].roleID = hero.GetBaseCard().id;
				}
				if (curTeamLineup.teamLineupMembers[j].equipID == 0)
				{
					continue;
				}
				CommonCardSimple equip = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", BoxEquips[j]);
				equip.Init(curTeamLineup.teamLineupMembers[j].equipID, -1, -1, -1, -1);
				equip.ShowStar();
				equip.ShowTaskImg();
				equip.SetClickAction(OnClickCardItem);
				equip.SetLongClickAction(OnLongClick);
				if (!string.IsNullOrEmpty(curTeamLineup.teamLineupMembers[j].roleUid))
				{
					CardModel.HeroCard heroCard = _cardModel.Get(curTeamLineup.teamLineupMembers[j].roleUid) as CardModel.HeroCard;
					equip.RefreshImgFrameBg(heroCard.colorTy);
				}
			}
		}

		private void RefreshTeamInfo()
		{
			float avgMp = 0f;
			float avgLv = 0f;
			int totalStar = 0;
			_teamLineupModel.GetTeamLineupInfo(out avgMp, out avgLv, out totalStar);
			TextTeamLineupAvgMp.text = avgMp.ToString();
			TextTeamLineupAvgLv.text = avgLv.ToString();
			TextTeamLineupTotalStar.text = totalStar.ToString();
		}

		private Transform FindEmptyChildTran(Transform[] boxs)
		{
			for (int i = 0; i < boxs.Length; i++)
			{
				Transform tran = boxs[i];
				CommonCardSimple[] componentsInChildren = tran.GetComponentsInChildren<CommonCardSimple>(true);
				if (componentsInChildren == null || componentsInChildren.Length == 0)
				{
					return tran;
				}
			}
			return null;
		}

		private void CreateTeamLineup(CommonCardItem commonCardItem)
		{
			CardModel.CardItemType ty = commonCardItem.GetTy();
			Transform tran = null;
			switch (ty)
			{
			case CardModel.CardItemType.ItemCard:
				tran = FindEmptyChildTran(BoxItems);
				break;
			case CardModel.CardItemType.EquipCard:
				tran = FindEmptyChildTran(BoxEquips);
				break;
			case CardModel.CardItemType.HeroCard:
				tran = FindEmptyChildTran(BoxHeros);
				break;
			}
			if (tran == null)
			{
				return;
			}
			CommonCardSimple commonCardSimple = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", tran);
			if (ty != CardModel.CardItemType.HeroCard)
			{
				commonCardSimple.Init(commonCardItem.GetID(), -1, -1, -1, -1);
				commonCardSimple.ShowTaskImg();
				commonCardSimple.SetClickAction(OnClickCardItem);
				commonCardSimple.SetLongClickAction(OnLongClick);
				if (ty == CardModel.CardItemType.EquipCard)
				{
					OnRefreshEquipCardColor(null);
				}
			}
			else
			{
				commonCardSimple.Init(commonCardItem.GetHeroUID(), -1, -1, -1, -1);
				commonCardSimple.HideLv(true);
				commonCardSimple.ShowTaskImg();
				commonCardSimple.ShowStar();
				commonCardSimple.SetTalentPositionOffset(Vector2.zero, 0.8f);
				commonCardSimple.SetTalentIcon(FindTalentID(commonCardSimple.GetBaseCard() as CardModel.HeroCard));
				commonCardSimple.SetClickAction(OnClickCardItem);
				commonCardSimple.SetLongClickAction(OnClickHeroCard);
				commonCardSimple.SetAutoRefreshTalent(false);
				OnRefreshEquipCardColor(null);
			}
			Animator component = tran.GetComponent<Animator>();
			if (component != null)
			{
				component.enabled = true;
				component.Play("PanelBoxLeft_VFX", 0, 0f);
			}
		}

		private int FindTalentID(CardModel.HeroCard heroCard)
		{
			int talentID = heroCard.inUseTalentID;
			TeamLineupModel.TeamLineupMember teamLineupMember = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().teamLineupMembers.Find((TeamLineupModel.TeamLineupMember s) => s.roleUidLast.Equals(heroCard.uid));
			if (teamLineupMember != null)
			{
				talentID = teamLineupMember.talentIDLast;
			}
			TeamLineupModel.TeamLineupMember teamLineupMember2 = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().teamLineupMembers.Find((TeamLineupModel.TeamLineupMember s) => s.roleUid.Equals(heroCard.uid));
			if (teamLineupMember2 != null)
			{
				teamLineupMember2.talentID = talentID;
			}
			return talentID;
		}

		private void ClearLineup()
		{
			ToggleMask.gameObject.SetActive(false);
			ClearBox(BoxHeros);
			ClearBox(BoxEquips);
			ClearBox(BoxItems);
		}

		// The original inlines this loop three times in ClearLineup.
		private static void ClearBox(Transform[] boxs)
		{
			if (boxs == null || boxs.Length < 1)
			{
				return;
			}
			for (int i = 0; i < boxs.Length; i++)
			{
				CommonCardSimple commonCardSimple = boxs[i].GetComponentInChildren<CommonCardSimple>();
				if (commonCardSimple != null)
				{
					commonCardSimple.DoRecycle();
				}
			}
		}

		private void OnClickCardItem(CommonCardSimple commonCardItem)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			CardModel.CardItemType ty = commonCardItem.GetBaseCard().ty;
			string heroUID = commonCardItem.GetHeroUID();
			int iD = commonCardItem.GetID();
			commonCardItem.DoRecycle();
			switch (ty)
			{
			case CardModel.CardItemType.ItemCard:
				_teamLineupModel.DoTeamLineupForItem(iD, TeamLineupModel.TeamLineupOp.Dis);
				break;
			case CardModel.CardItemType.EquipCard:
				_teamLineupModel.DoTeamLineupForEquip(iD, TeamLineupModel.TeamLineupOp.Dis);
				OnRefreshEquipCardColor(null);
				break;
			case CardModel.CardItemType.HeroCard:
				_teamLineupModel.DoTeamLineupForHero(heroUID, TeamLineupModel.TeamLineupOp.Dis);
				OnRefreshEquipCardColor(null);
				break;
			}
			CreateCardItemList(false);
		}

		private void OnLongClick(CommonCardSimple commonCardItem)
		{
			Singleton<CardController>.Ref().ShowCardDetailInfoLayer(commonCardItem.GetBaseCard());
		}

		private void OnClickHeroCard(CommonCardSimple commonCardItem)
		{
		}

		public void OnClickEditTeamLineupName()
		{
			Singleton<TeamLineupController>.Ref().ShowTeamLineupReNameDialog(_teamLineupModel.GetCurTeamLineup().id);
		}

		public void OnClickSkinEdit()
		{
			CollectingController.ShowMyCollectingLayer();
		}

		public void OnClickSwitchBattleType()
		{
			string errorMsg = null;
			if (!_teamLineupModel.CheckTeamLineup(out errorMsg))
			{
				Singleton<TeamLineupController>.Ref().ShowTeamLineupALert(errorMsg, delegate
				{
					ResetToggle();
				}, delegate
				{
					LayerManager.CloseLayer();
					OnRefreshTeamLineup();
				});
			}
		}

		private void SwitchTeamLineupByBattleType()
		{
		}

		private void Query()
		{
			if (_cardItemTys.Count >= 1)
			{
				_cardItems = _cardModel.Query("TeamLineupMainLayerQuery", true, false, _cardItemTys.ToArray());
			}
			else if (_heroTypes.Count >= 1)
			{
				_cardItems = _cardModel.Query("TeamLineupMainLayerQuery", true, false, _heroTypes.ToArray());
			}
			else
			{
				_cardItems = _cardModel.Query("TeamLineupMainLayerQuery", true, false);
			}
		}

		private void CreateCardItemList(bool isInit = false)
		{
			Query();
			if (_cardItems == null)
			{
				return;
			}
			int num = (_cardItems.Count + Column - 1) / Column;
			ScrollView.ClearSnapData();
			if (isInit)
			{
				ScrollView.InitListView(num, OnGetItemByIndex);
				CreateMpClolrLine();
				if (num >= 1)
				{
					Singleton<TutorialController>.Ref().CheckTriggerTutorial(TutorialController.TutorialType.Lineup, "", OnTriggerTutorial);
				}
			}
			else
			{
				ScrollView.SetListItemCount(num, true);
			}
			RefreshTeamInfo();
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int i)
		{
			LoopListViewItem loopListViewItem = listView.NewListViewItem("Item");
			loopListViewItem.GetComponent<TeamLineupCardItem>().OnUpdateItem(i);
			return loopListViewItem;
		}

		public void OnClickToggleUp(ToggleButton toggleButton)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			_cardItemTys.Clear();
			_heroTypes.Clear();
			ToggleEquip.isOn = false;
			ToggleItem.isOn = false;
			for (int i = 0; i < ToggleHeros.Length; i++)
			{
				if (!(ToggleHeros[i] != null))
				{
					continue;
				}
				if (ToggleHeros[i] == toggleButton)
				{
					if (toggleButton.isOn)
					{
						_heroTypes.Add((HeroType)(i + 1));
					}
				}
				else
				{
					ToggleHeros[i].isOn = false;
				}
			}
			CreateCardItemList(false);
		}

		public void OnClickToggleDown(ToggleButton toggleButton)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			_cardItemTys.Clear();
			_heroTypes.Clear();
			ToggleButton[] toggleHeros = ToggleHeros;
			for (int i = 0; i < toggleHeros.Length; i++)
			{
				if (toggleHeros[i] != null)
				{
					toggleHeros[i].isOn = false;
				}
			}
			if (toggleButton == ToggleEquip)
			{
				if (toggleButton.isOn)
				{
					_cardItemTys.Add(CardModel.CardItemType.EquipCard);
				}
				ToggleItem.isOn = false;
			}
			else if (toggleButton == ToggleItem)
			{
				if (toggleButton.isOn)
				{
					_cardItemTys.Add(CardModel.CardItemType.ItemCard);
				}
				ToggleEquip.isOn = false;
			}
			CreateCardItemList(false);
		}

		private void OnClickSaveTeamLineup()
		{
			string errorMsg = null;
			if (_teamLineupModel.CheckTeamLineup(out errorMsg))
			{
				Lineup lineup = _teamLineupModel.ChangeTeamLineup2Protocol(_teamLineupModel.GetCurTeamLineup());
				Singleton<TeamLineupController>.Ref().OnReq1201(lineup, delegate(AddField s)
				{
					LayerManager.CloseLayer();
					UITools.DispatchMessage("TeamLineupModel.OnEventExitAndSaveTeamLineup");
				}, true);
				Singleton<PlayerController>.Ref().OnReq1618(404);
			}
			else
			{
				Singleton<TeamLineupController>.Ref().ShowTeamLineupALert(errorMsg, null, delegate
				{
					LayerManager.CloseLayer();
					LayerManager.CloseLayer();
				});
			}
		}

		public void OnClickCreateDailog()
		{
			Singleton<TeamLineupController>.Ref().ShowTeamLineupCreateDialog();
		}

		public void OnClickSwitchTeam(int index)
		{
			ChangeToggleTextColor(index);
			if (_isAutoTouchToggle)
			{
				_isAutoTouchToggle = false;
			}
			else
			{
				if (_lastIsOnIndex == -1)
				{
					return;
				}
				if (Toggles[index].isOn)
				{
					ToggleMask.gameObject.SetActive(true);
					if (_lastIsOnIndex != -1)
					{
						PlayToggleAudio();
						SwitchTeamLineup(index);
					}
				}
				else if (_lastIsOnIndex != -1)
				{
					_lastIsOnIndex = index;
				}
			}
		}

		private void PlayToggleAudio()
		{
			if (_isInitToggle)
			{
				_isInitToggle = false;
			}
			else
			{
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			}
		}

		private void ChangeToggleTextColor(int index)
		{
			Color color = default(Color);
			Toggle toggle = Toggles[index];
			ColorUtility.TryParseHtmlString(toggle.isOn ? _colorAry[0] : _colorAry[1], out color);
			toggle.GetComponentInChildren<Text>().color = color;
		}

		private void ResetToggle()
		{
			int lastIsOnIndex = _lastIsOnIndex;
			_lastIsOnIndex = -1;
			Toggles[lastIsOnIndex].isOn = true;
			ToggleMask.gameObject.SetActive(false);
			_lastIsOnIndex = 0;
		}

		private void CreateMpClolrLine()
		{
			CleanMpClolrLine();
			_teamLineupModel.DoTeamLineupColorLine();
			int maxColorLineMp = _teamLineupModel.GetMaxColorLineMp();
			if (maxColorLineMp == 0)
			{
				return;
			}
			foreach (KeyValuePair<int, List<int>> item in _teamLineupModel.GetcolorLineDict())
			{
				TranColorLines[item.Key].fillAmount = (float)item.Value.Count / (float)maxColorLineMp;
			}
		}

		private void RefreshMpClolrLine()
		{
			CreateMpClolrLine();
		}

		private void CleanMpClolrLine()
		{
			for (int i = 0; i < TranColorLines.Length; i++)
			{
				TranColorLines[i].fillAmount = 0f;
			}
		}

		private void OnRefreshEquipCardColor(object[] param)
		{
			if (BoxEquips == null)
			{
				return;
			}
			for (int i = 0; i < BoxEquips.Length; i++)
			{
				CommonCardSimple equip = BoxEquips[i].GetComponentInChildren<CommonCardSimple>();
				if (!(equip != null))
				{
					continue;
				}
				CommonCardSimple hero = BoxHeros[i].GetComponentInChildren<CommonCardSimple>();
				if (hero != null)
				{
					CardModel.HeroCard heroCard = hero.GetBaseCard() as CardModel.HeroCard;
					if (heroCard != null)
					{
						equip.RefreshImgFrameBg(heroCard.colorTy);
					}
				}
				else
				{
					equip.RefreshImgFrameBg(0);
				}
			}
			CreateMpClolrLine();
		}

		private void PlayErrorAnim()
		{
			int[] array = _teamLineupModel.CheckTeamLineupErrorPos();
			for (int i = 0; i < array.Length; i++)
			{
				ErrorAnims[i].gameObject.SetActive(false);
				if (array[i] == 1)
				{
					ErrorAnims[i].gameObject.SetActive(true);
				}
			}
		}

		private void SaveCurTeamLineup(Action callback)
		{
			Lineup lineup = _teamLineupModel.ChangeTeamLineup2Protocol(_teamLineupModel.GetCurTeamLineup());
			Singleton<TeamLineupController>.Ref().OnReq1201(lineup, delegate
			{
				if (callback != null)
				{
					callback();
				}
			}, true);
		}

		private void SaveNextTeamLineup(int index)
		{
			TeamLineupModel.TeamLineup teamLineup = _teamLineupModel.Get(_battleType, index);
			if (teamLineup != null)
			{
				Lineup lineup = _teamLineupModel.ChangeTeamLineup2Protocol(teamLineup);
				Singleton<TeamLineupController>.Ref().OnReq1201(lineup, delegate
				{
					CreateMpClolrLine();
					UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineMainUI");
				}, true);
			}
		}

		private void SwitchTeamLineup(int index)
		{
			string errorMsg = null;
			if (_teamLineupModel.CheckTeamLineup(out errorMsg))
			{
				SaveCurTeamLineup(delegate
				{
					if (_teamLineupModel.GetCurTeamLineup().id == index)
					{
						ToggleMask.gameObject.SetActive(false);
					}
					else
					{
						SaveNextTeamLineup(index);
					}
				});
				return;
			}
			Singleton<TeamLineupController>.Ref().ShowTeamLineupALert(errorMsg, delegate
			{
				ResetToggle();
			}, delegate
			{
				LayerManager.CloseLayer();
				SaveNextTeamLineup(index);
			});
		}

		private void OnTriggerTutorial()
		{
			Singleton<TutorialController>.Ref().TriggerTutorial(TutorialController.TutorialType.AvailableCardsForLineup);
		}

		public void OnClickAvgLvTips(int type)
		{
			switch (type)
			{
			case 0:
				UITools.ShowItemTips(LanguageMgr.LanguageUI("UI_Lobby_TeamLineupMainLayer_Prefab_1"), LanguageMgr.LanguageUI("UI_Lobby_TeamLineupMainLayer_Prefab_2"), 1);
				break;
			case 2:
				UITools.ShowItemTips(LanguageMgr.LanguageUI("UI_Lobby_TeamLineupMainLayer_Prefab_3"), LanguageMgr.LanguageUI("UI_Lobby_TeamLineupMainLayer_Prefab_4"), 1);
				break;
			case 1:
				UITools.ShowItemTips(LanguageMgr.LanguageUI("UI_Lobby_TeamLineupMainLayer_Prefab_5"), LanguageMgr.LanguageUI("UI_Lobby_TeamLineupMainLayer_Prefab_6"), 1);
				break;
			}
		}
	}
}
