// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyDrawCardsLayer). All methods ported.
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Protocol;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Logic
{
	public class UILobbyDrawCardsLayer : BaseLayer
	{
		private enum FlipDirection
		{
			Left = -1,
			Right = 1
		}

		public Transform TopBarsTrans;

		public UIDrawCardsListView UIDrawCardsListView;

		public UIDrawCardControls UIDrawCardControls;

		public RectTransform ContentTrans;

		public AnimationCurve EaseCurve;

		public GameObject PreviousObj;

		public GameObject NextObj;

		public float FLIP_ANIM_DURATION = 0.8f;

		public float INSERT_ANIM_POS = 0.3f;

		public const string ScrollToCurrencyItemIDKey = "ScrollToCurrencyItemIDKey";

		private const string FLIP_ANIM_ID = "UILobbyDrawCardsLayer.FlipAnimID";

		private const int ResouceAnimEventID_SingleDraw = 28;

		private const int ResouceAnimEventID_MultiDraw = 27;

		private ShopModel _shopModel;

		private float _pageWidth = 1560f;

		private int _pageIndex;

		private UIMainUITopBars _topBars;

		private UIDrawCardView _drawCardView;

		private bool _fadeOut;

		private int _fadeIndex;

		private List<int> _redPointList = new List<int>();

		private bool _allowFlip = true;

		private bool allowFlip
		{
			get
			{
				return _allowFlip;
			}
			set
			{
				_allowFlip = value;
				if (UIDrawCardsListView != null)
				{
					UIDrawCardsListView.LoopListView.ScrollRect.horizontal = value;
					UIDrawCardsListView.EnableSnap = value;
				}
			}
		}

		private void Awake()
		{
			if (_topBars == null)
			{
				_topBars = UILobbyMainUILayer.CreateUITopBars(this, TopBarsTrans, LanguageMgr.LanguageUI("UI_Lobby_Basic_DrawCards_Prefab_1"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss);
			}
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(305);
			return false;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			int drawShopId = (intent.GetExtras() != null) ? intent.GetExtras().GetInt("ScrollToCurrencyItemIDKey") : 0;
			int shopItemIndex = Singleton<ShopModel>.Ref().GetShopItemIndex(drawShopId);
			_shopModel = Singleton<ShopModel>.Ref();
			_shopModel.SortDrawItems();
			StartCoroutine(InitUI(shopItemIndex));
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.DrawCards);
		}

		public override void OnResume()
		{
			base.OnResume();
			Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.DrawCards);
		}

		public override void OnExit()
		{
			base.OnExit();
			if (Singleton<ShopModel>.Ref().Exists(16))
			{
				_redPointList.Remove(16);
			}
			Singleton<RedPointController>.Ref().OnSyncStateRedPosProto(RedPosType.DrawCardShop, _redPointList, 1);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			StopFlip();
			if (_topBars != null)
			{
				_topBars.DoRecycle();
				_topBars = null;
			}
		}

		private IEnumerator InitUI(int index)
		{
			yield return new WaitForEndOfFrame();
			UIDrawCardsListView.Init(true, OnBeginDrag, OnEndDrag, OnSnapNearestChanged);
			if (UIDrawCardsListView != null)
			{
				_pageWidth = UIDrawCardsListView.LoopListView.ViewPortSize;
			}
			SetFlipButtons();
			int pageIndex = Mathf.Clamp(index, 0, _shopModel.Count);
			GotoPageIndex(pageIndex);
			SetControls(pageIndex);
			yield return new WaitForEndOfFrame();
			UIDrawCardsListView.SnapToItem(pageIndex);
			yield return new WaitForEndOfFrame();
			SetItemRedPointState(pageIndex);
		}

		private void GotoPageIndex(int index)
		{
			if (index != 0)
			{
				allowFlip = true;
				_pageIndex = index;
				UIDrawCardsListView.LoopListView.MovePanelToItemIndex(index, 0f);
			}
		}

		private void RefreshUI()
		{
			if (_pageIndex < _shopModel.Count)
			{
				UIDrawCardsListView.Refresh(_pageIndex, false);
			}
			else
			{
				_pageIndex = 0;
				UIDrawCardsListView.Refresh(0, true);
			}
			SetFlipButtons();
			SetControls(_pageIndex);
			SetItemRedPointState(_pageIndex);
		}

		private void AutoNext()
		{
			allowFlip = false;
			_pageIndex++;
			if (_pageIndex >= _shopModel.Count)
			{
				_pageIndex = 0;
			}
			Flip();
		}

		private void StopFlip()
		{
			DOTween.Kill("UILobbyDrawCardsLayer.FlipAnimID");
		}

		private void Flip()
		{
			StopFlip();
			FadeControls(false, true);
			Vector2 endValue = new Vector2(_pageWidth * (float)(-_pageIndex), 0f);
			DOTween.Sequence().Append(DOTween.To(() => ContentTrans.anchoredPosition, delegate(Vector2 x)
			{
				ContentTrans.anchoredPosition = x;
			}, endValue, FLIP_ANIM_DURATION).SetEase(EaseCurve).OnComplete(delegate
			{
				ContentTrans.anchoredPosition = endValue;
				UIDrawCardsListView.SnapToItem(_pageIndex);
				SetFlipButtons();
				allowFlip = true;
				SetItemRedPointState(_pageIndex);
			})).InsertCallback(INSERT_ANIM_POS, delegate
			{
				SetControls(_pageIndex);
				FadeControls(true, true);
			})
				.SetId("UILobbyDrawCardsLayer.FlipAnimID");
		}

		private IEnumerator SnapToItem(int index)
		{
			SetControls(_pageIndex);
			yield return new WaitForEndOfFrame();
			UIDrawCardsListView.SnapToItem(_pageIndex);
			yield return new WaitForEndOfFrame();
			SetItemRedPointState(_pageIndex);
		}

		private void SetPreviousEnabled(bool enabled = true)
		{
			if (PreviousObj != null && PreviousObj.activeSelf != enabled)
			{
				PreviousObj.SetActive(enabled);
			}
		}

		private void SetNextEnabled(bool enabled = true)
		{
			if (NextObj != null && NextObj.activeSelf != enabled)
			{
				NextObj.SetActive(enabled);
			}
		}

		private void SetFlipButtons()
		{
			SetPreviousEnabled(_pageIndex > 0);
			SetNextEnabled(_pageIndex < _shopModel.Count - 1);
		}

		private void SetControls(int index)
		{
			if (!(UIDrawCardControls == null))
			{
				_fadeIndex = index;
				UIDrawCardControls.Init(index);
			}
		}

		private void FadeControls(bool fadeIn = true, bool animated = true)
		{
			if (!(UIDrawCardControls == null))
			{
				UIDrawCardControls.Fade(fadeIn, animated);
			}
		}

		public void OnPreviousClicked()
		{
			if (_allowFlip && _pageIndex >= 1)
			{
				allowFlip = false;
				_pageIndex--;
				SetFlipButtons();
				Flip();
			}
		}

		public void OnNextClicked()
		{
			if (_allowFlip && _pageIndex < _shopModel.Count - 1)
			{
				allowFlip = false;
				_pageIndex++;
				SetFlipButtons();
				Flip();
			}
		}

		private void OnBeginDrag(PointerEventData eventData)
		{
			if (eventData == null || !_allowFlip || !((double)Mathf.Abs(eventData.delta.x) > 0.01))
			{
				return;
			}
			if ((eventData.delta.x < 0f) ? (_pageIndex < _shopModel.Count - 1) : (_pageIndex > 0))
			{
				FadeControls(false, true);
				_fadeOut = true;
			}
		}

		private void OnEndDrag(int nearestItemIndex)
		{
			if (_allowFlip)
			{
				int num = Mathf.Clamp(nearestItemIndex, 0, _shopModel.Count - 1);
				if (_fadeOut || num != _fadeIndex)
				{
					SetControls(num);
					FadeControls(true, true);
					_fadeOut = false;
				}
			}
		}

		private void OnSnapNearestChanged(int index)
		{
			_pageIndex = index;
			allowFlip = true;
			SetFlipButtons();
			SetItemRedPointState(_pageIndex);
		}

		private void SetItemRedPointState(int index)
		{
			if (UIDrawCardsListView == null || UIDrawCardsListView.LoopListView == null)
			{
				return;
			}
			LoopListViewItem shownItemByItemIndex = UIDrawCardsListView.LoopListView.GetShownItemByItemIndex(index);
			if (shownItemByItemIndex != null)
			{
				UILobbyDrawItem component = shownItemByItemIndex.GetComponent<UILobbyDrawItem>();
				if (component != null && component.Item != null && !_redPointList.Contains(component.Item.ID))
				{
					_redPointList.Add(component.Item.ID);
				}
			}
		}

		[EventMethod("ShopController.RefreshEvent", "ShopController.SellOutEvent")]
		private void OnRefreshEvent(params object[] param)
		{
			RefreshUI();
		}

		[EventMethod("ShopController.DrawCardEvent")]
		private void OnDrawCardEvent(params object[] param)
		{
			int num = (int)param[0];
			RepeatedField<AwardResult> repeatedField = param[1] as RepeatedField<AwardResult>;
			if (repeatedField == null || repeatedField.Count < 1)
			{
				return;
			}
			Cfg_DrawShop_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_DrawShop_Json.json") as Cfg_DrawShop_JsonReader).DataInFile.TryGetValue(num, out value);
			if (value != null && value.animate != 0)
			{
				RepeatedField<CAwardMsg> extraAwards = param[2] as RepeatedField<CAwardMsg>;
				Item extraAwardItem = null;
				if (extraAwards != null && extraAwards.Count >= 1)
				{
					CAwardMsg cAwardMsg = extraAwards[0];
					if (cAwardMsg != null && cAwardMsg.OriginAward != null && cAwardMsg.OriginAward.Bagitem != null)
					{
						extraAwardItem = new Item(cAwardMsg.OriginAward.Bagitem.Itemid, cAwardMsg.OriginAward.Bagitem.Itemnum);
					}
				}
				List<AwardResult> list = AwardModel.Filter(repeatedField, ItemType.Hero, ItemType.Equip);
				if (list != null && list.Count > 1)
				{
					if (_drawCardView != null)
					{
						AwardModel awardModel = null;
						AwardController.OnRefreshAward(repeatedField, out awardModel);
						if (awardModel != null)
						{
							_drawCardView.awardModel = awardModel;
						}
					}
					else
					{
						_drawCardView = AwardController.ShowDrawCardsLayer(repeatedField, extraAwardItem, num, true, delegate
						{
							_drawCardView = null;
							OnDrawCardCompleted(27, extraAwards);
						});
					}
				}
				else
				{
					AwardController.ShowSingleDrawCardLayer(repeatedField, extraAwardItem, true, delegate
					{
						OnDrawCardCompleted(28, extraAwards);
					});
				}
			}
			else
			{
				AwardController.ShowDrawCardsLayer(repeatedField, true, true);
			}
		}

		private void OnDrawCardCompleted(int resouceAnimEventID, RepeatedField<CAwardMsg> extraAwards)
		{
			if (extraAwards != null && extraAwards.Count >= 1)
			{
				Singleton<ResourceAnimController>.Ref().AddEventID(resouceAnimEventID, true);
				Singleton<ResourceAnimController>.Ref().Play(extraAwards[0], delegate
				{
					AwardController.RefreshAward(extraAwards);
				});
			}
		}

		[EventMethod("UILobbyDrawItem.InvalidEvent")]
		private void OnInvalidEvent(params object[] param)
		{
			Singleton<ShopModel>.Ref().RemoveAllInvalid();
			RefreshUI();
		}
	}
}
