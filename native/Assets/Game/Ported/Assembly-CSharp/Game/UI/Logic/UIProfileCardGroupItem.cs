// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileCardGroupItem). All methods ported (incl. ctor field initializers).
using Game.Model;
using SuperScrollView;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIProfileCardGroupItem : LoopListViewItem
	{
		public const int MAX_ITEMS_PER_GROUP = 2;

		public UIProfileItem[] profileItem;

		[HideInInspector]
		public UIProfileCardRecordView.SelectCardType SelectCard = UIProfileCardRecordView.SelectCardType.AllCard;

		[HideInInspector]
		public int SelectSesson = -1;

		[HideInInspector]
		public UIProfileCardRecordView.SelectModeType SelectMode = UIProfileCardRecordView.SelectModeType.AllMode;

		[HideInInspector]
		public PlayerModel.Profile Profile;

		public void Init(int startIndex, int length = 2)
		{
			for (int i = 0; i < 2; i++)
			{
				bool show = i < length;
				PlayerModel.Profile.ItemProfile data = GetData(startIndex + i);
				show = show && data != null;
				profileItem[i].ItemProfile = show ? data : null;
				profileItem[i].gameObject.SetActive(show);
			}
		}

		private int GetCardItemType()
		{
			switch (SelectCard)
			{
			case UIProfileCardRecordView.SelectCardType.HeroCard:
				return 3;
			case UIProfileCardRecordView.SelectCardType.EquipCard:
				return 5;
			case UIProfileCardRecordView.SelectCardType.ItemCard:
				return 6;
			default:
				return -1;
			}
		}

		private PlayerModel.Profile.ItemProfile GetData(int index)
		{
			if (Profile != null && Profile.cardProfiles != null && Profile.cardProfiles.Count > index)
			{
				return Profile.cardProfiles[index];
			}
			return null;
		}
	}
}
