// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UISocialGroupItem: Init). Nothing left PORT?.
using Game.Model;
using SuperScrollView;
using Tools;

namespace Game.UI.Logic
{
	public class UISocialGroupItem : LoopListViewItem
	{
		public SocialModel.SocialType Type;

		public const int MAX_ITEMS_PER_GROUP = 2;

		public UISocialItem[] Socials;

		public void Init(int startIndex, int length = 2)
		{
			SocialModel.Socials socials = Singleton<SocialModel>.Ref().Get(Type);
			if (socials == null || socials.Count <= startIndex)
			{
				return;
			}
			for (int i = 0; i < MAX_ITEMS_PER_GROUP; i++)
			{
				Socials[i].social = socials.Get(startIndex + i);
				Socials[i].gameObject.SetActive(i < length);
			}
		}
	}
}
