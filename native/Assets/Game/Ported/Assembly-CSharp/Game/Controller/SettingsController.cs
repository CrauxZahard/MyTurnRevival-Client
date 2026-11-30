// Ported from the 2.1 arm64 build (Game.Controller.SettingsController incl. SettingRules, <>c__DisplayClass11_0/14_0/19_0).
// All methods ported.
using System;
using System.Collections.Generic;
using Game.Manager;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class SettingsController
	{
		public class SettingRules
		{
			public int id;

			public bool isSelected;
		}

		private int _serviceHit;

		public const string ResetResolutionEvent = "SettingsController.ResetResolutionEvent";

		public List<SettingRules> rules = new List<SettingRules>();

		private int scaleWidth;

		private int scaleHeight;

		public int GetFps()
		{
			int num = PlayerPrefs.GetInt("MAXFPS");
			if (num == 0)
			{
				return Constant.FRAME_RATE_60;
			}
			return num;
		}

		public void SetFps(int fps)
		{
			PlayerPrefs.SetInt("MAXFPS", fps);
			Application.targetFrameRate = fps;
		}

		public float GetMusic()
		{
			return AudioMgr.Instance.MusicVolume;
		}

		public void SetMusic(float musicVolume)
		{
			AudioMgr.Instance.MusicVolume = musicVolume;
			FmodComponent.Instance.BgVolume = musicVolume;
		}

		public float GetSound()
		{
			return AudioMgr.Instance.EffectVolmue;
		}

		public void SetSound(float effectVolmue)
		{
			AudioMgr.Instance.EffectVolmue = effectVolmue;
			FmodComponent.Instance.AudioVolmue = effectVolmue;
		}

		public int GetRedPoint()
		{
			return _serviceHit;
		}

		public void SetServiceHit(int hit)
		{
			_serviceHit = hit;
		}

		public int GetLang()
		{
			string langShort = Singleton<LanguageMgr>.Ref().GetLanguageShort(Singleton<LanguageMgr>.Ref().GetLanguage());
			return Singleton<LanguageMgr>.Ref().SupportLangShot.FindIndex((string s) => s == langShort);
		}

		public void SetLang(SystemLanguage lang)
		{
			Singleton<LanguageMgr>.Ref().SetLanguage(lang.ToString());
			Singleton<LoginController>.Ref().OnReq1010(lang.ToString());
		}

		private void CopyFrontWithEditor(SystemLanguage lang)
		{
		}

		public int GetVocalLang()
		{
			string langShort = Singleton<LanguageMgr>.Ref().GetLanguageShort(Singleton<LanguageMgr>.Ref().GetVocalLanguage());
			return Singleton<LanguageMgr>.Ref().SupportVLangShot.FindIndex((string s) => s == langShort);
		}

		public void SetVocalLang(SystemLanguage lang)
		{
			Singleton<LanguageMgr>.Ref().SetVocalLanguage(lang.ToString());
		}

		public void SetSettingRulesData(int num)
		{
			rules.Clear();
			for (int i = 0; i < num; i++)
			{
				SettingRules settingRules = new SettingRules();
				settingRules.id = i;
				settingRules.isSelected = i == 0;
				rules.Add(settingRules);
			}
		}

		public void RefreshSettingRulesStatus(int id)
		{
			rules.ForEach(delegate(SettingRules r)
			{
				r.isSelected = r.id == id;
			});
		}

		public float GetResolutionValue()
		{
			float @float = PlayerPrefs.GetFloat("ResolutionKey", 1f);
			if (@float < 0.5f)
			{
				return 1f;
			}
			return @float;
		}

		public void SetResolutionValue(float value)
		{
			PlayerPrefs.SetFloat("ResolutionKey", value);
			PlayerPrefs.Save();
		}

		public void ResetResolution()
		{
			if (scaleWidth == 0)
			{
				if (scaleHeight != 0)
				{
					return;
				}
				if (Constant.ScreenResolutionOriginal.x == 0 && Constant.ScreenResolutionOriginal.y == 0)
				{
					Constant.ScreenResolutionOriginal = new Vector2Int(Screen.width, Screen.height);
				}
				float num = Constant.DesignResolution.x;
				float num2 = Constant.DesignResolution.y;
				float x = Constant.ScreenResolution.x;
				float y = Constant.ScreenResolution.y;
				float num3 = num / num2;
				float num4 = x / y;
				if (num3 < num4)
				{
					num = Mathf.Floor(num4 * num2);
				}
				else if (num3 > num4)
				{
					num2 = Mathf.FloorToInt(num / num4);
				}
				float num5 = num / x;
				if (num5 < 1f)
				{
					scaleWidth = (int)num;
					scaleHeight = (int)num2;
				}
				else
				{
					scaleWidth = (int)x;
					scaleHeight = (int)y;
				}
				Debug.Log(string.Format("ResetResolution ScreenResolution:{0}, ScreenResolution:{1}, s1:{2}, s2:{3}, contentScale:{4}", x, y, num3, num4, num5));
			}
			if (scaleWidth >= 1 && scaleHeight >= 1)
			{
				// PORT?: the binary computes scaleWidth + (2 & ~(scaleWidth << 1)) - 1, i.e. even -> +1, odd -> -1.
				scaleWidth = ((scaleWidth % 2 == 0) ? (scaleWidth + 1) : (scaleWidth - 1));
				float resolutionValue = GetResolutionValue();
				Screen.SetResolution((int)(resolutionValue * (float)scaleWidth), (int)(resolutionValue * (float)scaleHeight), true);
				UITools.DispatchMessage("SettingsController.ResetResolutionEvent", Array.Empty<object>());
				Debug.Log(string.Format("ResetResolution scaleWidth:{0}, scaleHeight:{1}, value:{2}", scaleWidth, scaleHeight, resolutionValue));
			}
		}
	}
}
