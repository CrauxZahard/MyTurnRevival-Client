// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendLineupDialogLayer). All methods ported, incl. the ctor
// initializers (_colorAry, _battleType = 1).
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendLineupDialogLayer : BaseDialogLayer
	{
		public Transform Grid;

		public GameObject LineupItemPrefab;

		public RectTransform[] Items;

		public RectTransform[] Heros;

		public RectTransform[] Equips;

		public Toggle[] Toggles;

		public Text TeamLineupAvgMpTxt;

		public const string FriendIDKey = "friendID";

		public const string BattleTypeKey = "battleTypeKey";

		public const string OnSelectedLineupActionKey = "OnSelectedLineupAction";

		public const string OnRefusedFightingActionKey = "OnRefusedFightingAction";

		private const int FIXED_COLUMN_COUNT = 5;

		private string[] _colorAry = new string[2] { "#562606", "#A56C47" };

		private TeamLineupModel _teamLineupModel;

		protected FriendController _friendController;

		private int _friendID;

		private int _battleType = 1;

		private bool _initialized;

		private Action<int> _onSelectedLineupAction;

		private Action<int> _onRefusedFightingAction;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			_friendID = extras.GetInt("friendID");
			_battleType = extras.GetInt("battleTypeKey");
			_onSelectedLineupAction = (Action<int>)extras.GetObject("OnSelectedLineupAction");
			_onRefusedFightingAction = (Action<int>)extras.GetObject("OnRefusedFightingAction");
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			_friendController = Singleton<FriendController>.Ref();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.WaitBattle);
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			_teamLineupModel = null;
			_friendController = null;
			_onSelectedLineupAction = null;
			_onRefusedFightingAction = null;
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("FriendController.FriendFightEvent", OnFriendFightEvent);
		}

		private void OnFriendFightEvent(object[] param)
		{
			if (param == null || param.Length < 1)
			{
				return;
			}
			switch ((FriendModel.EnumFriendFight)param[1])
			{
			case FriendModel.EnumFriendFight.MatchEnd:
				break;
			case FriendModel.EnumFriendFight.Refuse:
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_49"));
				break;
			case FriendModel.EnumFriendFight.Cancel:
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_42"));
				break;
			default:
				return;
			}
			OnCloseLayer();
		}

		private void InitUI()
		{
			TeamLineupModel.TeamLineup curTeamLineup = _teamLineupModel.GetCurTeamLineup();
			int index = (curTeamLineup != null) ? curTeamLineup.id : 0;
			Toggles[index].isOn = true;
			if (curTeamLineup != null)
			{
				InitLineup(curTeamLineup);
			}
			_friendController.chooseItemIdx = index;
			_friendController.chooseBattleType = _battleType;
			_initialized = true;
		}

		private void InitLineup(TeamLineupModel.TeamLineup teamLineup = null)
		{
			RefreshTeamInfo(teamLineup);
			ClearItems(Items);
			ClearItems(Heros);
			ClearItems(Equips);
			if (teamLineup == null)
			{
				return;
			}
			for (int i = 0; i < teamLineup.itemIDs.Count; i++)
			{
				if (teamLineup.itemIDs[i] != 0)
				{
					CommonCardSimple item = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", Items[i]);
					item.Init(teamLineup.itemIDs[i]);
					item.HideRarity(true);
				}
			}
			for (int j = teamLineup.teamLineupMembers.Count - 1; j >= 0; j--)
			{
				if (!string.IsNullOrEmpty(teamLineup.teamLineupMembers[j].roleUid))
				{
					CommonCardSimple hero = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", Heros[j]);
					hero.Init(teamLineup.teamLineupMembers[j].roleUid);
					hero.HideRarity(true);
				}
				if (teamLineup.teamLineupMembers[j].equipID != 0)
				{
					CommonCardSimple equip = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", Equips[j]);
					equip.Init(teamLineup.teamLineupMembers[j].equipID);
				}
			}
			RefreshEquipCardColor();
		}

		private void RefreshEquipCardColor()
		{
			for (int i = 0; i < Equips.Length; i++)
			{
				CommonCardSimple equip = Equips[i].GetComponentInChildren<CommonCardSimple>();
				if (equip != null)
				{
					CommonCardSimple hero = Heros[i].GetComponentInChildren<CommonCardSimple>();
					int colorTy = (hero != null && hero.GetBaseCard() != null) ? hero.GetBaseCard().colorTy : 0;
					equip.RefreshImgFrameBg(colorTy);
				}
			}
		}

		private void RefreshTeamInfo(TeamLineupModel.TeamLineup teamLineup = null)
		{
			float avgMp = 0f;
			float avgLv = 0f;
			int totalStar = 0;
			_teamLineupModel.GetTeamLineupInfo(out avgMp, out avgLv, out totalStar, teamLineup);
			TeamLineupAvgMpTxt.text = avgMp.ToString();
		}

		private void PlayToggleAudio()
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
		}

		private void ChangeToggleTextColor(int index)
		{
			Color color = default(Color);
			Toggle toggle = Toggles[index];
			ColorUtility.TryParseHtmlString(toggle.isOn ? _colorAry[0] : _colorAry[1], out color);
			toggle.GetComponentInChildren<Text>().color = color;
		}

		private void ClearItems(RectTransform[] items)
		{
			for (int i = 0; i < items.Length; i++)
			{
				CommonCardSimple card = items[i].GetComponentInChildren<CommonCardSimple>();
				if (card != null)
				{
					card.DoRecycle();
				}
			}
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerByName(new Intent(LayerType.FriendLineupDialogLayer));
		}

		public void OnClickSwitchTeam(int index)
		{
			ChangeToggleTextColor(index);
			if (Toggles[index].isOn && _initialized)
			{
				PlayToggleAudio();
			}
			_friendController.chooseItemIdx = index;
			_friendController.chooseBattleType = _battleType;
			InitLineup(_teamLineupModel.Get(_battleType, index));
		}

		public void OnClickGoBattle()
		{
			string errorMsg = null;
			TeamLineupModel.TeamLineup teamLineup = _teamLineupModel.Get(_battleType, _friendController.chooseItemIdx);
			if (_teamLineupModel.CheckTeamLineup(out errorMsg, teamLineup))
			{
				_onSelectedLineupAction?.Invoke(_friendID);
				OnCloseLayer();
			}
			else
			{
				UITools.ShowAlert(errorMsg, null, "");
			}
		}

		public void OnClickRefuse()
		{
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("friend_44"));
			_onRefusedFightingAction?.Invoke(_friendID);
			OnCloseLayer();
		}
	}
}
