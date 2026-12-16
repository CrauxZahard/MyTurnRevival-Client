// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardDetailCollectingItem). All methods ported.
using Game.Manager.RedMgr;
using Game.Model;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardDetailCollectingItem : MonoBehaviour
	{
		public const string OnSelectedEvent = "UICardDetailCollectingItem.OnSelectedEvent";

		public CollectingType CollectingType;

		public Image Icon;

		public GameObject InUseObj;

		public GameObject HighlightObj;

		public GameObject LockedObj;

		public RectTransform RedPointTrans;

		private CardDetailModel.CollectingItem _collectingItem;

		public CardDetailModel.CollectingItem Item
		{
			get
			{
				return _collectingItem;
			}
			set
			{
				_collectingItem = value;
				Reset();
				Init();
			}
		}

		public CollectingStatus status
		{
			set
			{
				if (_collectingItem != null)
				{
					_collectingItem.Status = value;
					SetStatus();
				}
			}
		}

		protected virtual void Init()
		{
			if (_collectingItem == null)
			{
				return;
			}
			if (Icon != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(_collectingItem.IconPath);
			}
			SetStatus();
			RefreshRedPoint(IsNew());
		}

		protected virtual void Reset()
		{
			ResetStatus();
			if (HighlightObj != null)
			{
				HighlightObj.SetActive(false);
			}
		}

		protected virtual void SetStatus()
		{
			if (InUseObj != null)
			{
				InUseObj.SetActive(_collectingItem.Status == CollectingStatus.InUse);
			}
			if (CollectingType == CollectingType.Skin)
			{
				// REVIVAL: skins one does not have: gray, with the lock this prefab lacks
				bool locked = _collectingItem.Status == CollectingStatus.Locked;
				Revival.Game.CosmeticLocks.SetGray(Icon, locked);
				if (locked && LockedObj == null)
				{
					LockedObj = Revival.Game.CosmeticLocks.AddLock(transform);
				}
			}
			if (LockedObj != null)
			{
				LockedObj.SetActive(_collectingItem.Status == CollectingStatus.Locked || _collectingItem.Status == CollectingStatus.Hide);
			}
		}

		protected virtual void ResetStatus()
		{
			if (InUseObj != null)
			{
				InUseObj.SetActive(false);
			}
			if (LockedObj != null)
			{
				LockedObj.SetActive(false);
			}
		}

		protected void RefreshRedPoint(bool available)
		{
			if (RedPointTrans != null)
			{
				Singleton<RedPointController>.Ref().CreateRedPoint(RedPointTrans, RedPointType.Img, available ? 1 : 0);
			}
		}

		protected bool IsNew()
		{
			if (CollectingType != CollectingType.Skin)
			{
				return false;
			}
			int heroId = _collectingItem.ID / 10;
			if (Singleton<RedPointModel>.Ref().GetRedPossNumFromID((int)RedPosType.Skin, heroId, _collectingItem.ID) > 0)
			{
				return true;
			}
			return Singleton<RedPointModel>.Ref().GetRedPointNumFromLocal(RedPosType.Skin, heroId, _collectingItem.ID) > 0;
		}

		public virtual void SetHighlight(bool highlight = true)
		{
			if (HighlightObj != null)
			{
				HighlightObj.SetActive(highlight);
			}
		}

		public virtual void OnItemClicked()
		{
			if (_collectingItem == null)
			{
				return;
			}
			switch (_collectingItem.Status)
			{
			case CollectingStatus.InUse:
			case CollectingStatus.Activated:
			case CollectingStatus.Locked:
			case CollectingStatus.Hide:
				UITools.DispatchMessage("UICardDetailCollectingItem.OnSelectedEvent", CollectingType, this);
				RefreshRedPoint(false);
				break;
			}
		}
	}
}
