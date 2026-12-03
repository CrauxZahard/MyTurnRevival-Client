// Ported from the 2.1 arm64 build (Mosframe.HtmlColor). All methods ported.
using UnityEngine;

namespace Mosframe
{
	public class HtmlColor
	{
		public const string aqua = "#00ffffff";

		public const string black = "#000000ff";

		public const string blue = "#0000ffff";

		public const string brown = "#a52a2aff";

		public const string cyan = "#00ffffff";

		public const string darkBlue = "#0000a0ff";

		public const string green = "#008000ff";

		public const string grey = "#808080ff";

		public const string lightBlue = "#add8e6ff";

		public const string lime = "#00ff00ff";

		public const string magenta = "#ff00ffff";

		public const string maroon = "#800000ff";

		public const string navy = "#000080ff";

		public const string olive = "#808000ff";

		public const string orange = "#ffa500ff";

		public const string purple = "#800080ff";

		public const string red = "#ff0000ff";

		public const string silver = "#c0c0c0ff";

		public const string teal = "#008080ff";

		public const string white = "#ffffffff";

		public const string yellow = "#ffff00ff";

		public static string convert(Color32 value)
		{
			return string.Format("#{0:x02}{1:x02}{2:x02}{3:x02}", value.r, value.g, value.b, value.a);
		}

		public static string convert(Color value)
		{
			Color32 c = value;
			return string.Format("#{0:x02}{1:x02}{2:x02}{3:x02}", c.r, c.g, c.b, c.a);
		}

		public static string convert(int value)
		{
			return string.Format("#{0:x02}{1:x02}{2:x02}ff", (value >> 16) & 0xFF, (value >> 8) & 0xFF, value & 0xFF);
		}

		public static string convert(uint value)
		{
			return string.Format("#{0:x02}{1:x02}{2:x02}{3:x02}", (value >> 16) & 0xFF, (value >> 8) & 0xFF, value & 0xFF, value >> 24);
		}
	}
}
