// Ported from the 2.1 arm64 build (Game.Controller.HeroVoiceTipsController incl. HeroVoiceEnum). All methods ported.
// Revival: none needed.
using System;
using System.Collections.Generic;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class HeroVoiceTipsController
	{
		public enum HeroVoiceEnum
		{
			Voice1 = 0,
			Voice2 = 1,
			Voice3 = 2,
			Voice4 = 3,
			Voice5 = 4,
			Voice6 = 5,
			Voice7 = 6,
			Voice8 = 7,
			Voice9 = 8,
			Voice10 = 9
		}

		private float _lastUpdataTime;

		private float _updataFrequency;

		private int _voiceThinking1Time;

		private int voiceThinking2Time;

		public HeroVoiceTipsController()
		{
			_voiceThinking1Time = int.Parse(LoadConfigMgr.GetGlobalConfig("voiceThinking1Time").value);
			voiceThinking2Time = int.Parse(LoadConfigMgr.GetGlobalConfig("voiceThinking2Time").value);
		}

		public void Clear()
		{
			_lastUpdataTime = 0f;
			_updataFrequency = 0f;
		}

		public void ResetTime()
		{
			_lastUpdataTime = Time.time;
		}

		public void Start()
		{
			_updataFrequency = Time.time;
			_lastUpdataTime = Time.time;
		}

		public void OnDestroy()
		{
			_lastUpdataTime = 0f;
			_updataFrequency = 0f;
		}

		public void Update()
		{
			if (Singleton<PvpInitCardController>.Ref().CheckInitSelectCard())
			{
				return;
			}
			if (Singleton<TutorialModel>.Ref().IsTutorialLevel())
			{
				return;
			}
			float time = Time.time;
			if (time - _updataFrequency < 1f)
			{
				return;
			}
			_updataFrequency = time;
			int elapsed = (int)(time - _lastUpdataTime);
			if (_voiceThinking1Time == elapsed)
			{
				DoThingVoice(HeroVoiceEnum.Voice1);
			}
			else if (voiceThinking2Time == elapsed)
			{
				DoThingVoice(HeroVoiceEnum.Voice2);
			}
		}

		public void DoThingVoice(HeroVoiceEnum voiceType)
		{
			PlayRandomHeroVoice(Singleton<PvpSceneModel>.Ref().CheckTurnMe() ? TeamType.My : TeamType.Other, voiceType);
		}

		public void DoTimingVoice(TeamType ty)
		{
			PlayRandomHeroVoice(ty, HeroVoiceEnum.Voice3);
		}

		public void DoManaVoice(string cellID)
		{
			PlayHeroVoice(cellID, HeroVoiceEnum.Voice4);
		}

		public void DoForbidVoice(string cellID)
		{
			PlayHeroVoice(cellID, HeroVoiceEnum.Voice5);
		}

		public void DoSuperSkillReadyVoice(string cellID)
		{
			if (Singleton<PvpSceneModel>.Ref().battleStatus != BattleStatus.None)
			{
				return;
			}
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(cellID);
			if (!role.CheckCanPlaySkillReadyVoice())
			{
				return;
			}
			role.AddSkillReadyVoicePlayNum();
			if (role.heroPos.container.transform.GetComponentInChildren<HeroVoiceAndTips>() != null)
			{
				return;
			}
			PlayHeroVoice(cellID, HeroVoiceEnum.Voice6);
		}

		public void DoHeroDieVoice(string cellID)
		{
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(cellID);
			if (role == null || role.Status != RoleStatus.Die)
			{
				return;
			}
			bool isMy = Singleton<PvpSceneModel>.Ref().GetMyTeam().TeamId == role.TeamId;
			string voice = role.Cfg.GetDieVoice(role.SkinID);
			if (isMy)
			{
				AudioMgr.PlayVocal(voice);
			}
			else
			{
				AudioMgr.PlayVocal2(voice);
			}
		}

		public void DoHeroHurtVoice(string cellID, float delay = 0f)
		{
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(cellID);
			if (role == null || role.Status != RoleStatus.Alive)
			{
				return;
			}
			int index = UnityEngine.Random.Range(0, 3);
			string voice = role.Cfg.GetHitVoice1(role.SkinID);
			switch (index)
			{
			case 0:
				voice = role.Cfg.GetHitVoice1(role.SkinID);
				break;
			case 1:
				voice = role.Cfg.GetHitVoice2(role.SkinID);
				break;
			case 2:
				voice = role.Cfg.GetHitVoice3(role.SkinID);
				break;
			}
			AudioMgr.PlayEffectPathDelay(voice, delay);
		}

		public void DoSuperSkillReadyVoiceByTurn(bool isTureMe)
		{
			PvpSceneModel sceneModel = Singleton<PvpSceneModel>.Ref();
			Team team = isTureMe ? sceneModel.GetMyTeam() : sceneModel.GetOtherTeam();
			if (team == null)
			{
				return;
			}
			Role[] roles = team.Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				Role role = roles[i];
				if (role.Status == RoleStatus.Alive && role.IsAngerFull() && role.GetStateTypeCount(StateType.LE25) == 0)
				{
					Singleton<HeroVoiceTipsController>.Ref().DoSuperSkillReadyVoice(role.CellId);
				}
			}
		}

		public void PlayHeroChat(string cellID, string msg, string voice, Action action)
		{
			if (Singleton<PvpSceneModel>.Ref().battleStatus == BattleStatus.None)
			{
				Role role = Singleton<PvpSceneModel>.Ref().GetRole(cellID);
				if (role != null && !(role.heroPos == null) && !(role.heroPos.container == null) && role.Status != RoleStatus.Die)
				{
					StopOtherToast(role);
					GameObject go = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(HeroVoiceAndTips.HeroVoiceTipsPath), role.heroPos.container.transform, false);
					go.GetComponent<Canvas>().worldCamera = PvpScene.Instance.UICamera;
					HeroVoiceAndTips tips = go.GetComponent<HeroVoiceAndTips>();
					tips.PlayChat(role, msg, voice, action);
					role.heroVoiceAndTips = tips;
					return;
				}
			}
			if (action != null)
			{
				action();
			}
		}

		public void PlayHeroVoice(string cellID, HeroVoiceEnum voiceType)
		{
			if (Singleton<PvpSceneModel>.Ref().battleStatus != BattleStatus.None)
			{
				return;
			}
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(cellID);
			if (role == null || role.heroPos == null || role.heroPos.container == null || role.Status == RoleStatus.Die)
			{
				return;
			}
			StopOtherToast(role);
			GameObject go = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode(HeroVoiceAndTips.HeroVoiceTipsPath), role.heroPos.container.transform, false);
			go.GetComponent<Canvas>().worldCamera = PvpScene.Instance.UICamera;
			HeroVoiceAndTips tips = go.GetComponent<HeroVoiceAndTips>();
			tips.Play(role, voiceType, true);
			role.heroVoiceAndTips = tips;
		}

		public void PlayRandomHeroVoice(TeamType ty, HeroVoiceEnum voiceType)
		{
			if (Singleton<PvpSceneModel>.Ref().battleStatus != BattleStatus.None)
			{
				return;
			}
			PvpSceneModel sceneModel = Singleton<PvpSceneModel>.Ref();
			Team team = (ty != TeamType.My) ? sceneModel.GetOtherTeam() : sceneModel.GetMyTeam();
			if (team == null)
			{
				return;
			}
			List<Role> alive = new List<Role>();
			Role[] roles = team.Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				if (roles[i].Status == RoleStatus.Alive)
				{
					alive.Add(roles[i]);
				}
			}
			if (alive.Count < 1)
			{
				return;
			}
			int index = UnityEngine.Random.Range(0, alive.Count);
			PlayHeroVoice(alive[index].CellId, voiceType);
		}

		private void StopOtherToast(Role role)
		{
			if (role.emojiTips == null)
			{
				return;
			}
			role.emojiTips.Stop();
		}
	}
}
