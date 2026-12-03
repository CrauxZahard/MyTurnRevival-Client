// Ported from the 2.1 arm64 build (Game.UI.Logic.BattleResultExtInfo). All methods ported (the label -> key switch is
// the .so's jump table at 0x32945b0).
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class BattleResultExtInfo : MonoBehaviour
	{
		[SerializeField]
		private Text TextInfo;

		private int lable;

		public void Init(int lable)
		{
			this.lable = lable;
			ShowUI();
		}

		private void ShowUI()
		{
			string key;
			switch (lable)
			{
			case 0:
				key = "battle_result_STREAK_BONUS";
				break;
			case 1:
				key = "battle_result_RESET_RANK_BONUS";
				break;
			case 2:
				key = "battle_result_CURRANK_DONT_MINUS_PONIT";
				break;
			case 3:
				key = "battle_result_CURRANK_DONT_MINUS_RANK";
				break;
			case 4:
				key = "battle_result_CARD_MASTER_BONUS";
				break;
			default:
				key = string.Empty;
				break;
			}
			TextInfo.text = LanguageMgr.LanguageUI(key);
		}
	}
}
