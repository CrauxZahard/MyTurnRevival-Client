// Ported from the 2.1 arm64 build (Game.Model.MailModel incl. Mail, Attachment, <>c__DisplayClass17_0).
// All methods ported. Revival: none.
using System;
using System.Collections.Generic;
using Game.UI.Logic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using Game.Manager;
using UnityEngine;

namespace Game.Model
{
	public class MailModel : BaseModel
	{
		public enum EnumAttachmentStatus
		{
			NotReceived = 1,
			Received = 2
		}

		public enum EnumMailStatus
		{
			UnRead = 1,
			Read = 2
		}

		[Serializable]
		public class Mail
		{
			public string id;

			public string title;

			public string content;

			public EnumMailStatus status;

			public List<Attachment> attachments;

			public EnumAttachmentStatus attachmentStatus;

			public int createDate;

			public long endDate;

			public bool isExpired;

			public string createDateFormat;

			public string leftDate;

			public bool isNull;

			public void UpdateMailSurvivalDay()
			{
				long serverTime = Singleton<TimeTools>.Ref().GetServerTime();
				long endSec = endDate / 1000;
				long left = endSec - serverTime;
				isExpired = left < 1;
				if (left <= 0)
				{
					leftDate = LanguageMgr.LanguageUI("mail_9");
					return;
				}
				TimeSpan span = TimeTools.ConvertToDateTime(endSec) - TimeTools.ConvertToDateTime(serverTime);
				// PORT?: the two TimeSpan getters (0x1420284 / 0x14202b0) are unnamed in the dump; read as Days / Hours
				int days = span.Days < 0 ? 0 : span.Days;
				int hours = span.Hours < 0 ? 0 : span.Hours;
				leftDate = string.Format(LanguageMgr.LanguageUI("mail_7"), days, hours);
			}

			public bool HaveAttachment()
			{
				if (attachments != null && attachments.Count >= 1)
				{
					return attachmentStatus == EnumAttachmentStatus.NotReceived;
				}
				return false;
			}
		}

		[Serializable]
		public class Attachment
		{
			public int itemID;

			public int itemNum;
		}

		public const int PageItemNum = 5;

		private List<Mail> _mails;

		public UIMailItem CurSelectMailItem;

		public string curSelectMailID;

		public bool IsAutoOpenMail;

		public int MaxMailNum = 50;

		public MailModel()
		{
			MaxMailNum = int.Parse(LoadConfigMgr.GetGlobalConfig("mailMaxNum").value);
			_mails = new List<Mail>();
		}

		public void ClearSelectMailItem()
		{
			if (CurSelectMailItem != null)
			{
				CurSelectMailItem.SetMailReadState();
			}
			CurSelectMailItem = null;
			curSelectMailID = null;
		}

		public void Clear()
		{
			_mails.Clear();
			ClearSelectMailItem();
		}

		public void Add(RepeatedField<Protocol.Mail> pMails)
		{
			ParseInitMails(pMails);
		}

		public Mail AddMail(Mail pMail)
		{
			if (pMail != null)
			{
				_mails.Add(pMail);
			}
			return pMail;
		}

		public Mail RemoveMail(string id)
		{
			Mail mail = Get(id);
			if (mail != null)
			{
				if (_mails.Count < 6)
				{
					// fewer than a page + 1: keep the slot as a placeholder
					mail.isNull = true;
				}
				else
				{
					_mails.Remove(mail);
				}
			}
			return mail;
		}

		public Mail RefreshMail(Mail pMail)
		{
			Mail mail = Get(pMail.id);
			if (mail != null)
			{
				mail.status = pMail.status;
				mail.attachmentStatus = pMail.attachmentStatus;
			}
			return mail;
		}

		public Mail Get(string id)
		{
			return _mails.Find((Mail s) => s.id.Equals(id));
		}

		public List<Mail> GetAll()
		{
			return _mails;
		}

		public List<Mail> GetSortedMails()
		{
			SortMails();
			return _mails;
		}

		public void SortMails()
		{
			if (_mails != null)
			{
				_mails.Sort((Mail a, Mail b) => SortFun(a, b));
			}
		}

		private int SortFun(Mail maila, Mail mailb)
		{
			int num = maila.isNull.CompareTo(mailb.isNull);
			if (num != 0)
			{
				return maila.isNull.CompareTo(mailb.isNull);
			}
			return -maila.createDate.CompareTo(mailb.createDate);
		}

		private int SortFun2(Mail maila, Mail mailb)
		{
			return maila.isNull.CompareTo(mailb.isNull);
		}

		public int GetRedPoint()
		{
			int count = Mathf.Clamp(_mails.Count, 0, MaxMailNum);
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				if (_mails[i].status == EnumMailStatus.UnRead)
				{
					num++;
				}
			}
			return num;
		}

		public void ParseInitMails(RepeatedField<Protocol.Mail> pMails)
		{
			Clear();
			if (pMails == null)
			{
				return;
			}
			foreach (Protocol.Mail pMail in pMails)
			{
				AddMail(ParseMail(pMail));
			}
			if (pMails.Count <= 4)
			{
				// pad the first page with empty placeholder mails
				int num = 5 - pMails.Count;
				for (int i = 1; i <= num; i++)
				{
					AddMail(new Mail
					{
						isNull = true
					});
				}
			}
			SortMails();
		}

		public List<Mail> ParseMails(RepeatedField<Protocol.Mail> pMails)
		{
			if (pMails == null)
			{
				return null;
			}
			List<Mail> list = new List<Mail>();
			foreach (Protocol.Mail pMail in pMails)
			{
				Mail mail = ParseMail(pMail);
				AddMail(mail);
				list.Add(mail);
			}
			SortMails();
			if (_mails.Count >= 6 && _mails[5].isNull)
			{
				// drop trailing placeholders once real mails fill the page
				while (_mails.Count > 5)
				{
					_mails.RemoveAt(_mails.Count - 1);
				}
			}
			return list;
		}

		public Mail ParseMail(Protocol.Mail pMail)
		{
			if (pMail == null)
			{
				return null;
			}
			Mail mail = new Mail();
			mail.id = pMail.MailID;
			mail.title = pMail.Title;
			mail.content = pMail.Content;
			mail.attachments = CreateAttachments(pMail.Attachment);
			mail.attachmentStatus = (EnumAttachmentStatus)pMail.AttachmentStatus;
			mail.status = (EnumMailStatus)pMail.Status;
			mail.createDate = pMail.CreateDate;
			mail.endDate = pMail.EndDate;
			mail.createDateFormat = TimeTools.ConvertToDateTime(pMail.CreateDate).ToString("MM/dd/yyyy  HH:mm");
			return mail;
		}

		private static List<Attachment> CreateAttachments(RepeatedField<BagItem> pBagItems)
		{
			if (pBagItems == null || pBagItems.Count == 0)
			{
				return null;
			}
			List<Attachment> list = new List<Attachment>();
			foreach (BagItem pBagItem in pBagItems)
			{
				Attachment attachment = new Attachment();
				attachment.itemID = pBagItem.Itemid;
				attachment.itemNum = pBagItem.Itemnum;
				list.Add(attachment);
			}
			return list;
		}

		public void UTSetData()
		{
			Clear();
			RepeatedField<Protocol.Mail> repeatedField = new RepeatedField<Protocol.Mail>();
			int num = 1;
			int count = MaxMailNum * 2;
			int createDate = 1537977600;
			for (int i = 0; i < count; i++)
			{
				Protocol.Mail mail = new Protocol.Mail();
				mail.MailID = num.ToString();
				mail.Title = string.Format("TestMail-{0}", num);
				mail.Content = string.Format("TestMailContent-{0}", num);
				mail.Status = 1;
				mail.CreateDate = createDate;
				BagItem bagItem = new BagItem();
				bagItem.Itemid = 120600;
				bagItem.Itemnum = 1;
				mail.Attachment.Add(bagItem);
				bagItem = new BagItem();
				bagItem.Itemid = 120601;
				bagItem.Itemnum = 20;
				mail.Attachment.Add(bagItem);
				mail.Attachment.Add(bagItem);
				mail.Attachment.Add(bagItem);
				mail.Attachment.Add(bagItem);
				mail.AttachmentStatus = 1;
				num++;
				repeatedField.Add(mail);
				createDate += 60;
			}
			ParseInitMails(repeatedField);
		}

		public void UTGetMail()
		{
			RepeatedField<Protocol.Mail> repeatedField = new RepeatedField<Protocol.Mail>();
			int num = 1000;
			for (int i = 0; i != 180; i += 60)
			{
				Protocol.Mail mail = new Protocol.Mail();
				mail.MailID = num.ToString();
				mail.Title = string.Format("AddMail-{0}", num);
				mail.Content = string.Format("TestAddMailContent-{0}", num);
				mail.Status = 1;
				mail.CreateDate = 1538119936 + i;
				BagItem bagItem = new BagItem();
				bagItem.Itemid = 120600;
				bagItem.Itemnum = 1;
				mail.Attachment.Add(bagItem);
				bagItem = new BagItem();
				bagItem.Itemid = 120601;
				bagItem.Itemnum = 20;
				mail.Attachment.Add(bagItem);
				mail.Attachment.Add(bagItem);
				mail.Attachment.Add(bagItem);
				mail.Attachment.Add(bagItem);
				mail.AttachmentStatus = 1;
				num++;
				repeatedField.Add(mail);
			}
			List<Mail> list = ParseMails(repeatedField);
			UITools.DispatchMessage("Rsp1804", list);
		}
	}
}
