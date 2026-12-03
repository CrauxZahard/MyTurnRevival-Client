// Ported from the 2.1 arm64 build (Game.Controller.Battle.BattleCommandParse). All methods ported, incl. the .cctor
// (s_parseHandlers, indexed by BattleModel.ECmd).
// A command is "<ECmd name> <DSL>", e.g. "PLAY_EFFECT ASSET_PATH:x ROLE_SELF:1 ..."; the attribute keys are the
// BattleModel.ECmdAttr names.
using System;
using System.Collections.Generic;
using Game.Model;
using Game.Model.Battle.Cmd;
using Tools;

namespace Game.Controller.Battle
{
	public class BattleCommandParse
	{
		private static Func<Dictionary<string, object>, Base>[] s_parseHandlers = new Func<Dictionary<string, object>, Base>[10]
		{
			ParseSet,
			ParseBehaviorEffect,
			ParseBehavitorAction,
			ParsePlayEffect,
			ParseEventStat,
			ParseEventMov,
			ParseEventVal,
			ParseShowHide,
			ParseAddNode,
			ParseCmdFinish
		};

		private static T CheckValue<T>(Dictionary<string, object> parseResult, string key)
		{
			return (T)Convert.ChangeType(parseResult[key], typeof(T));
		}

		private static Dictionary<string, T> CheckDict<T>(Dictionary<string, object> parseResult, string key)
		{
			Dictionary<string, T> result = new Dictionary<string, T>();
			object value = null;
			if (parseResult.TryGetValue(key, out value))
			{
				Dictionary<string, object> dict = value as Dictionary<string, object>;
				foreach (string k in dict.Keys)
				{
					// The original calls Add or the indexer through the generic context; the keys are unique either way.
					result.Add(k, (T)Convert.ChangeType(dict[k], typeof(T)));
				}
			}
			return result;
		}

		public static Base Parse(string fullCommand)
		{
			BattleModel.ECmd result = BattleModel.ECmd.SET;
			string name = Utility.CheckSubstring(fullCommand, 0, fullCommand.IndexOf(' '));
			if (!Enum.TryParse<BattleModel.ECmd>(name, out result))
			{
				return null;
			}
			Dictionary<string, object> parseResult = BattleDSLParse.Parse(Utility.CheckSubstring(fullCommand, name.Length));
			Base cmd = s_parseHandlers[(int)result](parseResult);
			cmd.CmdID = result;
			return cmd;
		}

		private static Base ParseSet(Dictionary<string, object> parseResult)
		{
			Set set = new Set();
			set.EnvVars = parseResult;
			return set;
		}

		private static Base ParseBehaviorEffect(Dictionary<string, object> parseResult)
		{
			BehaviorEffect behaviorEffect = new BehaviorEffect();
			behaviorEffect.PlayablePath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.PLAYABLE_PATH.ToString());
			behaviorEffect.AssetPath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.ASSET_PATH.ToString());
			behaviorEffect.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			behaviorEffect.Camera = CheckValue<int>(parseResult, BattleModel.ECmdAttr.CAMERA.ToString());
			behaviorEffect.EnvVars = CheckDict<object>(parseResult, BattleModel.ECmdAttr.SET.ToString());
			return behaviorEffect;
		}

		private static Base ParseBehavitorAction(Dictionary<string, object> parseResult)
		{
			BehavitorAction behavitorAction = new BehavitorAction();
			behavitorAction.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			behavitorAction.AssetPath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.ASSET_PATH.ToString());
			behavitorAction.RoleAction = CheckValue<string>(parseResult, BattleModel.ECmdAttr.ROLE_ACTION.ToString());
			behavitorAction.PlayablePath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.PLAYABLE_PATH.ToString());
			return behavitorAction;
		}

		private static Base ParsePlayEffect(Dictionary<string, object> parseResult)
		{
			PlayEffect playEffect = new PlayEffect();
			playEffect.PlayablePath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.PLAYABLE_PATH.ToString());
			playEffect.PosOffsetX = CheckValue<float>(parseResult, BattleModel.ECmdAttr.POS_OFFSET_X.ToString());
			playEffect.PosOffsetY = CheckValue<float>(parseResult, BattleModel.ECmdAttr.POS_OFFSET_Y.ToString());
			playEffect.PosOffsetZ = CheckValue<float>(parseResult, BattleModel.ECmdAttr.POS_OFFSET_Z.ToString());
			playEffect.AssetPath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.ASSET_PATH.ToString());
			playEffect.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			playEffect.PosScene = CheckValue<int>(parseResult, BattleModel.ECmdAttr.POS_SCENE.ToString());
			playEffect.PosSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.POS_SELF.ToString());
			playEffect.Camera = CheckValue<int>(parseResult, BattleModel.ECmdAttr.CAMERA.ToString());
			playEffect.EnvVars = CheckDict<object>(parseResult, BattleModel.ECmdAttr.SET.ToString());
			return playEffect;
		}

		private static Base ParseEventStat(Dictionary<string, object> parseResult)
		{
			EventStat eventStat = new EventStat();
			eventStat.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			eventStat.AddStatus = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ADD_STATUS.ToString());
			eventStat.SubStatus = CheckValue<int>(parseResult, BattleModel.ECmdAttr.SUB_STATUS.ToString());
			return eventStat;
		}

		private static Base ParseEventMov(Dictionary<string, object> parseResult)
		{
			EventMov eventMov = new EventMov();
			eventMov.TimeMov = CheckValue<float>(parseResult, BattleModel.ECmdAttr.TIME_MOV.ToString());
			eventMov.BonePath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.BONE_PATH.ToString());
			eventMov.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			eventMov.PosScene = CheckValue<int>(parseResult, BattleModel.ECmdAttr.POS_SCENE.ToString());
			eventMov.PosTarget = CheckValue<int>(parseResult, BattleModel.ECmdAttr.POS_TARGET.ToString());
			eventMov.RoleTarget = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_TARGET.ToString());
			eventMov.PosOffsetX = CheckValue<float>(parseResult, BattleModel.ECmdAttr.POS_OFFSET_X.ToString());
			eventMov.PosOffsetY = CheckValue<float>(parseResult, BattleModel.ECmdAttr.POS_OFFSET_Y.ToString());
			eventMov.PosOffsetZ = CheckValue<float>(parseResult, BattleModel.ECmdAttr.POS_OFFSET_Z.ToString());
			return eventMov;
		}

		private static Base ParseEventVal(Dictionary<string, object> parseResult)
		{
			EventVal eventVal = new EventVal();
			eventVal.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			eventVal.Weight = CheckDict<float>(parseResult, BattleModel.ECmdAttr.WEIGHT.ToString());
			return eventVal;
		}

		private static Base ParseShowHide(Dictionary<string, object> parseResult)
		{
			ShowHide showHide = new ShowHide();
			showHide.ShowOpt = CheckValue<int>(parseResult, BattleModel.ECmdAttr.SHOW_OPT.ToString());
			showHide.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			showHide.BonePath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.BONE_PATH.ToString());
			return showHide;
		}

		private static Base ParseAddNode(Dictionary<string, object> parseResult)
		{
			AddNode addNode = new AddNode();
			addNode.RoleSelf = CheckValue<int>(parseResult, BattleModel.ECmdAttr.ROLE_SELF.ToString());
			addNode.BonePath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.BONE_PATH.ToString());
			addNode.AssetPath = CheckValue<string>(parseResult, BattleModel.ECmdAttr.ASSET_PATH.ToString());
			addNode.NodeTag = CheckValue<string>(parseResult, BattleModel.ECmdAttr.NODE_TAG.ToString());
			addNode.NodeOpt = CheckValue<int>(parseResult, BattleModel.ECmdAttr.NODE_OPT.ToString());
			return addNode;
		}

		private static Base ParseCmdFinish(Dictionary<string, object> parseResult)
		{
			return new Base();
		}
	}
}
