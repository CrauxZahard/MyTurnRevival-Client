// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIWarOrderRewardItem incl. the lambdas). All ported.
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UiParticles;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIWarOrderRewardItem : MonoBehaviour
	{
		public Image BgImg;

		public GameObject HighlightStateObj;

		public Image HighlightImg;

		public GameObject DisabledStateObj;

		public GameObject SmallAwardObj;

		public Image RewardIcon;

		public GameObject SkinAwardObj;

		public MeshRenderer SkinMeshRenderer;

		public Color SkinMeshNormalColor = Color.white;

		public Color SkinMeshDisabledColor = Color.gray;

		public global::UiParticles.UiParticles UIParticles;

		public Color SkinParticleNormalColor = Color.white;

		public Color SkinParticleDisabledColor = Color.gray;

		public Image SkinRewardIcon;

		public Text RewardCountTxt;

		private bool _rewardReceived;

		private int _specType;

		private int _level;

		private ActiveTaskModel.AwardState _awardState = ActiveTaskModel.AwardState.None;

		private ActiveTaskModel.AwardType _awardType;

		private ActiveTaskModel.ActiveLevelReward _activeLevelReward;

		public bool IsRewardReceived
		{
			get
			{
				return _rewardReceived;
			}
			set
			{
				if (_level != 0)
				{
					_rewardReceived = value;
					OnRewardsReceivedEvent();
				}
			}
		}

		public void OnInit(ActiveTaskModel.ActiveLevelReward activeLevelReward, ActiveTaskModel.AwardType awardType, int type = 0)
		{
			Reset();
			_activeLevelReward = activeLevelReward;
			_awardType = awardType;
			_specType = type;
			int num = 0;
			if (awardType == ActiveTaskModel.AwardType.Normal)
			{
				if (activeLevelReward.normalReward != null)
				{
					_level = _activeLevelReward.level;
					num = _activeLevelReward.param1;
				}
			}
			else if (activeLevelReward.forPayReward != null)
			{
				_level = _activeLevelReward.level;
				num = _activeLevelReward.param2;
			}
			SetAwardData(_level, num);
			SetBackgroundImg(type);
		}

		private void Reset()
		{
			_rewardReceived = false;
			_level = 0;
			SkinAwardObj.gameObject.SetActive(false);
			SmallAwardObj.gameObject.SetActive(false);
			RewardCountTxt.text = string.Empty;
			SetRewardsState(ActiveTaskModel.AwardState.None);
		}

		private void OnDestroy()
		{
			_activeLevelReward = null;
		}

		private int GetLevelRewardState(int level)
		{
			// The parameter is unused: the original reads _level.
			return Singleton<ActiveTaskModel>.Ref().GetLevelRewardState(_level, _awardType);
		}

		private void SetBackgroundImg(int type)
		{
			string key = ((type == 1) ? ((_awardType == ActiveTaskModel.AwardType.Normal) ? "UI_Lobby_BattlePass_RewardBG1" : "UI_Lobby_BattlePass_RewardBG") : ((_awardType == ActiveTaskModel.AwardType.Normal) ? "UI_Lobby_BattlePass_NormalBG2" : "UI_Lobby_BattlePass_PassBG2"));
			string resourceCode = LoadConfigMgr.GetResourceCode(key);
			BgImg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(resourceCode);
		}

		private void SetAwardData(int level, int num)
		{
			if (level < 1)
			{
				SetNoneState(RewardIcon);
				return;
			}
			_awardState = (ActiveTaskModel.AwardState)GetLevelRewardState(_level);
			_rewardReceived = _awardState == ActiveTaskModel.AwardState.Received;
			if (_specType != 1)
			{
				SetRewardsState(_awardState);
			}
			SetRewardCount(Mathf.Max(num, 1));
			LoadNormalRewardIcon();
		}

		private void SetRewardsState(ActiveTaskModel.AwardState state)
		{
			HighlightStateObj.SetActive(state == ActiveTaskModel.AwardState.CanReceived);
			DisabledStateObj.SetActive(state == ActiveTaskModel.AwardState.Received);
			SetBigWardAnchPos();
			SetHighlightBg(state);
		}

		private void SetHighlightBg(ActiveTaskModel.AwardState state)
		{
			if (state == ActiveTaskModel.AwardState.CanReceived)
			{
				string key = ((_awardType == ActiveTaskModel.AwardType.Normal) ? "UI_Lobby_BattlePass_NormalBGActive1" : "UI_Lobby_BattlePass_PassBGActive1");
				HighlightImg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(key));
			}
		}

		private void SetBigWardAnchPos()
		{
			if (_awardType == ActiveTaskModel.AwardType.ForPay)
			{
				SetSkinKuang(_activeLevelReward.forPaylevelRewardType);
			}
			else if (_awardType == ActiveTaskModel.AwardType.Normal)
			{
				SetSkinKuang(_activeLevelReward.normallevelRewardType);
			}
		}

		private void SetRewardCount(int rewardCount)
		{
			if ((_awardType == ActiveTaskModel.AwardType.Normal && _activeLevelReward.normallevelRewardType == ActiveTaskModel.LevelRewardType.Small) || (_awardType == ActiveTaskModel.AwardType.ForPay && _activeLevelReward.forPaylevelRewardType == ActiveTaskModel.LevelRewardType.Small))
			{
				SetRewardTxt(rewardCount);
			}
		}

		private void SetRewardTxt(int rewardCount)
		{
			if (RewardCountTxt != null && rewardCount >= 2)
			{
				RewardCountTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_8"), rewardCount);
			}
		}

		private void SetNoneState(Image rewardIcon)
		{
			LoadRewardIcon(rewardIcon, LoadConfigMgr.GetResourceCode("UI_Lobby_BattlePass_Air"));
			SmallAwardObj.gameObject.SetActive(true);
		}

		private void LoadRewardIcon(Image rewardIcon, string iconPath)
		{
			if (!(rewardIcon != null))
			{
				return;
			}
			Sprite sprite = null;
			if (!string.IsNullOrEmpty(iconPath))
			{
				sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(iconPath);
			}
			rewardIcon.sprite = sprite;
			SetAwardIconState(rewardIcon);
			RectTransform component = rewardIcon.GetComponent<RectTransform>();
			Vector2 sizeDelta = component.sizeDelta;
			float x = sizeDelta.x;
			float y = sizeDelta.y;
			Sprite sprite2 = rewardIcon.sprite;
			if (sprite2 != null)
			{
				// PORT?: the two Rect getters are unnamed (0x1df3380 / 0x1df3390); read as width then height (keep width, follow the sprite's aspect).
				y = x * sprite2.rect.height / sprite2.rect.width;
			}
			component.sizeDelta = new Vector2(x, y);
		}

		private void SetAwardIconState(Image img)
		{
			if (_awardState == ActiveTaskModel.AwardState.None && _specType != 1 && _level != 0)
			{
				UIGray.SetUIGray(img);
			}
			else
			{
				UIGray.Recovery(img);
			}
		}

		private void LoadNormalRewardIcon()
		{
			if (_awardType == ActiveTaskModel.AwardType.Normal)
			{
				string iconPath = ((_activeLevelReward.normalReward != null) ? _activeLevelReward.normalReward.awardIcon : string.Empty);
				IsSkinAward(_activeLevelReward.normallevelRewardType, iconPath);
			}
			else
			{
				string iconPath2 = ((_activeLevelReward.forPayReward != null) ? _activeLevelReward.forPayReward.awardIcon : string.Empty);
				IsSkinAward(_activeLevelReward.forPaylevelRewardType, iconPath2);
			}
		}

		private void IsSkinAward(ActiveTaskModel.LevelRewardType rewardType, string iconPath)
		{
			if (rewardType == ActiveTaskModel.LevelRewardType.Small)
			{
				LoadRewardIcon(RewardIcon, iconPath);
				SmallAwardObj.gameObject.SetActive(!string.IsNullOrEmpty(iconPath));
				return;
			}
			LoadRewardIcon(SkinRewardIcon, iconPath);
			SkinAwardObj.gameObject.SetActive(!string.IsNullOrEmpty(iconPath));
			SetSkinKuang(rewardType);
			int levelRewardState = GetLevelRewardState(_level);
			bool normal = (uint)levelRewardState < 2u;
			if (SkinMeshRenderer.materials != null && SkinMeshRenderer.materials.Length != 0)
			{
				SkinMeshRenderer.materials[0].SetColor("_TintColor", normal ? SkinMeshNormalColor : SkinMeshDisabledColor);
			}
			UIParticles.material.SetColor("_TintColor", normal ? SkinParticleNormalColor : SkinParticleDisabledColor);
		}

		private void SetSkinKuang(ActiveTaskModel.LevelRewardType rewardType)
		{
			if (rewardType != ActiveTaskModel.LevelRewardType.Big)
			{
				return;
			}
			RectTransform component = SkinAwardObj.transform.GetComponent<RectTransform>();
			if (component != null)
			{
				if (_specType == 1 || GetLevelRewardState(_level) != 0)
				{
					component.anchoredPosition = new Vector2(0f, 0f);
				}
				else
				{
					component.anchoredPosition = new Vector2(0f, 10f);
				}
			}
		}

		private void OnRewardsReceivedEvent()
		{
			_awardState = (ActiveTaskModel.AwardState)GetLevelRewardState(_level);
			SetRewardsState((_awardState == ActiveTaskModel.AwardState.Received) ? ActiveTaskModel.AwardState.Received : ActiveTaskModel.AwardState.CanReceived);
		}

		public void OnRewardsClicked()
		{
			if (_activeLevelReward == null || _level == 0)
			{
				return;
			}
			if (GetLevelRewardState(_level) != 0)
			{
				OnShowAwardTips();
				return;
			}
			if (Singleton<ActiveTaskModel>.Ref().ExistsAwardItem(_level - 1, _awardType))
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_BattlePass_Tips05"));
				return;
			}
			SetGameObjectTag();
			Cfg_ActiveReward_JsonData cfg = ((_awardType == ActiveTaskModel.AwardType.Normal) ? _activeLevelReward.normalReward : _activeLevelReward.forPayReward);
			if (cfg.choiceAward1 >= 1)
			{
				Singleton<ActiveTaskController>.Ref().OnReq2064(_level, (int)_awardType);
			}
			else
			{
				Cfg_ActiveReward_JsonData cfg2 = ((_awardType == ActiveTaskModel.AwardType.Normal) ? _activeLevelReward.normalReward : _activeLevelReward.forPayReward);
				Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(cfg2.commonAward);
				if (config != null)
				{
					Cfg_Item_JsonData config2 = Cfg_Item_JsonReader.GetConfig(config.itemId1);
					if (config2 == null)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2064(_level, (int)_awardType);
					}
					else
					{
						ItemType itemType = config2.GetItemType();
						if (itemType >= ItemType.BlindBox && itemType <= ItemType.ItemPack)
						{
							Singleton<ActiveTaskController>.Ref().OnReq2065(_level, (int)_awardType);
						}
						else if (itemType == ItemType.Optional)
						{
							SelectOptionalCards(config.itemId1);
						}
						else if (itemType == ItemType.TargetedCard)
						{
							UISelectAwardLayer.ResItemNum = config.itemNum1;
							SelectTargetedCards(config.itemId1, config.itemNum1);
						}
						else
						{
							Singleton<ActiveTaskController>.Ref().OnReq2064(_level, (int)_awardType);
						}
					}
				}
			}
			Singleton<PlayerController>.Ref().OnReq1618(501);
		}

		private void SetGameObjectTag()
		{
			int id = 0;
			if (_awardType == ActiveTaskModel.AwardType.Normal)
			{
				id = _activeLevelReward.normalReward.commonAward;
			}
			if (_awardType == ActiveTaskModel.AwardType.ForPay)
			{
				id = _activeLevelReward.forPayReward.commonAward;
			}
			Cfg_Award_JsonData config = Cfg_Award_JsonReader.GetConfig(id);
			if (config == null)
			{
				return;
			}
			switch (config.itemId1)
			{
			case 120607:
				Singleton<ResourceAnimController>.Ref().AddEventID(21);
				RewardIcon.transform.tag = "resStartAppearance";
				break;
			case 120601:
				Singleton<ResourceAnimController>.Ref().AddEventID(17);
				RewardIcon.transform.tag = "resStartDiamond";
				break;
			case 120600:
				Singleton<ResourceAnimController>.Ref().AddEventID(16);
				RewardIcon.transform.tag = "resStartGold";
				break;
			}
		}

		private void SelectTargetedCards(int itemId, int itemNum)
		{
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemId, itemNum);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(itemId, targetedItems, null, delegate(int id)
				{
					if (id >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2065(_level, (int)_awardType, id, Constant.EnumAnimType.Merge);
					}
				}, "", true, true);
			}
		}

		private void SelectOptionalCards(int itemId)
		{
			RepeatedField<ItemRecord> targetedItems = Singleton<ItemModel>.Ref().GetTargetedItems(itemId, -1);
			if (targetedItems != null && targetedItems.Count >= 1)
			{
				AwardController.ShowSelectAwardLayer(itemId, targetedItems, null, delegate(int id)
				{
					if (id >= 1)
					{
						Singleton<ActiveTaskController>.Ref().OnReq2065(_level, (int)_awardType, id);
					}
				}, "", true, false);
			}
		}

		public void RemoveGameObjectTag()
		{
			RewardIcon.transform.tag = "Untagged";
		}

		public void OnShowAwardTips()
		{
			if (_activeLevelReward == null)
			{
				return;
			}
			Cfg_ActiveReward_JsonData cfg;
			if (_awardType == ActiveTaskModel.AwardType.ForPay)
			{
				if (_activeLevelReward.forPayReward == null)
				{
					return;
				}
				cfg = _activeLevelReward.forPayReward;
			}
			else if (_awardType == ActiveTaskModel.AwardType.Normal)
			{
				if (_activeLevelReward.normalReward == null)
				{
					return;
				}
				cfg = _activeLevelReward.normalReward;
			}
			else
			{
				cfg = _activeLevelReward.forPayReward;
			}
			PopupRewardTips(cfg.awardDesc);
		}

		private void PopupRewardTips(string str)
		{
			RectTransform component = RewardIcon.transform.GetComponent<RectTransform>();
			UITools.ShowAwardTips(str, component.position, FixedTipsPos(component));
		}

		private Vector2 FixedTipsPos(RectTransform rectTrans)
		{
			if (rectTrans == null)
			{
				return Vector2.zero;
			}
			float y;
			if (rectTrans.pivot.y >= 1f)
			{
				y = 0.5f * rectTrans.sizeDelta.y;
			}
			else if (rectTrans.pivot.y > 0f)
			{
				y = 0f;
			}
			else
			{
				y = -0.5f * rectTrans.sizeDelta.y;
			}
			return new Vector2(rectTrans.sizeDelta.x * 0.5f, y);
		}
	}
}
