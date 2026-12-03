// Ported from the 2.1 arm64 build (AnimatorControllerAudio). All methods ported. _audioClip is serialized but unused:
// OnStateEnter plays the bound role's hurt voice through HeroVoiceTipsController.
using Game.Controller;
using Tools;
using UnityEngine;

public class AnimatorControllerAudio : StateMachineBehaviour
{
	[SerializeField]
	private AudioClip _audioClip;

	private HeroPos _heroPos;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_audioClip == null)
		{
			return;
		}
		if (_heroPos == null)
		{
			_heroPos = animator.gameObject.transform.parent.parent.parent.GetComponent<HeroPos>();
		}
		if (_heroPos != null && _heroPos.bindRole != null)
		{
			Singleton<HeroVoiceTipsController>.Ref().DoHeroHurtVoice(_heroPos.bindRole.CellId, 0f);
		}
	}
}
