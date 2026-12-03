// Ported from the 2.1 arm64 build (Tools.TransformAnimationAtlasObject). All methods ported (ctor field initializer).
using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
	public class TransformAnimationAtlasObject : ScriptableObject
	{
		public List<TransformAnimation> Animations = new List<TransformAnimation>();
	}
}
