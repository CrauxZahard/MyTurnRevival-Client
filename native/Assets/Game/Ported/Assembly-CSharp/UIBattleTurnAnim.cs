// Ported from the 2.1 arm64 build (UIBattleTurnAnim). All methods ported.
using UnityEngine;

public class UIBattleTurnAnim : MonoBehaviour
{
	public GameObject PanelTurnFrame;

	public void OnTurnStart()
	{
		if (PanelTurnFrame != null)
		{
			PanelTurnFrame.SetActive(false);
		}
	}

	public void OnTurnEnd()
	{
		if (PanelTurnFrame != null)
		{
			PanelTurnFrame.SetActive(true);
		}
	}
}
