// Ported from the 2.1 arm64 build (Game.Model.Battle.Info.SceneInfo). Only the .ctor initializers (no methods).
using UnityEngine;

namespace Game.Model.Battle.Info
{
	public class SceneInfo
	{
		public Vector3[] PosScenes = new Vector3[3];

		public GameObject[] Cameras = new GameObject[1];
	}
}
