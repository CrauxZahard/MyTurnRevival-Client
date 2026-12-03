// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleCardLibraryLayer). All methods ported, incl. the .ctor
// initializer (ZoomPoint = Vector2.zero). SetZoomPoint's float literals (-585.8, 138.9) read from the .so.
using Tools;
using System.Collections.Generic;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.UIMgr;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIBattleCardLibraryLayer : BaseDialogLayer
	{
		public const string CardLibraryItemHandlerParamsKey = "UIBattleCardLibraryLayer.CardLibraryItemHandlerParams";

		public UIBattleCardLibraryGroupItem UIBattleCardLibraryGroupItem;

		public RectTransform ZoomTrans;

		public Vector2 ZoomPoint = Vector2.zero;

		public GameObject TouchToCloseButton;

		private PvpCardView _cardView;

		private bool _isDraging;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				Init();
				InitUI(extras.GetObject<List<List<CardLibraryItemHandlerParam>>>("UIBattleCardLibraryLayer.CardLibraryItemHandlerParams"));
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null)
			{
				myTeam.ClearCardLibraryCache();
			}
			if (_cardView != null)
			{
				_cardView.DoRecycle();
			}
		}

		public void OnTouchToCloseClicked()
		{
			ZoomOutCardView();
			SetTouchToCloseButtonEnabled(false);
		}

		private void Init()
		{
			if (UIBattleCardLibraryGroupItem != null)
			{
				UIBattleCardLibraryGroupItem.Init(OnClicked);
			}
			SetTouchToCloseButtonEnabled(false);
		}

		private void InitUI(List<List<CardLibraryItemHandlerParam>> handlerParamsGroups)
		{
			if (UIBattleCardLibraryGroupItem != null)
			{
				UIBattleCardLibraryGroupItem.Init(handlerParamsGroups);
			}
		}

		private void SetTouchToCloseButtonEnabled(bool enabled = true)
		{
			if (TouchToCloseButton != null && TouchToCloseButton.activeSelf != enabled)
			{
				TouchToCloseButton.SetActive(enabled);
			}
		}

		private void OnPressed(Card card)
		{
			ZoomOutCardView();
			InitCardView(card);
			SetZoomPoint();
		}

		private void OnPressReleased()
		{
			ZoomOutCardView();
		}

		private void OnClicked(Card card)
		{
			OnPressed(card);
			SetTouchToCloseButtonEnabled(true);
		}

		private void ZoomInCardView(Card card)
		{
			InitCardView(card);
			SetZoomPoint();
		}

		private void ZoomOutCardView()
		{
			if (_cardView != null)
			{
				_cardView.DoRecycle();
				_cardView = null;
			}
		}

		private PvpBaseCardView InitCardView(Card card)
		{
			_cardView = AssetBundleManager.Instance.LoadPrefab<PvpCardView>(LoadConfigMgr.GetResourceCode(PvpCardModel.CardPrefabPath));
			if (_cardView != null)
			{
				UITools.AddChildToParent(ZoomTrans, _cardView.transform);
				_cardView.transform.SetAsFirstSibling();
				if (card != null)
				{
					_cardView.InitUI(card);
				}
			}
			return _cardView;
		}

		private void SetZoomPoint()
		{
			Vector2 localPoint = Vector2.zero;
			if (_cardView == null)
			{
				return;
			}
			Vector2 screenPoint;
			if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
			{
				screenPoint = Input.GetTouch(0).position;
			}
			else
			{
				screenPoint = Input.mousePosition;
			}
			RectTransform rectTransform = _cardView.transform as RectTransform;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(ZoomTrans, screenPoint, _uiRootCanvas.worldCamera, out localPoint))
			{
				float x = Mathf.Min(ZoomPoint.x, (ZoomTrans.rect.width + -585.8f) * 0.5f);
				x = (x + 138.9f) * ((localPoint.x < 0f) ? 1f : -1f);
				rectTransform.anchoredPosition3D = new Vector3(x, ZoomPoint.y, 0f);
			}
		}

		private void OnCloseLayer()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UIBattleCardLibraryLayer), true);
		}

		[EventMethod("Team.CardLibraryChangedEvent")]
		private void OnCardLibraryChangedEvent(params object[] param)
		{
			List<List<CardLibraryItemHandlerParam>> handlerParamsGroups = null;
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null)
			{
				myTeam.TryGenerateCardLibraryHandlerParams(out handlerParamsGroups);
				InitUI(handlerParamsGroups);
			}
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}
	}
}
