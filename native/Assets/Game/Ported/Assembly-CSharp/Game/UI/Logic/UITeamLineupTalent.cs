// Ported from the 2.1 arm64 build (Game.UI.Logic.UITeamLineupTalent incl. <>c and the display classes).
// All methods ported, incl. the .ctor field initializer.
using System;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UITeamLineupTalent
	{
		private bool isSaveImmediate = true;

		public void SetSaveImmediate(bool saveImmediate)
		{
			isSaveImmediate = saveImmediate;
		}

		public void ShowTalentDialog(CardModel.BaseCard baseCard)
		{
			if (baseCard == null)
			{
				return;
			}
			int talentIDFromTeamLineup = GetTalentIDFromTeamLineup(baseCard.id);
			Intent intent = new Intent(LayerType.UI_Common_Hero_Talent_Layer);
			intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
			Bundle bundle = new Bundle();
			bundle.PutObject("UICollectionOverviewLayer.BaseCard", baseCard);
			bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UseItemCallback", OnUseTalent);
			bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UnlockItemCallback", OnLearnTalent);
			bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.LockItemCallback", OnForgetTalent);
			bundle.PutInt("UITalentOverviewLayer.TelentID", talentIDFromTeamLineup);
			bundle.PutObject("UITalentOverviewLayer.TelentUIMode", TalentModel.TelentUIType.Lineup);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
			SyncHeroTalentConsumeNum(baseCard.id);
		}

		public int GetTalentIDFromTeamLineup(int heroID)
		{
			TeamLineupModel.TeamLineupMember teamLineupMember = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().teamLineupMembers.Find((TeamLineupModel.TeamLineupMember x) => x.roleID == heroID);
			if (teamLineupMember != null)
			{
				Debug.LogWarning(string.Format("ShowTalentDialog talentID {0}", teamLineupMember.talentID));
				return teamLineupMember.talentID;
			}
			return 0;
		}

		public static void SyncHeroTalentConsumeNum(int heroID)
		{
			int learningNextTalentConsumeNum = Singleton<TalentModel>.Ref().GetLearningNextTalentConsumeNum(heroID);
			int heroUnlockableTalentNum = Singleton<TalentModel>.Ref().GetHeroUnlockableTalentNum(heroID);
			UITools.DispatchMessage("UITalentOverviewLayer.ConsumeItemNumChangedEvent", learningNextTalentConsumeNum, heroUnlockableTalentNum > 0);
		}

		public void UpdateTeamLineupHeroID(string heroUID, int updateHeroID)
		{
			TeamLineupModel.TeamLineupMember teamLineupMember = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().teamLineupMembers.Find((TeamLineupModel.TeamLineupMember x) => x.roleUid.Equals(heroUID));
			if (teamLineupMember != null)
			{
				Debug.LogWarning(string.Format("UpdateTeamLineupTalent heroUID:{0} updateHeroID:{1}", heroUID, updateHeroID));
				teamLineupMember.roleID = updateHeroID;
			}
		}

		private void UpdateTeamLineupTalent(int talentID, int heroID)
		{
			TeamLineupModel.TeamLineupMember teamLineupMember = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().teamLineupMembers.Find((TeamLineupModel.TeamLineupMember x) => x.roleID == heroID);
			if (teamLineupMember != null)
			{
				Debug.LogWarning(string.Format("UpdateTeamLineupTalent heroID:{0}, {1} --> {2}", heroID, teamLineupMember.talentID, talentID));
				teamLineupMember.talentID = talentID;
			}
		}

		private void OnForgetTalent(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.TalentItem talentItem = collectingItem as CardDetailModel.TalentItem;
				Singleton<CollectingController>.Ref().OnReq1622(collectingItem.ID, talentItem.HeroID);
			}
		}

		private void OnLearnTalent(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.TalentItem talentItem = collectingItem as CardDetailModel.TalentItem;
				Singleton<CollectingController>.Ref().OnReq1620(collectingItem.ID, talentItem.HeroID);
			}
		}

		private void OnUseTalent(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.TalentItem talentItem = collectingItem as CardDetailModel.TalentItem;
				UpdateTeamLineupTalent(talentItem.ID, talentItem.HeroID);
				SaveCurTeamLineup(delegate
				{
					LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Hero_Talent_Layer));
				});
			}
		}

		private void SaveCurTeamLineup(Action callback)
		{
			if (isSaveImmediate)
			{
				Protocol.Lineup lineup = Singleton<TeamLineupModel>.Ref().ChangeTeamLineup2Protocol(Singleton<TeamLineupModel>.Ref().GetCurTeamLineup());
				Singleton<TeamLineupController>.Ref().OnReq1201(lineup, delegate
				{
					if (callback != null)
					{
						callback();
					}
				});
				return;
			}
			UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup", Array.Empty<object>());
			if (callback != null)
			{
				callback();
			}
		}
	}
}
