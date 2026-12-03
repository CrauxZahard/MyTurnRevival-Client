// Ported from the 2.1 arm64 build (Game.UI.Logic.ReconnectBattleLoadingScene). All methods ported, incl. the .ctor
// field initializers (_waitTime = 10 s: back to the home scene if the reconnect hangs).
// Revival: none needed.
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	public class ReconnectBattleLoadingScene : BaseScene
	{
		private readonly float _waitTime = 10f;

		private float _curTime;

		private bool _isExit;

		public override void Awake()
		{
			base.Awake();
			_curTime = Time.time;
			Intent intent = new Intent(LayerType.UI_CommonLoadingLayer_Prefab);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			LayerManager.ShowLayer(intent);
		}

		private void Update()
		{
			if (!_isExit && Time.time - _curTime > _waitTime)
			{
				_isExit = true;
				GameSceneManager.Instance.EnterHomeScene(false);
			}
		}
	}
}
