// Ported from the 2.1 arm64 build (SeasonAwardInfo). All methods ported (FillFull, Init, OnRemove,
// OnClickSeasonAward, SetSelectCallBack) incl. the lambdas <OnClickSeasonAward>b__9_0/b__9_1 (both call
// SetSelectCallBack) and the .ctor initializer (_seanMonth = -1); no jump tables.
// As in the original, FillFull never stores _seanMonth/_rankDataCfgs and drops MatchLevelModel.GetRankDataFromPoint's result.
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.Logic;
using Protocol;
using Tools;
using UnityEngine;

public class SeasonAwardInfo : MonoBehaviour
{
	private Cfg_RankReward_JsonData _rankRewardCfgs;

	private Cfg_Rank_JsonData _rankDataCfgs;

	private Ranking _rankData;

	private int _battleType;

	private int _seanMonth = -1;

	private string _seanAwardTips;

	private void FillFull(int month)
	{
		_rankRewardCfgs = (Singleton<CfgMgr>.Ref().GetFile("Cfg_RankReward_Json.json") as Cfg_RankReward_JsonReader).GetRankRewardFromMonth(month, _battleType);
		if (_rankRewardCfgs == null)
		{
			OnRemove();
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(true);
		}
		Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(_rankData.MaxScore, _battleType);
		Cfg_Rank_JsonData rankJsonDataFromRank = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetRankJsonDataFromRank(_rankRewardCfgs.rankId, _battleType);
		if (rankJsonDataFromRank != null)
		{
			if (_rankData.Rank < _rankRewardCfgs.rankId)
			{
				_seanAwardTips = string.Format(LanguageMgr.LanguageUI("UI_Lobby_PVP_Rank_SeasonAward_Conditon"), rankJsonDataFromRank.rankName);
			}
			else
			{
				_seanAwardTips = "";
			}
		}
	}

	public void Init(Ranking ranking, int battleType)
	{
		_rankData = ranking;
		_battleType = battleType;
		if (ranking != null && ranking.MonthRewardSt != 1)
		{
			string[] array = _rankData.Month.Split('-');
			if (array.Length > 1)
			{
				FillFull(int.Parse(array[1]));
				return;
			}
			Debug.LogWarningFormat("Server send Ranking Data month is Error! month:{0} ", _rankData.Month);
		}
		OnRemove();
	}

	public void OnRemove()
	{
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(false);
		}
	}

	public void OnClickSeasonAward()
	{
		if (_rankData != null && _rankData.MonthRewardSt != 1 && _rankRewardCfgs != null)
		{
			var multiSelectAwardItems = Singleton<AchieveTaskModel>.Ref().GetMultiSelectAwardItems(_rankRewardCfgs.award);
			if (multiSelectAwardItems.Count >= 5)
			{
				AwardController.ShowSelectAwardLayer(0, multiSelectAwardItems, null, delegate(int itemID)
				{
					SetSelectCallBack(itemID);
				}, _seanAwardTips, true, true);
			}
			else
			{
				AwardController.ShowSelectItemLayer(multiSelectAwardItems, delegate(int itemID)
				{
					SetSelectCallBack(itemID);
				}, _seanAwardTips, true);
			}
		}
	}

	private void SetSelectCallBack(int itemID)
	{
		if (itemID >= 1)
		{
			Singleton<NewArenaController>.Ref().OnReq1449(2, _battleType, itemID);
			OnRemove();
		}
	}
}
