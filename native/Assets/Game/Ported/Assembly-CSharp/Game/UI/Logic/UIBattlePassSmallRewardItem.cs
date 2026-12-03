// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattlePassSmallRewardItem). All methods ported.
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattlePassSmallRewardItem : UIBattlePassRewardItemBase
	{
		public Text NormalRewardCountTxt;

		public Text ForPayRewardCountTxt;

		protected override void InitUI()
		{
			base.InitUI();
			if (activeLevelReward == null)
			{
				return;
			}
			SetRewardCount(NormalRewardCountTxt, Mathf.Max(activeLevelReward.param1, 1));
			SetRewardCount(ForPayRewardCountTxt, Mathf.Max(activeLevelReward.param2, 1));
		}

		protected override void LoadRewardIcon(Image rewardIcon, string iconPath)
		{
			base.LoadRewardIcon(rewardIcon, iconPath);
			if (rewardIcon != null)
			{
				RectTransform component = rewardIcon.GetComponent<RectTransform>();
				Vector2 sizeDelta = component.sizeDelta;
				Sprite sprite = rewardIcon.sprite;
				if (sprite != null)
				{
					sizeDelta.y = sizeDelta.x * sprite.rect.height / sprite.rect.width;
				}
				component.sizeDelta = sizeDelta;
			}
		}

		protected override void Reset()
		{
			base.Reset();
			NormalRewardCountTxt.text = string.Empty;
			ForPayRewardCountTxt.text = string.Empty;
		}

		private static void SetRewardCount(Text text, int rewardCount)
		{
			if (text != null)
			{
				text.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_8"), rewardCount.ToString());
			}
		}
	}
}
