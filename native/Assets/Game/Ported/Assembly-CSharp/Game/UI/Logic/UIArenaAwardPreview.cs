// Ported from the 2.1 arm64 build (Game.UI.Logic.UIArenaAwardPreview). All methods ported. Revival: none.
using System.Collections.Generic;
using System.Text;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIArenaAwardPreview : MonoBehaviour
	{
		public Text TextTitle;

		public Text TextBottonDes;

		public Image ImgAwardIcon;

		public Image ImgExtraIcon;

		private string _awardDesTitle;

		private string _awardDesContent;

		public void OnInit(int winNum)
		{
			Cfg_PeakAward_JsonData peakAwardDataByWinNum = (Singleton<CfgMgr>.Ref().GetFile("Cfg_PeakAward_Json.json") as Cfg_PeakAward_JsonReader).GetPeakAwardDataByWinNum(winNum);
			if (peakAwardDataByWinNum != null)
			{
				bool flag = Singleton<PeakModel>.Ref().NewPeak.TurnState == 1;
				SetTitle(peakAwardDataByWinNum, flag);
				SetAwardTipsData(peakAwardDataByWinNum, flag);
				SetAwardData(flag ? peakAwardDataByWinNum.award1 : peakAwardDataByWinNum.award2);
				SetExtraAwardData(peakAwardDataByWinNum.awardIcon);
			}
		}

		private void SetTitle(Cfg_PeakAward_JsonData peakAwardData, bool isFree)
		{
			TextTitle.text = peakAwardData.awardTitle;
			TextBottonDes.text = LanguageMgr.LanguageUI(isFree ? peakAwardData.awardDesc_language2 : peakAwardData.awardDesc_language4);
		}

		private void SetAwardTipsData(Cfg_PeakAward_JsonData peakAwardData, bool isFree)
		{
			_awardDesTitle = peakAwardData.awardTitle;
			_awardDesContent = LanguageMgr.LanguageUI(isFree ? peakAwardData.awardDesc_language1 : peakAwardData.awardDesc_language3);
		}

		private void SetAwardData(int awardId)
		{
			string[] array = GetAwardConverToItemData(awardId).Split(';');
			if (array.Length >= 3)
			{
				ImgAwardIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(array[1]);
				ImgAwardIcon.SetNativeSize();
			}
		}

		private void SetExtraAwardData(string icon)
		{
			ImgExtraIcon.gameObject.SetActive(!string.IsNullOrEmpty(icon));
			if (ImgExtraIcon.gameObject.activeSelf)
			{
				ImgExtraIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(icon);
				ImgExtraIcon.SetNativeSize();
			}
		}

		private string GetAwardConverToItemData(int awardId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Cfg_Item_JsonReader cfg_Item_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Item_Json.json") as Cfg_Item_JsonReader;
			List<ItemModel.Item> list = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader).BuildAwardItemList(awardId);
			for (int i = 0; i < list.Count; i++)
			{
				// PORT?: the original indexes list[0] on every iteration (not list[i]); kept as compiled
				Cfg_Item_JsonData value = null;
				if (cfg_Item_JsonReader.DataInFile.TryGetValue(list[0].id, out value))
				{
					stringBuilder.Append(value.itemName).Append(";").Append(value.icon)
						.Append(";")
						.Append(list[0].num);
				}
			}
			return stringBuilder.ToString();
		}

		public void OnClickAward()
		{
			UITools.ShowItemTips(_awardDesTitle, _awardDesContent, 1);
		}
	}
}
