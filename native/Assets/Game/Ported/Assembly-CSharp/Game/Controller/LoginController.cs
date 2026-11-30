// Ported from the 2.1 arm64 build (Game.Controller.LoginController incl. <>c and <>c__DisplayClass23/30/32/34/35/36/50_0).
// All methods ported. Revival: none here (the game host from the usercenter is mapped in LoginModel.ParseLoginWeb).
using System;
using System.IO;
using Game.Manager;
using Game.Manager.Net;
using Game.Model;
using Game.SDK;
using Game.UI.Logic;
using Game.UI.UIMgr;
using Protocol;
using Tool;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class LoginController
	{
		private string _hostUrl = "10.168.5.111";

		private int _port = 40004;

		public static readonly string ProtRsp1002 = "Rsp1002";

		public static readonly string ProtRsp1006 = "Rsp1006";

		public static readonly int PID1002 = 1002;

		public static readonly int PID1004 = 1004;

		public static readonly int PID1006 = 1006;

		public static readonly int PID1010 = 1010;

		public static readonly int PID1011 = 1011;

		public static readonly int PID1012 = 1012;

		public const string CheckPlayerInfoEvent = "LoginController.CheckPlayerInfoEvent";

		public const string LoginStepEvent = "LoginController.LoginStepEvent";

		private int _reconnectCount;

		private bool _isReconnectIng;

		private bool _isReconnectTimeOut;

		private int _maxCheckReconnectIngNum = 20;

		private int _checkReconnectIngNum;

		private PBNetMgr _mPBNetMgr;

		public static int ShowConnectToastCount = 0;

		public static int ShowInitSdkCount = 0;

		public LoginController()
		{
			_mPBNetMgr = Singleton<PBNetMgr>.Ref();
			_mPBNetMgr.RegMessage(PID1002, OnRsp1002);
			_mPBNetMgr.RegMessage(PID1004, OnRsp1004);
			_mPBNetMgr.RegMessage(PID1006, OnRsp1006);
			_mPBNetMgr.RegMessage(PID1010, OnRsp1010);
			_mPBNetMgr.RegMessage(PID1012, OnRsp1012);
		}

		public void SetServerInfo(string hostUrl, int port)
		{
			_hostUrl = hostUrl;
			_port = port;
		}

		public string GetServerIP()
		{
			return _hostUrl;
		}

		public void Connect(bool isReconnect, Action<ClientSocket.EStatus> callback)
		{
			LoginLog(701);
			Debug.LogWarning("Connect start");
			_mPBNetMgr.Connect(_hostUrl, _port, delegate(ClientSocket.EStatus status)
			{
				// <>c__DisplayClass23_0.<Connect>b__0 (runs on the socket thread; UI work is queued to the main thread)
				switch (status)
				{
				case ClientSocket.EStatus.CONN_OK:
					DoOnMainThread.ExecuteOnMainThread.Enqueue(delegate
					{
						Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.TcpConnectOk);
						LoginLog(703);
						LoginLog(704);
						Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginProtocol);
					});
					ShowInitSdkCount = 0;
					ShowConnectToastCount = 0;
					Debug.LogWarning(string.Format("OnReq1002 isReconnect:{0}", isReconnect));
					OnReq1002(isReconnect ? 2 : 1, delegate
					{
						if (isReconnect && callback != null)
						{
							callback(ClientSocket.EStatus.CONN_OK);
						}
					});
					break;
				case ClientSocket.EStatus.CONN_ERR:
					if (ShowConnectToastCount == 0)
					{
						DoOnMainThread.ExecuteOnMainThread.Enqueue(delegate
						{
							ToastManage.MakeUIText(LanguageMgr.LanguageUI("network_1"));
							LoginLog(702);
							Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.TcpConnectError);
						});
					}
					ShowConnectToastCount++;
					callback?.Invoke(ClientSocket.EStatus.CONN_ERR);
					break;
				case ClientSocket.EStatus.CONN_TIMEOUT:
					if (ShowConnectToastCount == 0)
					{
						DoOnMainThread.ExecuteOnMainThread.Enqueue(delegate
						{
							ToastManage.MakeUIText(LanguageMgr.LanguageUI("network_3"));
							LoginLog(706);
							Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.TcpConnectTimeout);
						});
					}
					ShowConnectToastCount++;
					// the original reports a timeout to the caller as CONN_ERR as well
					callback?.Invoke(ClientSocket.EStatus.CONN_ERR);
					break;
				}
			});
		}

		public void OnReq1002(int reconnect = 1, Action<AddField> action = null)
		{
			LoginModel loginModel = Singleton<LoginModel>.Ref();
			request1002 request = new request1002();
			request.Uuid = Singleton<SDKData>.Ref().Uuid;
			request.DeviceUuid = Singleton<LoginModel>.Ref().phoneUuid;
			request.NickName = loginModel.randomName;
			request.Reconnect = reconnect;
			request.Userid = loginModel.userId;
			request.Logintime = loginModel.loginTime;
			request.Logintoken = loginModel.loginToken;
			request.LanguageStr = loginModel.language;
			request.CountryCode = Singleton<PlayerModel>.Ref().CountryCode;
			request.Did = loginModel.sdkDeviceId;
			request.Os = SysPlatform.GetOs();
			request.UsingSdk = SysPlatform.IsUsingSDK();
			request.Ip = loginModel.localIp;
			request.Channel = loginModel.channel;
			_mPBNetMgr.SendMessage(PID1002, request, action, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
			Debug.LogWarning("OnReq1002 SendMessage");
		}

		private bool OnRsp1002(AddField extMessage, Stream stream)
		{
			Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginProtocolRecv);
			LoginLog(705);
			response1002 response = response1002.Parser.ParseFrom(stream);
			Singleton<LoginModel>.Ref().Waitbattle = 0;
			if (response.Reconnect == 1)
			{
				InitData(response);
				UITools.DispatchMessage(ProtRsp1002, response.Waitbattle == 1);
			}
			else if (response.Reconnect == 2)
			{
				Singleton<LoginModel>.Ref().Waitbattle = response.Waitbattle;
				InitData(response);
				ProcressTutorialReconnect(response.Waitbattle == 1);
				UITools.DispatchMessage("BattleReconnectController.ReconnectEvent", Array.Empty<object>());
				UITools.DispatchMessage("PlayerController.RefreshPlayerInfo", Array.Empty<object>());
			}
			UpdateHeartbeat.Instance.RunHeartbeat();
			return true;
		}

		private bool OnRsp1004(AddField extMessage, Stream stream)
		{
			response1004 response = response1004.Parser.ParseFrom(stream);
			UITools.ShowAlertBlock(response.Message, delegate
			{
				LayerManager.CloseLayer();
				ReturnToLoginScene();
			});
			return true;
		}

		private bool OnRsp1006(AddField extMessage, Stream stream)
		{
			Singleton<LoginModel>.Ref().IsAccountError = true;
			ShowAccountErrorDialog();
			UITools.DispatchMessage(BattleReconnectController.AccountErrorEvent, Array.Empty<object>());
			return true;
		}

		private void ProcressTutorialReconnect(bool haveBattle)
		{
			if (!haveBattle)
			{
				Singleton<TutorialController>.Ref().RequestTutorialLevelOnReconnect();
			}
		}

		public void StartLogin(MonoBehaviour obj, int svrId, Action<ClientSocket.EStatus> callback)
		{
			StartLogin(obj, svrId, false, callback);
		}

		public void StartLogin(MonoBehaviour obj, int svrId, bool isReconnect, Action<ClientSocket.EStatus> callback)
		{
			LoginModel loginModel = Singleton<LoginModel>.Ref();
			LoginLog(503, isReconnect ? "2" : "1");
			Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginLoginServer);
			Singleton<HttpMgr>.Ref().HttpPost(obj, Constant.DEFAULT_LOGINWEB_URL, loginModel.CreateLoginWebReq(svrId), delegate(string data)
			{
				try
				{
					loginModel.ParseLoginWeb(data);
					LoginLog(505);
					DoServerCodeEvent(obj, loginModel.code, isReconnect, callback);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("StartLogin error:" + ex.ToString());
					callback?.Invoke(ClientSocket.EStatus.CONN_ERR);
					LoginLog(504, ex.ToString());
					Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginLoginServerError);
				}
			}, delegate
			{
				callback?.Invoke(ClientSocket.EStatus.CONN_ERR);
				LoginLog(504);
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginLoginServerError);
			}, !isReconnect, false, true);
		}

		public static void LoginLog(int step, string info = "")
		{
			if (Constant.IsLog)
			{
				Singleton<HttpMgr>.Ref().HttpPostSimple(Constant.DEFAULT_LOG_URL, LoginModel.CreateLogReq(step, info));
			}
		}

		public void GetServerList(MonoBehaviour obj, Action callback)
		{
			LoginModel loginModel = Singleton<LoginModel>.Ref();
			Singleton<HttpMgr>.Ref().HttpPost(obj, Constant.DEFAULT_SERVERLIST_URL, loginModel.CreateGetSrvListReq(), delegate(string data)
			{
				try
				{
					loginModel.ParseServerList(data);
					LoginLog(202);
					callback?.Invoke();
				}
				catch (Exception ex)
				{
					UITools.ShowAlertBlock(data + " " + ex.ToString(), delegate
					{
						GetServerList(obj, callback);
					});
					Debug.LogWarning("ParseServerList error : " + data + " " + ex.ToString());
					LoginLog(203, data);
					Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.ServerListError);
				}
			}, delegate
			{
				LoginLog(204);
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.ServerListError);
			}, true, false, true);
		}

		private void DoServerCodeEvent(MonoBehaviour obj, int code, bool isReconnect, Action<ClientSocket.EStatus> callback)
		{
			LoginModel loginModel = Singleton<LoginModel>.Ref();
			if (code == -1)
			{
				ShowInitSdkCount++;
				AppEventForceExitGame();
			}
			else if (code == 30)
			{
				LoginLog(601);
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.Upgrade);
				AppEventForceUpdate(isReconnect, callback, loginModel);
			}
			else
			{
				AppEventNormal(obj, isReconnect, callback, loginModel, (LoginModel.ServerStatus)code);
			}
		}

		private void AppEventNormal(MonoBehaviour obj, bool isReconnect, Action<ClientSocket.EStatus> callback, LoginModel loginModel, LoginModel.ServerStatus codeStatus)
		{
			// CheckDownloadMgr is the old in-app hot update (replaced by the shell, see PORTING.md): Start is expected to say "nothing to do".
			if (new CheckDownloadMgr().Start(obj))
			{
				callback?.Invoke(ClientSocket.EStatus.CONN_OK);
				return;
			}
			switch (codeStatus)
			{
			case LoginModel.ServerStatus.Normal:
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.TcpConnect);
				Connect(isReconnect, callback);
				break;
			case LoginModel.ServerStatus.Freeze:
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginServerErrorCodeFreeze);
				UITools.ShowAlertBlock(LanguageMgr.LanguageUI("login_freeze"), delegate
				{
					LayerManager.CloseLayer();
				});
				break;
			case LoginModel.ServerStatus.StopService:
				Singleton<LoginController>.Ref().LoginStep(LoginModel.LoginStep.LoginServerErrorCodeStopService);
				LoginLog(609);
				AppEventServiceMaintenance(isReconnect, callback, loginModel);
				break;
			case LoginModel.ServerStatus.UpdatePrompt:
				UITools.ShowAlertBlock(loginModel.descc, delegate
				{
					LayerManager.CloseLayer();
					Connect(isReconnect, callback);
				});
				break;
			}
		}

		private void AppEventServiceMaintenance(bool isReconnect, Action<ClientSocket.EStatus> callback, LoginModel loginModel)
		{
			UITools.ShowMaintainDialog(loginModel.desct, loginModel.descc, loginModel.maintainImgUrl, loginModel.maintainUrl, delegate
			{
				callback?.Invoke(ClientSocket.EStatus.CONN_OK);
				LayerManager.CloseLayer();
				if (isReconnect)
				{
					ReturnToLoginScene();
				}
				if (Singleton<LoginModel>.Ref().IsWhitelist())
				{
					Connect(isReconnect, callback);
				}
			});
		}

		private void AppEventForceUpdate(bool isReconnect, Action<ClientSocket.EStatus> callback, LoginModel loginModel)
		{
			UITools.ShowAlertBlock(loginModel.descc, delegate
			{
				// PORT?: the original opens maintainUrl here (not appUrl)
				if (!string.IsNullOrEmpty(loginModel.maintainUrl))
				{
					Application.OpenURL(loginModel.maintainUrl);
				}
				callback?.Invoke(ClientSocket.EStatus.CONN_OK);
				LayerManager.CloseLayer();
				if (isReconnect)
				{
					ReturnToLoginScene();
				}
			});
		}

		private void AppEventForceExitGame()
		{
			if (ShowInitSdkCount < 2)
			{
				UITools.ShowAlertBlock(LanguageMgr.LanguageUI("UI_SDK_47"), delegate
				{
					SDKManager.GetInstance().DoLogin(); // SDK
				});
			}
			else
			{
				UITools.ShowAlertBlock(LanguageMgr.LanguageUI("system_15"), delegate
				{
					UITools.Quit();
				});
			}
		}

		public bool ReturnToLoginScene()
		{
			if (GameSceneManager.Instance.CurSceneType() == SceneType.LoginScene)
			{
				return false;
			}
			ClearData();
			return true;
		}

		public void ClearData()
		{
			Singleton<PvpSceneController>.Ref().ExitFight();
			LayerManager.GetInstance().ClearSceneData();
			MainScene.ClearAllGameSingleton();
			GameSceneManager.Instance.EnterLoginScene(true);
			_reconnectCount = 0;
			_isReconnectIng = false;
			_isReconnectTimeOut = false;
		}

		public void ShowAccountErrorDialog(bool isJudgeScene = false)
		{
			if (!Singleton<LoginModel>.Ref().IsAccountError)
			{
				return;
			}
			SceneType curSceneType = GameSceneManager.Instance.CurSceneType();
			if (isJudgeScene && curSceneType == SceneType.LoginScene)
			{
				return;
			}
			if (SceneType.LoadingScene == curSceneType)
			{
				return;
			}
			UITools.ShowAlertBlock(LanguageMgr.LanguageUI("network_2"), delegate
			{
				LayerManager.CloseLayer();
				ReturnToLoginScene();
				Singleton<LoginModel>.Ref().IsAccountError = false;
			});
		}

		public void ReConnect(Action<LoginModel.ReconnectStatus> reconnectCallback)
		{
			Debug.Log(string.Format("reconnect {0}", _reconnectCount));
			_checkReconnectIngNum = 0;
			_isReconnectIng = true;
			int maxReconnectNum = int.Parse(LoadConfigMgr.GetGlobalConfig("maxReconnectNum").value);
			if (maxReconnectNum - _reconnectCount > 0)
			{
				ShowReconnectDialog(maxReconnectNum - _reconnectCount);
				_reconnectCount++;
				DoReLogin(reconnectCallback);
			}
			else
			{
				DoReConnectTimeOut(_reconnectCount, reconnectCallback);
			}
		}

		private void DoReConnectTimeOut(int reconnectCount, Action<LoginModel.ReconnectStatus> reconnectCallback)
		{
			_isReconnectTimeOut = true;
			Debug.Log(string.Format("[Reconnect] reconnect:{0} , u must back to login scene and relogin yourself.....", reconnectCount));
			if (Constant.MAX_RECONNECT_COUNT + 1 == reconnectCount)
			{
				LayerManager.CloseLayerJustName(new Intent(LayerType.EmptyDialogLayer), true);
			}
			UITools.DispatchMessage("BattleReconnectController.ReconnectTimeOutEvent", Array.Empty<object>());
			UITools.ShowQuitGameDialog(LanguageMgr.LanguageUI("system_4"), delegate
			{
				LayerManager.CloseLayerJustName(new Intent(LayerType.AlertDialogLayer), true);
				ClearData();
			});
			reconnectCallback?.Invoke(LoginModel.ReconnectStatus.RECON_TIMEOUT);
		}

		private void ShowReconnectDialog(int reconnectNum)
		{
			UITools.HideCommonLoadingIcon();
			UITools.HideCommonWeakNetError();
			UITools.ShowReConnectDialog(reconnectNum);
		}

		private void IncreaseReconnectCount()
		{
			_reconnectCount++;
		}

		public void ResetReconnectVariable()
		{
			_reconnectCount = 0;
			_isReconnectIng = false;
		}

		public bool IsReconnectIng()
		{
			if (!_isReconnectIng)
			{
				return false;
			}
			_checkReconnectIngNum++;
			if (_checkReconnectIngNum < _maxCheckReconnectIngNum)
			{
				return true;
			}
			_checkReconnectIngNum = 0;
			_reconnectCount = 0;
			_isReconnectIng = false;
			return false;
		}

		public bool IsReconnectTimeOut()
		{
			return _isReconnectTimeOut;
		}

		public void SetReconnectTimeOut()
		{
			_isReconnectTimeOut = true;
		}

		public void LoginStep(LoginModel.LoginStep step)
		{
			Debug.LogWarning(string.Format("LoginStep {0}", step));
			UITools.DispatchMessage("LoginController.LoginStepEvent", (int)step);
		}

		private void DoReLogin(Action<LoginModel.ReconnectStatus> reconnectCallback)
		{
			UITools.DispatchMessage(BattleReconnectController.DisconnectEvent, Array.Empty<object>());
			int svrId = PlayerPrefs.GetInt("ServerID");
			Singleton<LoginController>.Ref().StartLogin(GameSceneManager.GMonoBehaviourObj, svrId, true, delegate(ClientSocket.EStatus status)
			{
				// <>c__DisplayClass50_0.<DoReLogin>b__0 (socket thread)
				if (status == ClientSocket.EStatus.CONN_ERR)
				{
					Debug.Log("reconnect fail!!!");
					DoOnMainThread.ExecuteOnMainThread.Enqueue(delegate
					{
						reconnectCallback?.Invoke(LoginModel.ReconnectStatus.RECON_FAIL);
					});
				}
				else if (status == ClientSocket.EStatus.CONN_OK)
				{
					Debug.Log("reconnect success!!!");
					reconnectCallback?.Invoke(LoginModel.ReconnectStatus.RECON_OK);
					_reconnectCount = 0;
					_isReconnectIng = false;
					DoOnMainThread.ExecuteOnMainThread.Enqueue(delegate
					{
						LayerManager.CloseLayerJustName(new Intent(LayerType.EmptyDialogLayer), true);
					});
				}
			});
		}

		private bool OnRsp1010(AddField extMessage, Stream stream)
		{
			response1010 response = response1010.Parser.ParseFrom(stream);
			request1010 request = new request1010();
			request.ServerTime = response.ServerTime;
			_mPBNetMgr.SendMessage(PID1010, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
			return true;
		}

		public void OnReq1010(string lang)
		{
			request1011 request = new request1011();
			request.LanguageStr = lang;
			_mPBNetMgr.SendMessage(PID1011, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		public void OnReq1012(string uid)
		{
			request1012 request = new request1012();
			request.Uuid = uid;
			_mPBNetMgr.SendMessage(PID1012, request, null, false, PBNetMgr.EnumLoadingStyle.CommonLoading);
		}

		private bool OnRsp1012(AddField extMessage, Stream stream)
		{
			response1012 response = response1012.Parser.ParseFrom(stream);
			UITools.DispatchMessage("LoginController.CheckPlayerInfoEvent", response.Role);
			return true;
		}

		private void InitData(response1002 response)
		{
			Singleton<TimeTools>.Ref().UpdateServerTime((long)response.Nowtime * 1000);
			Singleton<LoginModel>.Ref().ServerVersion = response.Serverversion;
			if (response.Pyr != null)
			{
				AwardController.OnClear();
				Singleton<NoticeModel>.Ref().Clear();
				Singleton<CardModel>.Ref().Clear();
				Singleton<NewArenaModel>.Ref().Clear();
				Singleton<MainUIModel>.Ref().Clear();
				Singleton<PlayerNameModel>.Ref().Clear();
				Singleton<ActivityModel>.Ref().Clear();
				Singleton<Game.Manager.RedMgr.RedPointModel>.Ref().Clear();
				Singleton<PlayerModel>.Ref().InitCheeseData();
				Singleton<PlayerModel>.Ref().ParsePlayerInfo(response.Pyr.Actinfo, response.Pyr.Baseinfo);
				Singleton<PlayerModel>.Ref().AddCoolDown(response.Pyr.Cools);
				Singleton<CardModel>.Ref().InitCardInfos(response.Pyr.Cards);
				Singleton<TalentModel>.Ref().Init();
				Singleton<CardModel>.Ref().InitHeroCards(response.Pyr.Roles);
				Singleton<CardModel>.Ref().InitEquipCards(response.Pyr.Equips);
				Singleton<ItemModel>.Ref().InitItems(response.Pyr.Bagitems);
				Singleton<FlashCardModel>.Ref().Init(response.Pyr.Bagitems);
				Singleton<AchieveTaskModel>.Ref().Init(response.Pyr.Bagitems);
				Singleton<CardModel>.Ref().InitUnActiveCardItem();
				Singleton<TeamLineupModel>.Ref().InitTeamLineup(response.Pyr.Lineups);
				Singleton<NewArenaModel>.Ref().ParseStandard(response.Pyr.Standard);
				Singleton<NewArenaModel>.Ref().ParseRanking(response.Pyr.Ranking);
				Singleton<NewArenaModel>.Ref().ParseNewArena(response.Pyr.NewArena);
				Singleton<ActiveTaskModel>.Ref().ParseActive(response.Pyr.Active);
				Singleton<PeakModel>.Ref().NewPeak = response.Pyr.NewPeak;
				Singleton<MailModel>.Ref().Add(response.Pyr.Mails);
				Singleton<FriendModel>.Ref().InitAddFriend(response.Pyr.Friends, response.Pyr.RecentOpponents, response.Pyr.ApplyFriends);
				Singleton<TutorialModel>.Ref().InitTutorial(response.Pyr.Tutorials);
				Singleton<MomentModel>.Ref().CardExchangeModel.Parse(response.Pyr.Swaps);
				Singleton<MomentModel>.Ref().FightingOneDuel.Parse(response.Pyr.Duels);
				Singleton<ShopModel>.Ref().ParseDrawCardTimes(response.Pyr.NewShop.DrawCardTimes);
				Singleton<ShopModel>.Ref().Init(response.Pyr.NewShop.DrawCards);
				Singleton<AchieveTaskModel>.Ref().ParseBaseCostMoney(response.Pyr.NewShop.CurrencyNum);
				Singleton<NoticeModel>.Ref().InitActivityUserData(response.Pyr.Activitys);
				Singleton<AchieveTaskModel>.Ref().ParseAchieve(response.Pyr.Tasks);
				Singleton<AchieveTaskController>.Ref().InitAchievementTask(response.Pyr.AchievementTask);
			}
			Singleton<MarqueeModel>.Ref().Parse(response.Marquees);
		}
	}
}
