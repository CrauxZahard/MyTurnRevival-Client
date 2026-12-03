// Ported from the 2.1 arm64 build (Game.Controller.PvpHistoryCardController). All methods ported. Revival: none needed.
using System.Collections.Generic;
using DG.Tweening;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.Logic;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpHistoryCardController
	{
		private PvpCardModel _cardModel;

		private readonly int MaxHistoryCardCount = 7;

		private readonly float DefaultIconWidth = 71f;

		private GameObject _historyCardPanel;

		public GameObject PanelCardHistoryPreview;

		public bool IsHold;

		private List<Game.Model.PVP.Card> HistoryCardWaitCache = new List<Game.Model.PVP.Card>();

		private bool _executeNext;

		public PvpHistoryCardController()
		{
			_cardModel = Singleton<PvpCardModel>.Ref();
		}

		private void OnDestory()
		{
			HistoryCardWaitCache.Clear();
		}

		public void Init(GameObject historyCardPanel, GameObject panelCardHistoryPreview)
		{
			_historyCardPanel = historyCardPanel;
			PanelCardHistoryPreview = panelCardHistoryPreview;
			HistoryCardWaitCache.Clear();
			_executeNext = false;
		}

		public void SaveHistoryCardInfo(Game.Model.PVP.Card card)
		{
			if (card != null && !(card.CardView == null))
			{
				card.HistoryDesc = card.CardView.SkillDesc();
				card.HistoryPower = card.Power;
			}
		}

		public void AddHistoryCardForWait(BCard bCard, TeamType eType, Game.Model.PVP.Card oldCard = null)
		{
			if (bCard == null || Singleton<PvpInitCardController>.Ref().CheckInitSelectCard() || bCard.Ty == 4 || bCard.Ty == 5)
			{
				return;
			}
			Game.Model.PVP.Card card = PvpCardModel.ParseCardData(bCard, eType);
			if (oldCard != null)
			{
				card.HistoryPower = oldCard.HistoryPower;
				card.HistoryDesc = oldCard.HistoryDesc;
			}
			else
			{
				Game.Model.PVP.Card handCard = _cardModel.GetCard(eType, card.Id);
				Singleton<PvpCardBuffController>.Ref().ResetCardPower(handCard, eType);
				SaveHistoryCardInfo(handCard);
				if (handCard != null)
				{
					card.HistoryPower = handCard.HistoryPower;
					card.HistoryDesc = handCard.HistoryDesc;
				}
			}
			_cardModel.HistoryCardWait.Enqueue(card);
		}

		public void ExecuteHistoryCard()
		{
			if (IsHold || CheckWaitQueue() < 1)
			{
				return;
			}
			if (HistoryCardWaitCache.Count >= 1)
			{
				_executeNext = true;
				return;
			}
			AddToCache();
			RemoveTailHistoryCard();
			MoveLeftHistoryCards(delegate
			{
				MoveDownNewHistoryCards();
			});
		}

		private void AddToCache()
		{
			while (_cardModel.HistoryCardWait.Count > 0)
			{
				HistoryCardWaitCache.Add(_cardModel.HistoryCardWait.Dequeue());
			}
		}

		private int CheckWaitQueue()
		{
			return _cardModel.HistoryCardWait.Count;
		}

		private void RemoveTailHistoryCard()
		{
			int historyCount = _cardModel.HistoryCards.Count;
			if (HistoryCardWaitCache.Count + historyCount <= MaxHistoryCardCount)
			{
				return;
			}
			int removeCount;
			if (HistoryCardWaitCache.Count < MaxHistoryCardCount)
			{
				if (HistoryCardWaitCache.Count + _cardModel.HistoryCards.Count <= MaxHistoryCardCount)
				{
					return;
				}
				removeCount = HistoryCardWaitCache.Count + _cardModel.HistoryCards.Count - MaxHistoryCardCount;
			}
			else
			{
				removeCount = _cardModel.HistoryCards.Count;
			}
			for (int i = 0; i < removeCount; i++)
			{
				if (_cardModel.HistoryCards.Count == 0)
				{
					break;
				}
				Game.Model.PVP.Card card = _cardModel.HistoryCards.Dequeue();
				if (card != null && card.HistoryCardView != null)
				{
					card.HistoryCardView.DestoryCardView();
				}
			}
		}

		private void MoveLeftHistoryCards(TweenCallback action = null)
		{
			int count = _cardModel.HistoryCards.Count;
			if (count == 0)
			{
				if (action != null)
				{
					action();
				}
				return;
			}
			int newCount = Mathf.Clamp(HistoryCardWaitCache.Count, 0, MaxHistoryCardCount);
			int remain = count - 1;
			foreach (Game.Model.PVP.Card card in _cardModel.HistoryCards)
			{
				if (card.HistoryCardView != null)
				{
					RectTransform rect = card.HistoryCardView.gameObject.transform as RectTransform;
					rect.anchoredPosition = new Vector3(rect.anchoredPosition.x, 0f, 0f);
					if (remain != 0)
					{
						MoveAnim(card.HistoryCardView.gameObject, new Vector3(0f - DefaultIconWidth * (float)newCount, 0f, 0f), 0.4f, 0f, null);
					}
					else
					{
						MoveAnim(card.HistoryCardView.gameObject, new Vector3(0f - DefaultIconWidth * (float)newCount, 0f, 0f), 0.4f, 0f, action);
					}
				}
				remain--;
			}
		}

		private void MoveDownNewHistoryCards()
		{
			int count = HistoryCardWaitCache.Count;
			int start = (count > MaxHistoryCardCount) ? (count - MaxHistoryCardCount) : 0;
			int index = Mathf.Clamp(count, 0, MaxHistoryCardCount);
			for (int i = start; i < count; i++)
			{
				Game.Model.PVP.Card card = HistoryCardWaitCache[i];
				_cardModel.HistoryCards.Enqueue(card);
				HistoryCardView view = CreateHistoryCardView(card, _historyCardPanel.transform, new Vector3(0f - DefaultIconWidth * (float)index, 100f, 0f));
				index--;
				if (view != null)
				{
					MoveAnim(view.gameObject, new Vector3(0f, -100f, 0f), 0.3f, 0f, null);
				}
			}
			HistoryCardWaitCache.Clear();
			if (_executeNext)
			{
				ExecuteHistoryCard();
			}
		}

		private HistoryCardView CreateHistoryCardView(Game.Model.PVP.Card card, Transform parent, Vector3 startPos)
		{
			HistoryCardView view = AssetBundleManager.Instance.LoadPrefab<HistoryCardView>(LoadConfigMgr.GetResourceCode(PvpCardModel.HistoryCardPrefabPath));
			GameObject go = view.gameObject;
			go.name = "historyCard_" + card.Id;
			go.transform.SetParent(parent, false);
			go.transform.localPosition = startPos;
			go.transform.localScale = Vector3.one;
			go.transform.localEulerAngles = Vector3.zero;
			card.HistoryCardView = view;
			view.Init(card);
			if (PanelCardHistoryPreview.activeSelf)
			{
				view.SetGrayColor();
			}
			return view;
		}

		private void MoveAnim(GameObject go, Vector2 offset, float time, TweenCallback action = null)
		{
			MoveAnim(go, offset, time, 0f, action);
		}

		private void MoveAnim(GameObject go, Vector2 offset, float time, float delay, TweenCallback action = null)
		{
			if (!(go == null))
			{
				RectTransform rect = go.transform as RectTransform;
				rect.DOLocalMove(rect.anchoredPosition + offset, time).SetEase(Ease.OutQuart).SetDelay(delay)
					.OnComplete(action);
			}
		}

		public void ClearHistoryCardArea()
		{
			foreach (Game.Model.PVP.Card card in Singleton<PvpCardModel>.Ref().HistoryCards)
			{
				card.HistoryCardView?.DestoryCardView();
			}
			if (!(_historyCardPanel != null))
			{
				return;
			}
			Transform panel = _historyCardPanel.transform;
			if (panel.childCount < 1)
			{
				return;
			}
			foreach (Transform item in panel)
			{
				// The original asks the panel itself (not the child) for the component.
				PvpBaseCardView cardView = panel.GetComponent<PvpBaseCardView>();
				if (cardView != null)
				{
					cardView.DestoryCardView(false, 0f);
				}
			}
		}

		public void Clear()
		{
			HistoryCardWaitCache.Clear();
			_executeNext = false;
			IsHold = false;
		}
	}
}
