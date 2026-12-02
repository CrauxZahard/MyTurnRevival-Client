// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIWarOrderItem). All ported.
using Game.Manager;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIWarOrderItem : LoopListViewItem
	{
		public Text LevelTxt;

		public UIWarOrderRewardItem NormalAwardObj;

		public UIWarOrderRewardItem GoldAwardObj;

		private string[] _titleLevelColor = new string[3] { "#9c674c", "#ffe9ba", "#ffbf63" };

		public void Init(ActiveTaskModel.ActiveLevelReward activeLevelReward, int type = 0)
		{
			if (activeLevelReward == null)
			{
				SetWarOrderItemShow(false);
				return;
			}
			SetLevelTxt(activeLevelReward.level, type);
			NormalAwardObj.OnInit(activeLevelReward, ActiveTaskModel.AwardType.Normal, type);
			GoldAwardObj.OnInit(activeLevelReward, ActiveTaskModel.AwardType.ForPay, type);
			SetWarOrderItemShow(true);
		}

		private void SetLevelTxt(int level, int type)
		{
			Color color = default(Color);
			if ((bool)LevelTxt)
			{
				int index;
				if (type == 1)
				{
					index = 2;
				}
				else
				{
					int normalState = Singleton<ActiveTaskModel>.Ref().GetLevelRewardState(level, ActiveTaskModel.AwardType.Normal);
					int forPayState = Singleton<ActiveTaskModel>.Ref().GetLevelRewardState(level, ActiveTaskModel.AwardType.ForPay);
					// Both states -1 (not reached) -> dark colour, otherwise the light one.
					index = ((normalState & forPayState) != -1) ? 1 : 0;
				}
				ColorUtility.TryParseHtmlString(_titleLevelColor[index], out color);
				LevelTxt.color = color;
				LevelTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_7"), level - 1);
			}
		}

		private void SetWarOrderItemShow(bool isShow)
		{
			base.transform.gameObject.SetActive(isShow);
		}

		public void RemoveGameObjectTag()
		{
			NormalAwardObj.RemoveGameObjectTag();
			GoldAwardObj.RemoveGameObjectTag();
		}
	}
}
