// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelHeroProfileLayer). All methods ported.
// Revival: none needed.
using Tools;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UITutorialLevelHeroProfileLayer : UITutorialLevelProfileBaseLayer
	{
		public UITutorialLevelHeroProfileItem Left;

		public UITutorialLevelHeroProfileItem Right;

		public Position[] Positions;

		private const string SKILL_LANGUAGE_KEY_FORMAT = "UI_TutorialLevel_HeroSkill_{0}";

		private const string IMG_LANGUAGE_KEY_FORMAT = "UI_Tutorial_Char_{0}";

		private const string TITLE_IMG_LANGUAGE_KEY_FORMAT = "UI_Tutorial_Char_Title_{0}";

		private const string SKILL_IMG_LANGUAGE_KEY_FORMAT = "UI_Tutorial_Char_Skill_{0}";

		private const int MAX_HITEM_COUNT = 2;

		protected override void InitUI()
		{
			if (_cardDetailList.Count < 1)
			{
				return;
			}
			if (_cardDetailList.Count <= 1)
			{
				CardModel.CardDetail item = Singleton<CardModel>.Ref().CreateSingleCardDetail(110001, 0, -1, 0, 1);
				_cardDetailList.Insert(0, item);
			}
			Left.profile = Format(_cardDetailList[0]);
			Right.profile = (_cardDetailList.Count >= 2) ? Format(_cardDetailList[1]) : null;
		}

		private TutorialModel.TutorialLevelHeroProfileItem Format(CardModel.CardDetail cardDetail)
		{
			if (cardDetail == null)
			{
				return null;
			}
			string title_language = string.Format("UI_Tutorial_Char_Title_{0}", cardDetail.id);
			string skill_language = string.Format("UI_Tutorial_Char_Skill_{0}", cardDetail.id);
			string imgPath = LanguageMgr.LanguageUI(string.Format("UI_Tutorial_Char_{0}", cardDetail.id));
			return new TutorialModel.TutorialLevelHeroProfileItem(string.Empty, title_language, skill_language, imgPath, Vector3.zero);
		}

		protected override global::Game.UI.UIMgr.LayerType LayerType()
		{
			if (Singleton<TutorialModel>.Ref().CurTutorialLevel() == TutorialModel.TutorialLevel.Level2)
			{
				return global::Game.UI.UIMgr.LayerType.UI_TutorialLevel_Hero_Profile_1;
			}
			return global::Game.UI.UIMgr.LayerType.UI_TutorialLevel_Hero_Profile_2;
		}

		public override void OnClose()
		{
			OnCloseLayer();
			TutorialController.Log(10, Singleton<TutorialModel>.Ref().CurTutorialLevel() - 1);
		}
	}
}
