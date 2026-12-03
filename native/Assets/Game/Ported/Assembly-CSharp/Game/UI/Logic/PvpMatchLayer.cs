// Ported from the 2.1 arm64 build (Game.UI.Logic.PvpMatchLayer). All methods ported, incl. the <ShowTimer>d__22
// coroutine and the ctor initializers. OnEnter's switch on the battle type: jump table read from the .so.
// The BGM calls go through FmodComponent as in the original (FMOD is a no-op in the revival).
using System.Collections;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class PvpMatchLayer : BaseLayer
	{
		public Text TextTime;

		public Text TextTips;

		public Text TextButtonName;

		private readonly int UpdateTipsTime = 5;

		private int _leftTime;

		private WaitForSeconds _oneSec = new WaitForSeconds(1f);

		private Cfg_LoadingTips_JsonReader _cfgReader;

		private Cfg_LoadingTips_JsonData _cfg;

		public Image ImgBg;

		private BattleType _battleType;

		private readonly string ImgBgPath = "SglPic_Match_BgImg";

		private void InitImageBg()
		{
			if (ImgBg != null)
			{
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(ImgBgPath));
				if (sprite != null)
				{
					ImgBg.sprite = sprite;
				}
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			InitImageBg();
			_battleType = (BattleType)intent.GetExtras().GetInt("battleType");
			switch (_battleType)
			{
			case BattleType.Training:
			case BattleType.Standard:
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.StandardModeMatch);
				break;
			case BattleType.Peak:
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.ArenaMatch);
				break;
			case BattleType.Ranking:
				Singleton<PlayerController>.Ref().OnReq1605(Constant.EnumGameModelType.RankMatch);
				break;
			}
			InitLoadingTipsConfig();
			SetTime(_leftTime);
			FmodComponent.Instance.StopBGM();
			FmodComponent.Instance.PlayBGMByKey(Game.Manager.AudioType.Main.MatchLoop.ToString(), null);
			StopCoroutine("ShowTimer");
			StartCoroutine(ShowTimer());
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("BattleReconnectController.ReconnectEvent", OnRspReconn);
			UITools.ReceiveMessage("MainUIController.OnMatchingEvent", OnMatchingEvent);
		}

		private void OnRspReconn(params object[] param)
		{
			LayerManager.CloseLayerByName(m_Intent);
			CloseMatchLayer();
		}

		public override void OnExit()
		{
			base.OnExit();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			UITools.RemoveMessage("BattleReconnectController.ReconnectEvent", OnRspReconn);
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus)
			{
				OnClickClose();
			}
		}

		private void InitLoadingTipsConfig()
		{
			_cfgReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_LoadingTips_Json.json") as Cfg_LoadingTips_JsonReader;
		}

		private string GetLoadingTips()
		{
			int key = Random.Range(1, _cfgReader.DataInFile.Count + 1);
			if (_cfgReader.DataInFile.TryGetValue(key, out _cfg))
			{
				return _cfg.info;
			}
			return string.Empty;
		}

		private void SetTime(int time)
		{
			TextTime.text = string.Format(LanguageMgr.LanguageUI("pvp_match_time"), time);
		}

		private void SetTips()
		{
			if (_leftTime % UpdateTipsTime == 0)
			{
				TextTips.text = GetLoadingTips();
			}
		}

		private IEnumerator ShowTimer()
		{
			while (true)
			{
				SetTips();
				SetTime(_leftTime);
				_leftTime++;
				yield return _oneSec;
			}
		}

		public void OnClickClose()
		{
			TextButtonName.text = LanguageMgr.LanguageUI("UI_Lobby_Match_Prefab_3");
			FmodComponent.Instance.StopAllAudio();
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn004.ToString(), null, false, true);
			CloseMatchLayer();
		}

		private void CloseMatchLayer()
		{
			StopCoroutine("ShowTimer");
			Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.CancelMatch, _battleType, null);
			FmodComponent.Instance.PlayBGMByKey(Game.Manager.AudioType.Main.UxMain.ToString(), null);
		}

		private void OnMatchingEvent(object[] param)
		{
			NewArenaModel.MatchType matchType = (NewArenaModel.MatchType)param[0];
			bool haveBattle = (bool)param[2];
			if (matchType == NewArenaModel.MatchType.CancelMatch)
			{
				Debug.LogWarning(string.Format("OnMatchingEvent itype:{0}, haveBattle:{1}", NewArenaModel.MatchType.CancelMatch, haveBattle));
				if (!haveBattle)
				{
					LayerManager.CloseLayerByName(m_Intent);
				}
			}
		}
	}
}
