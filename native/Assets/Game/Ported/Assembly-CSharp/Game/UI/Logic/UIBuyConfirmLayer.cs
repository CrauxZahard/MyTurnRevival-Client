// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBuyConfirmLayer). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBuyConfirmLayer : UIBuyConfirmBaseLayer
	{
		public Image Icon;

		public GameObject RelatedObj;

		public Image RelatedIcon;

		public GameObject SmallBackground;

		public GameObject BigBackground;

		public GameObject SkinStyle;

		public GameObject TrialButton;

		private float _clickTime;

		private Dictionary<ItemType, float> _scaleParams = new Dictionary<ItemType, float>
		{
			{ ItemType.Coin, 1f },
			{ ItemType.CardBack, 0.82f },
			{ ItemType.Emotion, 1f },
			{ ItemType.BlindBox, 0.75f },
			{ ItemType.Monument, 0.8f },
			{ ItemType.Map, 1f }, // REVIVAL
			{ ItemType.FlashCard, 1f },
			{ ItemType.Skin, 0.54f },
			{ ItemType.Avatar, 0.9f },
			{ ItemType.AvatarFrame, 0.4f },
			{ ItemType.ItemPack, 1f }
		};

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_BuyConfirm_Layer), true);
		}

		protected override void InitUI()
		{
			float scale = 0f;
			base.InitUI();
			if (_buyInfoModel == null)
			{
				return;
			}
			ItemType type = _buyInfoModel.Type;
			Icon.sprite = UITools.LoadObject<Sprite>(_buyInfoModel.IconPath);
			Icon.SetNativeSize();
			_scaleParams.TryGetValue(type, out scale);
			Icon.transform.localScale = Vector3.one * scale;
			RelatedObj.SetActive(type == ItemType.FlashCard);
			if (type == ItemType.FlashCard && !string.IsNullOrEmpty(_buyInfoModel.ExtensionField))
			{
				RelatedIcon.sprite = UITools.LoadObject<Sprite>(_buyInfoModel.ExtensionField);
			}
			SmallBackground.SetActive(type == ItemType.Map || type == ItemType.Emotion || type == ItemType.Monument || type == ItemType.Avatar || type == ItemType.AvatarFrame || type == ItemType.BlindBox);
			BigBackground.SetActive(type == ItemType.Skin);
			SkinStyle.SetActive(type == ItemType.Skin);
			TrialButton.SetActive(type == ItemType.Hero || type == ItemType.Skin || type == ItemType.Map); // REVIVAL: maps, too
		}

		public void OnTrialClicked()
		{
			if (_buyInfoModel == null)
			{
				return;
			}
			if (_buyInfoModel.Type == ItemType.Map)
			{
				// REVIVAL: a battle map: one's own team against the training dummies on it (the server takes the map's item id as cfgid)
				if (Time.time - _clickTime > 1f)
				{
					_clickTime = Time.time;
					Singleton<PvpSceneController>.Ref().Req1501(_buyInfoModel.ItemID, 0);
					Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Trial);
				}
				return;
			}
			int skinId = _buyInfoModel.Param;
			if (skinId >= 1)
			{
				Cfg_HeroSkin_JsonData config = Cfg_HeroSkin_JsonReader.GetConfig(skinId);
				int heroId = (config != null) ? config.heroId : 0;
				if (Time.time - _clickTime > 1f)
				{
					_clickTime = Time.time;
					Singleton<PvpSceneController>.Ref().Req1501(heroId, skinId);
					Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.Trial);
				}
			}
		}
	}
}
