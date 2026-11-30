// Ported: all (shared generic code from the 2.1 arm64 build). Nothing left PORT?. Not thread-safe, as the original.
namespace Tools
{
	public static class Singleton<T> where T : class, new()
	{
		private static T s_instace;

		public static T Create()
		{
			if (s_instace == null)
			{
				s_instace = new T();
			}
			return s_instace;
		}

		public static T Ref()
		{
			if (s_instace == null)
			{
				s_instace = new T();
			}
			return s_instace;
		}

		public static void Del()
		{
			s_instace = null;
		}
	}
}
