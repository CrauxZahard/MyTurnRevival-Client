// Ported from the 2.1 arm64 IL2CPP code (SuperScrollView.ItemPrefabConfData). All ported (data only; the .ctor has no
// field initializers).
using System;
using UnityEngine;

namespace SuperScrollView
{
	[Serializable]
	public class ItemPrefabConfData
	{
		public GameObject mItemPrefab;

		public float mPadding;

		public int mInitCreateCount;

		public float mStartPosOffset;
	}
}
