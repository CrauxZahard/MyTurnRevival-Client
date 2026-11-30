// Ported: all. Nothing left PORT?.
using System;

namespace MojoUnity
{
	internal static class DebugTool
	{
		public static void Assert(bool condition, string msg, params object[] args)
		{
			if (!condition)
			{
				throw new Exception(string.Format(msg, args));
			}
		}
	}
}
