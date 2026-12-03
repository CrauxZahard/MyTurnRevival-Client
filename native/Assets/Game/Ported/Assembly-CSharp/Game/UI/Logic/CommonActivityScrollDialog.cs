// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonActivityScrollDialog). All methods ported, field initializers
// (NoBtnDelta 849x460, IsBtnDelta 849x333) from .ctor.
using System;
using Game.Manager;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonActivityScrollDialog : BaseDialogLayer
	{
		public const string CommonActivityScrollDialogTitle = "CommonActivityScrollDialogTitle";

		public const string CommonActivityScrollDialogBody = "CommonActivityScrollDialogBody";

		public const string CommonActivityShowRule = "CommonActivityShowRule";

		private const string NORMAL_BTN_PATH = "UI_Common_YellowBTN";

		private const string GRAY_BTN_PATH = "UI_Common_GrayBTN";

		public Text TextTitle;

		public Text TextBody;

		public Text ButtonText;

		public Image ImgBtn;

		public GameObject Rule1Btn;

		public GameObject Rule2Btn;

		public GameObject LineObj;

		public RectTransform ScrollViewRect;

		private Action _callbackOk;

		private Vector2 NoBtnDelta = new Vector2(849f, 460f);

		private Vector2 IsBtnDelta = new Vector2(849f, 333f);

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			string value = extras.GetString("buttonText");
			string text = extras.GetString("CommonActivityScrollDialogTitle");
			string text2 = extras.GetString("CommonActivityScrollDialogBody");
			bool showRule = extras.GetBool("CommonActivityShowRule");
			_callbackOk = (Action)extras.GetObject("callbackOK");
			if (!string.IsNullOrEmpty(value))
			{
				ButtonText.text = extras.GetString("buttonText");
			}
			if (!string.IsNullOrEmpty(text))
			{
				TextTitle.text = text;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				TextBody.text = text2;
			}
			SetRuleShow(showRule);
			SetViewSize(showRule);
			SetBtnImage();
		}

		private void SetRuleShow(bool showRule)
		{
			SetGameObjectActive(Rule1Btn, showRule);
			SetGameObjectActive(Rule2Btn, showRule);
			SetGameObjectActive(LineObj, showRule);
			SetGameObjectActive(ImgBtn.gameObject, showRule);
		}

		private void SetViewSize(bool showRule)
		{
			if (ScrollViewRect != null)
			{
				ScrollViewRect.sizeDelta = showRule ? IsBtnDelta : NoBtnDelta;
			}
		}

		private void SetBtnImage()
		{
			LoadSprite(ImgBtn, LoadConfigMgr.GetResourceCode((_callbackOk == null) ? "UI_Common_GrayBTN" : "UI_Common_YellowBTN"));
		}

		private void LoadSprite(Image imgIcon, string path)
		{
			if (imgIcon != null)
			{
				imgIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			}
		}

		private void SetGameObjectActive(GameObject obj, bool show)
		{
			if (obj != null && obj.activeSelf != show)
			{
				obj.SetActive(show);
			}
		}

		public void OnClickOK()
		{
			if (_callbackOk != null)
			{
				LayerManager.CloseLayerJustName(new Intent(LayerType.UI_CommonActivity_Scroll_Dialog_Prefab), true);
				if (_callbackOk != null)
				{
					_callbackOk();
				}
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		public void OnClickRule1()
		{
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI("UI_Shop_AgreementTips01"), LanguageMgr.LanguageUI("UI_Shop_AgreementTips03"), null, "", TextAnchor.UpperLeft);
		}

		public void OnClickRule2()
		{
			UITools.ShowScrollDialog(LanguageMgr.LanguageUI("UI_Shop_AgreementTips02"), LanguageMgr.LanguageUI("UI_Shop_AgreementTips04"), null, "", TextAnchor.UpperLeft);
		}
	}
}
