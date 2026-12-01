// Ported from the 2.1 arm64 IL2CPP code (Game.UI.UIMgr.AnimateLayer: all methods). Nothing left PORT?.
using DG.Tweening;

namespace Game.UI.UIMgr
{
	public class AnimateLayer : BaseLayer
	{
		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
		}

		public override void OnExit()
		{
			base.OnExit();
		}

		public override void OnPause()
		{
			base.OnPause();
		}

		public override void OnResume()
		{
			base.OnResume();
		}

		public override void EnterLayerAnim()
		{
			if (LayerManager.GetEnableLayerAnim() && m_Intent.CheckAction(Intent.ACTION_ANIM_SCALE))
			{
				Sequence sequence = DOTween.Sequence();
				sequence.Append(base.transform.DOScale(1.1f, 0.2f).SetEase(Ease.OutExpo));
				sequence.Append(base.transform.DOScale(1f, 0.2f).SetEase(Ease.OutExpo));
			}
		}

		public override void CloseLayerAnim()
		{
			// The 2.1 build only reads m_Intent here (the close animation was compiled away).
			if (LayerManager.GetEnableLayerAnim() && m_Intent == null)
			{
				throw new System.NullReferenceException();
			}
		}
	}
}
