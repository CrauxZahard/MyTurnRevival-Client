// Ported from the 2.1 arm64 build (Tools.ToggleButton). All methods ported (incl. ctor field initializers).
// Note: the original isOn setter is Set(value, false) (no callback); only InternalToggle sends onValueChanged.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Tools
{
	public class ToggleButton : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
	{
		public enum ToggleTransition
		{
			None = 0,
			Fade = 1
		}

		[Serializable]
		public class ToggleEvent : UnityEvent<bool>
		{
		}

		public ToggleTransition toggleTransition = ToggleTransition.Fade;

		public Graphic graphic;

		public ToggleEvent onValueChanged = new ToggleEvent();

		[SerializeField]
		private bool m_IsOn;

		public Text TextOn;

		public Text TextOff;

		[SerializeField]
		private ToggleButtonGroup m_Group;

		public ToggleButtonGroup group
		{
			get
			{
				return m_Group;
			}
			set
			{
				m_Group = value;
				SetToggleGroup(m_Group, true);
				PlayEffect(true);
			}
		}

		public bool isOn
		{
			get
			{
				return m_IsOn;
			}
			set
			{
				Set(value, false);
			}
		}

		Transform ICanvasElement.transform
		{
			get
			{
				return base.transform;
			}
		}

		protected ToggleButton()
		{
		}

		private void SetToggleGroup(ToggleButtonGroup newGroup, bool setMemberValue)
		{
			ToggleButtonGroup oldGroup = m_Group;
			if (m_Group != null)
			{
				m_Group.UnregisterToggle(this);
			}
			if (setMemberValue)
			{
				m_Group = newGroup;
			}
			if (newGroup != null && IsActive())
			{
				newGroup.RegisterToggle(this);
			}
			if (newGroup != null && newGroup != oldGroup && isOn && IsActive())
			{
				newGroup.NotifyToggleOn(this);
			}
		}

		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			SetToggleGroup(m_Group, false);
			PlayEffect(true);
		}

		protected override void OnDisable()
		{
			SetToggleGroup(null, false);
			base.OnDisable();
		}

		private void Set(bool value)
		{
			Set(value, true);
		}

		private void Set(bool value, bool sendCallback)
		{
			if (m_IsOn == value)
			{
				return;
			}
			m_IsOn = value;
			if (m_Group != null && IsActive() && (m_IsOn || (!m_Group.AnyTogglesOn() && !m_Group.allowSwitchOff)))
			{
				m_IsOn = true;
				m_Group.NotifyToggleOn(this);
			}
			TextVal();
			PlayEffect(toggleTransition == ToggleTransition.None);
			if (sendCallback)
			{
				onValueChanged.Invoke(m_IsOn);
			}
		}

		private void PlayEffect(bool instant)
		{
			if (!(graphic == null))
			{
				graphic.CrossFadeAlpha(m_IsOn ? 1f : 0f, instant ? 0f : 0.1f, true);
			}
		}

		protected override void Start()
		{
			PlayEffect(true);
			TextVal();
		}

		private void InternalToggle()
		{
			if (IsActive() && IsInteractable())
			{
				Set(!isOn);
				TextVal();
			}
		}

		public virtual void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				InternalToggle();
			}
		}

		public virtual void OnSubmit(BaseEventData eventData)
		{
			InternalToggle();
		}

		public void LayoutComplete()
		{
		}

		public void GraphicUpdateComplete()
		{
		}

		private void TextVal()
		{
			if (TextOn != null)
			{
				TextOn.gameObject.SetActive(m_IsOn);
			}
			if (TextOff != null)
			{
				TextOff.gameObject.SetActive(!m_IsOn);
			}
		}
	}
}
