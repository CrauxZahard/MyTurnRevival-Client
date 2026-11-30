// Ported from the 2.1 arm64 build (Game.UI.Logic.PlayerNameBase). All methods ported.
using Game.Controller;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class PlayerNameBase
	{
		private PlayerName _playerName;

		private PlayerNameModel.PlayerNickName _playerNameData;

		public PlayerNameModel.PlayerNickName PlayerNameData
		{
			get
			{
				// The original reads PlayerName._nickNameData (0x70) directly (inlined NickNameData getter).
				return (_playerName != null) ? _playerName.NickNameData : null;
			}
			set
			{
				if (value != null && _playerName != null && _playerName.NickNameData != null && _playerName.NickNameData.playerId == value.playerId)
				{
					_playerNameData = value;
					OnChangePlayerNameData();
				}
			}
		}

		public PlayerName PlayName
		{
			get
			{
				return _playerName;
			}
		}

		public void OnDoRecycle()
		{
			if (_playerName != null)
			{
				_playerName.DoRecycle();
				_playerName = null;
			}
		}

		public void CreatePlayerName(Transform parent, string name, int playerId, int fontSize = 18, string fontColor = "#EED0B2")
		{
			PlayerNameModel.PlayerNickName playerNickName = new PlayerNameModel.PlayerNickName();
			playerNickName.name = name;
			playerNickName.playerId = playerId;
			Singleton<PlayerController>.Ref().ShowPlayerName(ref _playerName, playerNickName, parent, fontSize, fontColor);
		}

		private void OnChangePlayerNameData()
		{
			if (_playerName != null && _playerNameData != null)
			{
				Singleton<PlayerController>.Ref().ChangePlayNameData(_playerName, _playerNameData.name, _playerNameData.battlePassFlag, _playerNameData.attentionFlag);
			}
		}
	}
}
