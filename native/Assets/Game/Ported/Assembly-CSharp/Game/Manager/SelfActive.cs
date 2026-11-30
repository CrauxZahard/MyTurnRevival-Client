// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.SelfActive). All ported.
using UnityEngine;

namespace Game.Manager
{
	public class SelfActive : MonoBehaviour
	{
		public float LifeTime = 2f;

		private float _passTime;

		private void OnEnable()
		{
			_passTime = 0f;
		}

		private void OnDisable()
		{
			_passTime = 0f;
		}

		public void Update()
		{
			if (gameObject.activeSelf)
			{
				_passTime += Time.deltaTime;
				if (_passTime >= LifeTime)
				{
					gameObject.SetActive(false);
				}
			}
		}
	}
}
