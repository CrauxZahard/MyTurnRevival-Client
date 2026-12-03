// Ported from the 2.1 arm64 build (Game.Model.GameActorPos). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using UnityEngine;

namespace Game.Model
{
	public class GameActorPos : MonoBehaviour
	{
		public enum ActorPosAction
		{
			Idle = 0,
			Hit = 1,
			Atk = 2,
			Cast = 3,
			Count = 4
		}

		public SpriteRenderer spriteRenderer;

		public GameObject HeadBipObj;

		public GameObject MiddleBipObj;

		public GameObject TargetObj;

		public ActorPosAction actorAction;

		public ActorPosActionFrame[] ActorFrame = new ActorPosActionFrame[4];

		public void SetAction(ActorPosAction type)
		{
			if (ActorFrame.Length <= (int)type || spriteRenderer == null)
			{
				return;
			}
			spriteRenderer.sprite = ActorFrame[(int)type].ActionSprite;
			if (spriteRenderer.sprite != null)
			{
				Vector3 zero = Vector3.zero;
				float y = spriteRenderer.sprite.rect.height * 0.5f / spriteRenderer.sprite.pixelsPerUnit;
				spriteRenderer.transform.localPosition = new Vector3(zero.x, y, zero.z);
			}
			HeadBipObj.transform.localPosition = ActorFrame[(int)type].HeadBipPos;
			MiddleBipObj.transform.localPosition = ActorFrame[(int)type].MiddleBipPos;
			TargetObj.transform.localPosition = ActorFrame[(int)type].TargetPos;
		}
	}
}
