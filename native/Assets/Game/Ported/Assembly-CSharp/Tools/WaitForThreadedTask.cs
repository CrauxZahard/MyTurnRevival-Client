// Ported from the 2.1 arm64 build (Tools.WaitForThreadedTask). All methods ported (incl. the ctor's lambda,
// <>c__DisplayClass1_0.<.ctor>b__0).
using System;
using System.Threading;
using UnityEngine;

namespace Tools
{
	public class WaitForThreadedTask : CustomYieldInstruction
	{
		private bool isRunning;

		public override bool keepWaiting
		{
			get
			{
				return isRunning;
			}
		}

		public WaitForThreadedTask(Action task)
		{
			isRunning = true;
			new Thread(() =>
			{
				task();
				isRunning = false;
			}).Start();
		}
	}
}
