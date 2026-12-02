// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardSingleView). All methods ported.
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_DrawCard_x1_ItemVFX")]
	public class UIDrawCardSingleView : UIView<UIDrawCardSingleView>
	{
		public const string AwardKey = "Award";

		public const string ExtraAwardKey = "ExtraAward";

		public const string CallBackKey = "CallBack";

		public UIDrawCardBoxItem[] UIDrawCardItems;

		public CollisionListener[] CollisionListeners;

		public GameObject TipsObj;

		public GameObject ExtraAwardObj;

		public Image ExtraAwardIcon;

		public Text ExtraAwardInfo;

		public Transform BottomTrans;

		public Animator OKButtonEffectAnimator;

		public Button OKButton;

		private const string MUSIC_KEY = "DrawMusic";

		private const float SCALE_FROM = 0.5f;

		private const float ALPHA_FADE_TIME = 0.2f;

		protected const int MAX_ITEMS_PER_PAGE = 10;

		protected AwardModel _awardModel;

		protected Item _extraAward;

		protected List<AwardDetail> _cardDetailList;

		protected Action _callback;

		protected int _openCardCount;

		protected bool _onDrawCardFinished;

		protected int _pageCount = 1;

		protected Dictionary<int, List<AwardDetail>> _cardGroupDic;

		protected int _musicAudioId;

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				_awardModel = bundle.GetObject<AwardModel>(AwardKey);
				_extraAward = bundle.GetObject<Item>(ExtraAwardKey);
				_cardDetailList = _awardModel.CreateCardAwardDetailList(true);
				_cardGroupDic = GenerateCardGroup(_cardDetailList);
				_callback = bundle.GetObject<Action>(CallBackKey);
				_pageCount = (_cardDetailList != null) ? ((_cardDetailList.Count + 9) / MAX_ITEMS_PER_PAGE) : 1;
				RandomSort();
			}
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (_cardDetailList != null)
			{
				_cardDetailList.Clear();
				_cardDetailList = null;
			}
			if (_cardGroupDic != null)
			{
				_cardGroupDic.Clear();
				_cardGroupDic = null;
			}
			if (_callback != null)
			{
				_callback();
			}
		}

		protected Dictionary<int, List<AwardDetail>> GenerateCardGroup(List<AwardDetail> cardDetailList)
		{
			if (cardDetailList == null || cardDetailList.Count < 1)
			{
				return null;
			}
			Dictionary<int, List<AwardDetail>> dictionary = new Dictionary<int, List<AwardDetail>>();
			for (int i = 0; i < cardDetailList.Count; i++)
			{
				int itemID = cardDetailList[i].ItemID;
				if (dictionary.ContainsKey(itemID))
				{
					dictionary[itemID].Add(cardDetailList[i]);
					continue;
				}
				List<AwardDetail> list = new List<AwardDetail>();
				list.Add(cardDetailList[i]);
				dictionary.Add(itemID, list);
			}
			return dictionary;
		}

		protected AwardDetail GenerateACard()
		{
			List<AwardDetail> value = null;
			if (_cardGroupDic == null || _cardGroupDic.Count < 1 || _cardDetailList == null || _cardDetailList.Count <= _openCardCount)
			{
				return null;
			}
			AwardDetail awardDetail = _cardDetailList[_openCardCount];
			if (awardDetail == null)
			{
				return null;
			}
			int itemID = awardDetail.ItemID;
			if (!_cardGroupDic.TryGetValue(itemID, out value))
			{
				return awardDetail;
			}
			if (value == null || value.Count <= 0)
			{
				_cardGroupDic.Remove(itemID);
				return awardDetail;
			}
			awardDetail = value[0];
			value.RemoveAt(0);
			return awardDetail;
		}

		protected void RandomSort()
		{
			if (_pageCount < 2)
			{
				_cardDetailList = Utility.RandowSortList(_cardDetailList);
				return;
			}
			List<int> list = new List<int>();
			for (int i = 0; i < _pageCount; i++)
			{
				list.Add(i);
			}
			_cardDetailList = GetRandomAwardDetailList(list);
		}

		private List<AwardDetail> GetRandomAwardDetailList(List<int> pagelist)
		{
			List<int> pages = Utility.RandowSortList(pagelist);
			List<AwardDetail> result = new List<AwardDetail>();
			foreach (int page in pages)
			{
				List<AwardDetail> pageList = new List<AwardDetail>();
				for (int j = 0; j < MAX_ITEMS_PER_PAGE; j++)
				{
					int index = page * MAX_ITEMS_PER_PAGE + j;
					if (index < _cardDetailList.Count)
					{
						pageList.Add(_cardDetailList[index]);
					}
				}
				pageList = Utility.RandowSortList(pageList);
				result.AddRange(pageList);
			}
			return result;
		}

		protected virtual void InitUI()
		{
			ResetUI();
			int count = (_cardDetailList != null) ? _cardDetailList.Count : 0;
			for (int i = 0; i < UIDrawCardItems.Length; i++)
			{
				UIDrawCardItems[i].Init(OnDrawCardEvent, OnDrawCardAnimFinished);
				UIDrawCardItems[i].gameObject.SetActive(i < count);
			}
			SetExtraAward();
			_musicAudioId = FmodComponent.Instance.PlayAudioByKey(MUSIC_KEY);
			AudioMgr.FadeBackgroundMusic();
		}

		protected virtual void ResetUI()
		{
			Array.ForEach(UIDrawCardItems, delegate(UIDrawCardBoxItem item)
			{
				item.Reset();
				item.gameObject.SetActive(false);
			});
			FadeBottomTrans(0f, 0f, ALPHA_FADE_TIME, false, null);
		}

		protected virtual void CheckTips()
		{
			ShowTips(_openCardCount < _cardDetailList.Count);
		}

		protected void DisableCollisionListeners(bool disabled = true)
		{
			Array.ForEach(CollisionListeners, delegate(CollisionListener listener)
			{
				listener.enabled = !disabled;
			});
		}

		protected void ShowTips(bool show = true)
		{
			if (TipsObj != null && TipsObj.activeSelf != show)
			{
				TipsObj.SetActive(show);
			}
		}

		protected void ShowExtraAward(bool show = true)
		{
			if (ExtraAwardObj != null && ExtraAwardObj.activeSelf != show)
			{
				ExtraAwardObj.SetActive(show);
			}
		}

		protected void SetExtraAward()
		{
			if (_extraAward == null)
			{
				return;
			}
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(_extraAward.ItemId);
			if (config != null)
			{
				if (ExtraAwardIcon != null)
				{
					ExtraAwardIcon.sprite = UITools.LoadObject<Sprite>(config.icon2);
				}
				if (ExtraAwardInfo != null)
				{
					ExtraAwardInfo.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_DrawCardLayer_Prefab_15"), config.itemName, _extraAward.ItemNum);
				}
			}
		}

		protected void FadeInBottomComponent()
		{
			FadeBottomTrans(SCALE_FROM, 1f, ALPHA_FADE_TIME, true, OnFadeInComplete);
		}

		protected virtual void OnFadeInComplete()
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

		protected void FadeBottomTrans(float from, float to, float duration = 0.2f, bool animated = true, TweenCallback onComplete = null)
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

		public virtual void OnDrawCardEvent(UIDrawCardBoxItem item)
		{
			AwardDetail awardDetail = GenerateACard();
			if (awardDetail != null)
			{
				item.AwardDetail = awardDetail;
				int itemID = awardDetail.ItemID;
				NewCardActivatingModel.NewCardItem newCardItem = (_awardModel != null) ? _awardModel.FindActivatingItem(itemID) : null;
				if (newCardItem != null)
				{
					Camera.main.depth = -1f;
					DisableCollisionListeners(true);
					AwardController.ShowNewCardActivatingLayer(newCardItem, delegate
					{
						Camera.main.depth = 1f;
						DisableCollisionListeners(false);
						_awardModel.RemoveActivatedItem(itemID);
						item.IsNew = true;
						item.PlayDrawCardAnim(true);
					});
				}
				else
				{
					item.PlayDrawCardAnim(false);
				}
			}
			_openCardCount++;
			CheckTips();
		}

		public void OnCloseClicked()
		{
			FmodComponent.Instance.StopAudio(_musicAudioId, FMOD.Studio.STOP_MODE.IMMEDIATE);
			AudioMgr.UnPauseBackMusicSource();
			gameObject.Destroy(0f);
		}

		public virtual void OnPrepareAnimFinished()
		{
			Array.ForEach(UIDrawCardItems, delegate(UIDrawCardBoxItem item)
			{
				if (item != null && item.gameObject.activeInHierarchy)
				{
					item.OnPrepareAnimFinished();
				}
			});
			CheckTips();
		}

		public virtual void OnDrawCardAnimFinished()
		{
			if (!_onDrawCardFinished && _openCardCount >= ((_cardDetailList != null) ? _cardDetailList.Count : 0))
			{
				_onDrawCardFinished = true;
				FadeInBottomComponent();
			}
		}
	}
}
