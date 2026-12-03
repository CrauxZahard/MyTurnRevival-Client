// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattlePassBigRewardItem). All methods ported.
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattlePassBigRewardItem : UIBattlePassRewardItemBase
	{
		public Text NormalRewardNameTxt;

		public Text ForPayRewardNameTxt;

		protected override void InitUI()
		{
			base.InitUI();
			if (activeLevelReward == null)
			{
				return;
			}
			NormalRewardNameTxt.text = (activeLevelReward.normalReward != null) ? activeLevelReward.normalReward.awardDesc : string.Empty;
			ForPayRewardNameTxt.text = (activeLevelReward != null && activeLevelReward.forPayReward != null) ? activeLevelReward.forPayReward.awardDesc : string.Empty;
		}

		// The original does not call base.Reset() here.
		protected override void Reset()
		{
			NormalRewardNameTxt.text = string.Empty;
			ForPayRewardNameTxt.text = string.Empty;
		}
	}
}
