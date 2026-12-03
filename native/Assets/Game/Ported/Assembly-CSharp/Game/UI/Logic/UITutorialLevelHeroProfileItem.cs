// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelHeroProfileItem). All methods ported. Revival: none needed.
using Tools;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialLevelHeroProfileItem : MonoBehaviour
	{
		public Image HeroTitle;

		public Image Skill;

		public Image Img;

		private TutorialModel.TutorialLevelHeroProfileItem _profile;

		public TutorialModel.TutorialLevelHeroProfileItem profile
		{
			get
			{
				return _profile;
			}
			set
			{
				_profile = value;
				InitUI();
			}
		}

		private void InitUI()
		{
			if (_profile != null)
			{
				HeroTitle.sprite = UITools.LoadObject<Sprite>(_profile.title);
				HeroTitle.SetNativeSize();
				Skill.sprite = UITools.LoadObject<Sprite>(_profile.skill);
				Skill.SetNativeSize();
			}
		}
	}
}
