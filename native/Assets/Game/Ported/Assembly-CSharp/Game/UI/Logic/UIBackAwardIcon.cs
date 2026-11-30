// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBackAwardIcon). All methods ported. Revival: none.
using System;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBackAwardIcon : MonoBehaviour
	{
		public Text TextTime;

		private void Awake()
		{
			UITools.ReceiveMessage("Rsp2510", OnGetAward);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("Rsp2510", OnGetAward);
		}

		private void Start()
		{
			Init();
		}

		private void Repeating()
		{
			CancelRepeating();
			InvokeRepeating("Tick", 60f, 60f);
		}

		private void CancelRepeating()
		{
			CancelInvoke("Tick");
		}

		private void Tick()
		{
			// PORT?: the original Tick is a bare jump to Repeating (not RefreshUI); kept as compiled
			Repeating();
		}

		private void Init()
		{
			base.gameObject.SetActive(Singleton<TimeTools>.Ref().GetServerTime() <= Singleton<PlayerModel>.Ref().AccountInfo.comebackAwardTime);
			if (base.gameObject.activeSelf)
			{
				RefreshUI();
				Repeating();
			}
		}

		private void RefreshUI()
		{
			DateTime serverDateTime = Singleton<TimeTools>.Ref().GetServerDateTime();
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(Singleton<PlayerModel>.Ref().AccountInfo.comebackAwardTime) - serverDateTime;
			int days = timeSpan.Days;
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			string text;
			if (days >= 1)
			{
				text = string.Format("{0}{1}{2}{3}{4}{5}", days, LanguageMgr.LanguageUI("UI_BackAwardIcon_1"), hours, LanguageMgr.LanguageUI("UI_BackAwardIcon_2"), minutes, LanguageMgr.LanguageUI("UI_BackAwardIcon_3"));
			}
			else if (hours >= 1)
			{
				text = string.Format("{0}{1}{2}{3}", hours, LanguageMgr.LanguageUI("UI_BackAwardIcon_2"), minutes, LanguageMgr.LanguageUI("UI_BackAwardIcon_3"));
			}
			else
			{
				text = string.Format("{0}{1}", minutes, LanguageMgr.LanguageUI("UI_BackAwardIcon_3"));
			}
			TextTime.text = text;
		}

		public void OnClickAward()
		{
			Singleton<ActiveTaskController>.Ref().ShowBackRewardLayer();
		}

		private void OnGetAward(object[] param)
		{
			CancelRepeating();
			Init();
		}
	}
}
