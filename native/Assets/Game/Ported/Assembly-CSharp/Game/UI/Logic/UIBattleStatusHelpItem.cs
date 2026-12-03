// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleStatusHelpItem). All methods ported (incl. the <Init>b__6_0
// sprite callback, written as a lambda).
using Game.Manager;
using Game.Model.Battle;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleStatusHelpItem : RecycleAsset
	{
		public Image ImgIcon;

		public Text TextNum;

		public Text TextName;

		public Text TextDesc;

		public Transform TranMask;

		private void Start()
		{
		}

		public void Init(BattleStatusModel.BattleStatus data)
		{
			if (data != null)
			{
				TextName.text = data.name;
				TextDesc.text = data.desc;
				TextNum.gameObject.SetActive(data.value != 0);
				AssetBundleManager.Instance.LoadAssetAsync<Sprite>(data.iconPath, delegate(Sprite sprite)
				{
					if (sprite != null)
					{
						ImgIcon.sprite = sprite;
					}
				});
				TranMask.gameObject.SetActive(!data.isOn);
			}
		}
	}
}
