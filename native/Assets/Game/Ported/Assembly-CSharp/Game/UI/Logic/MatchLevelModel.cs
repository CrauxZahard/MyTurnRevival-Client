// Ported from the 2.1 arm64 build (Game.UI.Logic.MatchLevelModel incl. RankData). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;

namespace Game.UI.Logic
{
	public class MatchLevelModel : BaseModel
	{
		public class RankData
		{
			public Cfg_Rank_JsonData cfgData;

			public int needPoint;

			public int currPoint;
		}

		public RankData GetRankDataFromPoint(int point, int mode = 5)
		{
			RankData rankData = new RankData();
			Cfg_Rank_JsonData[] rankTotalPoint = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetRankTotalPoint(point, mode);
			rankData.cfgData = rankTotalPoint[0];
			rankData.needPoint = rankTotalPoint[1].totalPoint - rankTotalPoint[0].totalPoint;
			rankData.currPoint = point + 1 - rankTotalPoint[0].totalPoint;
			return rankData;
		}

		public List<Cfg_Rank_JsonReader.RankModeBigRank> GetBigRankDataFromMods(int mode)
		{
			return (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetBigRankFromMods(mode);
		}
	}
}
