// Ported from the 2.1 arm64 build (PeakMultipleInfo). All methods ported.
using Game.Manager;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class PeakMultipleInfo : MonoBehaviour
{
	public Text TxtMultiple;

	private NewPeak _peak
	{
		get
		{
			return Singleton<PeakModel>.Ref().NewPeak;
		}
	}

	private void InitView()
	{
		ShowMultipleInfo();
	}

	public void Enter()
	{
		if (_peak == null)
		{
			return;
		}
		if (_peak.CurrState == 2 || _peak.CurrState == 3)
		{
			ShowMultipleInfo();
			if (!base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(true);
			}
		}
		else
		{
			OnRemove();
		}
	}

	public void OnRemove()
	{
		if (base.transform.gameObject.activeSelf)
		{
			base.transform.gameObject.SetActive(false);
		}
	}

	private void ShowMultipleInfo()
	{
		if (_peak.CurrMultiple >= 1)
		{
			TxtMultiple.text = string.Format("{0}", _peak.CurrMultiple);
		}
		else
		{
			OnRemove();
		}
	}

	public void OnClickGetAward()
	{
		UITools.ShowItemTips(LanguageMgr.LanguageUI("UI_Lobby_PVP_Arena_WinStreak_AwardTitle"), LanguageMgr.LanguageUI("UI_Lobby_PVP_Arena_WinStreak_AwardInfo"), 1);
	}
}
