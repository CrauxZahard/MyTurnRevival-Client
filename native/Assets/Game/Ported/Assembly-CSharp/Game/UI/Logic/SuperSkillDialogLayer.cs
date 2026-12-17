// Ported from the 2.1 arm64 build (Game.UI.Logic.SuperSkillDialogLayer incl. <>c and <>c__DisplayClass17_0 as lambdas).
// All methods ported, incl. the .ctor initializer (Offset = Vector2.zero) and TutorialTarget's [Header] (string from
// the .so).
// Revival: none needed (the FmodComponent calls stay; FMOD is a no-op there).
using System.Collections.Generic;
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
	public class SuperSkillDialogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public Text TextMsg2;

		public RectTransform BarTarget;

		[Header("新手目标提示")]
		public RectTransform TutorialTarget;

		public RectTransform SingleTarget;

		public RectTransform MyTeamTarget;

		public RectTransform EnemyTeamTarget;

		public Vector2 Offset = Vector2.zero;

		private Camera _Camera;

		private Vector3 _lastPos;

		private Vector3 _barTargetScale;

		private Transform HeroTarget;

		private Role _role;

		private int _curPlayAudioID;

		private void Awake()
		{
			_Camera = PvpScene.Instance.SceneCamera;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_curPlayAudioID = FmodComponent.Instance.PlayAudioByKey(UIPlaySound.CommonSoundType.FinalAttackSing.ToString());
			_role = (Role)intent.GetExtras().GetObject("role");
			SkillInfoText(_role);
			HeroTarget = _role.heroPos.transform;
			_barTargetScale = BarTarget.localScale;
			_role.heroPos.ShowReadyFx2(true);
		}

		public override void OnExit()
		{
			base.OnExit();
			FmodComponent.Instance.StopAudio(_curPlayAudioID, FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			Singleton<PvpSceneController>.Ref().ClearAllTargetAction();
			_role.heroPos.ShowReadyFx2(false);
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.FinalAttackCancel.ToString(), null, false, true);
		}

		private void SkillInfoText(Role role)
		{
			Cfg_SkillDefine_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader).DataInFile.TryGetValue(int.Parse(role.SuperSkillData.SuperSkillCfgId), out value);
			CardModel.EquipCard equipCard = role.HaveEquip();
			bool isMyTeam = PlayerModel.IsMyTeam(role.TeamId);
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			int playerLv = isMyTeam ? pvpSceneModel.GetMyTeam().playerLv : pvpSceneModel.GetOtherTeam().playerLv;
			ExpressionParam expressionParam = new ExpressionParam();
			expressionParam.CfgSkillDefine = value;
			expressionParam.EquipLv = equipCard?.lv ?? 1;
			expressionParam.CurAtk = ((role != null) ? Singleton<PvpNCardController>.Ref().GetAtkValueAdd(role.Atk, role.SuperSkillData.CardData) : 0);
			expressionParam.CurHp = role?.CurHp ?? 0;
			expressionParam.MaxHp = role?.MaxHp ?? 0;
			expressionParam.CurAnger = role?.Anger ?? 0;
			expressionParam.CurShield = (int)(role?.GetBuffValueAdd("LE18") ?? 0f);
			expressionParam.CurMp = Singleton<PvpSceneModel>.Ref().GetCurMp(true);
			expressionParam.MaxMp = Singleton<PvpSceneModel>.Ref().GetMaxMp(true);
			expressionParam.Damage = () => Singleton<PvpNCardController>.Ref().GetDamageBuffValue(role.SuperSkillData.CardData);
			expressionParam.Energy = () => Singleton<PvpNCardController>.Ref().GetEnergyBuffValue(role.SuperSkillData.CardData);
			expressionParam.Heal = () => Singleton<PvpNCardController>.Ref().GetHealBuffValue(role.SuperSkillData.CardData);
			expressionParam.Shield = () => Singleton<PvpNCardController>.Ref().GetShieldBuffValue(role.SuperSkillData.CardData);
			expressionParam.CardsNowNum = () => Singleton<PvpCardModel>.Ref().GetCards(TeamType.My).Count;
			expressionParam.DeadAtkCellsNum = () => Singleton<PvpSceneModel>.Ref().GetDeadAtkCellsNum(true);
			expressionParam.DeadAllCellsNum = () => Singleton<PvpSceneModel>.Ref().GetDeadAllCellsNum();
			expressionParam.FuncCardStateStack = (int p) => PvpBuffController.GetBuffsStateNum(role.SuperSkillData.CardData.Buffs, p);
			expressionParam.FuncCellStateStack = (int p) => PvpBuffController.GetBuffsStateNum(role?.Buffs, p);
			expressionParam.PlayerLv = playerLv;
			string desc = SkillDescExpression.RunParameterExpr(expressionParam);
			string name = value.name;
			if (role.SuperSkillData.CardData.Lv >= 2)
			{
				name = string.Format("{0}+", name);
			}
			TextMsg.text = string.Format(TextMsg.text, name);
			TextMsg2.text = string.Format(TextMsg2.text, desc);
			SetSkillTargetTips(Singleton<PvpSceneController>.Ref().GetCardType(role.SuperSkillData.CardData));
		}

		// Newbie tutorial only: points at the single target, or shows the team-wide target hints.
		private void SetSkillTargetTips(CardType cardType)
		{
			if (!Singleton<TutorialController>.Ref().IsNewbie)
			{
				return;
			}
			List<Role> selectTargets = PvpSuperSkillModel.GetSelectTargets();
			if (selectTargets == null || selectTargets.Count < 1)
			{
				return;
			}
			if (cardType == CardType.MySelf || cardType == CardType.OtherFrontRow || selectTargets.Count == 1)
			{
				Transform target = (selectTargets[0].heroPos.Actor != null && selectTargets[0].heroPos.Actor.TargetObj != null)
					? selectTargets[0].heroPos.Actor.TargetObj.transform
					: selectTargets[0].heroPos.GetHeadBip();
				SingleTarget.anchoredPosition = WorldToLocalPoint(target.position) + Offset;
				SingleTarget.gameObject.SetActive(true);
			}
			else
			{
				SetMultiTargets(cardType);
			}
		}

		private void SetMultiTargets(CardType cardType)
		{
			switch (cardType)
			{
			case CardType.MyOne:
			case CardType.MyOneNoMe:
			case CardType.MyDieOne:
			case CardType.MyOneIncludeDead:
			case CardType.NotMyOne:
			case CardType.MyAll:
				MyTeamTarget.gameObject.SetActive(true);
				break;
			case CardType.SkillAll:
			case CardType.AllTeamOne:
			case CardType.MyOneOrOtherOneIncludeDead:
				MyTeamTarget.gameObject.SetActive(true);
				EnemyTeamTarget.gameObject.SetActive(true);
				break;
			case CardType.OtherOne:
			case CardType.OtherAll:
				EnemyTeamTarget.gameObject.SetActive(true);
				break;
			}
		}

		private Vector2 WorldToLocalPoint(Vector3 worldPoint)
		{
			Vector2 localPoint = Vector2.zero;
			Vector2 screenPoint = PvpScene.Instance.SceneCamera.WorldToScreenPoint(worldPoint);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(TutorialTarget, screenPoint, PvpScene.Instance.UICamera, out localPoint);
			return localPoint;
		}
	}
}
