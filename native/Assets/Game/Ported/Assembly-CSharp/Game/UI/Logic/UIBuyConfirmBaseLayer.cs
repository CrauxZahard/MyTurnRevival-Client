// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBuyConfirmBaseLayer). All methods ported.
using System;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UIBuyConfirmBaseLayer : BaseDialogLayer
	{
		public const string BuyInfoModelKey = "BuyInfoModel";

		public const string OnBuyCallBackKey = "OnBuyCallBack";

		public Text Name;

		public Text SubTitle;

		public GameObject SpliteLineObj;

		public RectTransform DescriptionLayout;

		public Text Description;

		public Image ConsumeIcon;

		public Text ConsumeNum;

		protected BuyInfoModel _buyInfoModel;

		private Action _buyCallback;

		private CommonHeroVoice _heroVoice;

		protected virtual void Awake()
		{
			_heroVoice = UxShareManager.CreateShareUI<CommonHeroVoice>("HeroVoice", transform);
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_buyInfoModel = extras.GetObject<BuyInfoModel>(BuyInfoModelKey);
				_buyCallback = extras.GetObject<Action>(OnBuyCallBackKey);
			}
			InitUI();
		}

		public abstract void OnClose();

		protected virtual void InitUI()
		{
			if (_buyInfoModel == null)
			{
				return;
			}
			Name.text = _buyInfoModel.Name;
			SubTitle.text = string.IsNullOrEmpty(_buyInfoModel.SubTitle) ? string.Empty : _buyInfoModel.SubTitle;
			bool noDescription = string.IsNullOrEmpty(_buyInfoModel.Description);
			DescriptionLayout.gameObject.SetActive(!noDescription);
			if (!noDescription)
			{
				float offset = 0f;
				if (string.IsNullOrEmpty(_buyInfoModel.SubTitle))
				{
					offset = SubTitle.rectTransform.rect.height * 0.5f;
				}
				Vector2 anchoredPosition = DescriptionLayout.anchoredPosition;
				DescriptionLayout.anchoredPosition = new Vector2(anchoredPosition.x, offset + anchoredPosition.y);
				Vector2 sizeDelta = DescriptionLayout.sizeDelta;
				DescriptionLayout.sizeDelta = new Vector2(sizeDelta.x, offset + sizeDelta.y);
				Description.text = _buyInfoModel.Description;
			}
			SpliteLineObj.SetActive(!noDescription && !string.IsNullOrEmpty(_buyInfoModel.SubTitle));
			if (!string.IsNullOrEmpty(_buyInfoModel.ConsumeIconPath))
			{
				ConsumeIcon.sprite = UITools.LoadObject<Sprite>(_buyInfoModel.ConsumeIconPath);
			}
			ConsumeNum.text = _buyInfoModel.ConsumeNum + "";
			PlayerHeroVoice();
		}

		private void PlayerHeroVoice()
		{
			VoiceModel.ConditionType voiceCondition = GetVoiceCondition();
			if (_heroVoice != null)
			{
				_heroVoice.PlayHeroVoice(-1, voiceCondition);
			}
		}

		private VoiceModel.ConditionType GetVoiceCondition()
		{
			if (_buyInfoModel == null)
			{
				return VoiceModel.ConditionType.Condtn_5005;
			}
			switch (_buyInfoModel.Type)
			{
			case Game.Config.ItemType.Equip:
				return VoiceModel.ConditionType.Condtn_5001;
			case Game.Config.ItemType.TargetedCard:
				return VoiceModel.ConditionType.Condtn_5002;
			case Game.Config.ItemType.ItemPack:
				return VoiceModel.ConditionType.Condtn_5003;
			case Game.Config.ItemType.Skin:
				return VoiceModel.ConditionType.Condtn_5004;
			default:
				return VoiceModel.ConditionType.Condtn_5005;
			}
		}

		public void OnBuyClicked()
		{
			if (_buyCallback != null)
			{
				_buyCallback();
			}
			OnClose();
		}
	}
}
