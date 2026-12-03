// Ported from the 2.1 arm64 build (Tools.ShakenParams). All methods ported, incl. the .ctor field initializers
// (0.15 read from the .so).
// Revival: none needed.
using System;
using UnityEngine;

namespace Tools
{
	[Serializable]
	public class ShakenParams
	{
		public Vector3 PosInfluence = Vector3.one * 0.15f;

		public Vector3 RotInfluence = Vector3.one;

		public float Magnitude = 1f;

		public float Roughness = 1f;

		public void ZeroParams()
		{
			PosInfluence = Vector3.zero;
			RotInfluence = Vector3.zero;
			Magnitude = 0f;
			Roughness = 0f;
		}

		public void BlendParams(ShakenParams param)
		{
			// The original takes the per-component maximum of PosInfluence, Magnitude and Roughness; RotInfluence is left as is.
			if (PosInfluence.x < param.PosInfluence.x)
			{
				PosInfluence.x = param.PosInfluence.x;
			}
			if (PosInfluence.y < param.PosInfluence.y)
			{
				PosInfluence.y = param.PosInfluence.y;
			}
			if (PosInfluence.z < param.PosInfluence.z)
			{
				PosInfluence.z = param.PosInfluence.z;
			}
			if (Magnitude < param.Magnitude)
			{
				Magnitude = param.Magnitude;
			}
			if (Roughness < param.Roughness)
			{
				Roughness = param.Roughness;
			}
		}
	}
}
