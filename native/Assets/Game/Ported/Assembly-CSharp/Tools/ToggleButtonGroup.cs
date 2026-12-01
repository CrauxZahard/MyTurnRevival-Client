// Ported from the 2.1 arm64 build (Tools.ToggleButtonGroup). All methods ported (incl. ctor field initializer, <>c lambdas).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tools
{
	[DisallowMultipleComponent]
	public class ToggleButtonGroup : UIBehaviour
	{
		[SerializeField]
		private bool m_AllowSwitchOff;

		private List<ToggleButton> m_Toggles = new List<ToggleButton>();

		public bool allowSwitchOff
		{
			get
			{
				return m_AllowSwitchOff;
			}
			set
			{
				m_AllowSwitchOff = value;
			}
		}

		private void ValidateToggleIsInGroup(ToggleButton toggle)
		{
			if (toggle == null || !m_Toggles.Contains(toggle))
			{
				throw new ArgumentException(string.Format("Toggle {0} is not part of ToggleGroup {1}", new object[2] { toggle, this }));
			}
		}

		public void NotifyToggleOn(ToggleButton toggle)
		{
			ValidateToggleIsInGroup(toggle);
			for (int i = 0; i < m_Toggles.Count; i++)
			{
				if (!(m_Toggles[i] == toggle))
				{
					m_Toggles[i].isOn = false;
				}
			}
		}

		public void UnregisterToggle(ToggleButton toggle)
		{
			if (m_Toggles.Contains(toggle))
			{
				m_Toggles.Remove(toggle);
			}
		}

		public void RegisterToggle(ToggleButton toggle)
		{
			if (!m_Toggles.Contains(toggle))
			{
				m_Toggles.Add(toggle);
			}
		}

		public bool AnyTogglesOn()
		{
			return m_Toggles.Find((ToggleButton x) => x.isOn) != null;
		}

		public IEnumerable<ToggleButton> ActiveToggles()
		{
			return m_Toggles.Where((ToggleButton x) => x.isOn);
		}

		public void SetAllTogglesOff()
		{
			bool oldAllowSwitchOff = m_AllowSwitchOff;
			m_AllowSwitchOff = true;
			for (int i = 0; i < m_Toggles.Count; i++)
			{
				m_Toggles[i].isOn = false;
			}
			m_AllowSwitchOff = oldAllowSwitchOff;
		}
	}
}
