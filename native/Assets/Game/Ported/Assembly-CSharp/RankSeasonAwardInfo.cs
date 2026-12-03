// Ported from the 2.1 arm64 build (RankSeasonAwardInfo). All methods ported (FillFull, GetSeasonAwardTips, Init,
// OnRemove, OnClickSkinAward) and the .ctor initializer (_seanMonth = -1); no lambdas, no jump tables.
// _rankDataCfgs is never assigned in the original, so GetSeasonAwardTips returns "" (kept as is).
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class RankSeasonAwardInfo : MonoBehaviour
{
	public Image ImgAward;

	public Text TextNeedRank;

	private Cfg_RankReward_JsonData _rankRewardCfgs;

	private Cfg_Rank_JsonData _rankDataCfgs;

	private int _seanMonth = -1;

	private string _seanAwardTips;

	private void FillFull(int month)
	{
		if (_seanMonth != month)
		{
			_seanMonth = month;
			_rankRewardCfgs = (Singleton<CfgMgr>.Ref().GetFile("Cfg_RankReward_Json.json") as Cfg_RankReward_JsonReader).GetRankRewardFromMonth(_seanMonth, 5);
			if (_rankRewardCfgs == null)
			{
				OnRemove();
				return;
			}
		}
		if (string.IsNullOrEmpty(_seanAwardTips))
		{
			_seanAwardTips = GetSeasonAwardTips();
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(true);
		}
	}

	private string GetSeasonAwardTips()
	{
		if (_rankDataCfgs != null)
		{
			return string.Format(LanguageMgr.LanguageUI("UI_Lobby_PVP_Rank_SeasonAwardContent"), _rankDataCfgs.rankName);
		}
		return "";
	}

	public void Init(string month)
	{
		string[] array = month.Split('-');
		if (array.Length > 1)
		{
			FillFull(int.Parse(array[1]));
			return;
		}
		Debug.LogWarningFormat("Server send Ranking Data month is Error! month:{0} ", month);
		OnRemove();
	}

	public void OnRemove()
	{
		_seanMonth = -1;
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(false);
		}
	}

	public void OnClickSkinAward()
	{
		if (_rankRewardCfgs != null && Singleton<NewArenaModel>.Ref() != null)
		{
			if (string.IsNullOrEmpty(_seanAwardTips))
			{
				_seanAwardTips = GetSeasonAwardTips();
			}
			UITools.ShowItemTips(LanguageMgr.LanguageUI("UI_Lobby_PVP_Rank_SeasonAwardTitle"), _seanAwardTips, 1);
		}
	}
}
