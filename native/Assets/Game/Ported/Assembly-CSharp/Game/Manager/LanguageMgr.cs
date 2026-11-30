// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.LanguageMgr incl. .cctor and the GetLanguage/GetVocalLanguage
// closures). All ported.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.Manager
{
	public class LanguageMgr
	{
		[Serializable]
		public enum LanguageType
		{
			Common = 0,
			UI = 1,
			Voice = 2,
			ErrorCode = 3
		}

		public static Dictionary<SystemLanguage, string> LanguageAudioMap = new Dictionary<SystemLanguage, string>
		{
			{ SystemLanguage.English, "EN" },
			{ SystemLanguage.Chinese, "CN" },
			{ SystemLanguage.ChineseTraditional, "CN" },
			{ SystemLanguage.ChineseSimplified, "CN" },
			{ SystemLanguage.Japanese, "JA" }
		};

		public static Dictionary<SystemLanguage, string> LanguageShortMap = new Dictionary<SystemLanguage, string>
		{
			{ SystemLanguage.English, "en" },
			{ SystemLanguage.Chinese, "zh" },
			{ SystemLanguage.ChineseTraditional, "zht" },
			{ SystemLanguage.ChineseSimplified, "zh" },
			{ SystemLanguage.Thai, "th" },
			{ SystemLanguage.Indonesian, "idn" },
			{ SystemLanguage.German, "de" },
			{ SystemLanguage.Japanese, "ja" }
		};

		public static List<SystemLanguage> SupportLanguages = new List<SystemLanguage>
		{
			SystemLanguage.English,
			SystemLanguage.Chinese,
			SystemLanguage.ChineseTraditional,
			SystemLanguage.ChineseSimplified,
			SystemLanguage.Thai,
			SystemLanguage.Indonesian,
			SystemLanguage.German,
			SystemLanguage.Japanese
		};

		private SystemLanguage _mDefaultLanguage;

		private SystemLanguage _mDefaultVocalLanguage;

		private SystemLanguage _mSystemLanguage;

		private SystemLanguage _mSystemVocalLanguage;

		private Cfg_Language_JsonReader _languageReader;

		private Cfg_LanguageVoice_JsonReader _languageVoiceReader;

		public List<string> SupportLangShot;

		public List<string> SupportLangName;

		public List<string> SupportVLangShot;

		public List<string> SupportVLangName;

		public void Init()
		{
			ParseSupportLang();
			ParseSupportVLang();
			SetDefaultLanguage();
			_mSystemLanguage = GetLanguage();
			LoadLanguageCfg();
		}

		public void LoadLanguageCfg()
		{
			_languageReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Language_Json.json") as Cfg_Language_JsonReader;
			_languageVoiceReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_LanguageVoice_Json.json") as Cfg_LanguageVoice_JsonReader;
		}

		private string GetSupportLangStr()
		{
			return LoadConfigMgr.GetGlobalConfig("supportLang").value;
		}

		private string GetSupportVLangStr()
		{
			return LoadConfigMgr.GetGlobalConfig("supportVLang").value;
		}

		// Format: "<name>,<short>|<name>,<short>|..."
		private void ParseSupportLang()
		{
			string[] array = GetSupportLangStr().Split('|');
			if (SupportLangName == null)
			{
				SupportLangName = new List<string>(array.Length);
			}
			if (SupportLangShot == null)
			{
				SupportLangShot = new List<string>(array.Length);
			}
			SupportLangName.Clear();
			SupportLangShot.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (!string.IsNullOrEmpty(text))
				{
					string[] array2 = text.Split(',');
					SupportLangName.Add(array2[0]);
					SupportLangShot.Add(array2[1]);
				}
			}
		}

		private void ParseSupportVLang()
		{
			string[] array = GetSupportVLangStr().Split('|');
			if (SupportVLangName == null)
			{
				SupportVLangName = new List<string>(array.Length);
			}
			if (SupportVLangShot == null)
			{
				SupportVLangShot = new List<string>(array.Length);
			}
			SupportVLangName.Clear();
			SupportVLangShot.Clear();
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (!string.IsNullOrEmpty(text))
				{
					string[] array2 = text.Split(',');
					SupportVLangName.Add(array2[0]);
					SupportVLangShot.Add(array2[1]);
				}
			}
		}

		public string GetLanguageAudioShort(SystemLanguage lang)
		{
			string value = null;
			if (LanguageAudioMap.TryGetValue(lang, out value))
			{
				return value;
			}
			return lang.ToString();
		}

		public string GetLanguageShort(SystemLanguage lang)
		{
			string value = null;
			if (LanguageShortMap.TryGetValue(lang, out value))
			{
				return value;
			}
			return lang.ToString();
		}

		public SystemLanguage GetLanguageByShort(string langShort)
		{
			foreach (KeyValuePair<SystemLanguage, string> item in LanguageShortMap)
			{
				if (item.Value == langShort)
				{
					return item.Key;
				}
			}
			return SystemLanguage.English;
		}

		public void SetDefaultLanguage(SystemLanguage lang)
		{
			_mDefaultLanguage = lang;
		}

		public void SetDefaultVocalLanguage(SystemLanguage lang)
		{
			if (lang == SystemLanguage.Chinese || lang == SystemLanguage.ChineseSimplified || lang == SystemLanguage.ChineseTraditional)
			{
				lang = SupportLanguages[1];
			}
			_mDefaultVocalLanguage = lang;
		}

		public void SetDefaultLanguage()
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			string languageShort = GetLanguageShort(systemLanguage);
			_mDefaultLanguage = (SupportLangShot.Contains(languageShort) ? systemLanguage : GetLanguageByShort(SupportLangShot[0]));
			if (SupportVLangShot.Contains(languageShort))
			{
				SetDefaultVocalLanguage(systemLanguage);
			}
			else
			{
				SetDefaultVocalLanguage(GetLanguageByShort(SupportVLangShot[0]));
			}
		}

		public void SetLanguage(string lang)
		{
			PlayerPrefs.SetString("Language", lang);
			PlayerPrefs.Save();
			_mSystemLanguage = GetLanguage();
			SceneType sceneType = GameSceneManager.Instance.CurSceneType();
			if (sceneType == SceneType.LoginScene || sceneType == SceneType.HomeScene)
			{
				LayerManager.RefreshAllLayer();
			}
		}

		public SystemLanguage GetLanguage()
		{
			SystemLanguage systemLanguage = (SystemLanguage)Enum.Parse(typeof(SystemLanguage), PlayerPrefs.GetString("Language", _mDefaultLanguage.ToString()), true);
			string langShort = GetLanguageShort(systemLanguage);
			if (SupportLangShot.Exists((string s) => s == langShort))
			{
				return systemLanguage;
			}
			return GetLanguageByShort(SupportLangShot[0]);
		}

		public void SetVocalLanguage(string lang)
		{
			PlayerPrefs.SetString("VocalLanguage", lang);
			PlayerPrefs.Save();
			_mSystemVocalLanguage = GetVocalLanguage();
		}

		public SystemLanguage GetVocalLanguage()
		{
			SystemLanguage systemLanguage = (SystemLanguage)Enum.Parse(typeof(SystemLanguage), PlayerPrefs.GetString("VocalLanguage", _mDefaultVocalLanguage.ToString()), true);
			string langShort = GetLanguageShort(systemLanguage);
			if (SupportVLangShot.Exists((string s) => s == langShort))
			{
				return systemLanguage;
			}
			return GetLanguageByShort(SupportVLangShot[0]);
		}

		public string GetLanguageSuffix()
		{
			SystemLanguage language = GetLanguage();
			if (language.Equals(SystemLanguage.Chinese) || SystemLanguage.ChineseSimplified.Equals(language))
			{
				return "";
			}
			return GetLanguageShort(language);
		}

		public static string GetFieldNameByLang(string field)
		{
			LanguageMgr languageMgr = Singleton<LanguageMgr>.Ref();
			return field + "_lang_" + languageMgr.GetLanguageShort(languageMgr.GetLanguage());
		}

		public static string GetFieldNameByVocalLang(string field)
		{
			LanguageMgr languageMgr = Singleton<LanguageMgr>.Ref();
			return field + "_vlang_" + languageMgr.GetLanguageShort(languageMgr.GetVocalLanguage());
		}

		// Uses the vocal language, as in the original.
		public static string GetFieldNameByShort(string field)
		{
			LanguageMgr languageMgr = Singleton<LanguageMgr>.Ref();
			return field + languageMgr.GetLanguageShort(languageMgr.GetVocalLanguage());
		}

		public static string Language(string key, LanguageType languageType = LanguageType.Common)
		{
			return Singleton<LanguageMgr>.Ref().LanguageBase(key, languageType);
		}

		public static string LanguageUI(string key)
		{
			return Language(key, LanguageType.UI);
		}

		public static string LanguageVoice(string key)
		{
			return Language(key, LanguageType.Voice);
		}

		public static string LanguageErrorCode(int key)
		{
			return Language(key.ToString(), LanguageType.ErrorCode);
		}

		private string LanguageBase(string key, LanguageType languageType = LanguageType.Common)
		{
			switch (languageType)
			{
			case LanguageType.Common:
			case LanguageType.UI:
			case LanguageType.ErrorCode:
				return GetLanguage(key);
			case LanguageType.Voice:
				return GetLanguageVoice(key);
			default:
				return "";
			}
		}

		// Column by _mSystemLanguage (set in Init/SetLanguage): zht, en, ja, else zh. Unknown key -> "".
		private string GetLanguage(string key)
		{
			if (_languageReader == null)
			{
				return null;
			}
			string result = "";
			Cfg_Language_JsonData value = null;
			if (_languageReader.DataInFile.TryGetValue(key, out value))
			{
				if (SystemLanguage.ChineseTraditional.Equals(_mSystemLanguage))
				{
					result = value.zht;
				}
				else if (SystemLanguage.English.Equals(_mSystemLanguage))
				{
					result = value.en;
				}
				else if (SystemLanguage.Japanese.Equals(_mSystemLanguage))
				{
					result = value.ja;
				}
				else
				{
					result = value.zh;
				}
			}
			return result;
		}

		private string GetLanguageVoice(string key)
		{
			if (_languageVoiceReader == null)
			{
				return null;
			}
			string result = "";
			string languageAudioShort = GetLanguageAudioShort(GetVocalLanguage());
			Cfg_LanguageVoice_JsonData value = null;
			if (_languageVoiceReader.DataInFile.TryGetValue(key, out value))
			{
				result = value.voice_path;
				if (result != null && result.Contains("{0}"))
				{
					result = result.Replace("{0}", languageAudioShort);
				}
			}
			return result;
		}
	}
}
