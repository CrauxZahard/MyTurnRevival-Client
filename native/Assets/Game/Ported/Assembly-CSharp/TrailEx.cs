// Ported from the 2.1 arm64 build (TrailEx). All methods ported, incl. the ctor initializers (time = 5, velocity = zero,
// mTotalPosition = 10): a LineRenderer trail of the last time * 60 frame positions kept in a ring buffer.
// UpdatePhysic is never called in the original either.
using UnityEngine;

[ExecuteInEditMode]
public class TrailEx : MonoBehaviour
{
	public float time = 5f;

	public Vector3 velocity = Vector3.zero;

	private int mTotalPosition = 10;

	private LineRenderer mLineRenderer;

	private Vector3[] mTarilPosition;

	private Vector3[] mInputPosition;

	private int BeginIndex;

	private void Awake()
	{
		mLineRenderer = GetComponent<LineRenderer>();
		mTotalPosition = (int)(time * 60f) + 1;
		mLineRenderer.positionCount = mTotalPosition;
	}

	private void Start()
	{
		ResetPoint();
	}

	private void OnEnable()
	{
		ResetPoint();
	}

	private void ResetPoint()
	{
		mTarilPosition = new Vector3[mTotalPosition];
		mInputPosition = new Vector3[mTotalPosition];
		if (mLineRenderer.useWorldSpace)
		{
			for (int i = 0; i < mTotalPosition; i++)
			{
				mTarilPosition[i] = transform.position;
				mInputPosition[i] = transform.position;
			}
		}
		else
		{
			for (int j = 0; j < mTotalPosition; j++)
			{
				mTarilPosition[j] = transform.localPosition;
				mInputPosition[j] = transform.localPosition;
			}
		}
		BeginIndex = mTarilPosition.Length - 1;
	}

	private void UpdatePhysic(ref Vector3[] list)
	{
		for (int i = 0; i < list.Length; i++)
		{
			list[i] += velocity * Time.deltaTime;
		}
	}

	private void Update()
	{
		int count = (int)(time * 60f) + 1;
		if (mTotalPosition != count)
		{
			mTotalPosition = count;
			mLineRenderer.positionCount = count;
			ResetPoint();
		}
		if (mTarilPosition == null)
		{
			return;
		}
		bool useWorldSpace = mLineRenderer.useWorldSpace;
		mTarilPosition[BeginIndex] = useWorldSpace ? transform.position : transform.localPosition;
		for (int i = 0; i < mTarilPosition.Length; i++)
		{
			mInputPosition[i] = mTarilPosition[(i + BeginIndex) % mTarilPosition.Length];
		}
		mLineRenderer.SetPositions(mInputPosition);
		BeginIndex = BeginIndex + mTarilPosition.Length - 1;
		BeginIndex %= mTarilPosition.Length;
	}
}
