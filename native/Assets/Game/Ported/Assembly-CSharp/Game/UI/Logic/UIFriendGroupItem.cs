// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupItem). All methods ported.
using Game.Model;
using SuperScrollView;
using Tools;

namespace Game.UI.Logic
{
	public class UIFriendGroupItem : LoopListViewItem
	{
		public const int MAX_ITEMS_PER_GROUP = 2;

		public UIFriendItem[] Friends;

		public void Init(int startIndex, int length = 2)
		{
			FriendModel friendModel = Singleton<FriendModel>.Ref();
			if (friendModel._friends == null || friendModel._friends.Count <= startIndex)
			{
				return;
			}
			for (int i = 0; i < MAX_ITEMS_PER_GROUP; i++)
			{
				UIFriendItem item = Friends[i];
				FriendModel.Friend f = i < length ? friendModel._friends[startIndex + i] : null;
				item.friend = f;
				Friends[i].gameObject.SetActive(i < length);
			}
		}
	}
}
