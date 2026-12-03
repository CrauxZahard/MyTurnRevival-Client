// Ported from the 2.1 arm64 build (AniSpeed). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using UnityEngine;

public class AniSpeed : MonoBehaviour
{
	public float Speed = 1f;

	private void Start()
	{
		GetComponent<Animator>().speed = Speed;
	}
}
