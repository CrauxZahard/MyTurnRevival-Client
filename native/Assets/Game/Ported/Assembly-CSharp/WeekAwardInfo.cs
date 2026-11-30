// Ported from the 2.1 arm64 build (WeekAwardInfo). All methods ported.
// Note: in the original nothing in this class sets _isAccetpAward/_nextWeekAwardStr/_currWeekAwardStr or calls
// SetViewTxtValue/GetWeekAwardItem/GetWeekAwardTips (kept as they are).
using System.Collections.Generic;
using System.Text;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class WeekAwardInfo : MonoBehaviour
{
	public Text TextTitle;

	public Text TextBottonDes;

	public Image ImgBg;

	public GameObject AwardEffect;

	private Ranking _rankData;

	private int _battleType;

	private string _nextWeekAwardStr;

	private string _currWeekAwardStr;

	private bool _isAccetpAward;

	private const string NORMAL_BTN_PATH = "UI_Lobby_Main_ChestBG";

	private const string AWARD_BTN_PATH = "UI_Lobby_Main_ChestBG1";

	private void SetAwardState()
	{
		if (_rankData != null)
		{
			SetBackground();
			SetAwardEffect();
		}
	}

	private void SetBackground()
	{
		if (ImgBg != null)
		{
			string resourceCode = LoadConfigMgr.GetResourceCode(_isAccetpAward ? AWARD_BTN_PATH : NORMAL_BTN_PATH);
			ImgBg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(resourceCode);
		}
	}

	private void SetAwardEffect()
	{
		if (AwardEffect != null)
		{
			AwardEffect.SetActive(_isAccetpAward);
		}
	}

	private void SetViewTxtValue(string titleTxt, string context)
	{
		TextTitle.text = titleTxt;
		TextBottonDes.text = context;
	}

	private string GetWeekAwardItem(int awardID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Cfg_Award_JsonData value = null;
		if ((Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader).DataInFile.TryGetValue(awardID, out value))
		{
			stringBuilder.Append(value.awardDesc);
		}
		return stringBuilder.ToString();
	}

	private string GetTipsByBattleType(BattleType battleType)
	{
		switch ((int)battleType)
		{
		case 5:
			return LanguageMgr.LanguageUI("UI_Lobby_StandRank_WeekAwardTips");
		case 6:
			return LanguageMgr.LanguageUI("UI_Lobby_ArenaRank_WeekAwardTips");
		case 7:
			return LanguageMgr.LanguageUI("UI_Lobby_PeakRank_WeekAwardTips");
		default:
			return string.Empty;
		}
	}

	private string GetWeekAwardTips()
	{
		string result = "";
		if (_rankData.WeekRewardSt <= 0)
		{
			return string.Format(GetTipsByBattleType((BattleType)_battleType), _nextWeekAwardStr);
		}
		if (_rankData.WeekRewardSt == 1)
		{
			return string.Format(LanguageMgr.LanguageUI("UI_Lobby_PVP_Rank_WeekAwardContent2"), _currWeekAwardStr);
		}
		return result;
	}

	public void Enter(Ranking ranking, int battleType)
	{
		if (!base.transform.gameObject.activeSelf)
		{
			base.transform.gameObject.SetActive(true);
		}
		_rankData = ranking;
		_battleType = battleType;
		SetAwardState();
	}

	public void OnRemove()
	{
		if (base.transform.gameObject.activeSelf)
		{
			base.transform.gameObject.SetActive(false);
		}
		_rankData = null;
	}

	public void OnClickAward()
	{
		Singleton<PeakController>.Ref().ShowPeakCardPoolLayer();
	}
}
