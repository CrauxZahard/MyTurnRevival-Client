// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIOfficialCircleMomentItem). All methods ported.
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIOfficialCircleMomentItem : UIFriendGroupMomentItem
	{
		public Image AttachedPic;

		public LayoutElement AttachedPicLayout;

		protected override int Max_Lines
		{
			get
			{
				return int.MaxValue;
			}
		}

		public override void InitUI()
		{
			if (Moment != null)
			{
				string imagePath = ((MomentModel.OfficicalTweetModel)Moment).ImagePath;
				AttachedPic.gameObject.SetActive(!string.IsNullOrEmpty(imagePath));
				if (!string.IsNullOrEmpty(imagePath))
				{
					Sprite sprite = UITools.LoadObject<Sprite>(imagePath);
					AttachedPic.sprite = sprite;
					float height = 0f;
					if (sprite != null)
					{
						// PORT?: the two Rect getters are inlined (0x1df3390 / 0x1df3380); read as height / width, which keeps
						// the picture's aspect ratio at the layout's preferred width.
						height = AttachedPicLayout.preferredWidth * sprite.rect.height / sprite.rect.width;
					}
					AttachedPicLayout.preferredHeight = height;
				}
			}
			base.InitUI();
		}

		protected override void CreatePlayerName()
		{
			base.CreatePlayerName();
			if (_playerNameBase != null && _playerNameBase.PlayName != null)
			{
				_playerNameBase.PlayName.Official = true;
			}
		}

		protected override void OnAvatarClicked(int userId)
		{
			if (!IsInteractionForbbidden() && Moment != null)
			{
				ShowOfficialIDProfile(new MomentModel.OfficicalTweetModel.OfficialIDProfile(Moment.NickName, Moment.Avatar, ((MomentModel.OfficicalTweetModel)Moment).Profile));
			}
		}

		public static void ShowOfficialIDProfile(MomentModel.OfficicalTweetModel.OfficialIDProfile officialIDProfile)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_OfficialCircle_Profile);
			intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
			Bundle bundle = new Bundle();
			bundle.PutObject("OfficialIDProfile", officialIDProfile);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}
	}
}
