// Ported from the 2.1 arm64 build (Tools.Common.SpriteFrameAnimation). All methods ported.
using UnityEngine;
using UnityEngine.U2D;

namespace Tools.Common
{
	public class SpriteFrameAnimation : CurveAdapt
	{
		private SpriteRenderer mRender;

		public SpriteAtlas atlas;

		public string[] FramesName;

		private Sprite[] sprite;

		private int CurKey;

		private void Awake()
		{
			mRender = GetComponent<SpriteRenderer>();
			sprite = new Sprite[FramesName.Length];
			for (int i = 0; i < FramesName.Length; i++)
			{
				sprite[i] = atlas.GetSprite(FramesName[i]);
			}
		}

		public override void DoUpdate(float CurValue)
		{
			if (FramesName != null && FramesName.Length != 0)
			{
				CurKey = Mathf.FloorToInt((float)FramesName.Length * CurValue);
				if (CurKey >= 0 && CurKey < FramesName.Length)
				{
					mRender.sprite = sprite[CurKey];
				}
			}
		}
	}
}
