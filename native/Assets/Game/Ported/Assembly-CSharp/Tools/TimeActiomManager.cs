// Ported: all (from the 2.1 arm64 build). Nothing left PORT?.
using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
	public class TimeActiomManager : MonoBehaviour
	{
		public static TimeActiomManager Instance;

		private List<TimeAction> timeActions;

		public static TimeActiomManager Create()
		{
			Debug.LogWarning("TimeActiomManager Create");
			GameObject gameObject = new GameObject("TimeActiomManager");
			Object.DontDestroyOnLoad(gameObject);
			Instance = gameObject.AddComponent<TimeActiomManager>();
			return Instance;
		}

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
				timeActions = new List<TimeAction>();
			}
		}

		private void Update()
		{
			if (timeActions != null && timeActions.Count != 0)
			{
				for (int i = 0; i < timeActions.Count; i++)
				{
					timeActions[i].OnUpdate();
				}
			}
		}

		private void OnDestroy()
		{
			timeActions.Clear();
			timeActions = null;
		}

		public void RegisterTimeAction(TimeAction timeAction)
		{
			if (!timeActions.Contains(timeAction))
			{
				timeActions.Add(timeAction);
			}
		}

		public void RemoveTimeAction(TimeAction timeAction)
		{
			timeActions.Remove(timeAction);
		}

		public TimeAction CreateTimeAction()
		{
			return new TimeAction();
		}
	}
}
