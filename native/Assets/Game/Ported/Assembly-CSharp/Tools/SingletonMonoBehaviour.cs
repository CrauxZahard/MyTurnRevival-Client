// Ported from the 2.1 arm64 build (Tools.SingletonMonoBehaviour<T>, shared generic code). All methods ported.
using UnityEngine;

namespace Tools
{
	public class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
	{
		protected static T _instance;

		public static T Instance
		{
			get
			{
				return _instance;
			}
		}

		private void Awake()
		{
			if (_instance != null)
			{
				Object.Destroy(this);
				return;
			}
			_instance = (T)(object)this;
		}
	}
}
