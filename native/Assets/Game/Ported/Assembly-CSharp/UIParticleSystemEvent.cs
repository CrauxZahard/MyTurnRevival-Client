// Ported from the 2.1 arm64 build (UIParticleSystemEvent). All methods ported.
using UnityEngine;
using UnityEngine.Events;

public class UIParticleSystemEvent : MonoBehaviour
{
	public GameObject Root;

	public bool HideOnStopped;

	public UnityEvent OnParticleSystemStoppedEvent;

	private void Start()
	{
		ParticleSystem.MainModule main = GetComponent<ParticleSystem>().main;
		main.stopAction = ParticleSystemStopAction.Callback;
	}

	private void OnParticleSystemStopped()
	{
		if (OnParticleSystemStoppedEvent != null)
		{
			OnParticleSystemStoppedEvent.Invoke();
		}
		if (HideOnStopped && Root != null)
		{
			Root.SetActive(false);
		}
	}
}
