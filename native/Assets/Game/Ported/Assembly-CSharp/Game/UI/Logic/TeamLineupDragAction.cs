// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupDragAction). All methods ported, incl. the lambdas
// <DropGameObject>b__30_0/1/2 and the closures <>c__DisplayClass31_0 (ExchangeEmptyGameObject), 34_0 / 35_0 (DoHeroCard),
// 36_0 (DoEquipCard) and 37_0 (DoItemCard). Start is empty in the original. Update: platforms 8 (IPhonePlayer) and
// 11 (Android) use the touch path, everything else the mouse path.
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class TeamLineupDragAction : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, ICancelHandler
	{
		public TeamLineupModel.TeamLineupTy TeamLineupType;

		public RectTransform[] TranOtherDrags;

		public Image ImgRoot;

		public RectTransform TranDrag;

		public RectTransform TranDragParent;

		public RectTransform TranRoot;

		private CommonCardBase _commonCardSimple;

		private RectTransform _commonCardItemTran;

		private bool _canDrag;

		private TeamLineupModel _teamLineupModel;

		private readonly float[] _screenSize = new float[2]
		{
			Screen.width,
			Screen.height
		};

		private void Awake()
		{
			_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			_teamLineupModel.IsDraging = false;
		}

		private void OnDestroy()
		{
			_teamLineupModel.IsDraging = false;
			TranOtherDrags = null;
		}

		private void Start()
		{
		}

		private void Update()
		{
			if (_teamLineupModel.IsDraging && _canDrag)
			{
				if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				{
					DoPhoneUpdate();
				}
				else
				{
					DoWindowUpdate();
				}
			}
		}

		private void DoWindowUpdate()
		{
			if (Input.GetMouseButtonUp(0) && _commonCardItemTran != null)
			{
				ResetGameObject();
				EndDragFinish();
			}
		}

		private void DoPhoneUpdate()
		{
			Touch[] touches = Input.touches;
			for (int i = 0; i < touches.Length; i++)
			{
				if (Input.touchCount >= 1)
				{
					Touch touch = Input.GetTouch(0);
					if (touch.phase == TouchPhase.Ended && _commonCardItemTran != null)
					{
						ResetGameObject();
						EndDragFinish();
					}
				}
			}
		}

		public void EnableTouch(bool enable)
		{
			ImgRoot.raycastTarget = enable;
		}

		private TeamLineupModel.TeamLineup GetTeamLineupData()
		{
			if (TeamLineupType == TeamLineupModel.TeamLineupTy.Peak)
			{
				return _teamLineupModel.GetPeakTeamLineup();
			}
			return _teamLineupModel.GetCurTeamLineup();
		}

		private void DragingStatusBegin()
		{
			_teamLineupModel.IsDraging = true;
		}

		private void DragingStatusEnd()
		{
			_teamLineupModel.IsDraging = false;
		}

		private void EndDragFinish()
		{
			ImgRoot.raycastTarget = true;
			if (_commonCardSimple != null)
			{
				_commonCardSimple.EnableTouch(true);
			}
			_teamLineupModel.IsDraging = false;
			_canDrag = false;
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (_teamLineupModel.IsDraging)
			{
				return;
			}
			_teamLineupModel.IsDraging = true;
			Init();
			if (_canDrag)
			{
				ImgRoot.raycastTarget = false;
				_commonCardSimple.EnableTouch(false);
				_commonCardItemTran.SetParent(TranDragParent, false);
				AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (!_canDrag)
			{
				return;
			}
			if (CheckDragOutScreen(eventData))
			{
				ResetGameObject();
				_canDrag = false;
				return;
			}
			Vector2 localPoint;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(TranDragParent, eventData.position, eventData.enterEventCamera, out localPoint))
			{
				_commonCardItemTran.localPosition = localPoint;
			}
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (_canDrag && !DoDropAction(eventData))
			{
				CommonCardBase dragEndObj = GetDragEndObj(eventData);
				if (!(dragEndObj == null))
				{
					if (_commonCardSimple.GetBaseCard().id == dragEndObj.GetBaseCard().id)
					{
						ResetGameObject();
					}
					else if (ExchangeGameObject(dragEndObj))
					{
						ExchangeTeamLineupData(_commonCardSimple, dragEndObj);
						AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
					}
					else
					{
						ResetGameObject();
					}
				}
			}
			EndDragFinish();
		}

		public void OnCancel(BaseEventData eventData)
		{
			if (_canDrag)
			{
				ResetGameObject();
			}
		}

		private void Init()
		{
			_commonCardSimple = TranDrag.GetComponentInChildren<CommonCardBase>();
			_canDrag = _commonCardSimple != null;
			if (_canDrag)
			{
				_commonCardItemTran = _commonCardSimple.GetComponent<RectTransform>();
			}
		}

		private void ResetGameObject()
		{
			if (_commonCardItemTran != null)
			{
				_commonCardItemTran.SetParent(TranDrag);
				_commonCardItemTran.localPosition = Vector3.zero;
			}
		}

		private CommonCardBase GetDragEndObj(PointerEventData eventData)
		{
			GameObject pointerEnter = eventData.pointerEnter;
			if (pointerEnter == null)
			{
				return null;
			}
			CommonCardBase commonCardBase = pointerEnter.name.StartsWith("box")
				? pointerEnter.GetComponentInChildren<CommonCardBase>()
				: pointerEnter.GetComponentInParent<CommonCardBase>();
			if (commonCardBase == null)
			{
				for (int i = 0; i < TranOtherDrags.Length; i++)
				{
					if (TranOtherDrags[i].name == pointerEnter.name)
					{
						ExchangeEmptyGameObject(pointerEnter);
						return null;
					}
				}
			}
			else if (commonCardBase.GetBaseCard().ty == _commonCardSimple.GetBaseCard().ty)
			{
				return commonCardBase;
			}
			ResetGameObject();
			return null;
		}

		private bool DoDropAction(PointerEventData eventData)
		{
			GameObject pointerEnter = eventData.pointerEnter;
			if (pointerEnter == null)
			{
				return false;
			}
			if ("Viewport" == pointerEnter.name)
			{
				DropGameObject();
				return true;
			}
			CommonCardBase commonCardBase = pointerEnter.GetComponentInParent<CommonCardBase>();
			if (commonCardBase != null && (commonCardBase.gameObject.transform.parent as RectTransform).name.StartsWith("Box"))
			{
				DropGameObject();
				return true;
			}
			return false;
		}

		private void DropGameObject()
		{
			TeamLineupModel.TeamLineup teamLineupData = GetTeamLineupData();
			switch (_commonCardSimple.GetBaseCard().ty)
			{
			case CardModel.CardItemType.HeroCard:
			{
				int index = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.roleUid == _commonCardSimple.GetBaseCard().uid);
				teamLineupData.teamLineupMembers[index].roleUid = "";
				teamLineupData.teamLineupMembers[index].talentID = 0;
				break;
			}
			case CardModel.CardItemType.EquipCard:
			{
				int index = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.equipID == _commonCardSimple.GetBaseCard().id);
				teamLineupData.teamLineupMembers[index].equipID = 0;
				break;
			}
			case CardModel.CardItemType.ItemCard:
			{
				int index = teamLineupData.itemIDs.FindIndex((int s) => _commonCardSimple.GetBaseCard().id == s);
				teamLineupData.itemIDs[index] = 0;
				break;
			}
			}
			_commonCardSimple.DoRecycle();
			UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup");
		}

		private void ExchangeEmptyGameObject(GameObject dropObj)
		{
			string name = dropObj.name;
			int toIndex = int.Parse(name.Substring(name.Length - 1));
			TeamLineupDragAction dragAction = dropObj.GetComponent<TeamLineupDragAction>();
			_commonCardItemTran.SetParent(dragAction.TranDrag, false);
			_commonCardItemTran.localPosition = Vector3.zero;
			TeamLineupModel.TeamLineup teamLineupData = GetTeamLineupData();
			CardModel.BaseCard baseCard = _commonCardSimple.GetBaseCard();
			toIndex--;
			switch (baseCard.ty)
			{
			case CardModel.CardItemType.HeroCard:
			{
				int fromIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.roleUid == baseCard.uid);
				teamLineupData.teamLineupMembers[toIndex].roleUid = teamLineupData.teamLineupMembers[fromIndex].roleUid;
				teamLineupData.teamLineupMembers[toIndex].talentID = teamLineupData.teamLineupMembers[fromIndex].talentID;
				teamLineupData.teamLineupMembers[fromIndex].roleUid = null;
				break;
			}
			case CardModel.CardItemType.EquipCard:
			{
				int fromIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.equipID == baseCard.id);
				teamLineupData.teamLineupMembers[toIndex].equipID = teamLineupData.teamLineupMembers[fromIndex].equipID;
				teamLineupData.teamLineupMembers[fromIndex].equipID = 0;
				break;
			}
			case CardModel.CardItemType.ItemCard:
			{
				int fromIndex = teamLineupData.itemIDs.FindIndex((int s) => baseCard.id == s);
				teamLineupData.itemIDs[toIndex] = teamLineupData.itemIDs[fromIndex];
				teamLineupData.itemIDs[fromIndex] = 0;
				break;
			}
			}
			UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineupCardColor");
		}

		private bool ExchangeGameObject(CommonCardBase dropCommonCardItem)
		{
			RectTransform parent = dropCommonCardItem.gameObject.transform.parent as RectTransform;
			if (parent.name.StartsWith("PanelDragParent"))
			{
				Debug.LogWarningFormat("can not exchange gameobject from PanelDragParent");
				return false;
			}
			dropCommonCardItem.gameObject.transform.SetParent(TranDrag);
			dropCommonCardItem.gameObject.transform.localPosition = Vector3.zero;
			_commonCardItemTran.SetParent(parent);
			_commonCardItemTran.localPosition = Vector3.zero;
			return true;
		}

		private void ExchangeTeamLineupData(CommonCardBase curCommonCardItem, CommonCardBase dropCommonCardItem)
		{
			GetTeamLineupData();
			switch (curCommonCardItem.GetBaseCard().ty)
			{
			case CardModel.CardItemType.HeroCard:
			{
				CardModel.BaseCard baseCard = curCommonCardItem.GetBaseCard();
				if (TeamLineupType == TeamLineupModel.TeamLineupTy.Peak)
				{
					DoHeroCard(baseCard.id, dropCommonCardItem.GetBaseCard().id, dropCommonCardItem.GetBaseCard().uid);
				}
				else
				{
					DoHeroCard(baseCard.uid, dropCommonCardItem.GetBaseCard().uid);
				}
				break;
			}
			case CardModel.CardItemType.EquipCard:
				DoEquipCard(curCommonCardItem.GetBaseCard().id, dropCommonCardItem.GetBaseCard().id);
				break;
			case CardModel.CardItemType.ItemCard:
				DoItemCard(curCommonCardItem.GetBaseCard().id, dropCommonCardItem.GetBaseCard().id);
				break;
			}
			UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineupCardColor");
		}

		private void DoHeroCard(string fromUID, string toUID)
		{
			TeamLineupModel.TeamLineup teamLineupData = GetTeamLineupData();
			int fromIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.roleUid == fromUID);
			int toIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.roleUid == toUID);
			TeamLineupModel.TeamLineupMember fromMember = teamLineupData.teamLineupMembers[fromIndex];
			if (toIndex != -1)
			{
				string roleUid = fromMember.roleUid;
				teamLineupData.teamLineupMembers[fromIndex].roleUid = teamLineupData.teamLineupMembers[toIndex].roleUid;
				teamLineupData.teamLineupMembers[toIndex].roleUid = roleUid;
				int talentID = teamLineupData.teamLineupMembers[fromIndex].talentID;
				teamLineupData.teamLineupMembers[fromIndex].talentID = teamLineupData.teamLineupMembers[toIndex].talentID;
				teamLineupData.teamLineupMembers[toIndex].talentID = talentID;
				string roleUidLast = teamLineupData.teamLineupMembers[fromIndex].roleUidLast;
				teamLineupData.teamLineupMembers[fromIndex].roleUidLast = teamLineupData.teamLineupMembers[toIndex].roleUidLast;
				teamLineupData.teamLineupMembers[toIndex].roleUidLast = roleUidLast;
				int talentIDLast = teamLineupData.teamLineupMembers[fromIndex].talentIDLast;
				teamLineupData.teamLineupMembers[fromIndex].talentIDLast = teamLineupData.teamLineupMembers[toIndex].talentIDLast;
				teamLineupData.teamLineupMembers[toIndex].talentIDLast = talentIDLast;
			}
			else
			{
				fromMember.roleUid = toUID;
				UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup");
			}
		}

		private void DoHeroCard(int fromID, int toID, string toUID)
		{
			TeamLineupModel.TeamLineup teamLineupData = GetTeamLineupData();
			int fromIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.roleID == fromID);
			int toIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.roleID == toID);
			TeamLineupModel.TeamLineupMember fromMember = teamLineupData.teamLineupMembers[fromIndex];
			if (toIndex != -1)
			{
				string roleUid = fromMember.roleUid;
				teamLineupData.teamLineupMembers[fromIndex].roleUid = teamLineupData.teamLineupMembers[toIndex].roleUid;
				teamLineupData.teamLineupMembers[toIndex].roleUid = roleUid;
				int roleID = teamLineupData.teamLineupMembers[fromIndex].roleID;
				teamLineupData.teamLineupMembers[fromIndex].roleID = teamLineupData.teamLineupMembers[toIndex].roleID;
				teamLineupData.teamLineupMembers[toIndex].roleID = roleID;
				int talentID = teamLineupData.teamLineupMembers[fromIndex].talentID;
				teamLineupData.teamLineupMembers[fromIndex].talentID = teamLineupData.teamLineupMembers[toIndex].talentID;
				teamLineupData.teamLineupMembers[toIndex].talentID = talentID;
			}
			else
			{
				fromMember.roleUid = toUID;
				teamLineupData.teamLineupMembers[fromIndex].roleID = toID;
				UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup");
			}
		}

		private void DoEquipCard(int fromID, int toID)
		{
			TeamLineupModel.TeamLineup teamLineupData = GetTeamLineupData();
			int fromIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.equipID == fromID);
			int toIndex = teamLineupData.teamLineupMembers.FindIndex((TeamLineupModel.TeamLineupMember s) => s.equipID == toID);
			TeamLineupModel.TeamLineupMember fromMember = teamLineupData.teamLineupMembers[fromIndex];
			if (toIndex != -1)
			{
				int equipID = fromMember.equipID;
				teamLineupData.teamLineupMembers[fromIndex].equipID = teamLineupData.teamLineupMembers[toIndex].equipID;
				teamLineupData.teamLineupMembers[toIndex].equipID = equipID;
			}
			else
			{
				fromMember.equipID = toID;
				UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup");
			}
		}

		private void DoItemCard(int fromID, int toID)
		{
			TeamLineupModel.TeamLineup teamLineupData = GetTeamLineupData();
			int fromIndex = teamLineupData.itemIDs.FindIndex((int s) => fromID == s);
			int toIndex = teamLineupData.itemIDs.FindIndex((int s) => toID == s);
			if (toIndex != -1)
			{
				int fromItem = teamLineupData.itemIDs[fromIndex];
				teamLineupData.itemIDs[fromIndex] = teamLineupData.itemIDs[toIndex];
				teamLineupData.itemIDs[toIndex] = fromItem;
			}
			else
			{
				teamLineupData.itemIDs[fromIndex] = toID;
				UITools.DispatchMessage("TeamLineupModel.OnRefreshTeamLineup");
			}
		}

		private bool CheckDragOutScreen(PointerEventData eventData)
		{
			Vector2 position = eventData.position;
			if (position.x < 0f || position.y < 0f || position.x > _screenSize[0] || position.y > _screenSize[1])
			{
				return true;
			}
			return false;
		}
	}
}
