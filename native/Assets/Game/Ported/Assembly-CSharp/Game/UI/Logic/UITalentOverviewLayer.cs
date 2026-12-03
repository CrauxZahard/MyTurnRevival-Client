// Ported from the 2.1 arm64 build (Game.UI.Logic.UITalentOverviewLayer). All methods ported, incl. the lambdas
// <InitUI>b__29_0/1/2, <OnLockClicked>b__33_0, <>c__DisplayClass32_0 (LoadEffect) and <>c__DisplayClass36_0 (FindIndex).
// GenerateDataSet's switch on _telentUIMode: jump table read from the .so (Lobby/Trial/Peak/Lineup).
using Tools;
using System;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITalentOverviewLayer : UICollectionOverviewLayer
	{
		public const string LockItemCallbackKey = "UICollectionOverviewLayer.LockItemCallback";

		public const string ConsumeItemNumChangedEvent = "UITalentOverviewLayer.ConsumeItemNumChangedEvent";

		public const string TrialModeKey = "UITalentOverviewLayer.TrialMode";

		public const string TelentUIModeKey = "UITalentOverviewLayer.TelentUIMode";

		public const string TelentIDKey = "UITalentOverviewLayer.TelentID";

		public Text TextTitle;

		public Text[] TextUseds;

		public Text TextButtonSet;

		public Text SkillDescription;

		public Image TalentStoneRarityIcon;

		public Text ConsumeTalentStoneNum;

		public GameObject ForgetButton;

		public RectTransform LearnTalentBackgroundEffectTrans;

		public RectTransform LearnTalentCellEffectTrans;

		protected const string LEARN_TALENT_CELL_EFFECT = "UI_Lobby_Hero_LearnTalent_01_Fx";

		protected const string LEARN_TALENT_BACKGROUND_EFFECT = "UI_Lobby_Hero_LearnTalent_02_Fx";

		protected Action<CardDetailModel.CollectingItem> _onLockItemCallback;

		protected bool _trialMode;

		protected int _telentID;

		protected TalentModel.TelentUIType _telentUIMode;

		protected GameObject _learnTalentBackgroundEffect;

		protected GameObject _learnTalentCellEffect;

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Hero_Talent_Layer), true);
		}

		public override void GenerateDataSet()
		{
			if (_baseCard == null)
			{
				return;
			}
			int heroID = _baseCard.id;
			switch (_telentUIMode)
			{
			case TalentModel.TelentUIType.Lobby:
				_collectingItemList = Singleton<TalentModel>.Ref().GetHeroTalents(heroID);
				break;
			case TalentModel.TelentUIType.Trial:
				_collectingItemList = Singleton<TalentModel>.Ref().GetTrialModeHeroTalents(heroID);
				break;
			case TalentModel.TelentUIType.Peak:
				_collectingItemList = Singleton<TalentModel>.Ref().GetTrialModeHeroTalentsWithPeak(heroID, _telentID);
				break;
			case TalentModel.TelentUIType.Lineup:
				_collectingItemList = Singleton<TalentModel>.Ref().GetTrialModeHeroTalentsWithLineup(heroID, _telentID);
				break;
			}
			_collectingItemList.Sort(Sort);
		}

		private void SetTextValue()
		{
			if (_telentUIMode != TalentModel.TelentUIType.Lobby)
			{
				TextTitle.text = LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_22");
				for (int i = 0; i < TextUseds.Length; i++)
				{
					TextUseds[i].text = LanguageMgr.LanguageUI("UI_Lobby_CardDetailInfo_Prefab_25");
				}
				TextButtonSet.text = LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_1");
				return;
			}
			TextTitle.text = LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_10");
			for (int j = 0; j < TextUseds.Length; j++)
			{
				Transform parent = TextUseds[j].transform.parent;
				if (parent != null)
				{
					parent.gameObject.SetActive(false);
				}
			}
			ReplaceButton.gameObject.SetActive(false);
			InUsingObj.gameObject.SetActive(false);
		}

		protected override void SetCollectionButtonState(CollectingStatus status)
		{
			if (UnlockButtonObj != null)
			{
				UnlockButtonObj.SetActive(status == CollectingStatus.Locked);
			}
		}

		protected override void OnSelectedItemEvent(params object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			UICardDetailCollectingItem item = param[1] as UICardDetailCollectingItem;
			if (item != null && item.Item != null)
			{
				CardDetailModel.TalentItem talentItem = item.Item as CardDetailModel.TalentItem;
				if (talentItem != null)
				{
					SkillDescription.text = talentItem.SkillDescription;
				}
				// PORT?: the original calls CanForgetTalent without a null check, so a non-talent item would throw here as well.
				SetForgetButtonEnabled(talentItem.CanForgetTalent(_trialMode));
			}
			base.OnSelectedItemEvent(param);
		}

		public override void OnUsingItemEvent(params object[] param)
		{
			if (param == null || param.Length < 2 || (CollectingType)param[0] != CollectingType.Talent)
			{
				return;
			}
			int talentID = (int)param[2];
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.SetInUsingItemByID(talentID);
			}
			if (_selectedItem != null && _selectedItem.Item != null && _selectedItem.Item.ID == talentID)
			{
				SetCollectionButtonState(CollectingStatus.InUse);
			}
		}

		public override void OnEnter(Intent intent)
		{
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_onLockItemCallback = extras.GetObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.LockItemCallback");
				_trialMode = extras.GetBool("UITalentOverviewLayer.TrialMode");
				_telentUIMode = extras.GetObject<TalentModel.TelentUIType>("UITalentOverviewLayer.TelentUIMode");
				_telentID = extras.GetInt("UITalentOverviewLayer.TelentID");
			}
			base.OnEnter(intent);
		}

		protected override void InitUI()
		{
			CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
			if (heroCard != null)
			{
				Cfg_Item_JsonData itemCfg = Cfg_Item_JsonReader.GetConfig(heroCard.cfg.talentStoneConsume);
				if (itemCfg != null)
				{
					SetUnlockItemIcon(itemCfg.avatarIcon);
					int rarityIndex = Mathf.Max(0, _baseCard.rare - 1);
					TalentStoneRarityIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(Constant.TalentStoneRarityIcon[rarityIndex]));
				}
				if (_collectingItemList.Exists((CardDetailModel.CollectingItem i) => i != null && (i.Status == CollectingStatus.Locked || (i as CardDetailModel.TalentItem).CanForgetTalent(_trialMode))))
				{
					if (_learnTalentBackgroundEffect == null)
					{
						LoadEffect("UI_Lobby_Hero_LearnTalent_02_Fx", LearnTalentBackgroundEffectTrans, delegate(GameObject go)
						{
							if (go != null)
							{
								go.GetComponent<SortingGroup>().sortingOrder = _uiRootCanvas.sortingOrder + 1;
							}
							_learnTalentBackgroundEffect = go;
						});
					}
					if (_learnTalentCellEffect == null)
					{
						LoadEffect("UI_Lobby_Hero_LearnTalent_01_Fx", LearnTalentCellEffectTrans, delegate(GameObject go)
						{
							_learnTalentCellEffect = go;
						});
					}
				}
			}
			base.InitUI();
			SetTextValue();
		}

		private void SetForgetButtonEnabled(bool enabled)
		{
			if (ForgetButton != null && ForgetButton.activeSelf != enabled)
			{
				ForgetButton.SetActive(enabled);
			}
		}

		private void SetTalentConsumeNum(int num)
		{
			if (ConsumeTalentStoneNum != null)
			{
				ConsumeTalentStoneNum.text = num.ToString();
			}
		}

		private static void LoadEffect(string path, RectTransform parent, Action<GameObject> onLoadFinished = null, bool active = false)
		{
			UITutorialTools.LoadEffect(LoadConfigMgr.GetResourceCode(path), delegate(GameObject prefab)
			{
				GameObject go = UITutorialTools.OnLoadFinished(prefab, parent, false);
				if (go != null)
				{
					go.SetActive(active);
				}
				if (onLoadFinished != null)
				{
					onLoadFinished(go);
				}
			});
		}

		public void OnLockClicked()
		{
			if (_selectedItem == null || _selectedItem.Item == null)
			{
				return;
			}
			int heroID = _baseCard != null ? _baseCard.id : 0;
			int consumeNum = Singleton<TalentModel>.Ref().GetLearningPreviousTalentConsumeNum(heroID);
			string msg = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_7"), _selectedItem.Item.Name, consumeNum);
			string okButtonText = LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_3");
			string alertTips = LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_5");
			string desc = string.Empty;
			CardDetailModel.TalentItem talentItem = _selectedItem.Item as CardDetailModel.TalentItem;
			if (talentItem != null)
			{
				DateTime forgetEnd = TimeTools.ConvertToDateTime(talentItem.ForgetEndTime);
				desc = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_6"), forgetEnd.Month, forgetEnd.Day, forgetEnd.Minute);
			}
			UIAlertDialogLayer.Show(msg, okButtonText, delegate
			{
				if (_onLockItemCallback != null)
				{
					_onLockItemCallback(_selectedItem?.Item);
				}
			}, UIAlertActionStyle.OK, "", desc, alertTips, "");
		}

		public override void OnUnlockClicked()
		{
			if (_selectedItem == null || _selectedItem.Item == null)
			{
				return;
			}
			CardDetailModel.TalentItem talentItem = _selectedItem.Item as CardDetailModel.TalentItem;
			if (talentItem == null)
			{
				return;
			}
			int consumeNum = Singleton<TalentModel>.Ref().GetLearningNextTalentConsumeNum(talentItem.HeroID);
			if (Singleton<ItemModel>.Ref().IsEnough(_selectedItem.Item.ActivateItemID, consumeNum))
			{
				UIAlertDialogLayer.Show(string.Format(LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_4"), _selectedItem.Item.Name), "", new Action(base.OnUnlockClicked));
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_Hero_Talent_Prefab_9"));
			}
		}

		[EventMethod("UITalentOverviewLayer.ConsumeItemNumChangedEvent")]
		private void OnConsumeItemNumChangedEvent(params object[] param)
		{
			if (param == null || param.Length == 0)
			{
				return;
			}
			int num = (int)param[0];
			bool enough = (bool)param[1];
			SetTalentConsumeNum(num);
			SetUnlockButtonState(enough);
		}

		[EventMethod("CollectingController.CollectionItemActivetedEvent")]
		private void OnCollectionItemActivetedEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (CollectingType)param[0] != CollectingType.Talent)
			{
				return;
			}
			int talentID = (int)param[1];
			int index = _collectingItemList.FindIndex((CardDetailModel.CollectingItem c) => c.ID == talentID);
			if (index != -1)
			{
				_collectingItemList[index].Status = CollectingStatus.Activated;
			}
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.SetItemCollectingStatus(talentID, CollectingStatus.Activated);
			}
			if (_selectedItem == null || _selectedItem.Item == null || _selectedItem.Item.ID != talentID)
			{
				return;
			}
			SetCollectionButtonState(CollectingStatus.Activated);
			// Restart the learn effects.
			if (_learnTalentBackgroundEffect != null)
			{
				_learnTalentBackgroundEffect.SetActive(false);
				_learnTalentBackgroundEffect.SetActive(true);
			}
			if (_learnTalentCellEffect != null)
			{
				_learnTalentCellEffect.SetActive(false);
				_learnTalentCellEffect.SetActive(true);
			}
			if (LearnTalentCellEffectTrans != null)
			{
				LearnTalentCellEffectTrans.pivot = ((RectTransform)_selectedItem.transform).pivot;
				LearnTalentCellEffectTrans.position = _selectedItem.transform.position;
			}
			CardDetailModel.TalentItem talentItem = _selectedItem.Item as CardDetailModel.TalentItem;
			SetForgetButtonEnabled(talentItem != null && talentItem.CanForgetTalent(_trialMode));
		}

		[EventMethod("CollectingController.CollectionItemRelockedEvent")]
		private void OnCollectionItemRelockedEvent(params object[] param)
		{
			if (param == null || param.Length == 0 || (CollectingType)param[0] != CollectingType.Talent)
			{
				return;
			}
			int heroID = (int)param[1];
			int talentID = (int)param[2];
			bool wasInUse = (bool)param[3];
			if (UICollectingGroupItem != null)
			{
				UICollectingGroupItem.SetItemCollectingStatus(talentID, CollectingStatus.Locked);
				if (wasInUse)
				{
					UICollectingGroupItem.SetItemCollectingStatus(0, CollectingStatus.InUse);
				}
			}
			if (_selectedItem != null && _selectedItem.Item != null && _selectedItem.Item.ID == talentID)
			{
				SetCollectionButtonState(CollectingStatus.Locked);
			}
			SetForgetButtonEnabled(false);
			Singleton<TeamLineupController>.Ref().ResetTeamLineupTalentID(heroID, talentID);
		}
	}
}
