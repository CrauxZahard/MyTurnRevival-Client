// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMailItem). All methods ported.
using Game.Controller;
using Game.Manager;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMailItem : LoopListViewItem
	{
		public Button BtnMail;

		public Image ImgIcon;

		public Color TitleNormalColor;

		public Color TitleHighlightColor;

		public Text TextTitle;

		public Image AttachmentIcon;

		public Color TimeNormalColor;

		public Color TimeHighlightColor;

		public Text TextCreateDate;

		public Text TextLeftDate;

		public RectTransform PanelMailInfo;

		public GameObject ItemObj;

		public GameObject EmptyObj;

		private const string ICON_MAIL_UNREAD = "UI_Lobby_Mail_List1";

		private const string ICON_MAIL_READ_HIGHLIGHT = "UI_Lobby_Mail_List2";

		private const string ICON_MAIL_READ_NORMAL = "UI_Lobby_Mail_List3";

		private MailModel _mailModel;

		private MailModel.Mail _mail;

		public MailModel.Mail mail
		{
			get
			{
				return _mail;
			}
			set
			{
				_mail = value;
				Reset();
				InitUI();
			}
		}

		private void Awake()
		{
			_mailModel = Singleton<MailModel>.Ref();
			UITools.ReceiveMessage(MailController.ProtRsp1801, OnReadMail);
			UITools.ReceiveMessage("Rsp1802", OnReadGetAttachment);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage(MailController.ProtRsp1801, OnReadMail);
			UITools.RemoveMessage("Rsp1802", OnReadGetAttachment);
		}

		private void InitUI()
		{
			if (_mail != null)
			{
				_mail.UpdateMailSurvivalDay();
				TextTitle.text = _mail.title;
				TextLeftDate.text = _mail.leftDate;
				TextCreateDate.text = _mail.createDateFormat;
				SetEmpty(_mail.isNull);
				RefreshReadState();
			}
		}

		private void Reset()
		{
			SetEmpty(true);
			TextTitle.text = string.Empty;
			TextLeftDate.text = string.Empty;
			TextCreateDate.text = string.Empty;
		}

		private void RefreshReadState()
		{
			ImgIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode((_mail.status == MailModel.EnumMailStatus.Read) ? "UI_Lobby_Mail_List3" : "UI_Lobby_Mail_List1"));
			if (_mailModel.curSelectMailID == _mail.id)
			{
				SetMailHighlight();
			}
			else
			{
				SetMailReadState();
			}
			AttachmentIcon.gameObject.SetActive(_mail.HaveAttachment());
		}

		private void SetMailHighlight()
		{
			if (_mailModel.CurSelectMailItem != null)
			{
				_mailModel.CurSelectMailItem.SetMailReadState();
			}
			_mailModel.CurSelectMailItem = this;
			_mailModel.curSelectMailID = _mail.id;
			ImgIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode("UI_Lobby_Mail_List2"));
			SetMailTextHighlight(true);
		}

		public void SetMailReadState()
		{
			ImgIcon.sprite = UITools.LoadObject<Sprite>(LoadConfigMgr.GetResourceCode((_mail.status == MailModel.EnumMailStatus.Read) ? "UI_Lobby_Mail_List3" : "UI_Lobby_Mail_List1"));
			SetMailTextHighlight(false);
		}

		public void SetMailTextHighlight(bool highlight = true)
		{
			if (highlight)
			{
				TextTitle.color = TitleHighlightColor;
				TextCreateDate.color = TimeHighlightColor;
				TextLeftDate.color = TimeHighlightColor;
			}
			else
			{
				TextTitle.color = TitleNormalColor;
				TextCreateDate.color = TimeNormalColor;
				TextLeftDate.color = TimeNormalColor;
			}
		}

		private void CreateMailInfo(bool empty = false)
		{
			UIMailInfo mailInfo = PanelMailInfo.GetComponentInChildren<UIMailInfo>();
			if (mailInfo == null)
			{
				mailInfo = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_MailInfo_Prefab"), PanelMailInfo, false).GetComponent<UIMailInfo>();
			}
			if (empty)
			{
				mailInfo.InitEmpty();
				return;
			}
			mailInfo.Init(_mail);
			if (_mail.status == MailModel.EnumMailStatus.UnRead)
			{
				Singleton<MailController>.Ref().OnReq1801(_mail.id, null);
			}
		}

		public void SetEmpty(bool empty)
		{
			ItemObj.SetActive(!empty);
			EmptyObj.SetActive(empty);
		}

		public void OnReadMailClicked()
		{
			_mailModel.IsAutoOpenMail = false;
			SetMailHighlight();
			CreateMailInfo(false);
		}

		private void OnReadMail(params object[] param)
		{
			MailModel.Mail readMail = param[0] as MailModel.Mail;
			if (readMail != null && _mail != null && readMail.id.Equals(_mail.id))
			{
				_mail = readMail;
				RefreshReadState();
			}
		}

		private void OnReadGetAttachment(object[] param)
		{
			MailModel.Mail getMail = param[0] as MailModel.Mail;
			if (getMail != null && getMail.id.Equals(_mail.id))
			{
				RefreshReadState();
			}
		}
	}
}
