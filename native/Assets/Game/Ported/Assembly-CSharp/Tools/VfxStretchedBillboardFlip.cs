// Ported from the 2.1 arm64 build (Tools.VfxStretchedBillboardFlip). All methods ported; the 0.02 s invoke delay read
// from the .so.
// Revival: none needed.
using UnityEngine;

namespace Tools
{
	public class VfxStretchedBillboardFlip : MonoBehaviour
	{
		private ParticleSystemRenderer[] particleSystemRenderers;

		private void Awake()
		{
			particleSystemRenderers = GetComponentsInChildren<ParticleSystemRenderer>();
		}

		private void OnDestroy()
		{
			particleSystemRenderers = null;
		}

		private void OnEnable()
		{
			CancelInvoke("ResetFlip");
			Invoke("ResetFlip", 0.02f);
		}

		private void ResetFlip()
		{
			// Stretched billboards ignore a negative parent scale: mirror their own x scale to the sign of ours.
			for (int i = 0; i < particleSystemRenderers.Length; i++)
			{
				ParticleSystemRenderer particleSystemRenderer = particleSystemRenderers[i];
				if (particleSystemRenderer.renderMode == ParticleSystemRenderMode.Stretch)
				{
					Vector3 localScale = particleSystemRenderer.transform.localScale;
					float sign = Mathf.Sign(base.transform.localScale.x);
					particleSystemRenderer.transform.localScale = new Vector3(Mathf.Abs(localScale.x) * sign, localScale.y, localScale.z);
				}
			}
		}
	}
}
