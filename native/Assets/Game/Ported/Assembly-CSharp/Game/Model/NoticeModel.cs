// Ported from the 2.1 arm64 build (Game.Model.NoticeModel incl. Notice, LocalNoticeEntity, <>c, <>c__DisplayClass14_0).
// All methods ported. Revival: none.
using System;
using System.Collections.Generic;
using Game.Manager;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model
{
	public class NoticeModel : BaseModel
	{
		public enum NoticeTypeEnum
		{
			Notice = 1,
			Events = 2,
			Special = 3
		}

		public enum NoticeStatus
		{
			Off = 0,
			On = 1
		}

		public class Notice
		{
			public int id;

			public NoticeTypeEnum ty;

			public string title;

			public string content;

			public long startDate;

			public long endDate;

			public string image;

			public NoticeStatus status;

			public int read;
		}

		[Serializable]
		public class LocalNoticeEntity
		{
			[Serializable]
			public class LocalNoticeInfo
			{
				public string title;

				public int ty;
			}

			public List<LocalNoticeInfo> localNoticeEntitys = new List<LocalNoticeInfo>();
		}

		public const string NoticeClickEvent = "NoticeClickEvent";

		public const string NoticeRedPoint = "NoticeModel.NoticeRedPoint";

		public bool FristShow = true;

		private string version = "";

		private string channel = "-1";

		private string language = "";

		public LocalNoticeEntity localNoticeEntity;

		public int noticeRedPointNum;

		public static string LocalNoticeEntityFile = Application.persistentDataPath + "/LocalNoticeEntity.dat";

		public List<Notice> notices = new List<Notice>();

		public List<ActivityUserData> ActivityUserDatas = new List<ActivityUserData>();

		public NoticeModel()
		{
			version = AppInfo.BundleVersion + "_" + AppInfo.SvnVersion;
		}

		public Notice Get(int id)
		{
			return notices.Find((Notice n) => n.id == id);
		}

		public void Clear()
		{
			FristShow = true;
		}

		public string CreateGetNoticeReq()
		{
			channel = Singleton<LoginModel>.Ref().channel;
			language = Singleton<LanguageMgr>.Ref().GetLanguage().ToString();
			int svrId = PlayerPrefs.GetInt("ServerID", -1);
			return new CreateJson().Begin().Join("svrId", svrId).Join("version", version)
				.Join("channel", channel)
				.Join("language", language)
				.End()
				.ToString();
		}

		public void ParseNotice(string data)
		{
			int ty = 0;
			MojoUnity.JsonValue json = MojoUnity.Json.Parse(data);
			if (json == null)
			{
				return;
			}
			notices.Clear();
			List<MojoUnity.JsonValue> array = json.AsArray();
			if (array == null)
			{
				return;
			}
			int id = 0;
			foreach (MojoUnity.JsonValue item in array)
			{
				Notice notice = new Notice();
				notice.id = id;
				string tyStr = item.AsObjectGetString("ty");
				if (tyStr != null)
				{
					int.TryParse(tyStr, out ty);
					notice.ty = (NoticeTypeEnum)ty;
				}
				notice.title = item.AsObjectGetString("title");
				notice.content = item.AsObjectGetString("content");
				long.TryParse(item.AsObjectGetString("startDate"), out notice.startDate);
				long.TryParse(item.AsObjectGetString("endDate"), out notice.endDate);
				notice.image = item.AsObjectGetString("image");
				notices.Add(notice);
				id++;
			}
			SetFristOnStatus();
		}

		public void SortNotice()
		{
			notices.Sort(delegate(Notice a, Notice b)
			{
				int result = a.ty.CompareTo(b.ty);
				if (result == 0)
				{
					result = b.startDate.CompareTo(a.startDate);
					if (result == 0)
					{
						result = a.endDate.CompareTo(b.endDate);
					}
				}
				return result;
			});
		}

		private void SetFristOnStatus()
		{
			if (notices.Count >= 1)
			{
				notices[0].status = NoticeStatus.On;
			}
		}

		public void UITest()
		{
			notices.Clear();
			// PORT?: the enum array comes from a <PrivateImplementationDetails> initializer whose bytes were not read; assumed 1,2,3
			NoticeTypeEnum[] types = new NoticeTypeEnum[3]
			{
				NoticeTypeEnum.Notice,
				NoticeTypeEnum.Events,
				NoticeTypeEnum.Special
			};
			long[] endDates = new long[2] { 100L, 10L };
			string[] images = new string[3] { "https://img04.sogoucdn.com/app/a/100520076/a5ec7bf55c2e54146b92abf35e1b7503", "http://gx.people.com.cn/NMediaFile/2019/0928/LOCAL201909282038000212512448742.jpg", "http://n.sinaimg.cn/default/1_img/upload/3933d981/749/w930h619/20190927/913e-ifffqup1868917.jpg" };
			for (int i = 0; i < 10; i++)
			{
				Notice notice = new Notice();
				notice.id = i;
				notice.ty = types[i % types.Length];
				notice.title = string.Format("Test-{0}", i);
				notice.startDate = 100L;
				notice.endDate = endDates[i % endDates.Length];
				notice.image = images[i % images.Length];
				notice.content = string.Format("test 32132132132131- {0} \n  NoticeTypeEnum:{1}, img:{2}", i, notice.ty, notice.image) + " \n       <a href=" + notice.image + "> ShowImage </a>";
				notices.Add(notice);
			}
			SetFristOnStatus();
		}

		public void InitActivityUserData(RepeatedField<ActivityUserData> activityUserData)
		{
			if (activityUserData == null)
			{
				return;
			}
			ActivityUserDatas.Clear();
			foreach (ActivityUserData item in activityUserData)
			{
				ActivityUserDatas.Add(item);
			}
		}
	}
}
