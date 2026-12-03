// Ported from the 2.1 arm64 build (Game.Controller.FightSkillPerformPlayer). All methods ported, incl. the .ctor field
// initializers; float literals read from the .so.
// Revival: none needed (sounds go through AudioMgr/FmodComponent like everywhere else).
using System.Collections.Generic;
using DG.Tweening;
using Game.Config;
using Game.Logic.Fight;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class FightSkillPerformPlayer
	{
		private List<SkillEffectPerformStep> PerformStepList = new List<SkillEffectPerformStep>();

		private FightPerform OwnerPerform;

		private int curPerformIndex = -1;

		public Cfg_SkillDefine_JsonData skillDefineData;

		public Role Attacker;

		public int AtkTeamIndex = -1;

		public int DefTeamIndex = -1;

		public string SkillUID;

		private const string SuperSkillEffectPath = "Hero_Com_Cast_SuperSkillEffect";

		private const string SuperSkillBackEffectPath = "Hero_Com_Cast_Fx_UniqueSkill";

		private const string EnemySuperSkillBackEffectPath = "Hero_Com_Cast_Fx_UniqueSkill_Enemy";

		public bool IsShowSuperSkillTime;

		private float ShowSuperSkillPassTime;

		private float ShowSuperSkillTotalTime = 1f;

		private float StartPlaySuperSkillPassTime;

		private float StartPlaySuperSkillTotalTime;

		private void OnInitSuperSkillAnimation()
		{
			IsShowSuperSkillTime = skillDefineData.skill_type == 3 && OwnerPerform.IsSkillPerform;
			if (!IsShowSuperSkillTime)
			{
				return;
			}
			if (Attacker == null)
			{
				IsShowSuperSkillTime = false;
				Debug.LogWarningFormat("Init Super Skill Animation Error! Attacker == null. skill id == {0}. close the super skill animation to make perform normally.", skillDefineData.skill_id);
				return;
			}
			Attacker.ResetSkillReadyVoicePlayNum();
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.FinalAttack.ToString());
			SelfRecycle superSkillEffect = AssetBundleManager.Instance.LoadPrefab<SelfRecycle>(LoadConfigMgr.GetResourceCode("Hero_Com_Cast_SuperSkillEffect"));
			if (superSkillEffect != null)
			{
				Attacker.heroPos.BindFx(superSkillEffect.gameObject);
			}
			SuperSkillRef superSkillRef = AssetBundleManager.Instance.LoadPrefab<SuperSkillRef>(LoadConfigMgr.GetResourceCode(Attacker.heroPos.IsEnemy ? "Hero_Com_Cast_Fx_UniqueSkill_Enemy" : "Hero_Com_Cast_Fx_UniqueSkill"));
			if (superSkillRef != null)
			{
				ShowSuperSkillTotalTime = 1.2f;
				StartPlaySuperSkillTotalTime = 0.7f;
				superSkillRef.transform.localPosition = new Vector3(0f, 2f, 13.82f);
				Sprite portrait = AssetBundleManager.Instance.LoadAsset<Sprite>(Attacker.Cfg.GetSuperSkillPortrait(GetAttackerSkinID(Attacker, SkillUID, "")));
				if (portrait != null && superSkillRef.HeroSprites != null)
				{
					for (int i = 0; i < superSkillRef.HeroSprites.Length; i++)
					{
						superSkillRef.HeroSprites[i].sprite = portrait;
					}
				}
			}
			BattlegroundFadeOut();
			ShowSuperSkillPassTime = 0f;
			StartPlaySuperSkillPassTime = 0f;
		}

		private bool OnUpdateSuperSkillAnimation()
		{
			if (!IsShowSuperSkillTime)
			{
				return true;
			}
			ShowSuperSkillPassTime += Time.deltaTime;
			IsShowSuperSkillTime = ShowSuperSkillPassTime <= ShowSuperSkillTotalTime;
			if (!IsShowSuperSkillTime)
			{
				BattlegroundFadeIn();
			}
			return !IsShowSuperSkillTime;
		}

		private void OnUpdateSuperSkillAnimationFinish()
		{
			if (IsShowSuperSkillTime)
			{
				BattlegroundFadeIn();
			}
		}

		private bool OnUpdatePlaySuperSkilln()
		{
			if (!IsShowSuperSkillTime)
			{
				return true;
			}
			StartPlaySuperSkillPassTime += Time.deltaTime;
			return StartPlaySuperSkillPassTime > StartPlaySuperSkillTotalTime;
		}

		private void BattlegroundFadeOut()
		{
			if (!Singleton<DebugModel>.Ref().IsShowScene)
			{
				return;
			}
			DOTween.Kill("BattlegroundFadeIn");
			MeshRenderer[] meshRenderers = PvpScene.Instance.sceneObjRoot.GetComponentsInChildren<MeshRenderer>();
			SpriteRenderer[] spriteRenderers = PvpScene.Instance.sceneObjRoot.GetComponentsInChildren<SpriteRenderer>();
			for (int i = 0; i < meshRenderers.Length; i++)
			{
				meshRenderers[i].material.color = Color.black;
			}
			for (int j = 0; j < spriteRenderers.Length; j++)
			{
				spriteRenderers[j].color = Color.black;
			}
		}

		private void BattlegroundFadeIn()
		{
			if (!Singleton<DebugModel>.Ref().IsShowScene || !(PvpScene.Instance != null))
			{
				return;
			}
			MeshRenderer[] meshRenderers = PvpScene.Instance.sceneObjRoot.GetComponentsInChildren<MeshRenderer>();
			SpriteRenderer[] spriteRenderers = PvpScene.Instance.sceneObjRoot.GetComponentsInChildren<SpriteRenderer>();
			if (meshRenderers != null && meshRenderers.Length >= 1)
			{
				for (int i = 0; i < meshRenderers.Length; i++)
				{
					meshRenderers[i].material.DOColor(Color.white, 0.5f).SetId("BattlegroundFadeIn");
				}
			}
			if (spriteRenderers != null && spriteRenderers.Length >= 1)
			{
				for (int j = 0; j < spriteRenderers.Length; j++)
				{
					spriteRenderers[j].DOColor(Color.white, 0.5f).SetId("BattlegroundFadeIn");
				}
			}
		}

		public static FightSkillPerformPlayer Create(FightPerform perform)
		{
			if (perform == null)
			{
				return null;
			}
			FightSkillPerformPlayer player = new FightSkillPerformPlayer();
			player.OwnerPerform = perform;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader).DataInFile.TryGetValue(perform.SkillCfgId, out player.skillDefineData);
			player.SkillUID = perform.SkillUid;
			player.Attacker = Singleton<PvpSceneModel>.Ref().GetRole(perform.AttackerUid);
			PvpSceneModel sceneModel = Singleton<PvpSceneModel>.Ref();
			if (player.Attacker != null)
			{
				player.AtkTeamIndex = (!sceneModel.teamList[0].TeamId.Equals(player.Attacker.TeamId)) ? 1 : 0;
			}
			else
			{
				Team team = sceneModel.GetTeam(perform.AttackerUid);
				if (team != null)
				{
					player.AtkTeamIndex = (!Singleton<PvpSceneModel>.Ref().teamList[0].TeamId.Equals(team.TeamId)) ? 1 : 0;
				}
			}
			player.DefTeamIndex = (player.AtkTeamIndex == 0) ? 1 : 0;
			for (int i = 0; i < perform.mSkillEffectPerformList.Count; i++)
			{
				SkillEffectPerform skillEffectPerform = perform.mSkillEffectPerformList[i];
				SkillEffectPerformStep step = new SkillEffectPerformStep();
				step.Attacker = Singleton<PvpSceneModel>.Ref().GetRole(perform.AttackerUid);
				step.EffectCfgId = skillEffectPerform.SkillEffectCfgId;
				step.CfgData = skillEffectPerform.SkillEffectData;
				step.IsSingleEffectPerform = skillEffectPerform.IsSingleEffectPerform;
				step.totalTime = (step.CfgData != null) ? step.CfgData.showInterval : 0f;
				player.PerformStepList.Add(step);
				for (int j = 0; j < skillEffectPerform.mAttribEventList.Count; j++)
				{
					step.AddAttribInfo(skillEffectPerform.mAttribEventList[j]);
				}
				step.SetEventList(skillEffectPerform.mEventList);
			}
			player.OnInitSuperSkillAnimation();
			return player;
		}

		public bool Update()
		{
			if (IsShowSuperSkillTime)
			{
				StartPlaySuperSkillPassTime += Time.deltaTime;
				if (StartPlaySuperSkillPassTime <= StartPlaySuperSkillTotalTime)
				{
					return false;
				}
			}
			int skinID = GetAttackerSkinID(Attacker, SkillUID, "");
			if (curPerformIndex == -1)
			{
				if (OwnerPerform.IsSkillPerform && Attacker != null)
				{
					if (Attacker.heroPos != null && Attacker.heroPos.Actor != null && skillDefineData != null)
					{
						if (!string.IsNullOrEmpty(skillDefineData.skillAnim))
						{
							bool isAttack = "Attack".Equals(skillDefineData.skillAnim);
							Attacker.heroPos.Actor.PlayAction(isAttack ? GameActor.ActorAction.Atk : GameActor.ActorAction.Cast, true);
						}
						string skillFx = skillDefineData.GetSkillFx(skinID, Attacker.SpecialStateFlag);
						if (!string.IsNullOrEmpty(skillFx) && Singleton<DebugModel>.Ref().IsShowFx)
						{
							SelfRecycle fx = AssetBundleManager.Instance.LoadPrefab<SelfRecycle>(skillFx);
							if (fx != null)
							{
								Attacker.heroPos.BindFx(fx.gameObject);
							}
						}
						FmodComponent.Instance.PlayAudio(skillDefineData.GetSkillAudio(skinID));
					}
					if (Attacker != null && skillDefineData != null)
					{
						PlaySideFx(skillDefineData.GetLeftFx(skinID, Attacker.SpecialStateFlag), AtkTeamIndex);
						AudioMgr.PlayEffectPath(skillDefineData.GetLeftAudio(skinID));
						PlaySideFx(skillDefineData.GetRightFx(skinID, Attacker.SpecialStateFlag), DefTeamIndex);
						AudioMgr.PlayEffectPath(skillDefineData.GetRightAudio(skinID));
					}
				}
				curPerformIndex = 0;
			}
			else
			{
				if (!PerformStepList[curPerformIndex].Update())
				{
					return false;
				}
				curPerformIndex++;
			}
			if (curPerformIndex >= PerformStepList.Count)
			{
				if (IsShowSuperSkillTime)
				{
					BattlegroundFadeIn();
				}
				OnFinishPlay();
				return true;
			}
			OnUpdateSuperSkillAnimation();
			PerformStepList[curPerformIndex].DoPlay(this);
			return false;
		}

		// PORT: the original inlines this twice in Update (left fx at the attacker team, right fx at the defender team).
		private void PlaySideFx(string fxPath, int teamIndex)
		{
			if (string.IsNullOrEmpty(fxPath) || !Singleton<DebugModel>.Ref().IsShowFx)
			{
				return;
			}
			SelfRecycle fx = AssetBundleManager.Instance.LoadPrefab<SelfRecycle>(fxPath);
			if (!(fx != null))
			{
				return;
			}
			PvpSceneModel sceneModel = Singleton<PvpSceneModel>.Ref();
			if (teamIndex != -1)
			{
				fx.transform.position = sceneModel.GetTeamCenter(sceneModel.teamList[teamIndex]);
			}
			else
			{
				fx.transform.position = sceneModel.GetFightCenter();
			}
			fx.transform.rotation = Quaternion.identity;
			if (teamIndex != sceneModel.MyTeamIndex && teamIndex != -1)
			{
				fx.transform.localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				fx.transform.localScale = Vector3.one;
			}
		}

		public int GetAttackerSkinID(Role attacker, string skillUID, string installerCell = "")
		{
			if (string.IsNullOrEmpty(installerCell))
			{
				if (attacker == null)
				{
					return 0;
				}
				int removeCardSkin = Singleton<PvpNCardController>.Ref().GetRemoveCardSkin(skillUID);
				if (removeCardSkin > 0)
				{
					return removeCardSkin;
				}
				return attacker.SkinID;
			}
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(installerCell);
			if (role != null)
			{
				return role.SkinID;
			}
			return 0;
		}

		public int GetAttackerRoleSpecialStateFlag(Role attacker, string installerCell = "")
		{
			if (!string.IsNullOrEmpty(installerCell))
			{
				attacker = Singleton<PvpSceneModel>.Ref().GetRole(installerCell);
			}
			if (attacker != null)
			{
				return attacker.SpecialStateFlag;
			}
			return -1;
		}

		public void OnFinishPlay()
		{
			for (int i = 0; i < PerformStepList.Count; i++)
			{
				List<DefenderAttribuData> roleDataList = PerformStepList[i].RoleDataList;
				for (int j = 0; j < roleDataList.Count; j++)
				{
					if (roleDataList[j] == null)
					{
						continue;
					}
					Role defeneder = roleDataList[j].Defeneder;
					if (defeneder != null && (defeneder.CurHp == 0 || defeneder.Status != RoleStatus.Die))
					{
						defeneder.CheckRoleStatus();
					}
				}
			}
			Singleton<PvpHistoryCardController>.Ref().ExecuteHistoryCard();
			Singleton<PvpCardModel>.Ref().ReducePlayEnemyFlopCardCount();
			if (!Singleton<FightModel>.Ref().HasFrameMsg())
			{
				Singleton<PvpNCardController>.Ref().DoEnableSkillAction();
			}
		}

		public void OnDispose()
		{
			BattlegroundFadeIn();
		}
	}
}
