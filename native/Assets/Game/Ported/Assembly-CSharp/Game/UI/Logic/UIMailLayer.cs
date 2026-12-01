// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMailLayer). All methods ported (incl. <>c lambda).
using System;
using System.Collections.Generic;
using Game.Controller;
using Game.Manager;
using Tools;
using Game.Model;
using Game.UI.UIMgr;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMailLayer : BaseLayer
	{
		public Image ImgBg;

		public RectTransform TopRoot;

		private UIMainUITopBars UIMainUITopBars;

		public Text TextMailMaxNum;

		public Button BtnReadAll;

		public LoopListView LoopListView;

		public GameObject MailListObj;

		public GameObject EmptyObj;

		private const string MAIL_ITEM = "UI_Mail_Item";

		private const string ImgBgPath = "SglPic_Bg_Universal";

		private MailModel _mailModel;

		private void Awake()
		{
			_mailModel = Singleton<MailModel>.Ref();
			InitUI();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			LoadBackground();
			RefreshMails(true);
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<MailModel>.Ref().IsAutoOpenMail = false;
			_mailModel.ClearSelectMailItem();
			if (UIMainUITopBars != null)
			{
				UIMainUITopBars.DoRecycle();
				UIMainUITopBars = null;
			}
			UITools.DispatchMessage(MailController.MailRedPoint, Array.Empty<object>());
		}

		private void InitUI()
		{
			TextMailMaxNum.text = string.Format(LanguageMgr.LanguageUI("mail_1"), _mailModel.MaxMailNum);
			if (UIMainUITopBars == null)
			{
				UIMainUITopBars = UILobbyMainUILayer.CreateUITopBars(this, TopRoot.transform, LanguageMgr.LanguageUI("mail_8"), (UIMainUITopBars.StateMask)72, OnViewWillDismiss, null, null);
			}
			RefreshUI();
		}

		private bool OnViewWillDismiss()
		{
			Singleton<PlayerController>.Ref().OnReq1618(2004, null);
			return false;
		}

		private void LoadBackground()
		{
			if (ImgBg != null)
			{
				ImgBg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode("SglPic_Bg_Universal"));
			}
		}

		private void RefreshUI()
		{
			bool haveAttachment = Singleton<MailController>.Ref().CheckHaveAttachment();
			BtnReadAll.gameObject.SetActive(haveAttachment);
			TextMailMaxNum.gameObject.SetActive(!haveAttachment);
		}

		private void RefreshMails(bool resetPos = false)
		{
			if (LoopListView != null)
			{
				int totalItemDataCount = GetTotalItemDataCount();
				if (LoopListView.IsListViewInited)
				{
					UITools.RefreshListView(LoopListView, totalItemDataCount, resetPos);
				}
				else
				{
					UITools.InitListView(LoopListView, totalItemDataCount, OnGetItemByIndex);
				}
			}
			List<MailModel.Mail> mails = _mailModel.GetAll();
			SetMaillListActive(mails != null && mails.Exists((MailModel.Mail mail) => !mail.isNull));
			RefreshUI();
		}

		private LoopListViewItem OnGetItemByIndex(LoopListView listView, int index)
		{
			if (index < 0 || index >= GetTotalItemDataCount())
			{
				return null;
			}
			List<MailModel.Mail> sortedMails = _mailModel.GetSortedMails();
			LoopListViewItem item = listView.NewListViewItem("UI_Mail_Item");
			if (item != null)
			{
				UIMailItem mailItem = item as UIMailItem;
				mailItem.mail = sortedMails[index];
				sortedMails[index].UpdateMailSurvivalDay();
			}
			return item;
		}

		private void SetMaillListActive(bool active = true)
		{
			MailListObj.SetActive(active);
			EmptyObj.SetActive(!active);
		}

		private int GetTotalItemDataCount()
		{
			if (_mailModel == null)
			{
				return 0;
			}
			return _mailModel.GetSortedMails().Count;
		}

		[EventMethod("Rsp1802")]
		private void OnGetAttachment(object[] param)
		{
			RefreshUI();
		}

		[EventMethod("Rsp1803")]
		private void OnRemoveMail(object[] param)
		{
			if (param[0] is MailModel.Mail)
			{
				_mailModel.ClearSelectMailItem();
				RefreshMails(false);
			}
		}

		[EventMethod("Rsp1804")]
		private void OnGetMail(params object[] param)
		{
			if (param[0] is List<MailModel.Mail>)
			{
				RefreshMails(true);
			}
		}

		public void OnClickOpenAllMail()
		{
			Singleton<MailModel>.Ref().IsAutoOpenMail = true;
			Singleton<MailController>.Ref().AutoReadAllMail();
		}
	}
}
