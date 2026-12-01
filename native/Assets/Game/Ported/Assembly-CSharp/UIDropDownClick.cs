// Ported from the 2.1 arm64 build (UIDropDownClick). All methods ported.
using Game.Manager;
using Tools;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDropDownClick : Dropdown
{
	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
	}
}
