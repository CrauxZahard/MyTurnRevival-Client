// Ported from the 2.1 arm64 build (Game.Model.PVP.PvpSceneModel incl. <>c__DisplayClass32_0/33_0/59_0/68_0/75_0,
// written in place as lambdas). All methods ported. Revival: none needed.
using System.Collections.Generic;
using System.Linq;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model.Battle;
using Game.UI.Logic;
using Google.Protobuf.Collections;
using Protocol;
using Tools;
using UnityEngine;

namespace Game.Model.PVP
{
	public class PvpSceneModel : BaseModel
	{
		public int ClientBattleUID;

		public Team[] teamList;

		public BattleStatus battleStatus;

		public Dictionary<string, Role> _mRoleDict = new Dictionary<string, Role>();

		public List<string> RoleResPathes = new List<string>();

		public int MyTeamIndex = -1;

		public int OtherTeamIndex = -1;

		public BattleResult battleResult = new BattleResult();

		public List<BattleShowLog> BattleShowLogs = new List<BattleShowLog>();

		private string CurTeamID = "";

		private bool IsSelfTurn;

		public string battleID = "";

		public BattleType battleType = BattleType.Training;

		public int pveGameLevelID;

		public int halfRoundNum = -1;

		public int RoundNum;

		public bool IsReconnect;

		public bool IsBattleExist;

		public bool IsTv;

		public bool IsTvForResource;

		public bool IsWatch;

		public bool IsWatchForResource;

		public int WatcherUserID;

		public List<Watcher> WatcherRequserList = new List<Watcher>();

		public int BattleIdleTime;

		public int CancleDirectiveSkillTimes;

		public int LackOfMpTipsTimes;

		public bool IsRoundTimeOut;

		public RoundTimeOut roundTimeOut = new RoundTimeOut();

		public void ResetWatchStatus()
		{
			IsWatch = false;
		}

		public void ResetTvStatus()
		{
			IsTv = false;
		}

		public void ParseWatcherRequser(RepeatedField<int> ids, RepeatedField<string> names)
		{
			if (ids != null && names != null && ids.Count != 0 && names.Count != 0 && ids.Count == names.Count)
			{
				WatcherRequserList.Clear();
				int count = ids.Count;
				for (int i = 0; i < count; i++)
				{
					int userID = ids[i];
					string uaerName = names[i];
					WatcherRequserList.Add(new Watcher
					{
						userID = userID,
						uaerName = uaerName
					});
				}
			}
		}

		public void AddWatcherRequser(int watcherRequserID, string watcherRequserName)
		{
			if (!WatcherRequserList.Exists((Watcher w) => w.userID == watcherRequserID))
			{
				WatcherRequserList.Add(new Watcher
				{
					userID = watcherRequserID,
					uaerName = watcherRequserName
				});
			}
		}

		public void RemoveWatcherRequser(int watcherRequserID)
		{
			WatcherRequserList.RemoveAll((Watcher w) => w.userID == watcherRequserID);
		}

		public List<Watcher> GetWatcherRequser()
		{
			return WatcherRequserList;
		}

		public void SetRoundTimeOut(string teamID, int endTime)
		{
			if (roundTimeOut == null)
			{
				roundTimeOut = new RoundTimeOut();
			}
			roundTimeOut.TeamID = teamID;
			roundTimeOut.EndTime = endTime;
			Team myTeam = GetMyTeam();
			if (myTeam != null && !teamID.Equals(myTeam.TeamId))
			{
				IsSelfTurn = false;
			}
		}

		public string GetFileDirectory(string fullPath)
		{
			int num = fullPath.LastIndexOfAny(new char[2] { '\\', '/' });
			if (num != -1)
			{
				return fullPath.Substring(0, num);
			}
			return fullPath;
		}

		public void SetBattleResult(bool isWin, bool isShowResultImmd, BattleType type, object externData)
		{
			battleResult.HasResult = true;
			battleResult.IsWin = isWin;
			battleResult.IsShowResultImmd = isShowResultImmd;
			battleResult.type = type;
			battleResult.ResultExternData = externData;
		}

		public void SetBattleGameResult(GameResult gameResult, MapField<int, int> dificultStars)
		{
			battleResult.GameResult = gameResult;
			battleResult.difficultUpStars = dificultStars;
			var curActive = Tools.Singleton<ActiveTaskModel>.Ref().curActive;
			battleResult.lastLv = curActive.level;
			battleResult.lastExp = curActive.lvExp;
		}

		public Team GetTeam(TeamType eType)
		{
			if (eType == TeamType.My)
			{
				return GetMyTeam();
			}
			return GetOtherTeam();
		}

		public Team GetTeam(string teamID)
		{
			if (teamList != null)
			{
				for (int i = 0; i < teamList.Length; i++)
				{
					Team team = teamList[i];
					if (team.TeamId.Equals(teamID))
					{
						return team;
					}
				}
			}
			return null;
		}

		public Team GetMyTeam()
		{
			if (teamList != null && MyTeamIndex < teamList.Length && MyTeamIndex >= 0)
			{
				return teamList[MyTeamIndex];
			}
			return null;
		}

		public int GetMyTeamLevel()
		{
			Team myTeam = GetMyTeam();
			if (myTeam == null)
			{
				return 0;
			}
			return myTeam.playerLv;
		}

		public Team GetOtherTeam()
		{
			if (teamList != null && OtherTeamIndex < teamList.Length && OtherTeamIndex >= 0)
			{
				return teamList[OtherTeamIndex];
			}
			return null;
		}

		public int GetOtherTeamLevel()
		{
			Team otherTeam = GetOtherTeam();
			if (otherTeam == null)
			{
				return 0;
			}
			return otherTeam.playerLv;
		}

		public int GetTeamAvgAtk(bool isMyTeam)
		{
			Team team = (isMyTeam ? GetMyTeam() : GetOtherTeam());
			int num = 0;
			for (int i = 0; i < team.Roles.Length; i++)
			{
				num += team.Roles[i].Atk;
			}
			return num / team.Roles.Length;
		}

		public int GetCurMp(bool isMyTeam = true)
		{
			Team team = (isMyTeam ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return 0;
			}
			return team.Mananow;
		}

		public int GetMaxMp(bool isMyTeam = true)
		{
			Team team = (isMyTeam ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return 0;
			}
			return team.Manamax;
		}

		public int GetDeadAtkCellsNum(bool isMyTeam = true)
		{
			Team team = (isMyTeam ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < team.Roles.Length; i++)
			{
				if (team.Roles[i].Status == RoleStatus.Die)
				{
					num++;
				}
			}
			return num;
		}

		public string GetCardBackAssetPath(bool isMyTeam = true)
		{
			Team team = (isMyTeam ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return null;
			}
			return team.cardBackPath;
		}

		public string GetTombstoneAssetPath(bool isMyTeam = true)
		{
			Team team = (isMyTeam ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return null;
			}
			return team.tombstonePath;
		}

		public int GetDeadAllCellsNum()
		{
			return GetDeadAtkCellsNum() + GetDeadAtkCellsNum(false);
		}

		public void Init(response1111 rsp)
		{
			ClientBattleUID++;
			IsBattleExist = true;
			IsWatch = (IsWatchForResource = rsp.Reconnect == 3);
			ParseWatcherRequser(rsp.Lookusers, rsp.Lookusernames);
			IsReconnect = rsp.Reconnect == 2;
			battleResult.HasResult = false;
			battleResult.IsWin = false;
			battleStatus = BattleStatus.None;
			battleID = rsp.BattleId;
			pveGameLevelID = rsp.LevelId;
			battleType = (BattleType)rsp.BattleType;
			IsSelfTurn = PlayerModel.IsMyTeam(rsp.Teamid);
			teamList = new Team[rsp.Teams.Count];
			RoleResPathes.Clear();
			_mRoleDict.Clear();
			Revival.Game.BattleMaps.NewBattle(); // REVIVAL
			for (int i = 0; i < rsp.Teams.Count; i++)
			{
				BTeam bTeam = rsp.Teams[i];
				Team team = new Team();
				team.TeamId = bTeam.Teamid;
				team.Mananow = bTeam.Mananow;
				team.Manamax = bTeam.Manamax;
				team.baseManaMax = bTeam.Manamax;
				team.CardLibraryNum = bTeam.Cardnum;
				team.CardNum = bTeam.Cardnum;
				team.ClientManamax = bTeam.Manamax;
				team.ClientMananow = bTeam.Mananow;
				team.Nickname = bTeam.Nickname;
				team.avatar = bTeam.Avatar;
				team.matchScore = bTeam.MatchScore;
				team.Roles = new Role[bTeam.Cells.Count];
				team.playerLv = bTeam.PlayerLv;
				team.signature = bTeam.Signature;
				team.isAI = bTeam.IsAI;
				team.rank = bTeam.Rank;
				team.Items = bTeam.Items.ToList();
				team.ItemSkills = bTeam.InitItems.ToList();
				team.isDifficultUp = bTeam.IsDifficultUp;
				team.difficultUpIds = bTeam.DifficultUpIds.ToList();
				team.Nickname = team.LangNickName();
				InitTeamBuff(bTeam.States, team);
				for (int j = 0; j < bTeam.Cells.Count; j++)
				{
					BCell bCell = bTeam.Cells[j];
					Role role = ParseCellData(bCell);
					if (role == null)
					{
						continue;
					}
					role.TeamId = team.TeamId;
					role.Pos = ChangePos(bCell.Pos, team.TeamId);
					// PORT?: the arm64 writes role.TeamId back into team.TeamId here (same value; kept as in the original).
					team.TeamId = role.TeamId;
					team.Roles[j] = role;
					if (_mRoleDict.ContainsKey(role.CellId))
					{
						FightLogLayer.AddFightLog(string.Format("_mRoleDict get a same key: role.cellid == {0}, role.Name == {1}", role.CellId, role.Name));
						continue;
					}
					InitRoleBuff(bCell.States, role);
					_mRoleDict.Add(role.CellId, role);
					RoleResPathes.Add(GetFileDirectory(role.CharacterPath));
				}
				TeamType teamType;
				if (PlayerModel.IsMyTeam(team.TeamId))
				{
					teamType = TeamType.My;
					MyTeamIndex = i;
				}
				else
				{
					teamType = TeamType.Other;
					OtherTeamIndex = i;
				}
				team.cardLibraryDatas = bTeam.CardsLib;
				teamList[i] = team;
				FightLogLayer.AddFightLog("============奥义初始==============\n");
				foreach (BCard bigskill in bTeam.Bigskills)
				{
					FightLogLayer.AddFightLog(string.Format("teamid:{0}, skillid: {1}\n", bTeam.Teamid, bigskill.Uid));
					Card card = PvpCardModel.ParseCardData(bigskill, TeamType.My);
					Role role2 = GetRole(card.OwnerCellId);
					if (role2 != null)
					{
						role2.SuperSkillData = new PvpSuperSkillModel.SuperSkill
						{
							Owner = role2,
							SuperSkillId = card.Id,
							SuperSkillCfgId = card.SkillId,
							SuperSkillCardType = card.Type,
							CardData = card
						};
					}
				}
				InitCards(bTeam.Nowskills, teamType);
				InitSelectCards(bTeam.Initskills, bTeam.Initendtime, teamType);
				if (!PlayerModel.IsMyTeam(team.TeamId) && bTeam.Initskills.Count > 0)
				{
					team.CardNum += bTeam.Initskills.Count;
				}
				InitFlashCards(bTeam.BagItems, team);
				InitCollections(bTeam.MyCollects, team);
				CheckSameFlashCardTypeIndex(team);
			}
			Singleton<BattleStatusModel>.Ref().Create();
		}

		private void InitFlashCards(RepeatedField<BagItem> bagItems, Team team)
		{
			if (team.FlashCards == null)
			{
				// two empty slots, as the arm64 (0x10bfa74: two List.Add(0); the third Add there is on the null-list path). With
				// three, a team of 4 heroes with 4 gear and no bagItems (the live server's AI) overflowed the int[10] in
				// CheckSameFlashCardTypeIndex and the battle never started.
				team.FlashCards = new List<int> { 0, 0 };
			}
			if (bagItems == null || bagItems.Count <= 0)
			{
				return;
			}
			team.FlashCards.Clear();
			foreach (BagItem bagItem in bagItems)
			{
				team.FlashCards.Add(FlashCardModel.GetTypeByItemID(bagItem.FlashCard));
			}
		}

		private void InitCollections(RepeatedField<int> myCollections, Team team)
		{
			int cardBackID = 0;
			int monumentID = 0;
			Revival.Game.BattleMaps.FromTeam(myCollections); // REVIVAL: the battle's map
			Singleton<CollectingModel>.Ref().Parse(myCollections, out cardBackID, out monumentID, PlayerModel.IsMyTeam(team.TeamId));
			Cfg_CardBack_JsonData cardBackConfig = CollectingModel.GetCardBackConfig(cardBackID);
			team.cardBackPath = cardBackConfig?.cardBack;
			team.cardLibraryPath = cardBackConfig?.cardLibrary;
			Cfg_Monument_JsonData tombstoneConfig = CollectingModel.GetTombstoneConfig(monumentID);
			team.tombstonePath = tombstoneConfig?.prefab;
		}

		private void InitSelectCards(RepeatedField<BCard> initskills, int initEndTime, TeamType ty)
		{
			if (initskills != null && initskills.Count > 0)
			{
				PvpCardModel pvpCardModel = Singleton<PvpCardModel>.Ref();
				pvpCardModel.InitCards[(int)ty] = initskills.ToList();
				pvpCardModel.InitEndTime = initEndTime;
				if (Singleton<PvpSceneModel>.Ref().IsTv)
				{
					Singleton<PvpInitCardController>.Ref().InitCardWithTeamForTV(ty);
				}
			}
		}

		private void InitCards(RepeatedField<BCard> nowskills, TeamType ty)
		{
			if (nowskills == null)
			{
				return;
			}
			PvpCardModel pvpCardModel = Singleton<PvpCardModel>.Ref();
			foreach (BCard nowskill in nowskills)
			{
				pvpCardModel.AddCard(nowskill, ty);
			}
		}

		private void InitTeamBuff(RepeatedField<BState> states, Team team)
		{
			if (states == null)
			{
				return;
			}
			team.Buffs.Clear();
			foreach (BState bState in states)
			{
				team.Buffs.Add(ParseState(bState));
			}
			team.UpdateManaMax();
		}

		private void InitRoleBuff(RepeatedField<BState> states, Role role)
		{
			if (states == null)
			{
				return;
			}
			role.Buffs.Clear();
			foreach (BState bState in states)
			{
				role.Buffs.Add(ParseState(bState));
			}
		}

		public void ParseBattleShowLog(RepeatedField<Protocol.BattleShowLog> pBattleShowLogs)
		{
			int maxRet;
			if (pBattleShowLogs == null || pBattleShowLogs.Count == 0)
			{
				CreateDefauleBattleShowLog();
				return;
			}
			BattleShowLogs.Clear();
			maxRet = 0;
			foreach (Protocol.BattleShowLog pBattleShowLog in pBattleShowLogs)
			{
				Role role = (string.IsNullOrEmpty(pBattleShowLog.Cellid) ? null : GetRole(pBattleShowLog.Cellid));
				BattleShowLog battleShowLog = new BattleShowLog();
				battleShowLog.cellid = pBattleShowLog.Cellid;
				battleShowLog.teamid = pBattleShowLog.Teamid;
				battleShowLog.dam = pBattleShowLog.Dam;
				battleShowLog.heal = pBattleShowLog.Heal;
				battleShowLog.obs = pBattleShowLog.Obs;
				battleShowLog.max = pBattleShowLog.Dam + pBattleShowLog.Heal + pBattleShowLog.Obs;
				battleShowLog.lv = pBattleShowLog.Lv;
				if (role != null)
				{
					CardModel.EquipCard equipCard = role.HaveEquip();
					if (equipCard != null)
					{
						battleShowLog.equipid = equipCard.id;
						battleShowLog.equipLv = equipCard.lv;
					}
					battleShowLog.roleid = role.Id;
				}
				if (battleShowLog.max > maxRet)
				{
					maxRet = battleShowLog.max;
				}
				BattleShowLogs.Add(battleShowLog);
			}
			BattleShowLogs.ForEach(delegate(BattleShowLog s)
			{
				s.max = maxRet;
			});
		}

		private void CreateDefauleBattleShowLog()
		{
			BattleShowLogs.Clear();
			foreach (KeyValuePair<string, Role> item in _mRoleDict)
			{
				BattleShowLog battleShowLog = new BattleShowLog();
				battleShowLog.cellid = item.Value.CellId;
				battleShowLog.teamid = item.Value.TeamId;
				battleShowLog.roleid = item.Value.Id;
				BattleShowLogs.Add(battleShowLog);
			}
		}

		public Role GetRole(int id, int teamIndex)
		{
			Team team = teamList[teamIndex];
			for (int i = 0; i < team.Roles.Length; i++)
			{
				Role role = team.Roles[i];
				if (role.Id == id)
				{
					return role;
				}
			}
			return null;
		}

		public Role GetRole(string id)
		{
			Role value = null;
			_mRoleDict.TryGetValue(id, out value);
			return value;
		}

		public List<Role> GetRoles(int id)
		{
			if (teamList == null || teamList.Length == 0)
			{
				return null;
			}
			List<Role> list = new List<Role>();
			Team[] array = teamList;
			for (int i = 0; i < array.Length; i++)
			{
				Team team = array[i];
				if (team == null || team.Roles == null || team.Roles.Length <= 0)
				{
					continue;
				}
				for (int j = 0; j < team.Roles.Length; j++)
				{
					Role role = team.Roles[j];
					if (role.Id == id)
					{
						list.Add(role);
					}
				}
			}
			return list;
		}

		public Role GetRoleFromPos(int pos, int teamIndex)
		{
			int num = pos % 4;
			if (num >= teamList[teamIndex].Roles.Length)
			{
				UnityEngine.Debug.LogWarning("GetRoleFromPos Pos Error, Pos :" + num);
			}
			if (num < 0)
			{
				return null;
			}
			return teamList[teamIndex].Roles[num];
		}

		public Role GetRandomRole(TeamType ty)
		{
			Team team = ((ty == TeamType.My) ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return null;
			}
			Role[] roles = team.Roles;
			if (roles.Length == 1)
			{
				return roles[0];
			}
			List<Role> list = new List<Role>();
			for (int i = 0; i < roles.Length; i++)
			{
				Role role = roles[i];
				if (role.Status == RoleStatus.Alive)
				{
					list.Add(role);
				}
			}
			if (list.Count > 0)
			{
				return list[UnityEngine.Random.Range(0, list.Count)];
			}
			return null;
		}

		public Role GetRandomRole(TeamType ty, int heroId)
		{
			Team team = ((ty == TeamType.My) ? GetMyTeam() : GetOtherTeam());
			if (team == null)
			{
				return null;
			}
			Role[] roles = team.Roles;
			if (roles.Length == 1)
			{
				return roles[0];
			}
			List<Role> list = new List<Role>();
			for (int i = 0; i < roles.Length; i++)
			{
				Role role = roles[i];
				if (role.Status == RoleStatus.Alive)
				{
					list.Add(role);
				}
			}
			if (list.Count > 0)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].Cfg != null && list[j].Cfg.hero_id == heroId)
					{
						return list[j];
					}
				}
				return list[UnityEngine.Random.Range(0, list.Count)];
			}
			return null;
		}

		public Role ParseCellData(BCell cell)
		{
			Cfg_Hero_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_Hero_Json.json") as Cfg_Hero_JsonReader).DataInFile.TryGetValue(cell.Heroid, out value);
			Role role = new Role();
			role.Id = cell.Heroid;
			role.CellId = cell.Cellid;
			role.UID = cell.Roleuid;
			role.Lv = cell.Lv;
			role.SkinID = cell.Skin;
			role.BaseHp = cell.Hpmax;
			role.CurHp = cell.Hpnow;
			role.Anger = cell.Anger;
			role.MaxAnger = cell.Angermax;
			role.HeroData = value;
			role.CharacterPath = value.GetModel(cell.Skin);
			role.Status = ((cell.Hpnow <= 0) ? RoleStatus.Die : RoleStatus.Alive);
			role.BaseAtk = cell.Atk;
			role.Name = value.hero_name;
			role.Cfg = value;
			role.FlashCard = cell.FlashCard;
			role.TalentID = cell.TalentId;
			if (cell.Equips != null && cell.Equips.Count > 0)
			{
				role.Equips = new List<CardModel.EquipCard>();
				foreach (Protocol.Equip equip in cell.Equips)
				{
					role.Equips.Add(new CardModel.EquipCard(equip.EquipId, equip.EquipLv, equip.FlashCard));
				}
			}
			role.FlashCardPath = FlashCardModel.CardFront(role.Cfg.heroType, FlashCardModel.GetTypeByItemID(role.FlashCard));
			return role;
		}

		private void CheckSameFlashCardTypeIndex(Team team)
		{
			int[] flashCardTypes;
			int i;
			if (team == null)
			{
				return;
			}
			flashCardTypes = new int[10];
			i = 0;
			if (team.Roles != null && team.Roles.Length > 0)
			{
				for (int j = 0; j < team.Roles.Length; j++)
				{
					Role role = team.Roles[j];
					flashCardTypes[i++] = FlashCardModel.GetTypeByItemID(role.FlashCard);
					if (role.Equips != null)
					{
						role.Equips.ForEach(delegate(CardModel.EquipCard equip)
						{
							flashCardTypes[i++] = equip.flashCardType;
						});
					}
				}
			}
			if (team.FlashCards != null)
			{
				team.FlashCards.ForEach(delegate(int itemFlashCard)
				{
					flashCardTypes[i++] = itemFlashCard;
				});
			}
			int num = 0;
			for (int k = 0; k < flashCardTypes.Length; k++)
			{
				int num2 = flashCardTypes[k];
				if (num2 == 0 || (num != 0 && num != num2))
				{
					num = 0;
					break;
				}
				num = num2;
			}
			team.SameFlashCardTypeIndex = num;
		}

		public void ReplaceRoleEquip(string roleuid, int equipId, int equipLv)
		{
			if (!string.IsNullOrEmpty(roleuid))
			{
				Role role = GetRole(roleuid);
				if (role != null)
				{
					role.ReplaceEquip(new CardModel.EquipCard(equipId, equipLv));
				}
			}
		}

		public State ParseState(BState state)
		{
			if (state == null)
			{
				return null;
			}
			State state2 = new State();
			state2.Uid = state.Uid;
			state2.Installer = state.Installer;
			state2.Owner = state.Owner;
			state2.NowStack = state.Nowstack;
			state2.NowDuration = state.NowDuration;
			state2.StateCfgId = state.Statecfgid;
			state2.Seqtypes = state.Seqtype.ToList();
			state2.Seqvalues = state.Seqvalue.ToArray();
			state2.Disable = state.Disable == 1;
			return state2;
		}

		public Vector3 GetFightCenter()
		{
			Vector3 zero = Vector3.zero;
			int num = 0;
			for (int i = 0; i < teamList.Length; i++)
			{
				Team team = teamList[i];
				for (int j = 0; j < team.Roles.Length; j++)
				{
					Role role = team.Roles[j];
					if (role != null && !(role.heroPos == null))
					{
						zero += role.heroPos.transform.position;
						num++;
					}
				}
			}
			if (num != 0)
			{
				zero /= (float)num;
			}
			return zero;
		}

		public Vector3 GetTeamCenter(Team team)
		{
			if (team == null || PvpScene.Instance == null)
			{
				return Vector3.zero;
			}
			bool isMyTeam = PlayerModel.IsMyTeam(team.TeamId);
			Vector3 zero = Vector3.zero;
			int num2 = 0;
			int num3 = (isMyTeam ? 0 : 4);
			for (int i = num3; i < num3 + 4 && i < PvpScene.Instance.fightRoot.heroPositions.Length; i++)
			{
				HeroPos heroPos = PvpScene.Instance.fightRoot.heroPositions[i];
				if (!(heroPos == null))
				{
					zero += heroPos.transform.position;
					num2++;
				}
			}
			if (num2 != 0)
			{
				zero /= (float)num2;
			}
			return zero;
		}

		public Vector3 GetTeamCenterOld(Team team)
		{
			if (team == null)
			{
				return Vector3.zero;
			}
			Vector3 zero = Vector3.zero;
			int num = 0;
			for (int i = 0; i < team.Roles.Length; i++)
			{
				Role role = team.Roles[i];
				if (role != null && !(role.heroPos == null))
				{
					zero += role.heroPos.transform.position;
					num++;
				}
			}
			if (num != 0)
			{
				zero /= (float)num;
			}
			return zero;
		}

		public int ChangePos(int pos, string teamId)
		{
			return pos + (PlayerModel.IsMyTeam(teamId) ? (-1) : 3);
		}

		public void ChangePosition(RepeatedField<string> roleuids)
		{
			if (roleuids == null || roleuids.Count <= 0)
			{
				return;
			}
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam == null || myTeam.Roles == null || myTeam.Roles.Length == 0)
			{
				return;
			}
			for (int i = 0; i < roleuids.Count; i++)
			{
				string roleuid = roleuids[i];
				if (!string.IsNullOrEmpty(roleuid))
				{
					int num = System.Array.FindIndex(myTeam.Roles, (Role r) => r != null && roleuid.Equals(r.UID));
					if (num != -1)
					{
						myTeam.Roles[num].Pos = i;
					}
				}
			}
		}

		public void SetCurrentTeamID(string teamId)
		{
			CurTeamID = teamId;
			IsSelfTurn = teamId.Equals(GetMyTeam().TeamId);
		}

		public void SetTurnMe(bool isTurnMe)
		{
			IsSelfTurn = isTurnMe;
		}

		public bool CheckTurnMe()
		{
			return IsSelfTurn;
		}

		public HeroBar CreateHeroBar(Transform parent, Role role)
		{
			GameObject obj = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Battle_HeroBar_Prefab"), parent, false);
			Canvas component = obj.GetComponent<Canvas>();
			component.worldCamera = PvpScene.Instance.SceneCamera;
			component.sortingLayerName = "FX";
			HeroBar component2 = obj.GetComponent<HeroBar>();
			component2.Init(role);
			return component2;
		}

		public void ClearAllBattle()
		{
			teamList = null;
			foreach (Role value in _mRoleDict.Values)
			{
				if (value != null)
				{
					value.Dispose();
				}
			}
			_mRoleDict.Clear();
			WatcherRequserList.Clear();
			halfRoundNum = -1;
			RoundNum = 0;
			battleType = BattleType.None;
			roundTimeOut = null;
			BattleIdleTime = 0;
			CancleDirectiveSkillTimes = 0;
			LackOfMpTipsTimes = 0;
			IsRoundTimeOut = false;
			battleID = "";
			BattleShowLogs.Clear();
			battleResult.difficultUpStars = null;
			IsBattleExist = false;
			Singleton<PvpCardModel>.Ref().Clear();
			UIAnims.Instance.Clear();
			Singleton<PVPCardSortController>.Ref().Clear();
			Singleton<PvpNCardController>.Ref().Clear();
			Singleton<HeroVoiceTipsController>.Ref().Clear();
			PvpSuperSkillModel.ClearSelectSkill();
			PvpDirectivitySkillModel.ClearSelectTragets();
			Singleton<PvpInitCardController>.Ref().Clear();
			Singleton<PvpHistoryCardController>.Ref().Clear();
			Singleton<HeroChatTipsController>.Ref().Clear();
			Singleton<PeakModel>.Ref().Clear();
			Singleton<BattleStatusModel>.Ref().Clear();
			Singleton<CollectingModel>.Ref().ClearBattleEmojis();
			Singleton<PvpCardController>.Ref().StopDragCardAudio();
			AudioMgr.StopAllLoopEffect();
			AudioMgr.StopEffect();
		}

		public float GetTiredRound()
		{
			int num = int.Parse(Game.Manager.LoadConfigMgr.GetGlobalConfig("tiredRound").value);
			if (RoundNum + 1 < num)
			{
				return 0f;
			}
			return Mathf.Clamp((RoundNum - num) * 25 + 50, 0f, 100f);
		}

		public string GetTiredRoundInfo()
		{
			string empty = string.Empty;
			int num = int.Parse(LoadConfigMgr.GetGlobalConfig("tiredRound").value);
			if (RoundNum == num - 2)
			{
				return LanguageMgr.LanguageUI("ui_battle_42");
			}
			if (RoundNum >= num - 1)
			{
				return LanguageMgr.LanguageUI("ui_battle_43");
			}
			return empty;
		}

		public int GetPower()
		{
			return GetMyTeam().Mananow;
		}

		public bool CheckPower(int power)
		{
			if (GetMyTeam().Mananow < power)
			{
				return false;
			}
			return CheckClientPower(power);
		}

		public void UsePower(int power)
		{
			// PORT?: only the dispatch is visible in the arm64 (power is not used).
			Tools.UITools.DispatchMessage("PVP.CardEvent.AddPower", System.Array.Empty<object>());
		}

		public void UseClientPower(int power)
		{
			GetMyTeam().ClientMananow -= power;
			if (GetMyTeam().ClientMananow < 0)
			{
				GetMyTeam().ClientMananow = 0;
			}
		}

		public bool CheckClientPower(int power)
		{
			return GetMyTeam().ClientMananow >= power;
		}
	}
}
