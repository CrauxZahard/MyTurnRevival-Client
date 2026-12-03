// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardsLayer, incl. <>c__DisplayClass25_0). All methods ported.
// Revival: none needed.
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIDrawCardsLayer : BaseDialogLayer
	{
		public const string AwardKey = "Award";

		public const string CallBackKey = "CallBack";

		public GridLayoutGroup Grid;

		public UIDrawCardItem[] UIDrawCardItems;

		public GameObject TipsObj;

		public Transform BottomTrans;

		public Animator OKButtonEffectAnimator;

		public Button OKButton;

		private const float SCALE_FROM = 0.5f;

		private const float ALPHA_FADE_TIME = 0.2f;

		private AwardModel _awardModel;

		private List<AwardDetail> _cardDetailList;

		private Action _callback;

		private int _curAnimIndex;

		private int _openCardCount;

		private bool _onDrawCardFinished;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_awardModel = extras.GetObject<AwardModel>(AwardKey);
				_cardDetailList = _awardModel.CreateCardAwardDetailList(false);
				_callback = extras.GetObject<Action>(CallBackKey);
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_cardDetailList != null)
			{
				_cardDetailList.Clear();
				_cardDetailList = null;
			}
		}

		private void InitUI()
		{
			int count = (_cardDetailList != null) ? _cardDetailList.Count : 0;
			for (int i = 0; i < UIDrawCardItems.Length; i++)
			{
				AwardDetail awardDetail = (i < count) ? _cardDetailList[i] : null;
				UIDrawCardItems[i].Init(awardDetail, OnPrepareNextAnim, OnDrawCardEvent, OnDrawCardAnimFinished);
				UIDrawCardItems[i].gameObject.SetActive(i < count);
			}
			ForceRebuildLayoutImmediate();
			ResetUI();
			UIDrawCardItems[0].PlayAnim(UIDrawCardItem.DEFAULT_ANIM_STATE);
			_curAnimIndex++;
		}

		private void ResetUI()
		{
			if (Grid != null)
			{
				Grid.enabled = false;
			}
			for (int i = 0; i < UIDrawCardItems.Length; i++)
			{
				UIDrawCardItems[i].gameObject.SetActive(false);
			}
			FadeBottomTrans(0f, 0f, ALPHA_FADE_TIME, false);
		}

		private void ForceRebuildLayoutImmediate()
		{
			if (Grid != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(Grid.GetComponent<RectTransform>());
			}
		}

		private void ShowTips(bool show = true)
		{
			if (TipsObj != null && TipsObj.activeSelf != show)
			{
				TipsObj.SetActive(show);
			}
		}

		private void FadeInOKButton()
		{
			FadeBottomTrans(SCALE_FROM, 1f, ALPHA_FADE_TIME, true, OnFadeInComplete);
		}

		private void OnFadeInComplete()
		{
			if (OKButton != null)
			{
				OKButton.enabled = true;
			}
			if (OKButtonEffectAnimator != null)
			{
				OKButtonEffectAnimator.enabled = true;
			}
		}

		private void FadeBottomTrans(float from, float to, float duration = 0.2f, bool animated = true, TweenCallback onComplete = null)
		{
			if (!(BottomTrans == null))
			{
				BottomTrans.localScale = new Vector3(from, from, from);
				if (animated)
				{
					BottomTrans.DOScale(new Vector3(to, to, to), duration).OnComplete(onComplete);
				}
				else
				{
					BottomTrans.localScale = new Vector3(to, to, to);
				}
			}
		}

		public void OnDrawCardEvent(UIDrawCardItem item)
		{
			int itemID = (item != null && item.AwardDetail != null) ? item.AwardDetail.ItemID : 0;
			NewCardActivatingModel.NewCardItem newCardItem = (_awardModel != null) ? _awardModel.FindActivatingItem(itemID) : null;
			if (newCardItem != null)
			{
				AwardController.ShowNewCardActivatingLayer(newCardItem, delegate
				{
					_awardModel.RemoveActivatedItem(itemID);
					item.PlayDrawCardAnim(true);
				});
			}
			else
			{
				item.PlayDrawCardAnim(false);
			}
			_openCardCount++;
			ShowTips(_openCardCount < _cardDetailList.Count);
		}

		public void OnCloseClicked()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_DrawCards_Prefab));
			if (_callback != null)
			{
				_callback();
			}
		}

		public void OnPrepareNextAnim()
		{
			if (_cardDetailList != null && _curAnimIndex < _cardDetailList.Count)
			{
				UIDrawCardItem uIDrawCardItem = UIDrawCardItems[_curAnimIndex];
				if (uIDrawCardItem != null)
				{
					uIDrawCardItem.PlayAnim(UIDrawCardItem.DEFAULT_ANIM_STATE);
				}
				_curAnimIndex++;
			}
		}

		public void OnDrawCardAnimFinished()
		{
			if (!_onDrawCardFinished && _openCardCount >= ((_cardDetailList != null) ? _cardDetailList.Count : 0))
			{
				_onDrawCardFinished = true;
				FadeInOKButton();
			}
		}
	}
}
