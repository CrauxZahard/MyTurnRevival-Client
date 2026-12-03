// Ported from the 2.1 arm64 build (Game.Controller.Battle.BattleTimeScaleScript). All methods ported.
using UnityEngine;
using UnityEngine.Playables;

namespace Game.Controller.Battle
{
	public class BattleTimeScaleScript : PlayableBehaviour
	{
		private BattleTimeScale _refAsset;

		public void Init(BattleTimeScale refAsset)
		{
			_refAsset = refAsset;
		}

		public override void OnGraphStop(Playable playable)
		{
			if (playable.GetTime() != 0.0 || playable.GetPlayState() == PlayState.Playing)
			{
				Time.timeScale = _refAsset.EndScale;
			}
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			if (_refAsset != null)
			{
				Time.timeScale = Mathf.Lerp(_refAsset.BegScale, _refAsset.EndScale, info.weight * (float)(playable.GetTime() / playable.GetDuration()));
				base.ProcessFrame(playable, info, playerData);
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			base.OnPlayableDestroy(playable);
			Time.timeScale = _refAsset.EndScale;
		}
	}
}
