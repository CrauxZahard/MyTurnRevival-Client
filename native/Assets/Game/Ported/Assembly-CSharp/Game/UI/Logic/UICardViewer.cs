// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardViewer). All methods ported.
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UICardViewer : MonoBehaviour
	{
		public const string CardZoomInEvent = "UICardViewer.CardZoomInEvent";

		public Transform CardItemTrans;

		private const string CARD_DETAIL_ITEM_PATH = "UI_Common_CardCell_Prefab";

		private UICardDetailCell _commonCardDetail;

		public CardModel.CardDetail cardDetail { get; set; }

		private void Awake()
		{
			UITools.ReceiveMessage("UICardViewer.CardZoomInEvent", OnCardZoomInEvent);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("UICardViewer.CardZoomInEvent", OnCardZoomInEvent);
			if (_commonCardDetail != null)
			{
				Destroy(_commonCardDetail.gameObject);
			}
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
				GameObject go = AssetBundleManager.Instance.LoadPrefabNotPool<GameObject>(LoadConfigMgr.GetResourceCode("UI_Common_CardCell_Prefab"));
				if (go != null)
				{
					_commonCardDetail = go.GetComponent<UICardDetailCell>();
					go.transform.SetParent(CardItemTrans, false);
				}
			}
			SetDetailActive(true);
			if (_commonCardDetail != null)
			{
				_commonCardDetail.Init(cardDetail, true, true);
			}
		}

		public void OnItemClicked()
		{
			CreateCardDetail(cardDetail);
			UITools.DispatchMessage("UICardViewer.CardZoomInEvent", true);
		}

		protected void OnCardZoomInEvent(params object[] param)
		{
			if (param != null && param.Length != 0 && (bool)param[0])
			{
				return;
			}
			SetDetailActive(false);
		}
	}
}
