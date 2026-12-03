// Ported from the 2.1 arm64 build (Game.UI.Logic.HardBattleDialogLayer incl. <ShowTimer>d__9 as a yield iterator).
// All methods ported. Revival: none needed.
using System;
using System.Collections;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class HardBattleDialogLayer : BaseDialogLayer
	{
		private int _finishTime;

		private TimeTools _timeTools;

		private Action _action;

		public void Awake()
		{
			_finishTime = int.Parse(LoadConfigMgr.GetGlobalConfig("hardBattleStartShowTime").value) / 1000;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_action = intent.GetExtras().GetObject("action") as Action;
			_timeTools = Singleton<TimeTools>.Ref();
			StartTimer();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_action = null;
		}

		private void InitUI()
		{
			StartTimer();
		}

		private void StartTimer()
		{
			// The arm64 adds in 32 bits (GetServerTime is a long).
			_finishTime = (int)(_finishTime + _timeTools.GetServerTime());
			StopTimer();
			StartCoroutine(ShowTimer());
		}

		private void StopTimer()
		{
			StopCoroutine("ShowTimer");
		}

		private IEnumerator ShowTimer()
		{
			while ((int)(_finishTime - _timeTools.GetServerTime()) > 0)
			{
				yield return Constant.WaitSec1;
			}
			StopTimer();
			OnClose();
		}

		private void OnClose()
		{
			if (_action != null)
			{
				_action();
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.HardBattleDialogLayer), true);
		}
	}
}
