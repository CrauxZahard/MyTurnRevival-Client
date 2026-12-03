// Ported from the 2.1 arm64 build (Game.Manager.SuperSkillRef). All methods ported (Awake is empty in the original),
// incl. the .ctor field initializers (LifeTime = 5, as in SelfRecycle); 180 read from the .so.
// Revival: none needed.
using Game.UI.Logic;
using UnityEngine;

namespace Game.Manager
{
	public class SuperSkillRef : SelfRecycle
	{
		public SpriteRenderer[] HeroSprites;

		public void Awake()
		{
		}

		public override void OnReset()
		{
			// The original calls RecycleAsset.OnReset directly and resets PassTime itself (same as SelfRecycle.OnReset).
			base.OnReset();
		}

		public override void Update()
		{
			base.Update();
			if (!(PvpScene.Instance == null))
			{
				// Face the scene camera: same yaw as the camera, turned around.
				float y = PvpScene.Instance.SceneCamera.transform.eulerAngles.y + 180f;
				base.transform.eulerAngles = new Vector3(0f, y, 0f);
			}
		}
	}
}
