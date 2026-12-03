// Ported from the 2.1 arm64 build (Game.UI.Logic.PVPSceneLayout). All methods ported, incl. the .ctor initializers
// (teamAngle = 5, teamPosDistX = 0.5).
using UnityEngine;

namespace Game.UI.Logic
{
	[ExecuteInEditMode]
	public class PVPSceneLayout : MonoBehaviour
	{
		public float teamAngle = 5f;

		public float teamPosDistX = 0.5f;

		public GameObject sceneRoot;

		public GameObject myTeamRoot;

		public GameObject[] myTeamList;

		public GameObject enemyTeamRoot;

		public GameObject[] enemyTeamList;

		private void CalTeamObjPosition()
		{
			if (myTeamRoot == null || enemyTeamRoot == null)
			{
				return;
			}
			Vector3 zero = Vector3.zero;
			float startX = zero.x + teamPosDistX * (float)myTeamList.Length * -0.5f;
			for (int i = 0; i < myTeamList.Length; i++)
			{
				float x = startX + teamPosDistX * (float)(myTeamList.Length - i);
				float z = zero.z + (float)i * -0.001f;
				myTeamList[i].transform.localPosition = new Vector3(x, zero.y, z);
			}
			zero = Vector3.zero;
			startX = zero.x + teamPosDistX * (float)enemyTeamList.Length * -0.5f;
			for (int j = 0; j < enemyTeamList.Length; j++)
			{
				float x = startX + teamPosDistX * (float)j;
				float z = zero.z + (float)j * -0.001f;
				enemyTeamList[j].transform.localPosition = new Vector3(x, zero.y, z);
			}
			Vector3 eulerAngles = myTeamRoot.transform.eulerAngles;
			myTeamRoot.transform.eulerAngles = new Vector3(eulerAngles.x, teamAngle, eulerAngles.z);
			eulerAngles = enemyTeamRoot.transform.eulerAngles;
			enemyTeamRoot.transform.eulerAngles = new Vector3(eulerAngles.x, 0f - teamAngle, eulerAngles.z);
		}

		private void Update()
		{
			CalTeamObjPosition();
		}
	}
}
