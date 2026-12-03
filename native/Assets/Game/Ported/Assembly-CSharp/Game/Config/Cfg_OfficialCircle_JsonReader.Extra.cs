// Ported from the 2.1 arm64 build (Game.Config.Cfg_OfficialCircle_JsonReader, the members outside the generated config pattern). All members ported.
// Hand-port them here; tools/native_gen_cfg.py creates this file once and never overwrites it.
using System.Collections.Generic;
using Game.Model;
using MojoUnity;

namespace Game.Config
{
	public partial class Cfg_OfficialCircle_JsonReader
	{
		// Ported (2.1 arm64).
		public static int GetOfficialId(int id)
		{
			return id + 100000000;
		}

		// Ported (2.1 arm64).
		public static int GetConfigId(int officialId)
		{
			return officialId - 100000000;
		}

		// Ported (2.1 arm64).
		public static bool IsOfficial(int id)
		{
			return id > 100000000;
		}

		// Ported (2.1 arm64).
		public static Cfg_OfficialCircle_JsonData GetConfig(int id)
		{
			Cfg_OfficialCircle_JsonData value = null;
			Cfg_OfficialCircle_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_OfficialCircle_Json.json") as Cfg_OfficialCircle_JsonReader;
			if (reader == null)
			{
				return null;
			}
			reader.mDataInFile.TryGetValue(id, out value);
			return value;
		}

		// Ported (2.1 arm64). The values are walked in table order: entries of lower groups are skipped and the walk
		// stops at the first entry of a higher group.
		public static List<MomentModel.Reply> GetOfficialCommentList(int groupId, int atId)
		{
			Cfg_OfficialCircle_JsonReader reader = Tools.Singleton<Game.Manager.CfgMgr>.Ref().GetFile("Cfg_OfficialCircle_Json.json") as Cfg_OfficialCircle_JsonReader;
			if (reader == null || reader.mDataInFile == null)
			{
				return null;
			}
			List<MomentModel.Reply> list = new List<MomentModel.Reply>();
			int officialAtId = GetOfficialId(atId);
			foreach (Cfg_OfficialCircle_JsonData value in reader.mDataInFile.Values)
			{
				if (value.groupID < groupId || value.display == 0 || value.id == atId)
				{
					continue;
				}
				if (value.groupID > groupId)
				{
					break;
				}
				MomentModel.Reply reply = new MomentModel.Reply();
				reply.Time = value.startTime;
				reply.ReviewerId = GetOfficialId(value.id);
				reply.NickName = value.speaker;
				reply.ReviewerContent = value.content;
				reply.Avatar = value.portrait + "_" + value.portraitFrame;
				if (!string.IsNullOrEmpty(value.interviewee))
				{
					reply.AtId = officialAtId;
				}
				reply.AtNickName = value.interviewee;
				reply.Order = value.sort;
				list.Add(reply);
			}
			list.Sort((MomentModel.Reply a, MomentModel.Reply b) => a.Order.CompareTo(b.Order));
			return list;
		}
	}
}
