// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardCommentDetailView). All methods ported.
using Game.Controller;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardCommentDetailView : UICardCommentItemBase
	{
		public Text CardStarTips;

		public Text CardStars;

		public Text EditTimeTxt;

		public GameObject ContentEditButton;

		public GameObject DeleteButton;

		public GameObject EditButton;

		protected override void InitUI()
		{
			base.InitUI();
			if (_comment != null)
			{
				SetCardStarTips();
				CardStars.text = _comment.Star.ToString();
				SetTimeText(EditTimeTxt, _comment.EditTime, LanguageMgr.LanguageUI("UI_Lobby_InfoContent_Prefab_15"));
				int commentId = _comment.CommentId;
				int userId = Singleton<PlayerModel>.Ref().AccountInfo.userId;
				ContentEditButton.SetActive(commentId == userId);
				DeleteButton.SetActive(commentId == userId);
				EditButton.SetActive(commentId == userId);
			}
		}

		protected override void Awake()
		{
			base.Awake();
			UITools.ReceiveMessage("CardController.MyCommentChangedEvent", OnCardCommmentContentChanged);
			UITools.ReceiveMessage("CardController.CardCommmentContentChanged", OnCardCommmentContentChanged);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			UITools.RemoveMessage("CardController.MyCommentChangedEvent", OnCardCommmentContentChanged);
			UITools.RemoveMessage("CardController.CardCommmentContentChanged", OnCardCommmentContentChanged);
		}

		protected override void SetContentTxt(string content)
		{
			ContentTxt.text = content;
		}

		protected override void Reset()
		{
			base.Reset();
			CardStarTips.text = string.Empty;
			CardStars.text = "0";
			EditTimeTxt.text = string.Empty;
			ContentEditButton.SetActive(false);
			DeleteButton.SetActive(false);
			EditButton.SetActive(false);
		}

		private void SetCardStarTips()
		{
			string cardName = Singleton<CardModel>.Ref().GetCardName(_cardId);
			CardStarTips.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_InfoContent_Prefab_16"), cardName);
		}

		public void OnEditMyCommentClicked()
		{
			if (_comment == null)
			{
				return;
			}
			if (Singleton<TimeTools>.Ref().IsCurMonth(_comment.PublishTime))
			{
				UICardCommentView.ShowPostCardCommentLayer(_cardId, (_comment != null) ? _comment.Comment : string.Empty);
			}
			else
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Lobby_InfoContent_Prefab_26"));
			}
		}

		public void OnDeleteMyCommentClicked()
		{
			UITools.ShowConfirm(LanguageMgr.LanguageUI("system_1"), LanguageMgr.LanguageUI("UI_Lobby_InfoContent_Prefab_24"), LanguageMgr.LanguageUI("system_11"), delegate
			{
				Singleton<CardController>.Ref().OnReq4002(_cardId);
			}, null, null, "");
		}

		private void OnCardCommmentContentChanged(params object[] param)
		{
			if (param == null || param.Length < 2)
			{
				return;
			}
			int cardId = (int)param[0];
			if (param[1] is CardCommentModel.CardCommentItem comment && _cardId == cardId && _comment != null && _comment.CommentId == comment.CommentId)
			{
				_comment.Comment = comment.Comment;
				_comment.EditTime = comment.EditTime;
				SetContentTxt(comment.Comment);
			}
		}
	}
}
