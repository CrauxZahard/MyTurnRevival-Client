// Ported from the 2.1 arm64 build (Game.UI.Logic.EquipTips). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class EquipTips : BaseDialogLayer
	{
		public GameObject NpcTipItemPrefab;

		public RectTransform TipsBg;

		public Text TextName;

		public Text TextLv;

		public Text TextAttrib;

		public RectTransform PanelSkills;

		private CardModel.EquipCard _equip;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_equip = (CardModel.EquipCard)intent.GetExtras().GetObject("equip");
			FillUI();
			CreateSkills();
		}

		private void Start()
		{
			ResetTipsPostion();
		}

		// Puts the tips beside the touch / mouse position (left of it when it fits, else right of it).
		private void ResetTipsPostion()
		{
			Vector2 screenPos = (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				? Input.GetTouch(0).position
				: (Vector2)Input.mousePosition;
			Vector2 size = TipsBg.sizeDelta;
			Canvas canvas = LayerManager.GetInstance().GetRootCanvas().GetComponent<Canvas>();
			CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
			Camera worldCamera = canvas.worldCamera;
			Vector2 localPoint = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, screenPos, worldCamera, out localPoint))
			{
				float x = (localPoint.x - size.x > scaler.referenceResolution.x * -0.5f)
					? localPoint.x - size.x * 0.5f + -10f
					: size.x * 0.5f + localPoint.x + 10f;
				TipsBg.anchoredPosition = new Vector2(x, 0f);
			}
		}

		private void FillUI()
		{
			Cfg_EquipLvUp_JsonData equipLvUpCfg = (Singleton<CfgMgr>.Ref().GetFile("Cfg_EquipLvUp_Json.json") as Cfg_EquipLvUp_JsonReader).GetEquipLvUpCfg(_equip.cfg.id, _equip.lv);
			TextName.text = _equip.cfgItem.itemName;
			TextLv.text = string.Format("{0}{1}", _equip.lv, LanguageMgr.LanguageUI("battle_role_info_1"));
			TextLv.rectTransform.anchoredPosition = new Vector2(TextName.preferredWidth + 35f, TextLv.rectTransform.anchoredPosition.y);
			TextAttrib.text = string.Format("<color=#BA8C58FF>{0}</color> {1}", LanguageMgr.LanguageUI("tip_attr_note"), equipLvUpCfg.hpMaxAdd);
		}

		private void CreateSkills()
		{
			if (!(NpcTipItemPrefab == null))
			{
				GameObject gameObject = Object.Instantiate(NpcTipItemPrefab);
				gameObject.transform.SetParent(PanelSkills, false);
				gameObject.transform.localPosition = Vector3.zero;
			}
		}
	}
}
