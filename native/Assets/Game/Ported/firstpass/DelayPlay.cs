// Ported from the 2.1 arm64 build (DelayPlay). All methods ported: stops and hides Owner's PlayableDirector on Awake,
// then after Delay seconds shows it and plays it again.
using UnityEngine;
using UnityEngine.Playables;

public class DelayPlay : MonoBehaviour
{
	public float Delay;

	public GameObject Owner;

	private void Awake()
	{
		Owner.GetComponent<PlayableDirector>().Stop();
		Owner.SetActive(false);
		Invoke("DelayRun", Delay);
	}

	private void Update()
	{
	}

	private void DelayRun()
	{
		Owner.SetActive(true);
		Owner.GetComponent<PlayableDirector>().Play();
	}
}
