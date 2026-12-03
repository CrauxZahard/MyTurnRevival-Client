// Ported from the 2.1 arm64 build (Tools.ColorAnimationAtlasObject). All methods ported (ctor field initializer).
using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
	public class ColorAnimationAtlasObject : ScriptableObject
	{
		public List<ColorAnimation> Animations = new List<ColorAnimation>();
	}
}
