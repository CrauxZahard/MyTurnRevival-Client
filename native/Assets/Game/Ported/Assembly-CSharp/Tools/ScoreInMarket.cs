// Ported from the 2.1 arm64 build (Tools.ScoreInMarket). All methods ported.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.SDK;
using UnityEngine;

namespace Tools
{
	public class ScoreInMarket : MonoBehaviour
	{
		public const string TaskSeriesWinKey = "TaskSeriesWinNum";

		private const string FinishContionName = "FinishContionName{0}{1}";

		private const string FinishScoreInMarketFlag = "{0}HaveScoreInMarket";

		private const string OpenMarketWindowFlag = "{0}GotoMarket";

		private const string ThreeDayPoolTime = "CloseDayTime{0}";

		private const string ArenaBattleWinNum = "ArenaBttleWinNum{0}";

		private int _taskWinMax;

		private int _arenaWinMax;

		private int _leaveGameTime;

		private int _coolDayMax;

		private bool _goToMarket;

		private string _saveName = string.Empty;

		private static ScoreInMarket _instance;

		private bool _isPaused;

		private DateTime _lastPause;

		public static ScoreInMarket Instance
		{
			get
			{
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("ScoreInMarket");
					_instance = gameObject.AddComponent<ScoreInMarket>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					Debug.Log("ScoreInMarket Created!");
				}
				return _instance;
			}
		}

		private static int UserId => Singleton<PlayerModel>.Ref().AccountInfo.userId;

		private void Awake()
		{
			_taskWinMax = 5;
			_arenaWinMax = int.Parse(LoadConfigMgr.GetGlobalConfig("evaluateArenaVictory").value);
			_coolDayMax = int.Parse(LoadConfigMgr.GetGlobalConfig("guideCooling").value);
		}

		public void GotoScoreInMarket(bool forceDisplay = false)
		{
			if (!Singleton<PlayerModel>.Ref().GetFunctionIsOpen(FunctionType.Func_GuideScore))
			{
				return;
			}
			if (!forceDisplay)
			{
				if (JudgeHaveScoreInMarket() || !JudgeShowScoreInMarket())
				{
					return;
				}
				SaveFinishContion();
			}
			Singleton<MainUIController>.Ref().OnShowGotoMarketDialog(OnGotoMarket, OnCloseCallbackReset);
		}

		private void OnCloseCallbackReset()
		{
			AwardController.ExistsNewGoldHeroCard = false;
			AwardController.ExistsGoldCardRare = false;
		}

		private void OnGotoMarket()
		{
			OpenGoogleScore();
		}

		private bool JudgeShowScoreInMarket()
		{
			if (ExitsNewGoldHeroCard() || ExitsGoldCardRare() || ExistTaskOpenBattleSeriresWin() || ExistArenaBattleSeriresWin())
			{
				return true;
			}
			return ExistSign7DaysAndFirstWin();
		}

		private void OpenGoogleScore()
		{
			PlayerPrefs.SetInt(string.Format("{0}GotoMarket", UserId), 1);
			Application.OpenURL("https://play.google.com/store/apps/details?id=" + Application.identifier);
		}

		private void OpenIOSStoreScore()
		{
			PlayerPrefs.SetInt(string.Format("{0}GotoMarket", UserId), 1);
		}

		private void SaveHaveScoreInMarket(int isHave)
		{
			PlayerPrefs.SetInt(string.Format("{0}HaveScoreInMarket", UserId), isHave);
		}

		private void SaveTreeDayCoolingTime()
		{
			PlayerPrefs.SetInt(string.Format("CloseDayTime{0}", UserId), (int)TimeTools.ConvertDateTimeToInt(Singleton<TimeTools>.Ref().GetServerDateTime()));
		}

		private void SaveFinishContion()
		{
			PlayerPrefs.SetInt(string.Format("FinishContionName{0}{1}", UserId, _saveName), (int)TimeTools.ConvertDateTimeToInt(Singleton<TimeTools>.Ref().GetServerDateTime()));
		}

		private void SaveArenaWinNum(int num)
		{
			PlayerPrefs.SetInt(string.Format("ArenaBttleWinNum{0}", UserId), num);
		}

		private int GetArenaWinNum()
		{
			return PlayerPrefs.GetInt(string.Format("ArenaBttleWinNum{0}", UserId));
		}

		private bool ExitsNewGoldHeroCard()
		{
			_saveName = "NewGoldHeroCard";
			if (RecordFinishOneShow(_saveName))
			{
				AwardController.ExistsNewGoldHeroCard = false;
				return false;
			}
			if (JudgeThreeDayCoolingTimesIsReset() && AwardController.ExistsNewGoldHeroCard)
			{
				SaveTreeDayCoolingTime();
				return true;
			}
			return false;
		}

		private bool ExitsGoldCardRare()
		{
			_saveName = "GoldCardRare";
			if (RecordFinishOneShow(_saveName))
			{
				AwardController.ExistsGoldCardRare = false;
				return false;
			}
			if (JudgeThreeDayCoolingTimesIsReset() && AwardController.ExistsGoldCardRare)
			{
				SaveTreeDayCoolingTime();
				return true;
			}
			return false;
		}

		private bool JudgeHaveScoreInMarket()
		{
			return PlayerPrefs.GetInt(string.Format("{0}HaveScoreInMarket", UserId)) == 1;
		}

		private bool JudgeThreeDayCoolingTimesIsReset()
		{
			// The original formats the key with an extra (unused) argument: the GameObject's name.
			int closeTime = PlayerPrefs.GetInt(string.Format("CloseDayTime{0}", UserId, base.name));
			if (closeTime == 0)
			{
				return true;
			}
			DateTime serverDateTime = Singleton<TimeTools>.Ref().GetServerDateTime();
			// PORT?: the TimeSpan getter is unnamed in the dump; Days fits the int compare with "guideCooling" (days).
			return serverDateTime.Subtract(TimeTools.ConvertToDateTime(closeTime)).Days >= _coolDayMax;
		}

		private bool RecordFinishOneShow(string name)
		{
			return PlayerPrefs.GetInt(string.Format("FinishContionName{0}{1}", UserId, name)) > 0;
		}

		private bool JudgeIsChannelPackage()
		{
			return SDKManager.GetInstance().GetChannelId() == "350011";
		}

		private bool ExistTaskOpenBattleSeriresWin()
		{
			_saveName = "TaskOpenBattleSeriresWin";
			if (RecordFinishOneShow(_saveName) || !JudgeThreeDayCoolingTimesIsReset())
			{
				return false;
			}
			int battleWinCount = Singleton<NewArenaModel>.Ref().GetBattleWinCount("TaskSeriesWinNum");
			if (_taskWinMax == 0 || battleWinCount < _taskWinMax)
			{
				return false;
			}
			SaveTreeDayCoolingTime();
			Singleton<NewArenaModel>.Ref().SetContinuousField(false, (BattleType)1);
			return true;
		}

		private bool ExistArenaBattleSeriresWin()
		{
			_saveName = "ArenaBattleSeriresWin";
			if (RecordFinishOneShow(_saveName) || !JudgeThreeDayCoolingTimesIsReset())
			{
				return false;
			}
			if (Singleton<PeakModel>.Ref().NewPeak == null)
			{
				return false;
			}
			if (Singleton<PeakModel>.Ref().NewPeak.CurrState == 3)
			{
				SaveArenaWinNum(Singleton<PeakModel>.Ref().GetWinNum());
				return false;
			}
			if (_arenaWinMax == 0 || GetArenaWinNum() < _arenaWinMax)
			{
				return false;
			}
			SaveTreeDayCoolingTime();
			SaveArenaWinNum(0);
			return true;
		}

		private bool ExistSign7DaysAndFirstWin()
		{
			_saveName = "Sign7DaysAndFirstWin";
			if (RecordFinishOneShow(_saveName) || !JudgeThreeDayCoolingTimesIsReset())
			{
				return false;
			}
			ActiveTaskModel.SignStats curSignStats = Singleton<ActiveTaskModel>.Ref().curSignStats;
			if (curSignStats == null || Singleton<NewArenaModel>.Ref().newArena == null)
			{
				return false;
			}
			if (curSignStats.signId != 7 || curSignStats.signStats != 2)
			{
				return false;
			}
			if (Singleton<NewArenaModel>.Ref().newArena.firstWinSt != NewArenaModel.FirstWinStatus.Available)
			{
				return false;
			}
			if (Singleton<ShopModel>.Ref().IsDayFreeDiscount())
			{
				return false;
			}
			SaveTreeDayCoolingTime();
			return true;
		}

		private void OnEnable()
		{
			_isPaused = false;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			_isPaused = !hasFocus;
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			_goToMarket = PlayerPrefs.GetInt(string.Format("{0}GotoMarket", UserId)) == 1;
			if (!_goToMarket)
			{
				return;
			}
			_isPaused = pauseStatus;
			Debug.LogWarningFormat("ScoreInMarket :{0}, {1}, {2}, {3}", UserId, TimeTools.ConvertMsToDateTime(Singleton<TimeTools>.Ref().GetServerTimeMs()), DateTime.UtcNow, _isPaused);
			if (_isPaused)
			{
				_lastPause = DateTime.UtcNow;
				return;
			}
			_leaveGameTime = int.Parse(LoadConfigMgr.GetGlobalConfig("leaveGameTime").value);
			Singleton<SettingsController>.Ref().ResetResolution();
			// PORT?: the TimeSpan getter is unnamed in the dump; it returns a double (TotalSeconds by the log text).
			double totalSeconds = (DateTime.UtcNow - _lastPause).TotalSeconds;
			Debug.LogWarningFormat("ScoreInMarket OnApplicationPause  pauseSec:{0}", totalSeconds);
			SaveHaveScoreInMarket((totalSeconds > (double)_leaveGameTime) ? 1 : 0);
			_lastPause = DateTime.UtcNow;
			PlayerPrefs.SetInt(string.Format("{0}GotoMarket", UserId), 0);
		}
	}
}
