// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.LoopListViewInitParam incl. .ctor field initializers).
// All ported. The 2.1 fork's defaults differ from the Asset Store package (300/200/300/200, 145).
namespace SuperScrollView
{
	public class LoopListViewInitParam
	{
		public float mDistanceForRecycle0 = 300f;

		public float mDistanceForNew0 = 200f;

		public float mDistanceForRecycle1 = 300f;

		public float mDistanceForNew1 = 200f;

		public float mSmoothDumpRate = 0.3f;

		public float mSnapFinishThreshold = 0.01f;

		public float mSnapVecThreshold = 145f;

		public float mItemDefaultWithPaddingSize = 20f;

		public static LoopListViewInitParam CopyDefaultInitParam()
		{
			return new LoopListViewInitParam();
		}
	}
}
