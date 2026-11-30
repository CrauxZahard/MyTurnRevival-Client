// Ported from the 2.1 arm64 IL2CPP code (Tools.UITouchEffectItem). All ported.
using Game.Manager;

namespace Tools
{
	public class UITouchEffectItem : RecycleAsset
	{
		public void PlayEffect()
		{
			gameObject.SetActive(true);
		}

		public void OnParticleSystemStopped()
		{
			DoRecycle();
		}
	}
}
