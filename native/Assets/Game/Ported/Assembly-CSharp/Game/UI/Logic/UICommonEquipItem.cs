// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonEquipItem). All methods ported.
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonEquipItem : RecycleAsset
	{
		public Image SkillIcon;

		private int _id;

		public int Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
				SetSkillIcon(value);
			}
		}

		public override void OnReset()
		{
			base.OnReset();
			Id = 0;
			SkillIcon.sprite = null;
		}

		private void SetSkillIcon(int id)
		{
			Cfg_SkillState_JsonData value = null;
			SkillIcon.enabled = id > 0;
			if (id < 1)
			{
				return;
			}
			Cfg_SkillState_JsonReader cfg_SkillState_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader;
			if (cfg_SkillState_JsonReader != null && cfg_SkillState_JsonReader.DataInFile.TryGetValue(id, out value))
			{
				SkillIcon.sprite = UITools.LoadObject<Sprite>(value.icon);
			}
		}
	}
}
