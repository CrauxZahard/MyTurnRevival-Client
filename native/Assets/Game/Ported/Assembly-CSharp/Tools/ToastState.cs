// Ported from the 2.1 arm64 build (Tools.ToastState). All methods ported; Init(Cfg_SkillState_JsonData) is empty in
// the original.
using Game.Config;
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class ToastState : Toast
	{
		public Image stateIconImage;

		public Text StateName;

		public Text StateDesc;

		public void Init(Cfg_SkillState_JsonData data)
		{
		}

		public void Init(string spritePath, string name, string desc)
		{
			stateIconImage.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(spritePath);
			stateIconImage.SetNativeSize();
			StateName.text = name;
			StateDesc.text = desc;
		}

		private void Update()
		{
			if (stateIconImage == null)
			{
				return;
			}
			Color color = stateIconImage.color;
			if (StateName != null)
			{
				StateName.color = color;
			}
			if (StateDesc != null)
			{
				StateDesc.color = color;
			}
		}
	}
}
