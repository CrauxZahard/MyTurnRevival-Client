// Ported from the 2.1 arm64 build (ToggleLabelColor). All methods ported.
using UnityEngine;
using UnityEngine.UI;

public class ToggleLabelColor : MonoBehaviour
{
	[SerializeField]
	private Color OnColor;

	[SerializeField]
	private Color OffColor;

	[SerializeField]
	private Color OutlineOnColor;

	[SerializeField]
	private Color OutlineOffColor;

	private Text label;

	private Toggle toggle;

	private OutlineEx outlineEx;

	private Shadow shadow;

	private void Start()
	{
		toggle = GetComponent<Toggle>();
		if (toggle != null)
		{
			toggle.onValueChanged.AddListener(OnToggleValueChanged);
			label = toggle.GetComponentInChildren<Text>();
			if (label != null)
			{
				outlineEx = label.GetComponent<OutlineEx>();
				shadow = label.GetComponent<Shadow>();
			}
			ChangeColor(toggle.isOn);
		}
	}

	private void OnDestroy()
	{
		if (toggle != null)
		{
			toggle.onValueChanged.RemoveAllListeners();
		}
	}

	private void OnToggleValueChanged(bool isOn)
	{
		ChangeColor(isOn);
	}

	private void ChangeColor(bool isOn)
	{
		if (label != null)
		{
			label.color = isOn ? OnColor : OffColor;
		}
		if (outlineEx != null)
		{
			outlineEx.effectColor = isOn ? OutlineOnColor : OutlineOffColor;
		}
		if (shadow != null)
		{
			shadow.effectColor = isOn ? OutlineOnColor : OutlineOffColor;
		}
	}
}
