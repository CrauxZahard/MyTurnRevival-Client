// Ported from the 2.1 arm64 build (Game.Manager.SelfRecycle). All methods ported, incl. the .ctor field initializers.
// Revival: none needed.
using System;
using UnityEngine;

namespace Game.Manager
{
	public class SelfRecycle : RecycleAsset
	{
		public float LifeTime = 5f;

		private float PassTime;

		public Action OnRecycleAction;

		public override void OnReset()
		{
			base.OnReset();
			PassTime = 0f;
		}

		public virtual void Update()
		{
			PassTime += Time.deltaTime;
			if (PassTime >= LifeTime)
			{
				if (OnRecycleAction != null)
				{
					OnRecycleAction();
				}
				DoRecycle();
			}
		}
	}
}
