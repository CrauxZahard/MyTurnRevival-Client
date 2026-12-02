// Ported from the 2.1 arm64 build (UIAnimationEvent). All methods ported.
using UnityEngine;
using UnityEngine.Events;

public class UIAnimationEvent : MonoBehaviour
{
	public UnityEvent OnAnimationEvent;

	public void OnAnimationTriggerEvent()
	{
		if (OnAnimationEvent != null)
		{
			OnAnimationEvent.Invoke();
		}
	}
}
