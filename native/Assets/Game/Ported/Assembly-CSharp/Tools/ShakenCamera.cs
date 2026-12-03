// Ported from the 2.1 arm64 build (Tools.ShakenCamera). All methods ported, incl. the .ctor field initializers and the
// .cctor (the camera table).
// Revival: none needed.
using System.Collections.Generic;
using UnityEngine;

namespace Tools
{
	public class ShakenCamera : MonoBehaviour
	{
		private ShakenParams m_ShakenParams = new ShakenParams();

		private float roughMod = 1f;

		private float magnMod = 1f;

		private bool sustain;

		private float tick;

		private Vector3 amt;

		public int CameraIndex;

		private List<ShakenInstance> shakenInstances = new List<ShakenInstance>();

		private static Dictionary<int, ShakenCamera> ms_ShakenCameraTable = new Dictionary<int, ShakenCamera>();

		public static void RegShakenInstance(int Index, ShakenInstance instance)
		{
			if (instance == null)
			{
				Debug.LogWarningFormat("RegShakenInstance to Index:({0}) error! instance == null.", Index);
				return;
			}
			ShakenCamera shakenCamera = null;
			if (!ms_ShakenCameraTable.TryGetValue(Index, out shakenCamera))
			{
				// PORT: the original only logs here and goes on with the null camera (NullReferenceException below).
				Debug.LogWarningFormat("RegShakenInstance to Index:({0}) error! camera not found.", Index);
			}
			if (!shakenCamera.shakenInstances.Contains(instance))
			{
				shakenCamera.shakenInstances.Add(instance);
			}
		}

		public static void UnregShakenInstance(int Index, ShakenInstance instance)
		{
			if (instance == null)
			{
				Debug.LogWarningFormat("UnregShakenInstance to Index:({0}) error! instance == null.", Index);
				return;
			}
			ShakenCamera shakenCamera = null;
			if (ms_ShakenCameraTable.TryGetValue(Index, out shakenCamera))
			{
				shakenCamera.shakenInstances.Remove(instance);
			}
			else
			{
				Debug.LogWarningFormat("UnregShakenInstance to Index:({0}) error! camera not found.", Index);
			}
		}

		public static Vector3 MultiplyVectors(Vector3 v, Vector3 w)
		{
			v.x *= w.x;
			v.y *= w.y;
			v.z *= w.z;
			return v;
		}

		private void Awake()
		{
			if (ms_ShakenCameraTable.ContainsKey(CameraIndex))
			{
				Debug.LogWarningFormat("ShakenCamera Index {0} is existed!", CameraIndex);
				while (ms_ShakenCameraTable.ContainsKey(CameraIndex))
				{
					CameraIndex++;
				}
				Debug.LogWarningFormat("ShakenCamera Index reset to {0}!", CameraIndex);
			}
			ms_ShakenCameraTable.Add(CameraIndex, this);
		}

		public Vector3 UpdateShake()
		{
			amt.x = Mathf.PerlinNoise(tick, 0f) - 0.5f;
			amt.y = Mathf.PerlinNoise(0f, tick) - 0.5f;
			amt.z = Mathf.PerlinNoise(tick, tick) - 0.5f;
			tick += Time.deltaTime * m_ShakenParams.Roughness * roughMod;
			return amt * m_ShakenParams.Magnitude * magnMod;
		}

		private void Update()
		{
			if (shakenInstances.Count == 0)
			{
				return;
			}
			m_ShakenParams.ZeroParams();
			float deltaTime = Time.deltaTime;
			for (int i = 0; i < shakenInstances.Count; i++)
			{
				ShakenParams param = shakenInstances[i].OnUpdateInstance(deltaTime);
				m_ShakenParams.BlendParams(param);
				if (shakenInstances[i].IsOverLife())
				{
					shakenInstances.RemoveAt(i);
					i--;
				}
			}
			if (shakenInstances.Count != 0)
			{
				base.transform.localPosition = MultiplyVectors(UpdateShake(), m_ShakenParams.PosInfluence);
				base.transform.localEulerAngles = MultiplyVectors(UpdateShake(), m_ShakenParams.RotInfluence);
			}
			else
			{
				base.transform.localPosition = Vector3.zero;
				base.transform.localRotation = Quaternion.identity;
			}
		}

		private void OnDestroy()
		{
			ms_ShakenCameraTable.Remove(CameraIndex);
		}
	}
}
