// Ported from the 2.1 arm64 build (Game.UI.Logic.PlayerNameFactory incl. <>c.<OnReqProtePlayerName>b__6_0). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Model;
using Google.Protobuf.Collections;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public static class PlayerNameFactory
	{
		// .cctor: new List<PlayerNameBase>().
		private static List<PlayerNameBase> mPool = new List<PlayerNameBase>();

		private static PlayerNameBase GetPlayerNameBase()
		{
			if (mPool.Count == 0)
			{
				return new PlayerNameBase();
			}
			PlayerNameBase result = mPool[mPool.Count - 1];
			mPool.RemoveAt(mPool.Count - 1);
			return result;
		}

		public static void OnResetPlayerName(PlayerNameBase playerNameBase)
		{
			if (playerNameBase != null)
			{
				PlayerNameModel.PlayerNickName playerNickName = new PlayerNameModel.PlayerNickName();
				playerNickName.name = "";
				playerNickName.playerId = 0;
				// The original inlines PlayerName.NickNameData's setter here: ResetUI(); _nickNameData = value; InitUI().
				playerNameBase.PlayName.NickNameData = playerNickName;
			}
		}

		public static void OnReleasePlayerName(ref PlayerNameBase playerNameBase)
		{
			if (playerNameBase != null)
			{
				mPool.Add(playerNameBase);
				playerNameBase.OnDoRecycle();
			}
		}

		public static void OnCreatePlayerName(ref PlayerNameBase playerNameBase, Transform root, string name, int userId, int fontSize = 22, string fontColor = "#EED0B2")
		{
			if (playerNameBase == null)
			{
				playerNameBase = GetPlayerNameBase();
			}
			playerNameBase.CreatePlayerName(root, name, userId, fontSize, fontColor);
			if (!Cfg_OfficialCircle_JsonReader.IsOfficial(userId))
			{
				OnReqProtePlayerName(userId);
			}
		}

		public static void OnReqProtePlayerName(int userId)
		{
			if (Singleton<FriendModel>.Ref().FindById(userId) == null && Singleton<PlayerNameModel>.Ref().GetPlayerNameData(userId) == null && Singleton<PlayerModel>.Ref().AccountInfo.userId != userId)
			{
				Singleton<PlayerController>.Ref().OnReq1617(userId);
			}
		}

		public static void OnReqProtePlayerName(List<int> userIds)
		{
			List<int> list = userIds.FindAll((int id) => id >= 10000 && Singleton<PlayerNameModel>.Ref().GetPlayerNameData(id) == null && Singleton<FriendModel>.Ref().FindById(id) == null);
			if (list.Count >= 1)
			{
				RepeatedField<int> repeatedField = new RepeatedField<int>();
				repeatedField.AddRange(list);
				Singleton<PlayerController>.Ref().OnReq1617(repeatedField);
			}
		}
	}
}
