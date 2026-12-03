// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattlePassRewardItemBase). All methods ported.
// Virtual calls resolved by vtable slot: 4 PopupNormalRewardTips, 5 PopupForPayRewardTips, 8 InitUI, 9 LoadRewardIcon, 10 Reset.
// [Header] strings read from the .so attribute generators.
using Game.Manager;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UIBattlePassRewardItemBase : LoopListViewItem
	{
		public Text LevelTxt;

		[Header("普通(免费)战令")]
		public GameObject FreePassObj;

		public GameObject NormalStateObj_Free;

		public GameObject HighlightStateObj_Free;

		public GameObject DisabledStateObj_Free;

		public Image RewardIcon_Free;

		[Header("黄金战令")]
		public GameObject ForPayPassObj;

		public GameObject NormalStateObj_ForPay;

		public GameObject HighlightStateObj_ForPay;

		public GameObject DisabledStateObj_ForPay;

		public Image RewardIcon_ForPay;

		private ActiveTaskModel.ActiveLevelReward _activeLevelReward;

		private bool _isNormalRewardReceived;

		private bool _isForPayRewardReceived;

		public ActiveTaskModel.ActiveLevelReward activeLevelReward
		{
			get
			{
				return _activeLevelReward;
			}
			set
			{
				_activeLevelReward = value;
				Reset();
				InitUI();
			}
		}

		public bool IsNormalRewardReceived
		{
			get
			{
				return _isNormalRewardReceived;
			}
			set
			{
				if (_isNormalRewardReceived != value)
				{
					_isNormalRewardReceived = value;
					SetNormalRewardsState(1);
				}
			}
		}

		public bool IsForPayRewardReceived
		{
			get
			{
				return _isForPayRewardReceived;
			}
			set
			{
				if (_isForPayRewardReceived != value)
				{
					_isForPayRewardReceived = value;
					SetForPayRewardsState(1);
				}
			}
		}

		protected virtual void PopupNormalRewardTips()
		{
			if (_activeLevelReward != null && _activeLevelReward.normalReward != null)
			{
				RectTransform component = FreePassObj.GetComponent<RectTransform>();
				string awardDesc = _activeLevelReward.normalReward.awardDesc;
				UITools.ShowAwardTips(awardDesc, component.position, FixedTipsPos(component));
			}
		}

		protected virtual void PopupForPayRewardTips()
		{
			if (_activeLevelReward != null && _activeLevelReward.forPayReward != null)
			{
				RectTransform component = ForPayPassObj.GetComponent<RectTransform>();
				string awardDesc = _activeLevelReward.forPayReward.awardDesc;
				UITools.ShowAwardTips(awardDesc, component.position, FixedTipsPos(component));
			}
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

		public virtual void OnNormalRewardsClicked()
		{
			if (_activeLevelReward != null)
			{
				if (GetLevelRewardState(_activeLevelReward.level, ActiveTaskModel.AwardType.Normal) == -1)
				{
					PopupNormalRewardTips();
				}
				else
				{
					Singleton<ActiveTaskController>.Ref().OnReq2064(_activeLevelReward.level, 1, null);
				}
			}
		}

		public virtual void OnForPayRewardsClicked()
		{
			if (_activeLevelReward != null)
			{
				if (GetLevelRewardState(_activeLevelReward.level, ActiveTaskModel.AwardType.ForPay) == -1)
				{
					PopupForPayRewardTips();
				}
				else
				{
					Singleton<ActiveTaskController>.Ref().OnReq2064(_activeLevelReward.level, 2, null);
				}
			}
		}

		protected virtual void InitUI()
		{
			if (_activeLevelReward == null)
			{
				return;
			}
			LevelTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_7"), _activeLevelReward.level.ToString());
			FreePassObj.SetActive(_activeLevelReward.normalReward != null);
			if (_activeLevelReward.normalReward != null)
			{
				int levelRewardState = GetLevelRewardState(_activeLevelReward.level, ActiveTaskModel.AwardType.Normal);
				_isNormalRewardReceived = levelRewardState == 1;
				SetNormalRewardsState(levelRewardState);
				if (!_isNormalRewardReceived)
				{
					LoadNormalRewardIcon();
				}
			}
			ForPayPassObj.SetActive(_activeLevelReward.forPayReward != null);
			if (_activeLevelReward.forPayReward != null)
			{
				int levelRewardState2 = GetLevelRewardState(_activeLevelReward.level, ActiveTaskModel.AwardType.ForPay);
				_isForPayRewardReceived = levelRewardState2 == 1;
				SetForPayRewardsState(levelRewardState2);
				if (!_isForPayRewardReceived)
				{
					LoadForPayRewardIcon();
				}
			}
		}

		protected virtual void LoadRewardIcon(Image rewardIcon, string iconPath)
		{
			if (rewardIcon != null)
			{
				Sprite sprite = null;
				if (!string.IsNullOrEmpty(iconPath))
				{
					sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(iconPath);
				}
				rewardIcon.sprite = sprite;
			}
		}

		// The original ignores 'level' and uses _activeLevelReward.level.
		protected int GetLevelRewardState(int level, ActiveTaskModel.AwardType awardType)
		{
			return Singleton<ActiveTaskModel>.Ref().GetLevelRewardState(_activeLevelReward.level, awardType);
		}

		protected virtual void Reset()
		{
			_isNormalRewardReceived = false;
			_isForPayRewardReceived = false;
			LevelTxt.text = string.Empty;
		}

		protected virtual void OnDestroy()
		{
			_activeLevelReward = null;
		}

		private void OnNormalRewardsReceivedEvent()
		{
			SetNormalRewardsState(1);
		}

		private void OnForPayRewardsReceivedEvent()
		{
			SetForPayRewardsState(1);
		}

		private void SetNormalRewardsState(int state)
		{
			NormalStateObj_Free.SetActive(state != 1);
			HighlightStateObj_Free.SetActive(state == 0);
			DisabledStateObj_Free.SetActive(state == 1);
		}

		private void SetForPayRewardsState(int state)
		{
			NormalStateObj_ForPay.SetActive(state != 1);
			HighlightStateObj_ForPay.SetActive(state == 0);
			DisabledStateObj_ForPay.SetActive(state == 1);
		}

		private void LoadNormalRewardIcon()
		{
			LoadRewardIcon(RewardIcon_Free, (_activeLevelReward != null && _activeLevelReward.normalReward != null) ? _activeLevelReward.normalReward.awardIcon : string.Empty);
		}

		private void LoadForPayRewardIcon()
		{
			LoadRewardIcon(RewardIcon_ForPay, (_activeLevelReward != null && _activeLevelReward.forPayReward != null) ? _activeLevelReward.forPayReward.awardIcon : string.Empty);
		}
	}
}
