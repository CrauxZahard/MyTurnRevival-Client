// Ported: all. Nothing left PORT?.
using System;
using UnityEngine;

namespace Tools
{
	public class TimeAction
	{
		public bool m_IsPause;

		private float m_CurrRunTime;

		private int m_CurrLoop;

		private float m_DelayTime;

		private float m_Interval;

		private int m_Loop;

		private float m_LastPauseTime;

		private float m_PauseTime;

		private Action m_OnStar;

		private Action<int> m_OnUpdate;

		private Action m_OnComplete;

		public bool IsRuning { get; private set; }

		public TimeAction Init(float delayTime, float interval, int loop, Action onStar, Action<int> onUpdate, Action onComplete)
		{
			m_DelayTime = delayTime;
			m_Interval = interval;
			m_Loop = loop;
			m_OnStar = onStar;
			m_OnUpdate = onUpdate;
			m_OnComplete = onComplete;
			return this;
		}

		public void Run()
		{
			TimeActiomManager.Instance.RegisterTimeAction(this);
			m_CurrRunTime = Time.time;
			m_IsPause = false;
		}

		public void Stop()
		{
			if (m_OnComplete != null)
			{
				m_OnComplete();
			}
			IsRuning = false;
			TimeActiomManager.Instance.RemoveTimeAction(this);
		}

		public void Pause()
		{
			m_LastPauseTime = Time.time;
			m_IsPause = true;
		}

		public void Resume()
		{
			m_IsPause = false;
			m_PauseTime = Time.time - m_LastPauseTime;
		}

		internal void OnUpdate()
		{
			if (m_IsPause)
			{
				return;
			}
			if (Time.time > m_CurrRunTime + m_DelayTime + m_PauseTime)
			{
				if (!IsRuning)
				{
					m_CurrRunTime = Time.time;
					m_PauseTime = 0f;
					if (m_OnStar != null)
					{
						m_OnStar();
					}
					IsRuning = true;
				}
			}
			else if (!IsRuning)
			{
				return;
			}
			if (Time.time > m_CurrRunTime + m_PauseTime)
			{
				m_PauseTime = 0f;
				m_CurrRunTime = Time.time + m_Interval;
				if (m_OnUpdate != null)
				{
					m_OnUpdate(m_Loop - m_CurrLoop);
				}
				m_CurrLoop++;
				if (m_CurrLoop >= m_Loop)
				{
					Stop();
				}
			}
		}
	}
}
