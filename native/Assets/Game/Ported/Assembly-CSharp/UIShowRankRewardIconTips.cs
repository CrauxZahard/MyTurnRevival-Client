// Ported from the 2.1 arm64 build (UIShowRankRewardIconTips). All methods ported (Init, OnClick, ShowRewardTips);
// no lambdas, no jump tables.
using Game.Config;
using Tools;
using UnityEngine;

public class UIShowRankRewardIconTips : MonoBehaviour
{
	private int itemID;

	public void Init(int id)
	{
		itemID = id;
	}

	public void OnClick()
	{
		ShowRewardTips(itemID);
	}

	private void ShowRewardTips(int itemID)
	{
		Debug.LogWarning(string.Format("ShowRewardTips:{0}", itemID));
		Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(itemID);
		if (config != null)
		{
			UITools.ShowItemTips(config.itemName, config.itemDesc, 1);
		}
	}
}
