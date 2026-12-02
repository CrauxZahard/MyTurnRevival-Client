// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardDetailInfoLayer incl. <>c__DisplayClass17_0). All methods ported.
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Tools;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UICardDetailInfoLayer : UIGeneralTabBarsLayer
	{
		public CardModel.CardItemType CardType;

		public Image Background;

		public Text Name;

		public Image Icon;

		public Text CommentCount;

		public const string SaveInstanceStateEvent = "UICardDetailInfoLayer.SaveInstanceStateEvent";

		private const string CARD_QUERY_KEY = "UICardDetailInfoQueryKey";

		protected CardModel.BaseCard _baseCard;

		protected Bundle _state;

		protected override void Awake()
		{
			base.Awake();
			LoadBackground();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			if (_bundle != null)
			{
				_baseCard = _bundle.GetObject<CardModel.BaseCard>("BaseCardKey");
			}
			Reset();
			Refresh();
		}

		public override void OnExit()
		{
			base.OnExit();
			_baseCard = null;
		}

		protected virtual void Reset()
		{
		}

		protected virtual void Refresh()
		{
			RefreshDetailInfo(CreateCardDetail(_baseCard));
			RequestCardComments();
			SendRedPointStatus(RedPosType.Collection);
		}

		protected override bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(2112);
			return false;
		}

		protected abstract CardModel.CardDetail CreateCardDetail(CardModel.BaseCard baseCard);

		protected abstract void RefreshDetailInfo(CardModel.CardDetail cardDetail);

		protected static CardModel.BaseCard FindNextCard(CardModel.CardItemType cardType, int id, bool forward)
		{
			List<CardModel.BaseCard> list = Singleton<CardModel>.Ref().Query("UICardDetailInfoQueryKey", false, false, new CardModel.CardItemType[1] { cardType });
			if (list == null || list.Count < 1)
			{
				return null;
			}
			int index = list.FindIndex((CardModel.BaseCard c) => c.id == id);
			int next;
			if (forward)
			{
				next = (index + 1 < list.Count) ? (index + 1) : 0;
			}
			else
			{
				next = index - 1;
				if (next < 0)
				{
					next = list.Count - 1;
				}
			}
			CardModel.BaseCard result = list[next];
			Singleton<CardModel>.Ref().ClearQueryResult("UICardDetailInfoQueryKey");
			return result;
		}

		protected void SetName(string name)
		{
			if (Name != null)
			{
				Name.text = name;
			}
		}

		protected virtual void LoadIcon(string path)
		{
			if (Icon != null)
			{
				Icon.sprite = UITools.LoadObject<Sprite>(path);
			}
		}

		private void LoadBackground()
		{
			string resourceCode = LoadConfigMgr.GetResourceCode("SglPic_CardInfo_BgImage");
			if (Background != null)
			{
				Background.sprite = UITools.LoadObject<Sprite>(resourceCode);
			}
		}

		protected void RequestCardComments()
		{
			if (_baseCard != null)
			{
				Singleton<CardController>.Ref().OnReq4005(_baseCard.id, CardCommentType.History, 0);
			}
		}

		public virtual void OnSwitchCard(bool forward)
		{
			CardModel.BaseCard next = FindNextCard(CardType, (_baseCard != null) ? _baseCard.id : 0, forward);
			if (next != null)
			{
				_baseCard = next;
				_bundle.PutObject("BaseCardKey", next);
				OnSelectTabEvent(_curTabIndex);
				Reset();
				Refresh();
			}
		}

		[EventMethod("UICardDetailInfoLayer.SaveInstanceStateEvent")]
		protected void OnSaveInstanceStateEvent(params object[] param)
		{
			if (param == null || param.Length % 2 != 0 || param.Length < 2)
			{
				return;
			}
			for (int i = 0; i < param.Length / 2; i++)
			{
				string key = param[i * 2] as string;
				object value = param[i * 2 + 1];
				if (value != null)
				{
					_bundle.PutObject(key, value);
				}
				else
				{
					_bundle.PutObjects(key, new object[1]);
				}
			}
		}

		[EventMethod("CardController.RefreshCommentListEvent")]
		protected void OnRefreshCommentListEvent(params object[] param)
		{
			if (_baseCard == null)
			{
				return;
			}
			int cardId = (int)param[0];
			CardCommentType searchType = (CardCommentType)param[1];
			if (searchType == CardCommentType.History && _baseCard.id == cardId && CommentCount != null)
			{
				CommentCount.text = Singleton<CardCommentModel>.Ref().Total.ToString();
			}
		}

		protected void SendRedPointStatus(RedPosType redPosType)
		{
			int id = _baseCard.id;
			if (Singleton<RedPointModel>.Ref().GetRedPosDataTypeFromID((int)redPosType, id) != -1 || Singleton<CardModel>.Ref().GetAddNewCard(id) != null)
			{
				Singleton<RedPointController>.Ref().OnSyncStateRedPosProto(redPosType, id, GetItemType());
			}
		}

		protected int GetItemType()
		{
			switch (_baseCard.ty)
			{
			case CardModel.CardItemType.HeroCard:
				return 3;
			case CardModel.CardItemType.EquipCard:
				return 5;
			case CardModel.CardItemType.ItemCard:
				return 6;
			default:
				return -1;
			}
		}
	}
}
