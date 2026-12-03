// Ported from the 2.1 arm64 build (Game.Controller.HeroChatTipsController incl. BattleHeroChat, <>c__DisplayClass15_0,
// 16_0, 19_0, 21_0). All methods ported. Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model.PVP;
using Tools;

namespace Game.Controller
{
	public class HeroChatTipsController
	{
		private class BattleHeroChat
		{
			public string cellIDLeft;

			public string cellIDRight;

			public Cfg_BattleChat_JsonData cfg;
		}

		private readonly HeroVoiceTipsController _heroVoiceTipsController;

		private readonly List<Cfg_BattleChat_JsonData> _commonCfgChats;

		private readonly List<Cfg_BattleChat_JsonData> _commonSkinCfgChats;

		private readonly List<Cfg_BattleChat_JsonData> _specialCfgChats;

		private readonly List<Cfg_BattleChat_JsonData> _specialSkinCfgChats;

		private Tuple<BattleHeroChat, BattleHeroChat> _commonChat;

		private BattleHeroChat _specialChat;

		private BattleHeroChat _specialSkinChat;

		public HeroChatTipsController()
		{
			_heroVoiceTipsController = Singleton<HeroVoiceTipsController>.Ref();
			_commonCfgChats = new List<Cfg_BattleChat_JsonData>();
			_commonSkinCfgChats = new List<Cfg_BattleChat_JsonData>();
			_specialCfgChats = new List<Cfg_BattleChat_JsonData>();
			_specialSkinCfgChats = new List<Cfg_BattleChat_JsonData>();
			Init();
		}

		public void Clear()
		{
			_specialChat = null;
			_specialSkinChat = null;
			_commonChat = null;
		}

		public void Play(Action action)
		{
			FindData(action);
		}

		public void Stop(Action action)
		{
			AudioMgr.StopEffect();
			Singleton<PvpSceneController>.Ref().StopAllHeroChatTips();
			if (action != null)
			{
				action();
			}
		}

		private void Init()
		{
			_commonCfgChats.Clear();
			_specialCfgChats.Clear();
			_commonSkinCfgChats.Clear();
			_specialSkinCfgChats.Clear();
			Dictionary<int, Cfg_BattleChat_JsonData> data = (Singleton<CfgMgr>.Ref().GetFile("Cfg_BattleChat_Json.json") as Cfg_BattleChat_JsonReader).DataInFile;
			foreach (KeyValuePair<int, Cfg_BattleChat_JsonData> item in data)
			{
				switch (item.Value.dialogueType)
				{
				case 1:
					_specialCfgChats.Add(item.Value);
					break;
				case 2:
					_commonCfgChats.Add(item.Value);
					break;
				case 3:
					_commonSkinCfgChats.Add(item.Value);
					break;
				case 4:
					_specialSkinCfgChats.Add(item.Value);
					break;
				}
			}
		}

		private void FindData(Action action)
		{
			_specialChat = null;
			_specialSkinChat = null;
			_commonChat = null;
			if (DoSpecialChat())
			{
				PlaySpecialChat(_specialChat, action);
			}
			else if (DoCommonChat())
			{
				PlayCommonChat(_commonChat, action);
			}
			else if (action != null)
			{
				action();
			}
		}

		private bool PlaySpecialChat(BattleHeroChat specialChat, Action action)
		{
			if (specialChat == null)
			{
				if (action != null)
				{
					action();
				}
				return false;
			}
			_heroVoiceTipsController.PlayHeroChat(specialChat.cellIDLeft, specialChat.cfg.content1, specialChat.cfg.voice1, delegate
			{
				_heroVoiceTipsController.PlayHeroChat(specialChat.cellIDRight, specialChat.cfg.content2, specialChat.cfg.voice2, action);
			});
			return true;
		}

		private bool PlayCommonChat(Tuple<BattleHeroChat, BattleHeroChat> commonChat, Action action)
		{
			if (commonChat != null && commonChat.Item1 != null && commonChat.Item2 != null)
			{
				_heroVoiceTipsController.PlayHeroChat(commonChat.Item1.cellIDLeft, commonChat.Item1.cfg.content1, commonChat.Item1.cfg.voice1, delegate
				{
					if (_commonChat != null && _commonChat.Item2 != null)
					{
						_heroVoiceTipsController.PlayHeroChat(_commonChat.Item2.cellIDLeft, _commonChat.Item2.cfg.content1, _commonChat.Item2.cfg.voice1, action);
					}
				});
				return true;
			}
			if (action != null)
			{
				action();
			}
			return false;
		}

		private void FindBothHero(TeamType ty1, int heroSkinID1, TeamType ty2, int heroSkinID2, out Role lr, out Role rr)
		{
			lr = FindHeroBySkinID(ty1, heroSkinID1);
			rr = FindHeroBySkinID(ty2, heroSkinID2);
		}

		private bool DoSpecialSkinChat()
		{
			List<BattleHeroChat> list = new List<BattleHeroChat>();
			foreach (Cfg_BattleChat_JsonData cfg in _specialSkinCfgChats)
			{
				FindBothHero(TeamType.My, cfg.leftSkin, TeamType.Other, cfg.rightSkin, out Role lr, out Role rr);
				if (lr != null && rr != null)
				{
					list.Add(new BattleHeroChat
					{
						cellIDLeft = lr.CellId,
						cellIDRight = rr.CellId,
						cfg = cfg
					});
				}
				FindBothHero(TeamType.Other, cfg.leftSkin, TeamType.My, cfg.rightSkin, out lr, out rr);
				if (lr != null && rr != null)
				{
					list.Add(new BattleHeroChat
					{
						cellIDLeft = lr.CellId,
						cellIDRight = rr.CellId,
						cfg = cfg
					});
				}
			}
			if (list.Count < 1)
			{
				return false;
			}
			_specialSkinChat = list[UnityEngine.Random.Range(0, list.Count)];
			return true;
		}

		private bool DoCommonSkinChat()
		{
			Role lr;
			Role rr;
			if (Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				lr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.My);
				rr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.Other);
			}
			else
			{
				lr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.Other);
				rr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.My);
			}
			Cfg_BattleChat_JsonData left = _commonSkinCfgChats.Find((Cfg_BattleChat_JsonData s) => s.leftSkin == lr.Skin);
			// The original compares s.leftSkin (not rightSkin) with rr.Skin here too.
			Cfg_BattleChat_JsonData right = _commonSkinCfgChats.Find((Cfg_BattleChat_JsonData s) => s.leftSkin == rr.Skin);
			if (left == null || right == null)
			{
				return false;
			}
			_commonChat = Tuple.Create(new BattleHeroChat
			{
				cellIDLeft = lr.CellId,
				cfg = left
			}, new BattleHeroChat
			{
				cellIDLeft = rr.CellId,
				cfg = right
			});
			return true;
		}

		private bool DoSpecialChat()
		{
			List<BattleHeroChat> list = new List<BattleHeroChat>();
			foreach (Cfg_BattleChat_JsonData cfg in _specialCfgChats)
			{
				FindBothHero(TeamType.My, cfg.leftSkin, TeamType.Other, cfg.rightSkin, out Role lr, out Role rr);
				if (lr != null && rr != null)
				{
					list.Add(new BattleHeroChat
					{
						cellIDLeft = lr.CellId,
						cellIDRight = rr.CellId,
						cfg = cfg
					});
				}
				FindBothHero(TeamType.Other, cfg.leftSkin, TeamType.My, cfg.rightSkin, out lr, out rr);
				if (lr != null && rr != null)
				{
					list.Add(new BattleHeroChat
					{
						cellIDLeft = lr.CellId,
						cellIDRight = rr.CellId,
						cfg = cfg
					});
				}
			}
			if (list.Count < 1)
			{
				return false;
			}
			_specialChat = list[UnityEngine.Random.Range(0, list.Count)];
			return true;
		}

		private bool DoCommonChat()
		{
			Role lr;
			Role rr;
			if (Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				lr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.My);
				rr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.Other);
			}
			else
			{
				lr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.Other);
				rr = Singleton<PvpSceneModel>.Ref().GetRandomRole(TeamType.My);
			}
			Cfg_BattleChat_JsonData left = _commonCfgChats.Find((Cfg_BattleChat_JsonData s) => s.leftSkin == lr.Skin);
			// The original compares s.leftSkin (not rightSkin) with rr.Skin here too.
			Cfg_BattleChat_JsonData right = _commonCfgChats.Find((Cfg_BattleChat_JsonData s) => s.leftSkin == rr.Skin);
			if (left == null || right == null)
			{
				return false;
			}
			_commonChat = Tuple.Create(new BattleHeroChat
			{
				cellIDLeft = lr.CellId,
				cfg = left
			}, new BattleHeroChat
			{
				cellIDLeft = rr.CellId,
				cfg = right
			});
			return true;
		}

		private Role FindHeroBySkinID(TeamType eType, int heroSkinID)
		{
			Team team = Singleton<PvpSceneModel>.Ref().GetTeam(eType);
			if (team == null)
			{
				return null;
			}
			for (int i = 0; i < team.Roles.Length; i++)
			{
				Role role = team.Roles[i];
				if (role.Cfg.hero_id * 10 == heroSkinID)
				{
					return role;
				}
			}
			return null;
		}
	}
}
