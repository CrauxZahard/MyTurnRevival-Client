// Ported from the 2.1 arm64 build (Tools.SwitchButton). All methods ported (incl. ctor field initializer, Init lambdas).
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Tools
{
	public class SwitchButton : UIBehaviour
	{
		[Serializable]
		public class ToggleEvent : UnityEvent<bool>
		{
		}

		public Toggle ToggleA;

		public Text TextToggleA;

		public Toggle ToggleB;

		public Text TextToggleB;

		public Color ColorOn;

		public Color ColorOff;

		public ToggleEvent onValueChanged = new ToggleEvent();

		public bool isOn;

		protected override void Start()
		{
			base.Start();
			Init();
		}

		private void Init()
		{
			ToggleA.onValueChanged.AddListener(delegate
			{
				ToggleAValueChange();
			});
			ToggleB.onValueChanged.AddListener(delegate
			{
				ToggleBValueChange();
			});
			SetValue();
		}

		private void SetValue()
		{
			ToggleA.isOn = isOn;
			ToggleB.isOn = !isOn;
			ToggleA.interactable = !isOn;
			ToggleB.interactable = isOn;
			TextToggleA.color = ToggleA.isOn ? ColorOn : ColorOff;
			TextToggleB.color = ToggleB.isOn ? ColorOn : ColorOff;
		}

		public void ToggleAValueChange()
		{
			if (ToggleA.isOn != isOn)
			{
				isOn = ToggleA.isOn;
				SetValue();
				if (isOn)
				{
					onValueChanged.Invoke(true);
				}
			}
		}

		public void ToggleBValueChange()
		{
			if (ToggleB.isOn == isOn)
			{
				isOn = !ToggleB.isOn;
				SetValue();
				if (!isOn)
				{
					onValueChanged.Invoke(false);
				}
			}
		}
	}
}
