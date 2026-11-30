// Ported from the 2.1 arm64 build (Game.Model.PlayerNameModel incl. PlayerNickName). All methods ported.
using System.Collections.Generic;

namespace Game.Model
{
	public class PlayerNameModel : BaseModel
	{
		public class PlayerNickName
		{
			public string name;

			public int playerId;

			public bool battlePassFlag;

			public bool attentionFlag;
		}

		private List<int> mPool = new List<int>();

		private Dictionary<int, PlayerNickName> playerNameDic = new Dictionary<int, PlayerNickName>();

		private int maxCacheCount = 5000;

		private int cycleCount;

		public void Clear()
		{
			playerNameDic.Clear();
			mPool.Clear();
			cycleCount = 0;
		}

		private void OnRemovePlayerNameDic(int playerId)
		{
			PlayerNickName value = null;
			if (playerNameDic.TryGetValue(playerId, out value))
			{
				playerNameDic.Remove(playerId);
			}
		}

		public void SavePlayerNameData(int userId, string nickName, int battlePassFlag, bool attention)
		{
			PlayerNickName value = null;
			if (playerNameDic.TryGetValue(userId, out value))
			{
				// The original stores the existing entry back unchanged (name/flags are not updated).
				playerNameDic[userId] = value;
				return;
			}
			if (playerNameDic.Count < maxCacheCount)
			{
				mPool.Add(userId);
			}
			else
			{
				OnRemovePlayerNameDic(mPool[cycleCount]);
				mPool[cycleCount] = userId;
				cycleCount++;
			}
			value = new PlayerNickName();
			value.playerId = userId;
			value.name = nickName;
			value.battlePassFlag = battlePassFlag > 0;
			value.attentionFlag = attention;
			playerNameDic.Add(userId, value);
		}

		public PlayerNickName GetPlayerNameData(int playerId)
		{
			PlayerNickName value = null;
			playerNameDic.TryGetValue(playerId, out value);
			return value;
		}
	}
}
