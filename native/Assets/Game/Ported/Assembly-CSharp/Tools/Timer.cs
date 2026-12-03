// Ported from the 2.1 arm64 build (Tools.Timer). All methods ported, incl. the <RunTimer>d__4 iterator.
// As in the original, setCount is never reset: a restarted Timer counts on from where it stopped.
using System;
using System.Collections;
using Game;
using Game.UI.UIMgr;
using UnityEngine;

namespace Tools
{
	public class Timer
	{
		private int setCount;

		private Coroutine _coroutine;

		public Timer Start(int sec, Action finish)
		{
			return Start(sec, null, finish);
		}

		public Timer Start(int sec, Action each, Action finish)
		{
			Stop();
			_coroutine = GameSceneManager.GMonoBehaviourObj.StartCoroutine(RunTimer(sec, each, finish));
			return this;
		}

		private IEnumerator RunTimer(float sec, Action each, Action finish)
		{
			while (sec > (float)setCount)
			{
				yield return Constant.WaitSec1;
				setCount++;
				if (each != null)
				{
					each();
				}
			}
			if (finish != null)
			{
				finish();
			}
		}

		public void Stop()
		{
			if (_coroutine != null)
			{
				GameSceneManager.GMonoBehaviourObj.StopCoroutine(_coroutine);
			}
		}
	}
}
