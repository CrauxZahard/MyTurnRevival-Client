// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardView). All methods ported.
using System;
using System.Collections;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_DrawCard_x10_ItemVFX")]
	public class UIDrawCardView : UIDrawCardSingleView
	{
		public const string ShopIDKey = "ShopID";

		public GameObject ProgressObj;

		public Text ProgressTxt;

		public GameObject DrawFinishedLayoutObj;

		public Text OnceAgainButtonTxt;

		public GameObject ContinueObj;

		public UIPlayLayerSound UISound;

		public Animator DrawCardAnimator;

		public Animator[] Animators;

		public Button[] Buttons;

		public Animator[] ButtonEffectAnimators;

		public float AutoModelInterval = 0.3f;

		private const string CRIT_NUM_CONFIG_FIELD = "cardPoolCriticalNum";

		private int _shopId;

		private int _pageIndex;

		private int _rareCritCount;

		private bool _autoMode;

		public AwardModel awardModel
		{
			set
			{
				_awardModel = value;
				_cardDetailList = value.CreateCardAwardDetailList(true);
				_cardGroupDic = GenerateCardGroup(_cardDetailList);
				_openCardCount = 0;
				_pageIndex = 0;
				_pageCount = (_cardDetailList != null) ? ((_cardDetailList.Count + 9) / 10) : 1;
				_autoMode = false;
				RandomSort();
				Restart();
			}
		}

		protected override void Awake()
		{
			base.Awake();
			int.TryParse(LoadConfigMgr.GetGlobalConfig("cardPoolCriticalNum").value, out _rareCritCount);
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			// PORT?: with a null bundle the original stores the (zeroed) argument register, i.e. 0.
			_shopId = (bundle != null) ? bundle.GetInt("ShopID") : 0;
		}

		private void Restart()
		{
			int startIndex = 0;
			int length = 0;
			Reset();
			_autoMode = !GenerateCurPageData(out startIndex, out length);
			UpdateUI(startIndex, length);
		}

		protected override void InitUI()
		{
			int startIndex = 0;
			int length = 0;
			base.InitUI();
			_autoMode = !GenerateCurPageData(out startIndex, out length);
		}

		protected override void ResetUI()
		{
			base.ResetUI();
			ShowTips(false);
			SetProgress(false);
			if (DrawFinishedLayoutObj != null)
			{
				DrawFinishedLayoutObj.SetActive(false);
			}
			if (ContinueObj != null)
			{
				ContinueObj.SetActive(false);
			}
		}

		protected override void CheckTips()
		{
			ShowTips(!_autoMode && _pageIndex < _pageCount && _openCardCount < _cardDetailList.Count);
		}

		protected override void OnFadeInComplete()
		{
			base.OnFadeInComplete();
			if (Buttons != null)
			{
				Array.ForEach(Buttons, (Button button) =>
				{
					button.enabled = true;
				});
			}
			if (ButtonEffectAnimators != null)
			{
				Array.ForEach(ButtonEffectAnimators, (Animator animator) =>
				{
					animator.enabled = true;
				});
			}
		}

		private void UpdateUI(int startIndex, int length)
		{
			ResetUI();
			for (int i = 0; i < UIDrawCardItems.Length; i++)
			{
				UIDrawCardItems[i].gameObject.SetActive(i < length);
			}
		}

		private void Reset()
		{
			if (UISound != null)
			{
				UISound.PlaySound(UISound.OpenLayerSoundKey);
			}
			if (DrawCardAnimator != null)
			{
				DrawCardAnimator.enabled = true;
				DrawCardAnimator.SetTrigger("Reset");
			}
			if (Animators != null)
			{
				Array.ForEach(Animators, (Animator animator) =>
				{
					AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
					animator.enabled = true;
					animator.Play(currentAnimatorStateInfo.fullPathHash, -1, 0f);
				});
			}
		}

		private void SetProgress(bool active = true)
		{
			if (ProgressObj != null)
			{
				ProgressObj.SetActive(active);
			}
			if (ProgressTxt != null)
			{
				ProgressTxt.text = active ? string.Format(LanguageMgr.LanguageUI("UI_Lobby_Shop_DrawCards_Prefab_2"), _pageIndex + 1, _pageCount) : string.Empty;
			}
		}

		private bool GenerateCurPageData(out int startIndex, out int length)
		{
			startIndex = _pageIndex * 10;
			if (_cardDetailList == null || _cardDetailList.Count < 1)
			{
				length = 0;
				return false;
			}
			length = Mathf.Min(10, _cardDetailList.Count - startIndex);
			for (int i = 0; i < length; i++)
			{
				AwardDetail awardDetail = _cardDetailList[startIndex + i];
				if (_awardModel.ExistsActivatingItem(awardDetail.ItemID) || awardDetail.CardDetail.num >= _rareCritCount)
				{
					return true;
				}
			}
			return false;
		}

		private void SetDrawState()
		{
			_onDrawCardFinished = false;
			Array.ForEach(UIDrawCardItems, (UIDrawCardBoxItem item) =>
			{
				if (item != null && item.gameObject.activeInHierarchy)
				{
					item.Interactive = !_autoMode;
				}
			});
			if (_autoMode)
			{
				StopCoroutine("AutoDrawCards");
				StartCoroutine("AutoDrawCards");
			}
		}

		private IEnumerator AutoDrawCards()
		{
			do
			{
				OnDrawCardEvent(UIDrawCardItems[_openCardCount % 10]);
				yield return new WaitForSeconds(AutoModelInterval);
			}
			while (_openCardCount % 10 != 0);
		}

		public override void OnDrawCardEvent(UIDrawCardBoxItem item)
		{
			base.OnDrawCardEvent(item);
			if (_openCardCount % 10 == 0)
			{
				_pageIndex++;
			}
		}

		public void OnContinueButtonClicked()
		{
			Restart();
		}

		public void OnOnceAgainButtonClicked()
		{
		}

		public override void OnPrepareAnimFinished()
		{
			base.OnPrepareAnimFinished();
			SetProgress(_pageCount > 1);
			SetDrawState();
		}

		public override void OnDrawCardAnimFinished()
		{
			if (_onDrawCardFinished)
			{
				return;
			}
			bool flag = _pageIndex >= _pageCount;
			bool flag2 = false;
			if (!flag)
			{
				if (_openCardCount % 10 == 0)
				{
					flag2 = true;
					if (ContinueObj != null)
					{
						ContinueObj.SetActive(true);
					}
				}
			}
			else
			{
				if (DrawFinishedLayoutObj != null)
				{
					DrawFinishedLayoutObj.SetActive(true);
				}
				if (OnceAgainButtonTxt != null)
				{
					OnceAgainButtonTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Shop_DrawCards_Prefab_4"), _pageCount);
				}
			}
			if (flag2 || flag)
			{
				_onDrawCardFinished = true;
				FadeInBottomComponent();
			}
		}
	}
}
