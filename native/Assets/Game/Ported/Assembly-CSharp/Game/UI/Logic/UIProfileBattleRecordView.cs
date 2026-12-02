// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileBattleRecordView incl. <InitBattleRecordListViewCo>d__12). All methods ported.
using System.Collections;
using System.Collections.Generic;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Profile_BattleRecordPanel_Prefab")]
	public class UIProfileBattleRecordView : UIView<UIProfileBattleRecordView>
	{
		public LoopListView LoopListView;

		public GameObject EmptyObj;

		private const string BattleItem = "BattleItem";

		private PlayerModel.Profile _profile;

		private PlayerModel _playerModel;

		private PlayerController _playerController;

		protected override void Awake()
		{
			base.Awake();
			_playerController = Singleton<PlayerController>.Ref();
			_playerModel = Singleton<PlayerModel>.Ref();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		public override void OnLeave()
		{
			base.OnLeave();
		}

		private void InitUI()
		{
			EmptyObj.SetActive(GetTotalGroupItemCount() == 0);
			InitBattleRecordListViewAsync();
		}

		private void InitBattleRecordListViewAsync()
		{
			StopCoroutine("InitBattleRecordListViewCo");
			StartCoroutine("InitBattleRecordListViewCo");
		}

		private IEnumerator InitBattleRecordListViewCo()
		{
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			InitList();
		}

		private void InitList()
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
			ReqPlayerNameProto();
		}

		private void ReqPlayerNameProto()
		{
			List<int> list = new List<int>();
			foreach (BattleRecord record in _profile.records)
			{
				BattleRecordLineup opponent = SetLineups(record.Lineups);
				// The original has no null check on the opponent lineup here.
				if (opponent.UserId >= 10000 && !list.Contains(opponent.UserId))
				{
					// The original calls this and ignores the result.
					Singleton<PlayerNameModel>.Ref().GetPlayerNameData(opponent.UserId);
					list.Add(opponent.UserId);
				}
			}
			PlayerNameFactory.OnReqProtePlayerName(list);
		}

		private BattleRecordLineup SetLineups(RepeatedField<BattleRecordLineup> lineups)
		{
			if (lineups == null)
			{
				return null;
			}
			BattleRecordLineup result = null;
			foreach (BattleRecordLineup lineup in lineups)
			{
				if (_profile.userId != lineup.UserId)
				{
					result = lineup;
				}
			}
			return result;
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= GetTotalGroupItemCount())
			{
				return null;
			}
			int startIndex = index * 2;
			int length = Mathf.Min(GetTotalItemDataCount() - startIndex, 2);
			LoopListViewItem loopListViewItem = listView.NewListViewItem("BattleItem");
			if (loopListViewItem != null)
			{
				UIProfileBattleRecordGroupItem groupItem = loopListViewItem as UIProfileBattleRecordGroupItem;
				groupItem.Profile = _profile;
				groupItem.Init(startIndex, length);
			}
			return loopListViewItem;
		}

		private int GetTotalItemDataCount()
		{
			if (_profile != null && _profile.records != null)
			{
				return _profile.records.Count;
			}
			return 0;
		}

		private int GetTotalGroupItemCount()
		{
			return (GetTotalItemDataCount() + 1) / 2;
		}
	}
}
