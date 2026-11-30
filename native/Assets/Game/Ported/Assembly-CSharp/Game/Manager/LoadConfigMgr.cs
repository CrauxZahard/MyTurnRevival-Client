// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.LoadConfigMgr incl. <>c and <LoadCfgAsync>b__70_1). All ported.
// REVIVAL: LoadAll loads _configNameAry with LoadCfg (sequential) instead of LoadCfgAsync (docs/CLIENT_PATCHES.md);
// LoadCfgAsync itself is kept as in the original.
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Game.Config;
using Tools;
using UnityEngine;

namespace Game.Manager
{
	public class LoadConfigMgr
	{
		[StructLayout(LayoutKind.Sequential, Size = 16)]
		private struct TmpCfg
		{
			public string name;

			public string jsonValue;
		}

		private CfgMgr _mCfgMgr;

		public const string _configBasePath = "Assets/HotRes/Cfg/";

		public const string CFGGlobalConfig = "Cfg_GlobalConfig_Json.json";

		public const string CFGResourceCode = "Cfg_ResourceCode_Json.json";

		public const string CFGHero = "Cfg_Hero_Json.json";

		public const string CFGHeroSkin = "Cfg_HeroSkin_Json.json";

		public const string CFGHeroTalent = "Cfg_HeroTalent_Json.json";

		public const string CFGHeroTalentConsume = "Cfg_HeroTalentConsume_Json.json";

		public const string CFGSkillDefine = "Cfg_SkillDefine_Json.json";

		public const string CFGSkillState = "Cfg_SkillState_Json.json";

		public const string CFGSkillEffect = "Cfg_SkillEffect_Json.json";

		public const string CFGAudio = "Cfg_Audio_Json.json";

		public const string CFGLanguage = "Cfg_Language_Json.json";

		public const string CFGLanguageVoice = "Cfg_LanguageVoice_Json.json";

		public const string CFGKeyWord = "Cfg_KeyWord_Json.json";

		public const string CFGHeroLvUp = "Cfg_HeroLvUp_Json.json";

		public const string CFGItem = "Cfg_Item_Json.json";

		public const string CFGEquip = "Cfg_Equip_Json.json";

		public const string CFGEquipLvUp = "Cfg_EquipLvUp_Json.json";

		public const string CFGAward = "Cfg_Award_Json.json";

		public const string CFGArenaNpc = "Cfg_ArenaNPC_Json.json";

		public const string CFGBattleScene = "Cfg_BattleScene_Json.json";

		public const string CFGNameRandom = "Cfg_NameRandom_Json.json";

		public const string CFGNameFilter = "Cfg_NameFilter_Json.json";

		public const string CFGLoadingTips = "Cfg_LoadingTips_Json.json";

		public const string CFGEmotion = "Cfg_Emotion_Json.json";

		public const string CFGCardBack = "Cfg_CardBack_Json.json";

		public const string CFGMonument = "Cfg_Monument_Json.json";

		public const string CFGFlashCard = "Cfg_FlashCard_Json.json";

		public const string CFGPortrait = "Cfg_Portrait_Json.json";

		public const string CFGPortraitFrame = "Cfg_PortraitFrame_Json.json";

		public const string CFGPlayerLevel = "Cfg_PlayerLevel_Json.json";

		public const string CFGTutorial = "Cfg_Tutorial_Json.json";

		public const string CFGTutorialLevel = "Cfg_NewerLevel_Json.json";

		public const string CFGBattleChat = "Cfg_BattleChat_Json.json";

		public const string CFGDialog = "Cfg_Dialog_Json.json";

		public const string CFSelectAward = "Cfg_SelectAward_Json.json";

		public const string CFGActiveReward = "Cfg_ActiveReward_Json.json";

		public const string CFGActiveLevel = "Cfg_ActiveLevel_Json.json";

		public const string CFGArenaStarTotal = "Cfg_ArenaStarTotal_Json.json";

		public const string CFGArenaStarLvUp = "Cfg_ArenaStarLvUp_Json.json";

		public const string CFGHeroStory = "Cfg_HeroStory_Json.json";

		public const string CFGDiscount = "Cfg_Discount_Json.json";

		public const string CFGDrawShop = "Cfg_DrawShop_Json.json";

		public const string CFGRecharge = "Cfg_Recharge_Json.json";

		public const string CFGShop = "Cfg_Shop_Json.json";

		public const string CFGRank = "Cfg_Rank_Json.json";

		public const string CFGRankReward = "Cfg_RankReward_Json.json";

		public const string CFGActivity = "Cfg_Activity_Json.json";

		public const string CFGActivityCon = "Cfg_ActivityCon_Json.json";

		public const string CFGTask = "Cfg_Task_Json.json";

		public const string CFGActiveSeason = "Cfg_ActiveSeason_Json.json";

		public const string CFGResourceAnimation = "Cfg_ResourceAnimation_Json.json";

		public const string CFGPeakAward = "Cfg_PeakAward_Json.json";

		public const string CFGSignInReward = "Cfg_SignInReward_Json.json";

		public const string CFGTriggerVoice = "Cfg_TriggerVoice_Json.json";

		public const string CFGEventConfig = "Cfg_EventConfig_Json.json";

		public const string CFGOfficeCircle = "Cfg_OfficialCircle_Json.json";

		public const string CFGDuelModeRankReward = "Cfg_DuelModeRankReward_Json.json";

		public const string CFGFunctionSwitch = "Cfg_FunctionSwitch_Json.json";

		public const string CFGChannel = "Cfg_Channel_Json.json";

		public const string CFGCareerTask = "Cfg_CareerTask_Json.json";

		private readonly string[] _configNameAryMainScene = new string[4]
		{
			CFGGlobalConfig,
			CFGLanguage,
			CFGLanguageVoice,
			CFGResourceCode
		};

		private readonly string[] _configNameArySpecial = new string[1] { CFGNameRandom };

		private readonly string[] _configNameAry = new string[55]
		{
			CFGAudio,
			CFGNameFilter,
			CFGHero,
			CFGHeroSkin,
			CFGHeroTalent,
			CFGHeroTalentConsume,
			CFGSkillDefine,
			CFGSkillState,
			CFGSkillEffect,
			CFGKeyWord,
			CFGHeroLvUp,
			CFGItem,
			CFGEquip,
			CFGEquipLvUp,
			CFGAward,
			CFGArenaNpc,
			CFSelectAward,
			CFGLoadingTips,
			CFGEmotion,
			CFGCardBack,
			CFGMonument,
			CFGFlashCard,
			CFGPortrait,
			CFGPortraitFrame,
			CFGBattleScene,
			CFGPlayerLevel,
			CFGTutorial,
			CFGTutorialLevel,
			CFGBattleChat,
			CFGDialog,
			CFGActiveReward,
			CFGActiveLevel,
			CFGArenaStarTotal,
			CFGArenaStarLvUp,
			CFGHeroStory,
			CFGDiscount,
			CFGDrawShop,
			CFGRecharge,
			CFGShop,
			CFGRank,
			CFGRankReward,
			CFGActivity,
			CFGActivityCon,
			CFGTask,
			CFGActiveSeason,
			CFGResourceAnimation,
			CFGPeakAward,
			CFGSignInReward,
			CFGTriggerVoice,
			CFGEventConfig,
			CFGOfficeCircle,
			CFGDuelModeRankReward,
			CFGFunctionSwitch,
			CFGChannel,
			CFGCareerTask
		};

		private Task[] _tasks;

		public LoadConfigMgr()
		{
			_mCfgMgr = Singleton<CfgMgr>.Ref();
		}

		public void ReLoadAll()
		{
			AssetBundleManager.Instance.LoadAssetBundleAsync("assets/hotres/cfg.bundle", LoadAll);
		}

		private void LoadCfg(string[] cfgs)
		{
			if (cfgs == null)
			{
				Debug.LogWarningFormat("Load Cfgs is null");
				return;
			}
			if (cfgs.Length == 0)
			{
				Debug.LogWarningFormat("Load Cfgs is empty");
				return;
			}
			for (int i = 0; i < cfgs.Length; i++)
			{
				string text = cfgs[i];
				string assetName = "Assets/HotRes/Cfg/" + text;
				TextAsset textAsset = AssetBundleManager.Instance.LoadAsset<TextAsset>(assetName);
				if (textAsset == null)
				{
					Debug.LogWarningFormat("{0} is not exist!", assetName);
				}
				else
				{
					_mCfgMgr.Add(text, textAsset.text);
				}
			}
		}

		private void LoadCfgAsync(string[] cfgs)
		{
			if (cfgs == null)
			{
				Debug.LogWarningFormat("Load Cfgs is null");
				return;
			}
			if (cfgs.Length == 0)
			{
				Debug.LogWarningFormat("Load Cfgs is empty");
				return;
			}
			_tasks = new Task[cfgs.Length];
			for (int i = 0; i < cfgs.Length; i++)
			{
				string text = cfgs[i];
				string assetName = "Assets/HotRes/Cfg/" + text;
				TextAsset textAsset = AssetBundleManager.Instance.LoadAsset<TextAsset>(assetName);
				if (textAsset == null)
				{
					Debug.LogWarningFormat("{0} is not exist!", assetName);
					continue;
				}
				// PORT?: the original reads textAsset.text once more here and drops the result.
				_ = textAsset.text;
				_tasks[i] = Task.Factory.StartNew(delegate(object o)
				{
					TmpCfg tmpCfg = (TmpCfg)o;
					_mCfgMgr.Add(tmpCfg.name, tmpCfg.jsonValue);
				}, new TmpCfg
				{
					name = text,
					jsonValue = textAsset.text
				});
			}
			Task[] array = _tasks.Where((Task t) => t != null).ToArray();
			if (array.Length != 0)
			{
				Task.WaitAll(array);
			}
		}

		public void LoadAll()
		{
			_mCfgMgr.Clear();
			LoadCfg(_configNameAryMainScene);
			Singleton<LanguageMgr>.Ref().Init();
			LoadCfg(_configNameArySpecial);
			// REVIVAL: the original ends with LoadCfgAsync(_configNameAry): one Task per table, each calling
			// CfgMgr.Add -> Dictionary.Add without a lock, which loses tables (then login fails with an NRE in
			// HeroCard.InitSkin). It blocked on Task.WaitAll anyway, so load them one after another.
			LoadCfg(_configNameAry);
		}

		public static Cfg_GlobalConfig_JsonData GetGlobalConfig(string key)
		{
			Cfg_GlobalConfig_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_GlobalConfig_Json.json") as Cfg_GlobalConfig_JsonReader).DataInFile.TryGetValue(key, out value);
			return value;
		}

		public static string GetResourceCode(string key)
		{
			Cfg_ResourceCode_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_ResourceCode_Json.json") as Cfg_ResourceCode_JsonReader).DataInFile.TryGetValue(key, out value);
			return value.res_path;
		}

		public static bool CheckSensitiveWord(string word)
		{
			if ((Singleton<CfgMgr>.Ref().GetFile("Cfg_NameFilter_Json.json") as Cfg_NameFilter_JsonReader).CheckName(word))
			{
				return true;
			}
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.UiCardError.ToString(), null, false, true);
			ToastManage.MakeUIText(LanguageMgr.LanguageUI("profile_13"));
			return false;
		}
	}
}
