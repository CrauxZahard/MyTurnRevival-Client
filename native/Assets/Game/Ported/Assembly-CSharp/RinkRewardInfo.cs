// Ported from the 2.1 arm64 build (RinkRewardInfo). All methods ported; SetAwardState and OnClickAward are empty in
// the original, GetWeekAwardTips returns "". No lambdas, no jump tables.
using System.Collections.Generic;
using System.Text;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class RinkRewardInfo : MonoBehaviour
{
	public Text TextNeedStar;

	public Text TextTitle;

	public Image ImgAward;

	private string _nextWeekAwardStr;

	private string _currWeekAwardStr;

	private void SetAwardState(NewArenaModel.WeekRewardStatus rewardStatus)
	{
	}

	private void SetViewTxtValue(string titleTxt, string contentTxt)
	{
		TextTitle.text = titleTxt;
		TextNeedStar.text = contentTxt;
	}

	private string GetWeekAwardItem(int awardID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Cfg_Item_JsonReader itemReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
		List<ItemModel.Item> list = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader).BuildAwardItemList(awardID);
		for (int i = 0; i < list.Count; i++)
		{
			ItemModel.Item item = list[i];
			Cfg_Item_JsonData itemCfg = null;
			if (itemReader.DataInFile.TryGetValue(item.id, out itemCfg))
			{
				stringBuilder.Append(string.Format(LanguageMgr.LanguageUI("UI_Lobby_PVP_Rank_WeekAward_06"), itemCfg.itemName, item.num));
			}
			if (i < list.Count - 1)
			{
				stringBuilder.Append(LanguageMgr.LanguageUI("UI_Lobby_PVP_Rank_WeekAward_07"));
			}
		}
		return stringBuilder.ToString();
	}

	private string GetWeekAwardTips()
	{
		return "";
	}

	public void Enter(NewArenaModel.WeekRewardStatus rewardStatus)
	{
		if (!transform.gameObject.activeSelf)
		{
			transform.gameObject.SetActive(true);
		}
	}

	public void OnRemove()
	{
		if (transform.gameObject.activeSelf)
		{
			transform.gameObject.SetActive(false);
		}
	}

	public void OnClickAward()
	{
	}
}
