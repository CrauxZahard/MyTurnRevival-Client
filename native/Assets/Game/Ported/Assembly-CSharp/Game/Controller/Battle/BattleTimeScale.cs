// Ported from the 2.1 arm64 build (Game.Controller.Battle.BattleTimeScale). All methods ported.
using UnityEngine;
using UnityEngine.Playables;

namespace Game.Controller.Battle
{
	public class BattleTimeScale : PlayableAsset
	{
		public float BegScale;

		public float EndScale;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			ScriptPlayable<BattleTimeScaleScript> playable = ScriptPlayable<BattleTimeScaleScript>.Create(graph, 0);
			playable.GetBehaviour().Init(this);
			return playable;
		}
	}
}
