// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonSkinAward). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonSkinAward : CommonAwardItem
	{
		public Text SkinNameTxt;

		public Image HeroIcon;

		public GameObject Owned;

		public void ShowSkinData(int id, bool isCanSelect)
		{
			SelectId = id;
			TextNum.text = LanguageMgr.LanguageUI("UI_SelectAward_Tips01");
			HeroIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(GetHeroAvatarIcon(id));
			bool flag = isCanSelect && Singleton<ItemModel>.Ref().IsEnough(id, 1);
			Owned.gameObject.SetActive(flag);
			base.NotCanSelected = flag;
		}

		private string GetHeroAvatarIcon(int itemID)
		{
			string result = string.Empty;
			Cfg_Item_JsonData value = null;
			Cfg_Item_JsonData value2 = null;
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			if (cfg_Item_JsonReader == null)
			{
				return result;
			}
			if (cfg_Item_JsonReader.DataInFile.TryGetValue(itemID, out value) && value != null)
			{
				int key = (value.itemType == 3) ? value.para1 : (value.para1 / 10);
				if (value.itemType == 8 && cfg_Item_JsonReader.DataInFile.TryGetValue(key, out value2) && value2 != null)
				{
					result = value2.avatarIcon;
					SkinNameTxt.text = value.itemName;
					return result;
				}
				result = value.avatarIcon;
				SkinNameTxt.text = value.itemName;
			}
			return result;
		}
	}
}
