// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileBattleRecordGroupItem). All methods ported.
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using SuperScrollView;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIProfileBattleRecordGroupItem : LoopListViewItem
	{
		public const int MAX_ITEMS_PER_GROUP = 2;

		public UIBattleProfileItem[] BattleItem;

		[HideInInspector]
		public PlayerModel.Profile Profile;

		public void Init(int startIndex, int length = 2)
		{
			for (int i = 0; i < 2; i++)
			{
				bool show = i < length;
				object data = GetData(startIndex + i);
				BattleItem[i].UserId = (Profile != null) ? Profile.userId : 0;
				show = show && data != null;
				BattleItem[i].ItemProfile = show ? (data as BattleRecord) : null;
				BattleItem[i].gameObject.SetActive(show);
			}
		}

		private object GetData(int index)
		{
			if (Profile != null && Profile.records != null && index >= 0 && Profile.records.Count > index)
			{
				return Profile.records[index];
			}
			return null;
		}

		private BattleRecordLineup GetLineups(RepeatedField<BattleRecordLineup> lineups)
		{
			if (lineups == null)
			{
				return null;
			}
			int userId = (Profile != null) ? Profile.userId : 0;
			BattleRecordLineup result = null;
			foreach (BattleRecordLineup lineup in lineups)
			{
				if (userId != lineup.UserId)
				{
					result = lineup;
				}
			}
			return result;
		}
	}
}
