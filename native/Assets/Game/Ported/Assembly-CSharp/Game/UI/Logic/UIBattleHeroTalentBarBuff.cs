// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleHeroTalentBarBuff). All methods ported.
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleHeroTalentBarBuff : MonoBehaviour
	{
		public Image ImgBuff;

		private int roleID;

		private void Awake()
		{
			UITools.ReceiveMessage("UICollectionOverviewLayer.UseItemEvent", OnUseItemEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("UICollectionOverviewLayer.UseItemEvent", OnUseItemEvent);
		}

		public void Init(int roleID, int talentID)
		{
			this.roleID = roleID;
			SetTalentBuff(talentID);
		}

		private void OnUseItemEvent(object[] param)
		{
			if (param != null && param.Length >= 3)
			{
				object paramRoleID = param[1];
				int talentID = (int)param[2];
				if ((int)paramRoleID == roleID)
				{
					SetTalentBuff(talentID);
				}
			}
		}

		public void SetTalentBuff(int talentID)
		{
			string iconPath = GetTalentIconPath(talentID);
			if (ImgBuff != null)
			{
				ImgBuff.sprite = UITools.LoadObject<Sprite>(iconPath);
			}
		}

		private string GetTalentIconPath(int talentID)
		{
			Cfg_HeroTalent_JsonData config = Cfg_HeroTalent_JsonReader.GetConfig(talentID);
			if (config != null)
			{
				return config.icon_small;
			}
			return LoadConfigMgr.GetResourceCode("UI_Common_Talent_SmallIconDefault");
		}
	}
}
