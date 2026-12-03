// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardZoomer). All methods ported.
using Game.Manager;
using Game.Model;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.UI.Logic
{
	public class UICardZoomer : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		public Transform CardItemTrans;

		private const string CARD_DETAIL_ITEM_PATH = "UI_Common_CardCell_Prefab";

		private UICardDetailCell _commonCardDetail;

		public CardModel.CardDetail cardDetail { get; set; }

		private void OnDestroy()
		{
			if (_commonCardDetail != null)
			{
				Destroy(_commonCardDetail.gameObject);
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				SetDetailActive(false);
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			CreateCardDetail(cardDetail);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			SetDetailActive(false);
		}

		private void SetDetailActive(bool active = true)
		{
			if (_commonCardDetail != null && _commonCardDetail.gameObject.activeSelf != active)
			{
				_commonCardDetail.gameObject.SetActive(active);
			}
		}

		private void CreateCardDetail(CardModel.CardDetail cardDetail)
		{
			if (cardDetail == null)
			{
				return;
			}
			if (_commonCardDetail == null)
			{
				GameObject gameObject = AssetBundleManager.Instance.LoadPrefabNotPool<GameObject>(LoadConfigMgr.GetResourceCode("UI_Common_CardCell_Prefab"));
				if (gameObject != null)
				{
					_commonCardDetail = gameObject.GetComponent<UICardDetailCell>();
					gameObject.transform.SetParent(CardItemTrans, false);
				}
			}
			SetDetailActive(true);
			if (_commonCardDetail != null)
			{
				CardModel.CardDetail current = _commonCardDetail.GetCardDetail();
				if (current == null || current.id != cardDetail.id)
				{
					_commonCardDetail.Init(cardDetail, true, true);
				}
			}
		}
	}
}
