// Ported from the 2.1 arm64 build (Game.UI.Logic.RankDesDialogLayer). All methods ported, incl. the .ctor initializer
// (battleType = Standard). No lambdas or jump tables.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class RankDesDialogLayer : BaseDialogLayer
	{
		public Text TitleInfo;

		public Image[] ImgRankIcon;

		public Image[] ImgRankIconBg;

		public Text[] TextRankName;

		public GameObject[] ObjRankAward;

		public GameObject[] ObjStatus;

		public Sprite[] ImgGetRewardBgs;

		public Color[] NameTextColors;

		public Color[] NumberTextColors;

		public Color[] IconColors;

		public Sprite[] ImgIconBgs;

		public RectTransform[] TipsTrans;

		public RectTransform TipsObj;

		public Text TextTips;

		public Button BtnLeft;

		public Button BtnRight;

		private const int everyPageCount = 5;

		private int curPage;

		private int totalPage;

		private BattleType battleType = BattleType.Standard;

		private Ranking rankData;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				battleType = (BattleType)extras.GetInt("BattleType");
				rankData = extras.GetObject<Ranking>("RankData");
			}
			FillUI();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("Rsp1441", RefreshUIStatus);
			UITools.ReceiveMessage("Rsp1449", RefreshUIStatus);
		}

		private void FillUI()
		{
			InitPage();
			ShowRewards(curPage);
			SetTitleInfo();
		}

		private void ShowRewards(int page)
		{
			for (int i = page * 5; i < page * 5 + 5; i++)
			{
				int num = i - page * 5;
				if (i > Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType).Count - 1)
				{
					ObjRankAward[num].SetActive(false);
					continue;
				}
				if (!ObjRankAward[num].activeSelf)
				{
					ObjRankAward[num].SetActive(true);
				}
				NewArenaModel.DuelReward duelReward = Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType)[i];
				int statusValue = (duelReward.status == NewArenaModel.RewardStatus.Received) ? 1 : 0;
				SetRankIcon(num, duelReward.icon);
				SetRankNamTxt(num, duelReward.name, statusValue);
				SetAwardData(num, duelReward.duelRewardItems, statusValue);
				SetStatus(num, duelReward);
			}
			ShowTips(page);
			ShowButton(page);
		}

		private void InitPage()
		{
			totalPage = (Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType).Count + 4) / 5;
			curPage = GetPage(rankData.Rank);
		}

		private int GetPage(int rank)
		{
			return Mathf.Clamp(rank / 5, 0, totalPage - 1);
		}

		private void NextPage()
		{
			if (curPage < totalPage - 1)
			{
				curPage++;
				ShowRewards(curPage);
			}
		}

		private void PrePage()
		{
			if (curPage - 1 >= 0)
			{
				curPage--;
				ShowRewards(curPage);
			}
		}

		private void ShowButton(int curPage)
		{
			BtnLeft.gameObject.SetActive(curPage > 0);
			BtnRight.gameObject.SetActive(totalPage - 1 > curPage);
		}

		private void ShowTips(int page)
		{
			if (GetPage(rankData.Rank) == page)
			{
				Cfg_Rank_JsonData rankJsonDataFromRank = (Singleton<CfgMgr>.Ref().GetFile("Cfg_Rank_Json.json") as Cfg_Rank_JsonReader).GetRankJsonDataFromRank(rankData.Rank + 1, (int)battleType);
				if (rankJsonDataFromRank != null)
				{
					int num = rankData.Rank % 5;
					TipsObj.gameObject.SetActive(true);
					TipsObj.SetParent(TipsTrans[num]);
					TipsObj.anchoredPosition = Vector2.zero;
					TextTips.text = string.Format(LanguageMgr.LanguageUI("UI_RankDes_6"), rankJsonDataFromRank.totalPoint - rankData.Score);
					return;
				}
			}
			TipsObj.gameObject.SetActive(false);
		}

		private void SetTitleInfo()
		{
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(rankData.NextSeasonEndTime).Subtract(TimeTools.ConvertToDateTime(Singleton<TimeTools>.Ref().GetServerTime()));
			TitleInfo.text = string.Format(LanguageMgr.LanguageUI("UI_RankDes_2"), timeSpan.Days);
		}

		private void SetStatus(int index, NewArenaModel.DuelReward duelReward)
		{
			NewArenaModel.RewardStatus status = duelReward.status;
			if (status == NewArenaModel.RewardStatus.Available)
			{
				ObjRankAward[index].GetComponent<Image>().sprite = ImgGetRewardBgs[1];
				ObjStatus[index].SetActive(true);
				ObjStatus[index].transform.Find("TextClick").gameObject.SetActive(true);
				ObjStatus[index].transform.Find("ImgFinish").gameObject.SetActive(false);
			}
			else if (status == NewArenaModel.RewardStatus.Received)
			{
				ObjRankAward[index].GetComponent<Image>().sprite = ImgGetRewardBgs[2];
				ObjStatus[index].SetActive(true);
				ObjStatus[index].transform.Find("TextClick").gameObject.SetActive(false);
				ObjStatus[index].transform.Find("ImgFinish").gameObject.SetActive(true);
			}
			else
			{
				ObjRankAward[index].GetComponent<Image>().sprite = ImgGetRewardBgs[0];
				ObjStatus[index].SetActive(false);
			}
		}

		private void RefreshUIStatus(params object[] param)
		{
			ShowRewards(curPage);
		}

		private void SetRankIcon(int index, string icon)
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(icon);
			if (sprite != null)
			{
				ImgRankIcon[index].sprite = sprite;
			}
		}

		private void SetRankNamTxt(int index, string rankName, int statusValue)
		{
			if (TextRankName[index] != null)
			{
				TextRankName[index].text = rankName;
			}
			TextRankName[index].color = NameTextColors[statusValue];
		}

		private void SetAwardData(int index, List<NewArenaModel.DuelRewardItem> duelRewardItems, int statusValue)
		{
			if (ObjRankAward[index] == null)
			{
				return;
			}
			for (int i = 0; i < duelRewardItems.Count; i++)
			{
				if (!string.IsNullOrEmpty(duelRewardItems[i].icon))
				{
					SetAwardObjData(ObjRankAward[index], i, duelRewardItems[i].id, duelRewardItems[i].icon, duelRewardItems[i].num, statusValue);
				}
			}
		}

		private void SetAwardObjData(GameObject obj, int index, int id, string icon, int num, int statusValue)
		{
			string n = string.Format("Group{0}/AwardObj{1}", index / 2 + 1, index % 2 + 1);
			if (obj.transform.Find(n) == null)
			{
				return;
			}
			GameObject gameObject = obj.transform.Find(n).gameObject;
			if (!(gameObject != null))
			{
				return;
			}
			GameObject gameObject2 = gameObject.transform.Find("AwardIcon").gameObject;
			if (gameObject2 != null)
			{
				Image component = gameObject2.transform.GetComponent<Image>();
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(icon);
				if (sprite != null && component != null)
				{
					component.sprite = sprite;
				}
				component.color = IconColors[statusValue];
			}
			GameObject gameObject3 = gameObject.transform.Find("AwardBg").gameObject;
			if (gameObject3 != null)
			{
				gameObject3.transform.GetComponent<Image>().sprite = ImgIconBgs[statusValue];
				gameObject3.GetComponent<UIShowRankRewardIconTips>().Init(id);
			}
			Text componentInChildren = gameObject.transform.GetComponentInChildren<Text>();
			if (componentInChildren != null)
			{
				componentInChildren.text = string.Format("{0}", num);
				componentInChildren.color = NumberTextColors[statusValue];
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		public void OnClickLeft()
		{
			if (curPage - 1 >= 0)
			{
				curPage--;
				ShowRewards(curPage);
			}
		}

		public void OnClickRight()
		{
			if (curPage < totalPage - 1)
			{
				curPage++;
				ShowRewards(curPage);
			}
		}

		public void OnClickTips(int index)
		{
			int num = curPage * 5 + index;
			if (Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType) == null || Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType)[num] == null || Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType)[num].status != NewArenaModel.RewardStatus.Available)
			{
				return;
			}
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn002.ToString());
			if (num - 1 >= 0 && Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType)[num - 1].status == NewArenaModel.RewardStatus.Available)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_RankDes_3"));
			}
			else
			{
				Singleton<NewArenaController>.Ref().OnReq1449(2, (int)battleType, Singleton<NewArenaModel>.Ref().GetRewardDataByBattleType(battleType)[num].id);
			}
		}
	}
}
