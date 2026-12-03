// Ported from the 2.1 arm64 build (Game.Model.BattleModel). Auto-properties only; the .ctor creates SlotInfos, SceneInfo
// and EnvTree.
using System.Collections.Generic;
using Game.Model.Battle;
using Game.Model.Battle.Info;

namespace Game.Model
{
	public class BattleModel
	{
		public enum ECmd
		{
			SET = 0,
			BEHAVIOR_EFFECT = 1,
			BEHAVIOR_ACTION = 2,
			PLAY_EFFECT = 3,
			EVENT_STAT = 4,
			EVENT_MOV = 5,
			EVENT_VAL = 6,
			ROLE_SHOW = 7,
			ADD_NODE = 8,
			CMD_FINISH = 9
		}

		public enum ECmdAttr
		{
			SET = 0,
			VALUE = 1,
			WEIGHT = 2,
			CAMERA = 3,
			TIME_MOV = 4,
			ROLE_SELF = 5,
			ROLE_TARGET = 6,
			ROLE_ACTION = 7,
			POS_SCENE = 8,
			POS_SELF = 9,
			POS_TARGET = 10,
			POS_OFFSET_X = 11,
			POS_OFFSET_Y = 12,
			POS_OFFSET_Z = 13,
			PLAYABLE_PATH = 14,
			ASSET_PATH = 15,
			ADD_STATUS = 16,
			SUB_STATUS = 17,
			SHOW_OPT = 18,
			BONE_PATH = 19,
			NODE_TAG = 20,
			NODE_OPT = 21,
			CMD_OBJ_REF = 22,
			CMD_END_FUN = 23,
			CMD_REF_NUN = 24,
			CMD_BEHAVIOR = 25
		}

		public enum EValue
		{
			ADD_HP = 0,
			SUB_HP = 1,
			SUB_HP_RESIST = 2,
			SUB_HP_RESTRAIN = 3,
			ADD_HPEX = 4,
			SUB_HPEX = 5,
			ADD_BUFF = 6,
			SUB_BUFF = 7,
			UP_BUFF = 8,
			ADD_RAGE = 9,
			SUB_RAGE = 10
		}

		public enum ERoleStat
		{
			NONE = -1,
			NORMAL_IDLE = 0,
			BATTLE_IDLE = 1,
			DEAD = 2,
			HIT = 3,
			STORY_IDLE = 4
		}

		public enum ERolePos
		{
			ORIGIN = 0,
			FRONT = 1,
			BACK = 2,
			HIT = 3,
			ENUM_SIZE = 4
		}

		public enum EShowOpt
		{
			SHOW = 0,
			HIDE = 1,
			ONLY_SHOW = 2,
			ONLY_HIDE = 3,
			ALL_SHOW = 4,
			ALL_HIDE = 5
		}

		public BattleEnvTree EnvTree { get; set; }

		public SceneInfo SceneInfo { get; set; }

		public List<SlotInfo> SlotInfos { get; set; }

		public BattleModel()
		{
			SlotInfos = new List<SlotInfo>();
			SceneInfo = new SceneInfo();
			EnvTree = new BattleEnvTree();
		}
	}
}
