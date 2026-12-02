// Ported from the 2.1 arm64 build (SuperScrollView.Rotate). All methods ported (incl. ctor field initializer).
using UnityEngine;

namespace SuperScrollView
{
	public class Rotate : MonoBehaviour
	{
		public float speed = 1f;

		private void Update()
		{
			Vector3 localEulerAngles = gameObject.transform.localEulerAngles;
			localEulerAngles.z += speed * Time.deltaTime;
			gameObject.transform.localEulerAngles = localEulerAngles;
		}
	}
}
