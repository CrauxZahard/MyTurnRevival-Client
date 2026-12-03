// Ported from the 2.1 arm64 build (Game.UI.Logic.SingleStar). All methods ported (Awake, OnEnable, OnDisable,
// Refresh, OnAddStarAnimEnd); no lambdas. Refresh's switch on state is a compare chain (no jump table).
using Tools.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class SingleStar : MonoBehaviour
	{
		public enum State
		{
			None = 0,
			AddAnim = 1,
			ReduceAnim = 2
		}

		public State state;

		public Image Star;

		public Image StarBg;

		public GameObject StarEffectRoot;

		public TransformAnimation AddStarAnim;

		public ColorAnimation ReduceStarAnim;

		public void Awake()
		{
			if (AddStarAnim != null)
			{
				AddStarAnim.OnPassEnd += OnAddStarAnimEnd;
			}
		}

		public void OnEnable()
		{
			Refresh();
		}

		public void OnDisable()
		{
			if (StarEffectRoot != null)
			{
				StarEffectRoot.SetActive(false);
			}
		}

		public void Refresh()
		{
			switch (state)
			{
			case State.None:
				if (AddStarAnim != null)
				{
					AddStarAnim.enabled = false;
				}
				if (ReduceStarAnim != null)
				{
					ReduceStarAnim.enabled = false;
				}
				ReduceStarAnim.transform.localPosition = Vector3.zero;
				break;
			case State.ReduceAnim:
				if (AddStarAnim != null)
				{
					AddStarAnim.enabled = false;
				}
				if (ReduceStarAnim != null)
				{
					ReduceStarAnim.enabled = true;
				}
				ReduceStarAnim.transform.localPosition = Vector3.zero;
				break;
			case State.AddAnim:
				if (AddStarAnim != null)
				{
					AddStarAnim.enabled = true;
				}
				if (ReduceStarAnim != null)
				{
					ReduceStarAnim.enabled = false;
				}
				break;
			}
		}

		private void OnAddStarAnimEnd(CurveAdapt curveAdapt)
		{
			if (StarEffectRoot == null)
			{
				return;
			}
			StarEffectRoot.SetActive(true);
		}
	}
}
