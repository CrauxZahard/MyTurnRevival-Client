// Ported from the 2.1 arm64 build (Game.UI.Logic.SkillIcon). All methods ported.
using System;
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class SkillIcon : RecycleAsset
	{
		public Image ImgIcon;

		public Image ImgEquip;

		public Image ImgSuperSkillIcon;

		private int _id;

		private int _heroLv;

		private int _talentId;

		private Action<int, int, int> _clickCallback;

		public override void OnReset()
		{
			base.OnReset();
			ImgEquip.gameObject.SetActive(false);
			ImgSuperSkillIcon.gameObject.SetActive(false);
			base.transform.localScale = Vector3.one;
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
		}

		public void Init(int skillID, int heroLv = 0, int talentId = 0, Action<int, int, int> clickCallcack = null)
		{
			Cfg_SkillDefine_JsonData value = null;
			_id = skillID;
			_heroLv = heroLv;
			_talentId = talentId;
			if ((Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader).DataInFile.TryGetValue(skillID, out value))
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(value.image);
				if (sprite != null)
				{
					ImgIcon.sprite = sprite;
				}
				if (value.skill_type == 8)
				{
					ImgEquip.gameObject.SetActive(true);
				}
				else if (value.skill_type == 3)
				{
					ImgSuperSkillIcon.gameObject.SetActive(true);
				}
			}
			_clickCallback = clickCallcack;
		}

		public void OnClickIcon()
		{
			if (_clickCallback != null)
			{
				_clickCallback(_id, _heroLv, _talentId);
			}
		}
	}
}
