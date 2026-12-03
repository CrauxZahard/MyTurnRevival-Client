// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupCardItem). All methods ported, incl. the lambda
// <>c__DisplayClass8_0.<OnUpdateItem>b__0 (find the lineup member whose roleUidLast is the card's uid).
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class TeamLineupCardItem : MonoBehaviour
	{
		public RectTransform[] Boxes;

		private Dictionary<int, CommonCardItem> _commonCardItems;

		private int _listItemLength;

		private int _maxBagItemNum;

		private CardModel _cardModel;

		private Vector3 _cardScale = Vector3.one;

		private void Awake()
		{
			List<CardModel.BaseCard> cards = null;
			_cardModel = Singleton<CardModel>.Ref();
			_listItemLength = Boxes.Length;
			_commonCardItems = new Dictionary<int, CommonCardItem>();
			if (_cardModel.QueryResultCards.TryGetValue("TeamLineupMainLayerQuery", out cards))
			{
				_maxBagItemNum = cards.Count;
			}
		}

		private void OnDestroy()
		{
			foreach (KeyValuePair<int, CommonCardItem> pair in _commonCardItems)
			{
				if (pair.Value != null)
				{
					pair.Value.DoRecycle();
				}
			}
			_commonCardItems.Clear();
			Boxes = null;
		}

		public void OnUpdateItem(int index)
		{
			List<CardModel.BaseCard> cards = null;
			if (_cardModel.QueryResultCards.TryGetValue("TeamLineupMainLayerQuery", out cards))
			{
				_maxBagItemNum = cards.Count;
			}
			int length = _listItemLength;
			int start = length * index;
			for (int i = 0; i < length; i++)
			{
				CommonCardItem cardIcon;
				if (!_commonCardItems.TryGetValue(i, out cardIcon))
				{
					cardIcon = Boxes[i].GetComponentInChildren<CommonCardItem>(true);
				}
				int cardIndex = start + i;
				if (cardIndex < _maxBagItemNum)
				{
					if (cardIcon != null && !cardIcon.gameObject.activeSelf)
					{
						cardIcon.gameObject.SetActive(true);
					}
					if (cardIcon == null)
					{
						cardIcon = UxShareManager.CreateShareUI<CommonCardItem>("CommonCardItem", Boxes[i]);
						cardIcon.transform.localScale = _cardScale;
						cardIcon.transform.localPosition = Vector3.zero;
						cardIcon.SetClickAction(OnClick);
						cardIcon.SetLongClickAction(OnLongClick);
						_commonCardItems.Add(i, cardIcon);
					}
					CardModel.BaseCard baseCard = _cardModel.QueryResultCards["TeamLineupMainLayerQuery"][cardIndex];
					if (baseCard.ty != CardModel.CardItemType.HeroCard)
					{
						cardIcon.Init(baseCard.id, -1, -1, -1, -1);
						cardIcon.ShowTaskImg();
					}
					else
					{
						cardIcon.Init(baseCard.uid, -1, -1, -1);
						cardIcon.HideLv(true);
						cardIcon.ShowTaskImg();
						CommonCardItem icon = cardIcon;
						TeamLineupModel.TeamLineupMember member = Singleton<TeamLineupModel>.Ref().GetCurTeamLineup().teamLineupMembers
							.Find((TeamLineupModel.TeamLineupMember s) => s.roleUidLast == icon.GetBaseCard().uid);
						if (member != null)
						{
							cardIcon.SetTalentIcon(member.talentIDLast);
						}
					}
				}
				else if (cardIcon != null && cardIcon.gameObject.activeSelf)
				{
					cardIcon.gameObject.SetActive(false);
				}
			}
		}

		private void OnClick(CommonCardItem commonCardItem)
		{
			Debug.LogFormat("TeamLineup OnClick:{0}", new object[] { commonCardItem.name });
			string msg = string.Empty;
			switch (commonCardItem.GetTy())
			{
			case CardModel.CardItemType.HeroCard:
				if (Singleton<TeamLineupModel>.Ref().DoTeamLineupForHero(commonCardItem.GetHeroUID(), TeamLineupModel.TeamLineupOp.Add))
				{
					break;
				}
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_14"));
				return;
			case CardModel.CardItemType.EquipCard:
				if (Singleton<TeamLineupModel>.Ref().DoTeamLineupForEquip(commonCardItem.GetID(), TeamLineupModel.TeamLineupOp.Add))
				{
					break;
				}
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_15"));
				return;
			case CardModel.CardItemType.ItemCard:
				if (Singleton<TeamLineupModel>.Ref().DoTeamLineupForItem(commonCardItem.GetID(), TeamLineupModel.TeamLineupOp.Add))
				{
					break;
				}
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("ui_lobby_teamlineup_16"));
				return;
			default:
				ToastManage.MakeUIText(msg);
				return;
			}
			UITools.DispatchMessage("TeamLineupModel.OnQueryAllCardItem", new object[] { commonCardItem });
		}

		private void OnLongClick(CommonCardItem commonCardItem)
		{
			Debug.LogFormat("OnLongClick:{0}", new object[] { commonCardItem.name });
			Singleton<CardController>.Ref().ShowCardDetailInfoLayer(commonCardItem.GetBaseCard());
		}
	}
}
