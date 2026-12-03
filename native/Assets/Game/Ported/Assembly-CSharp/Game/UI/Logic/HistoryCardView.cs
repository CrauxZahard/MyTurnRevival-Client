// Ported from the 2.1 arm64 build (Game.UI.Logic.HistoryCardView). All methods ported (incl. ctor field initializers).
// Note: as in the original, ResetColor and SetGrayColor both apply grayColor (#BFBFBF); SetLightColor applies white.
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class HistoryCardView : RecycleAsset
	{
		public readonly string IMG_RecordFrame_Blue = "UI_Battle_RecordBorderBlue";

		public readonly string IMG_RecordFrame_Red = "UI_Battle_RecordBorderRed";

		public GameObject BtnHistoryCard;

		public Image ImgFrame;

		public Image ImgSkill;

		private Card _card;

		private PvpBaseCardView _cardView;

		private PvpCardModel _cardModel;

		private PvpHistoryCardController _historyCardController;

		private Color grayColor;

		public override void OnReset()
		{
			base.OnReset();
			ResetColor();
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
		}

		public void DestoryCardView()
		{
			DoRecycle();
		}

		private void Awake()
		{
			_cardModel = Singleton<PvpCardModel>.Ref();
			_historyCardController = Singleton<PvpHistoryCardController>.Ref();
			ColorUtility.TryParseHtmlString("#BFBFBF", out grayColor);
		}

		public void OnBeginLongClickHistoryCard()
		{
			UITools.DispatchMessage("RoleEvent.OnShowCardHistoryMask", true);
			_cardView = CreateCardView(_card);
			ResetPostion();
			SetLightColor();
			_historyCardController.IsHold = true;
		}

		public void OnEndLongClickHistoryCard()
		{
			UITools.DispatchMessage("RoleEvent.OnShowCardHistoryMask", false);
			HideCardView();
			ResetColor();
		}

		public void OnReleaseClickHistoryCard()
		{
			_historyCardController.IsHold = false;
			_historyCardController.ExecuteHistoryCard();
		}

		public void Init(Card card)
		{
			_card = card;
			InitUI();
		}

		private void InitUI()
		{
			if (_card == null)
			{
				return;
			}
			Sprite sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode(_card.IsEnemy ? IMG_RecordFrame_Red : IMG_RecordFrame_Blue));
			if (sprite != null)
			{
				ImgFrame.sprite = sprite;
			}
			if (_card.Cfg != null && !string.IsNullOrEmpty(_card.Cfg.image))
			{
				ImgSkill.sprite = UITools.LoadObject<Sprite>(_card.Cfg.image);
			}
		}

		public void SetGrayColor()
		{
			ImgFrame.color = grayColor;
			ImgSkill.color = grayColor;
		}

		public void SetLightColor()
		{
			ImgFrame.color = Color.white;
			ImgSkill.color = Color.white;
		}

		public void ResetColor()
		{
			ImgFrame.color = grayColor;
			ImgSkill.color = grayColor;
		}

		private void SetQueueCardsColor(bool isGray)
		{
			if (_cardModel.HistoryCards == null)
			{
				return;
			}
			foreach (Card historyCard in _cardModel.HistoryCards)
			{
				if (!(historyCard.HistoryCardView == null))
				{
					if (isGray)
					{
						historyCard.HistoryCardView.SetGrayColor();
					}
					else
					{
						historyCard.HistoryCardView.ResetColor();
					}
				}
			}
		}

		private void ShowCardView()
		{
			_cardView = CreateCardView(_card);
			ResetPostion();
		}

		private void HideCardView()
		{
			GameObject panelCardHistoryPreview = Singleton<PvpHistoryCardController>.Ref().PanelCardHistoryPreview;
			if (panelCardHistoryPreview != null)
			{
				PvpBaseCardView[] componentsInChildren = (panelCardHistoryPreview.transform as RectTransform).GetComponentsInChildren<PvpBaseCardView>();
				if (componentsInChildren != null && componentsInChildren.Length > 0)
				{
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						if (componentsInChildren[i] != null)
						{
							componentsInChildren[i].DestoryCardView(false, 0f);
						}
					}
				}
			}
			_cardView = null;
		}

		private PvpBaseCardView CreateCardView(Card card)
		{
			GameObject panelCardHistoryPreview = Singleton<PvpHistoryCardController>.Ref().PanelCardHistoryPreview;
			PvpCardView pvpCardView = AssetBundleManager.Instance.LoadPrefab<PvpCardView>(LoadConfigMgr.GetResourceCode(PvpCardModel.CardPrefabPath), false);
			GameObject gameObject = pvpCardView.gameObject;
			gameObject.name = "historyCard_" + card.Id;
			gameObject.transform.SetParent(panelCardHistoryPreview.transform);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localEulerAngles = Vector3.zero;
			card.CardView = pvpCardView;
			pvpCardView.Init(card, true);
			return pvpCardView;
		}

		private void ResetPostion()
		{
			Vector2 screenPoint = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? ((Vector2)Input.mousePosition) : Input.GetTouch(0).position);
			RectTransform rectTransform = _cardView.transform as RectTransform;
			Vector2 sizeDelta = rectTransform.sizeDelta;
			Canvas component = LayerManager.GetInstance().GetRootCanvas().GetComponent<Canvas>();
			component.GetComponent<CanvasScaler>();
			Camera worldCamera = component.worldCamera;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(component.transform as RectTransform, screenPoint, worldCamera, out var localPoint))
			{
				rectTransform.anchoredPosition3D = new Vector3(sizeDelta.x * 0.5f + localPoint.x + 50f, localPoint.y + Constant.DesignResolution.y * 0.5f - sizeDelta.y * 0.5f + -50f, 0f);
			}
		}
	}
}
