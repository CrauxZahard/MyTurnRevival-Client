// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardCommentItem). All methods ported.
using Game.Manager;
using Game.Model;
using Tools;

namespace Game.UI.Logic
{
	public class UICardCommentItem : UICardCommentItemBase
	{
		public const string FoldStateChangedEvent = "UICardCommentItem.FoldStateChangedEvent";

		public ToggleButton FoldStateToggleButton;

		public ToggleButton SlaveToggleButton;

		private const int SHORT_REVIEW_LENGTH = 27;

		protected override void Awake()
		{
			base.Awake();
			UITools.ReceiveMessage("UICardCommentItem.FoldStateChangedEvent", OnFoldStateChangedEvent);
			UITools.ReceiveMessage("UICardCommentView.MyCommentFoldStateChangedEvent", OnMyCommentFoldStateChangedEvent);
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			UITools.RemoveMessage("UICardCommentItem.FoldStateChangedEvent", OnFoldStateChangedEvent);
			UITools.RemoveMessage("UICardCommentView.MyCommentFoldStateChangedEvent", OnMyCommentFoldStateChangedEvent);
			DoRecycle();
		}

		protected override void SetContentTxt(string content)
		{
			if (string.IsNullOrEmpty(content))
			{
				return;
			}
			int length = System.Math.Min(content.Length, 27);
			string text = content.Substring(0, length);
			if (content.Length >= 28)
			{
				text += LanguageMgr.LanguageUI("common_dots");
			}
			ContentTxt.text = text;
		}

		protected override void Reset()
		{
			base.Reset();
			FoldStateToggleButton.isOn = false;
			SlaveToggleButton.isOn = false;
			SlaveToggleButton.PlayToggleEffect();
		}

		public void OnFoldStateChanged(ToggleButton toggleButton)
		{
			SlaveToggleButton.isOn = toggleButton.isOn;
			SlaveToggleButton.PlayToggleEffect();
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
			UITools.DispatchMessage("UICardCommentItem.FoldStateChangedEvent", toggleButton.isOn, _cardId, _comment);
		}

		private void OnFoldStateChangedEvent(params object[] param)
		{
			if (param == null || param.Length < 3 || !(bool)param[0])
			{
				return;
			}
			int cardId = (int)param[1];
			CardCommentModel.CardCommentItem comment = param[2] as CardCommentModel.CardCommentItem;
			if (_cardId == cardId && comment != null && _comment != null && _comment.CommentId != comment.CommentId && FoldStateToggleButton.isOn)
			{
				FoldStateToggleButton.isOn = false;
				SlaveToggleButton.isOn = false;
				SlaveToggleButton.PlayToggleEffect();
			}
		}

		private void OnMyCommentFoldStateChangedEvent(params object[] param)
		{
			if (param == null || param.Length < 3)
			{
				return;
			}
			bool isOn = (bool)param[0];
			int cardId = (int)param[1];
			CardCommentModel.CardCommentItem comment = param[2] as CardCommentModel.CardCommentItem;
			if (_cardId == cardId && comment != null && _comment != null)
			{
				bool fold = isOn && _comment.CommentId == comment.CommentId;
				if (fold != FoldStateToggleButton.isOn)
				{
					FoldStateToggleButton.isOn = fold;
					SlaveToggleButton.isOn = fold;
					SlaveToggleButton.PlayToggleEffect();
				}
			}
		}
	}
}
