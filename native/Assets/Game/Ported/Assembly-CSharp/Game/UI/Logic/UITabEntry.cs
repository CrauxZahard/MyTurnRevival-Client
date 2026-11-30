// Ported from the 2.1 arm64 build (Game.UI.Logic.UITabEntry). All methods ported.
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UITabEntry : MonoBehaviour, IUITabEntry
	{
		public Button Tab;

		public int TabIndex;

		public Action<UITabEntry> OnPreSelected { get; set; }

		public Action<UITabEntry> OnSelected { get; set; }

		public Action<UITabEntry> Callback { get; set; }

		public virtual void OnDestroy()
		{
			OnSelected = null;
			Callback = null;
			OnPreSelected = null;
		}

		public abstract void SwapIn();

		public abstract void SwapOut();
	}
}
