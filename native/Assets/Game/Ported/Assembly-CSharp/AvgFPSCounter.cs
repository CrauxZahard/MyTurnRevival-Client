// Ported from the 2.1 arm64 build (AvgFPSCounter). All methods ported, incl. the ctor's MaxFrameInCalculation = 200.
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class AvgFPSCounter : MonoBehaviour
{
	private Text m_Text;

	private int MaxFrameInCalculation = 200;

	private int[] UsingTimeInFrame;

	private int TotalTime;

	private int CalCount;

	private bool HasFullList;

	public int AvgFPS;

	private const float fpsMeasurePeriod = 0.5f;

	private int m_FpsAccumulator;

	private float m_FpsNextPeriod;

	private int m_CurrentFps;

	private const string display = "{0}fps({1}ms)";

	private void Start()
	{
		m_FpsNextPeriod = Time.realtimeSinceStartup + fpsMeasurePeriod;
		m_Text = GetComponent<Text>();
		m_Text.enabled = Singleton<DebugModel>.Ref().IsShowFPS;
		UITools.ReceiveMessage("ShowFPSChange", OnShowFPSChange);
	}

	private void Update()
	{
		if (!m_Text.enabled)
		{
			return;
		}
		m_FpsAccumulator++;
		if (Time.realtimeSinceStartup > m_FpsNextPeriod)
		{
			m_CurrentFps = (int)(m_FpsAccumulator / fpsMeasurePeriod);
			m_FpsAccumulator = 0;
			m_FpsNextPeriod += fpsMeasurePeriod;
		}
		m_Text.text = string.Format(display, m_CurrentFps, (m_CurrentFps >= 1) ? (1000 / m_CurrentFps) : 0);
	}

	private void OnDestroy()
	{
		UITools.RemoveMessage("ShowFPSChange", OnShowFPSChange);
	}

	private void OnShowFPSChange(params object[] Param)
	{
		if (m_Text == null)
		{
			return;
		}
		m_Text.enabled = Singleton<DebugModel>.Ref().IsShowFPS;
	}

	public void InitFPS()
	{
		UsingTimeInFrame = new int[MaxFrameInCalculation];
		CalCount = 0;
		HasFullList = false;
	}

	public void InitFPS(int NewMaxFrameInCalculation)
	{
		MaxFrameInCalculation = NewMaxFrameInCalculation;
		InitFPS();
	}

	public void UpdateFPS(int FrameUsingMSTime)
	{
		if (HasFullList)
		{
			TotalTime -= UsingTimeInFrame[CalCount];
		}
		UsingTimeInFrame[CalCount] = FrameUsingMSTime;
		TotalTime += FrameUsingMSTime;
		CalCount++;
		if (CalCount >= MaxFrameInCalculation)
		{
			HasFullList = true;
		}
		CalCount %= MaxFrameInCalculation;
		if (TotalTime != 0)
		{
			AvgFPS = (HasFullList ? MaxFrameInCalculation : CalCount) * 1000 / TotalTime;
		}
	}
}
