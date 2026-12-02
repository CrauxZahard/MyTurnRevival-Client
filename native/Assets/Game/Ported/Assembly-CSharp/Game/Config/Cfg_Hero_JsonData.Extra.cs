// Not ported yet: the members of Cfg_Hero_JsonData outside the generated config pattern (stubs from the rip).
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;

namespace Game.Config
{
	public partial class Cfg_Hero_JsonData
	{
		private static readonly string[] ms_RareName;

		private static readonly string[] ms_HeroTypeName;

		public HeroType eHeroType
		{
			get
			{
				// Ported (2.1 arm64).
				return (HeroType)heroType;
			}
		}

		public string GetRareName()
		{
			return null;
		}

		public string GetHeroTypeName()
		{
			return null;
		}

		// Ported (2.1 arm64).
		public string GetHeroCV()
		{
			Game.Manager.LanguageMgr languageMgr = Tools.Singleton<Game.Manager.LanguageMgr>.Ref();
			string languageShort = languageMgr.GetLanguageShort(Tools.Singleton<Game.Manager.LanguageMgr>.Ref().GetVocalLanguage());
			return Game.Manager.LanguageMgr.Language(hero_cv.Replace("{0}", languageShort));
		}

		public void Refresh()
		{
		}

		// Ported (2.1 arm64): the skin getters below (no null check on the skin config, like the original).
		public string GetModel(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).model;
		}

		public string GetUIem(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).uiem;
		}

		public string GetSkinProtrait(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).skinProtrait;
		}

		public string GetThinkingVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).thinkingVoice;
		}

		public string GetTimingVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).timingVoice;
		}

		public string GetManaVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).manaVoice;
		}

		public string GetBanningVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).banningVoice;
		}

		public string GetReadyVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).readyVoice;
		}

		public string GetThinkingWords(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).thinkingWords;
		}

		public string GetTimingWords(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).timingWords;
		}

		public string GetManaWords(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).manaWords;
		}

		public string GetBanningWords(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).banningWords;
		}

		public string GetReadyWords(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).readyWords;
		}

		public string GetDieVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).dieVoice;
		}

		public string GetHitVoice1(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).hit1Voice;
		}

		public string GetHitVoice2(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).hit2Voice;
		}

		public string GetHitVoice3(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).hit3Voice;
		}

		public string GetSuperSkillPortrait(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).superSkillPortrait;
		}

		public string GetPeakPortrait(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).peakPortrait;
		}

		public string GetBattleLifeIcon(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).battleLifeIcon;
		}

		public string GetBattleSettlementIcon(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).battleSettlementIcon;
		}

		public string GetVsProtraitVoice(int skinID)
		{
			return Game.Model.SkinModel.FindSkinCfgData(skinID, hero_id).vsProtrait;
		}
	}
}
