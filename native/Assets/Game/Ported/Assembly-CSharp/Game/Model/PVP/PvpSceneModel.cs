// Ported from the 2.1 arm64 build (Game.Model.PVP.PvpSceneModel incl. <>c__DisplayClass32_0/33_0).
// Ported: the constructor (field initializers), ResetWatchStatus, ResetTvStatus, the watcher list, SetRoundTimeOut,
// GetFileDirectory, SetBattleResult, SetBattleGameResult, GetTeam (both), GetMyTeam/GetOtherTeam (+Level), GetCurMp,
// GetMaxMp, GetCardBackAssetPath, GetTombstoneAssetPath, GetDeadAllCellsNum, ChangePos, SetCurrentTeamID, SetTurnMe,
// CheckTurnMe, GetTiredRound, GetPower, CheckPower, UsePower, UseClientPower, CheckClientPower.
// NOT ported yet (still stub bodies): GetTeamAvgAtk, GetDeadAtkCellsNum, Init(response1111), InitFlashCards,
// InitCollections, InitSelectCards, InitCards, InitTeamBuff, InitRoleBuff, ParseBattleShowLog, CreateDefauleBattleShowLog,
// GetRole (both), GetRoles, GetRoleFromPos, GetRandomRole (both), ParseCellData, CheckSameFlashCardTypeIndex,
// ReplaceRoleEquip, ParseState, GetFightCenter, GetTeamCenter, GetTeamCenterOld, ChangePosition, CreateHeroBar,
// ClearAllBattle, GetTiredRoundInfo.
using System.Collections.Generic;
using Game.UI.Logic;
using Google.Protobuf.Collections;
using Protocol;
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
			return 0;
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
			return 0;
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
		}

		private void InitFlashCards(RepeatedField<BagItem> bagItems, Team team)
		{
		}

		private void InitCollections(RepeatedField<int> myCollections, Team team)
		{
		}

		private void InitSelectCards(RepeatedField<BCard> initskills, int initEndTime, TeamType ty)
		{
		}

		private void InitCards(RepeatedField<BCard> nowskills, TeamType ty)
		{
		}

		private void InitTeamBuff(RepeatedField<BState> states, Team team)
		{
		}

		private void InitRoleBuff(RepeatedField<BState> states, Role role)
		{
		}

		public void ParseBattleShowLog(RepeatedField<Protocol.BattleShowLog> pBattleShowLogs)
		{
		}

		private void CreateDefauleBattleShowLog()
		{
		}

		public Role GetRole(int id, int teamIndex)
		{
			return null;
		}

		public Role GetRole(string id)
		{
			return null;
		}

		public List<Role> GetRoles(int id)
		{
			return null;
		}

		public Role GetRoleFromPos(int pos, int teamIndex)
		{
			return null;
		}

		public Role GetRandomRole(TeamType ty)
		{
			return null;
		}

		public Role GetRandomRole(TeamType ty, int heroId)
		{
			return null;
		}

		public Role ParseCellData(BCell cell)
		{
			return null;
		}

		private void CheckSameFlashCardTypeIndex(Team team)
		{
		}

		public void ReplaceRoleEquip(string roleuid, int equipId, int equipLv)
		{
		}

		public State ParseState(BState state)
		{
			return null;
		}

		public Vector3 GetFightCenter()
		{
			return default(Vector3);
		}

		public Vector3 GetTeamCenter(Team team)
		{
			return default(Vector3);
		}

		public Vector3 GetTeamCenterOld(Team team)
		{
			return default(Vector3);
		}

		public int ChangePos(int pos, string teamId)
		{
			return pos + (PlayerModel.IsMyTeam(teamId) ? (-1) : 3);
		}

		public void ChangePosition(RepeatedField<string> roleuids)
		{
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
			return null;
		}

		public void ClearAllBattle()
		{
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
			return null;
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
