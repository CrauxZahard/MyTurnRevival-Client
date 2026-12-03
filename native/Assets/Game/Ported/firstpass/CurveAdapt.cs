// Ported from the 2.1 arm64 build (CurveAdapt). All methods ported, incl. the ctor initializers (EndValue = 1,
// TotalTime = 1, IsPlayByTime = IsPlaying = true, Reback = 1, Curve = keys (0,0,0,1), (1,1,1,0)): drives
// DoUpdate(Lerp(BeginValue, EndValue, Curve(PassTime / TotalTime))) once, looping or ping-ponging.
using UnityEngine;

public class CurveAdapt : MonoBehaviour
{
	public delegate void EventFunction(CurveAdapt curveAdapt);

	public float BeginValue;

	public float EndValue = 1f;

	public float PassTime;

	public float TotalTime = 1f;

	public CurveAnimType AnimType;

	public bool IsPlayByTime = true;

	public bool IsUseUnScaleTime;

	public bool IsAutoDisable;

	public bool IsPlaying = true;

	public EventFunction OnPassEnd;

	private int Reback = 1;

	public AnimationCurve Curve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	public virtual void OnReset()
	{
		PassTime = 0f;
		DoUpdate(BeginValue);
	}

	private void OnEnable()
	{
		PassTime = 0f;
		IsPlaying = true;
	}

	private void OnDisable()
	{
		OnReset();
	}

	private void Update()
	{
		if (!IsPlaying)
		{
			return;
		}
		if (IsPlayByTime)
		{
			PassTime += (IsUseUnScaleTime ? Time.unscaledDeltaTime : Time.deltaTime) * (float)Reback;
		}
		DoUpdate(Mathf.Lerp(BeginValue, EndValue, Curve.Evaluate(PassTime / TotalTime)));
		if (PassTime < TotalTime)
		{
			if (PassTime < 0f)
			{
				PassTime = 0f - PassTime;
				Reback = 1;
				if (OnPassEnd != null)
				{
					OnPassEnd(this);
				}
			}
			return;
		}
		switch (AnimType)
		{
		case CurveAnimType.Once:
			IsPlaying = false;
			if (OnPassEnd != null)
			{
				OnPassEnd(this);
			}
			break;
		case CurveAnimType.Loop:
			PassTime -= TotalTime;
			Reback = 1;
			if (OnPassEnd != null)
			{
				OnPassEnd(this);
			}
			break;
		case CurveAnimType.Pingpong:
			PassTime = TotalTime - (PassTime - TotalTime);
			Reback = -1;
			break;
		}
	}

	public virtual void DoUpdate(float CurValue)
	{
	}
}
