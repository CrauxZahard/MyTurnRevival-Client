// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileCardRecordView). All methods ported (incl. ctor field initializers).
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Profile_CardRecordPanel_Prefab")]
	public class UIProfileCardRecordView : UIView<UIProfileCardRecordView>
	{
		public enum SelectCardType
		{
			AllCard = -1,
			HeroCard = 0,
			EquipCard = 1,
			ItemCard = 2,
			Count = 3
		}

		public enum SelectSeasonType
		{
			AllSeason = -1,
			CurrSeason = 0,
			PreSeason = 1,
			Count = 2
		}

		public enum SelectModeType
		{
			AllMode = -1,
			StandMode = 0,
			PeakMode = 1,
			ArenaMode = 2,
			Count = ArenaMode
		}

		public LoopListView LoopListView;

		public Text TxtCardType;

		public Text TxtSeason;

		public Text TxtBattleType;

		private const string ProfileItem = "ProfileItem";

		private PlayerModel.Profile _profile;

		private PlayerModel _playerModel;

		private PlayerController _playerController;

		private ProfileLayer.ProfileType _profileType = ProfileLayer.ProfileType.Hero;

		private int _selectCardType = -1;

		private int _selectSeason = -1;

		private int _selectBattleType = -1;

		private int _curSeason;

		protected override void Awake()
		{
			base.Awake();
			_playerController = Singleton<PlayerController>.Ref();
			_playerModel = Singleton<PlayerModel>.Ref();
			_curSeason = GetSeasonId();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			InitUI();
		}

		public override void OnLeave()
		{
			base.OnLeave();
		}

		private void InitUI()
		{
			InitList();
		}

		private void InitList()
		{
			InitDefaultSelect();
			OnRereshList();
		}

		private void InitDefaultSelect()
		{
			TxtCardType.text = GetCardTypeName();
			TxtSeason.text = GetSeasonName();
			TxtBattleType.text = GetBattleTypeName();
		}

		private void OnRereshList()
		{
			if (LoopListView != null)
			{
				LoopListView.ClearSnapData();
				if (LoopListView.IsListViewInited)
				{
					LoopListView.SetListItemCount(GetTotalGroupItemCount(), true);
				}
				else
				{
					LoopListView.InitListView(GetTotalGroupItemCount(), OnGetItemByIndex, null);
				}
			}
		}

		private int GetSeasonId()
		{
			long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
			Cfg_ActiveSeason_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ActiveSeason_Json.json") as Cfg_ActiveSeason_JsonReader;
			if (reader != null)
			{
				foreach (KeyValuePair<int, Cfg_ActiveSeason_JsonData> item in reader.DataInFile)
				{
					if (serverTime >= item.Value.beginDate && serverTime < item.Value.endDate)
					{
						return item.Key;
					}
				}
			}
			return 1;
		}

		private int GetSelectSeasonId()
		{
			switch (_selectSeason)
			{
			case 0:
				return _curSeason;
			case 1:
				return _curSeason - 1;
			default:
				return -1;
			}
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= GetTotalGroupItemCount())
			{
				return null;
			}
			int startIndex = index * 2;
			int length = Mathf.Min(GetTotalItemDataCount() - startIndex, 2);
			LoopListViewItem loopListViewItem = listView.NewListViewItem("ProfileItem");
			if (loopListViewItem != null)
			{
				UIProfileCardGroupItem groupItem = loopListViewItem as UIProfileCardGroupItem;
				groupItem.SelectCard = (SelectCardType)_selectCardType;
				groupItem.SelectSesson = GetSelectSeasonId();
				groupItem.SelectMode = (SelectModeType)_selectBattleType;
				groupItem.Profile = _profile;
				groupItem.Init(startIndex, length);
			}
			return loopListViewItem;
		}

		private int GetTotalItemDataCount()
		{
			if (_profile == null)
			{
				return 0;
			}
			int cardType;
			switch (_selectCardType)
			{
			case 0:
				cardType = 3;
				break;
			case 1:
				cardType = 5;
				break;
			case 2:
				cardType = 6;
				break;
			default:
				cardType = -1;
				break;
			}
			_profile.CreateCardsProfiles(cardType, GetSelectSeasonId(), _selectBattleType);
			if (_profile.cardProfiles != null)
			{
				return _profile.cardProfiles.Count;
			}
			return 0;
		}

		private int GetTotalGroupItemCount()
		{
			return (GetTotalItemDataCount() + 1) / 2;
		}

		private void CreateRoleProfilesIfNeed()
		{
			if (_profile != null && (_profile.roleProfiles == null || _profile.roleProfiles.Count <= 0))
			{
				_profile.CreateRoleProfiles();
			}
		}

		private void CreateEquipProfilesIfNeed()
		{
			if (_profile != null && (_profile.equipProfiles == null || _profile.equipProfiles.Count <= 0))
			{
				_profile.CreateEquipProfiles();
			}
		}

		private string GetCardTypeName()
		{
			string result = LanguageMgr.LanguageUI("UI_MainProfile_Tips15");
			switch (_selectCardType)
			{
			case -1:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips15");
				break;
			case 0:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips16");
				break;
			case 1:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips17");
				break;
			case 2:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips18");
				break;
			}
			return result;
		}

		private string GetSeasonName()
		{
			string result = LanguageMgr.LanguageUI("UI_MainProfile_Tips19");
			switch (_selectSeason)
			{
			case -1:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips19");
				break;
			case 0:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips20");
				break;
			case 1:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips21");
				break;
			}
			return result;
		}

		private string GetBattleTypeName()
		{
			string result = LanguageMgr.LanguageUI("UI_MainProfile_Tips22");
			switch (_selectBattleType)
			{
			case -1:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips22");
				break;
			case 0:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips23");
				break;
			case 1:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips25");
				break;
			case 2:
				result = LanguageMgr.LanguageUI("UI_MainProfile_Tips24");
				break;
			}
			return result;
		}

		public void OnClickCardType()
		{
			_selectCardType = (_selectCardType + 1 > 2) ? (-1) : (_selectCardType + 1);
			TxtCardType.text = GetCardTypeName();
			OnRereshList();
		}

		public void OnClickSeason()
		{
			_selectSeason = (_selectSeason + 1 > 1) ? (-1) : (_selectSeason + 1);
			TxtSeason.text = GetSeasonName();
			OnRereshList();
		}

		public void OnClickBattleType()
		{
			_selectBattleType = (_selectBattleType + 1 > 1) ? (-1) : (_selectBattleType + 1);
			TxtBattleType.text = GetBattleTypeName();
			OnRereshList();
		}
	}
}
