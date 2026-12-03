// Ported from the 2.1 arm64 build (UIBattleTurnStart). All methods ported.
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIBattleTurnStart : MonoBehaviour
{
	public GameObject TiredRound;

	public Text TextTiredRound;

	private void OnEnable()
	{
		ShowTiredRound();
	}

	private void ShowTiredRound()
	{
		string tiredRoundInfo = Singleton<PvpSceneModel>.Ref().GetTiredRoundInfo();
		if (string.IsNullOrEmpty(tiredRoundInfo))
		{
			TiredRound.SetActive(false);
			return;
		}
		TiredRound.SetActive(true);
		TextTiredRound.text = tiredRoundInfo;
	}
}
