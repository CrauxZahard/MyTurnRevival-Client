// Ported from the 2.1 arm64 build (Game.UI.Logic.StarInfo). All methods ported (Update, Refresh, StarNum/IsFullRank
// accessors) and the .ctor initializers (StarNumMax 5, singleStarAngle 30, radiusOffset 199); no lambdas, no jump
// tables. The degrees-to-radians factor (0.017453292f) was read from the .so: Mathf.Deg2Rad.
using UnityEngine;
using UnityEngine.UI;
using Tools;

namespace Game.UI.Logic
{
	public class StarInfo : MonoBehaviour
	{
		public SingleStar[] StarList;

		public Text TextFullRankLvNum;

		public GameObject NormalStarRoot;

		public GameObject FullRankLvStarRoot;

		public int StarNumMax = 5;

		public float StarBeginAngle;

		public float singleStarAngle = 30f;

		public float radiusOffset = 199f;

		public int mStarNum;

		private bool mIsFullRank;

		public int StarNum
		{
			get
			{
				return mStarNum;
			}
			set
			{
				mStarNum = value;
			}
		}

		public bool IsFullRank
		{
			get
			{
				return mIsFullRank;
			}
			set
			{
				if (mIsFullRank != value)
				{
					mIsFullRank = value;
				}
			}
		}

		private void Update()
		{
			Refresh();
		}

		public void Refresh(SingleStar.State AnimState = SingleStar.State.None)
		{
			int i = 0;
			float halfAngle = singleStarAngle * (StarNumMax - 1) * 0.5f;
			for (; i < StarNumMax && i < StarList.Length; i++)
			{
				Vector3 localPosition = StarList[i].transform.localPosition;
				float angle = (singleStarAngle * i - halfAngle) * Mathf.Deg2Rad;
				localPosition.x = Mathf.Sin(angle) * radiusOffset;
				localPosition.y = Mathf.Cos(angle) * radiusOffset;
				StarList[i].transform.localPosition = localPosition;
				StarList[i].gameObject.SetActive(true);
			}
			for (; i < StarList.Length; i++)
			{
				StarList[i].gameObject.SetActive(false);
			}
			NormalStarRoot.SetActive(!mIsFullRank);
			FullRankLvStarRoot.SetActive(mIsFullRank);
			if (mIsFullRank)
			{
				if (AnimState != SingleStar.State.None)
				{
					UITools.PlayTextChangeScaleAnim(TextFullRankLvNum, mStarNum);
				}
				else
				{
					TextFullRankLvNum.text = string.Format("{0}", mStarNum);
				}
				return;
			}
			for (int j = 0; j < StarList.Length; j++)
			{
				if (j + 1 < mStarNum)
				{
					StarList[j].state = SingleStar.State.None;
				}
				else if (j + 1 == mStarNum)
				{
					StarList[j].state = (AnimState == SingleStar.State.AddAnim) ? SingleStar.State.AddAnim : SingleStar.State.None;
				}
				else if (j == mStarNum && AnimState == SingleStar.State.ReduceAnim)
				{
					StarList[j].state = SingleStar.State.ReduceAnim;
				}
				else
				{
					StarList[j].Star.enabled = false;
					continue;
				}
				StarList[j].Star.enabled = true;
				StarList[j].Refresh();
			}
		}
	}
}
