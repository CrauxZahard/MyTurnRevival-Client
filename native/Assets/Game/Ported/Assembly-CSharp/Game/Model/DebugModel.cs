// Ported from the 2.1 arm64 build (Game.Model.DebugModel). All methods ported. Revival: none needed.
using Game.Controller;
using Game.Model.PVP;
using Game.UI.Logic;
using Tools;

namespace Game.Model
{
	public class DebugModel : BaseModel
	{
		private bool ms_IsShowPlayer = true;

		private bool ms_IsShowScene = true;

		private bool ms_IsShowBattleUI = true;

		private bool ms_IsShowCard = true;

		private bool ms_IsShowFx = true;

		private bool ms_IsShowFPS;

		public bool IsShowPlayer
		{
			get
			{
				return ms_IsShowPlayer;
			}
			set
			{
				if (ms_IsShowPlayer == value)
				{
					return;
				}
				ms_IsShowPlayer = value;
				if (PvpScene.Instance == null || PvpScene.Instance.fightRoot == null)
				{
					return;
				}
				for (int i = 0; i < PvpScene.Instance.fightRoot.heroPositions.Length; i++)
				{
					HeroPos heroPos = PvpScene.Instance.fightRoot.heroPositions[i];
					if (heroPos != null)
					{
						heroPos.RefreshDebugModelSetting();
					}
				}
			}
		}

		public bool IsShowBattleUI
		{
			get
			{
				return ms_IsShowBattleUI;
			}
			set
			{
				if (ms_IsShowBattleUI != value)
				{
					ms_IsShowBattleUI = value;
					Singleton<DebugController>.Ref().DispatchShowBattleUIChange();
				}
			}
		}

		public bool IsShowScene
		{
			get
			{
				return ms_IsShowScene;
			}
			set
			{
				if (ms_IsShowScene != value)
				{
					ms_IsShowScene = value;
					if (!(PvpScene.Instance == null) && !(PvpScene.Instance.sceneObjRoot == null))
					{
						PvpScene.Instance.sceneObjRoot.SetActive(ms_IsShowScene);
					}
				}
			}
		}

		public bool IsShowCard
		{
			get
			{
				return ms_IsShowCard;
			}
			set
			{
				if (ms_IsShowCard != value)
				{
					ms_IsShowCard = value;
					Singleton<PvpNCardController>.Ref().HideCardArea(!ms_IsShowCard);
					Singleton<PvpNCardController>.Ref().HideEnemyCardArea(!ms_IsShowCard);
				}
			}
		}

		public bool IsShowFx
		{
			get
			{
				return ms_IsShowFx;
			}
			set
			{
				if (ms_IsShowFx == value)
				{
					return;
				}
				ms_IsShowFx = value;
				if (PvpScene.Instance == null || PvpScene.Instance.fightRoot == null)
				{
					return;
				}
				for (int i = 0; i < PvpScene.Instance.fightRoot.heroPositions.Length; i++)
				{
					HeroPos heroPos = PvpScene.Instance.fightRoot.heroPositions[i];
					if (heroPos == null || heroPos.bindRole == null)
					{
						continue;
					}
					for (int j = 0; j < heroPos.bindRole.Buffs.Count; j++)
					{
						if (!(heroPos.bindRole.Buffs[j].StateEffectObj == null))
						{
							heroPos.bindRole.Buffs[j].StateEffectObj.gameObject.SetActive(ms_IsShowFx);
						}
					}
				}
			}
		}

		public bool IsShowFPS
		{
			get
			{
				return ms_IsShowFPS;
			}
			set
			{
				if (ms_IsShowFPS != value)
				{
					ms_IsShowFPS = value;
					Singleton<DebugController>.Ref().DispatchShowFPS();
				}
			}
		}
	}
}
