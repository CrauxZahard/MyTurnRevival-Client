// Ported from the 2.1 arm64 build (Game.Model.PVP.BattleResult). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using Game.Controller;
using Game.UI.Logic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;

namespace Game.Model.PVP
{
	public class BattleResult
	{
		public BattleType type = BattleType.Training;

		public bool HasResult;

		public bool IsWin;

		public bool IsShowResultImmd;

		public object ResultExternData;

		public GameResult GameResult;

		public int lastLv;

		public int lastExp;

		public MapField<int, int> difficultUpStars;

		public void ShowEnd()
		{
			Singleton<PvpSceneController>.Ref().ShowBattleResultLayer(type, IsWin, ResultExternData);
			PvpScene.Instance.SetState(PvpScene.SceneState.EndFight);
			ResultExternData = null;
		}
	}
}
