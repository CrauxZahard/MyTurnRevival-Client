// Ported from the 2.1 arm64 build (Game.Controller.PvpCardController). All methods ported.
// Revival: none here (the FmodComponent calls stay; FMOD itself is a no-op in the revival).
using System;
using Game.Manager;
using Game.Model.PVP;
using Game.UI.Logic;
using Tools;
using UnityEngine;

namespace Game.Controller
{
	public class PvpCardController
	{
		private PvpCardModel mCardModel = Singleton<PvpCardModel>.Ref();

		private PvpSceneModel mPvpSceneModel = Singleton<PvpSceneModel>.Ref();

		private PvpSceneController mPvpSceneController = Singleton<PvpSceneController>.Ref();

		private int _curPlayAudioID;

		public bool CheckGameFinish()
		{
			if (Singleton<PvpSceneModel>.Ref().battleStatus != BattleStatus.None)
			{
				return !Singleton<PvpSceneModel>.Ref().IsTv;
			}
			return false;
		}

		public bool CheckLockCardTouch()
		{
			return Singleton<PvpCardModel>.Ref().LockCardTouch;
		}

		public void LockTouchCard()
		{
			mCardModel.LockCardTouch = true;
		}

		public void UnLockTouchCard()
		{
			mCardModel.LockCardTouch = false;
		}

		public void LockTouchDrag()
		{
			mCardModel.LockCardDrag = true;
		}

		public void UnLockTouchDrag()
		{
			mCardModel.LockCardDrag = false;
		}

		public void StopDragCardAudio()
		{
			FmodComponent.Instance.StopAudio(_curPlayAudioID, FMOD.Studio.STOP_MODE.IMMEDIATE);
		}

		public void PlayCard(Card card, Role touchRole)
		{
			if (PvpScene.Instance == null || PvpScene.Instance.fightRoot == null)
			{
				return;
			}
			Role ownerRole = mPvpSceneModel.GetRole(card.OwnerCellId);
			string defCellId;
			string defTeamId;
			if (touchRole != null)
			{
				defCellId = touchRole.CellId;
				defTeamId = touchRole.TeamId;
			}
			else
			{
				defCellId = string.Empty;
				defTeamId = string.Empty;
			}
			if (ownerRole != null && card.Owner != 0)
			{
				mPvpSceneController.ReqUseCardEvent(card.Id, ownerRole.TeamId, ownerRole.CellId, defTeamId, defCellId);
			}
			else
			{
				mPvpSceneController.ReqUseCardEvent(card.Id, "", "", defTeamId, defCellId);
			}
		}

		public GameObject PlayTurnAnim(bool turnMe, Action callBack = null)
		{
			if (turnMe)
			{
				return AnimatorTools.CreateAnimatorEvent(LoadConfigMgr.GetResourceCode(PvpCardModel.RoundTurnPath), callBack).gameObject;
			}
			if (callBack != null)
			{
				callBack();
			}
			return null;
		}

		public void ShowHeroReadyAction(int roleId, int teamIndex)
		{
			if (roleId == 0 || PvpScene.Instance == null || PvpScene.Instance.fightRoot == null)
			{
				return;
			}
			Role role = mPvpSceneModel.GetRole(roleId, teamIndex);
			if (role == null)
			{
				return;
			}
			PvpFightRoot fightRoot = PvpScene.Instance.fightRoot;
			if (role.Pos < fightRoot.heroPositions.Length)
			{
				if (role.Status == RoleStatus.Alive)
				{
					HideAllHeroReadyAction();
					fightRoot.heroPositions[role.Pos].ShowReadyFx2(true);
					_curPlayAudioID = FmodComponent.Instance.PlayAudioByKey(UIPlaySound.CommonSoundType.UiCardDrag.ToString());
				}
			}
			else
			{
				Debug.LogWarning(string.Format("hero roleid = {0}, position is {1}, out of range!", roleId, role.Pos));
			}
		}

		public void HideAllHeroReadyAction()
		{
			PvpFightRoot fightRoot = PvpScene.Instance.fightRoot;
			if (fightRoot == null)
			{
				return;
			}
			Team myTeam = mPvpSceneModel.GetMyTeam();
			if (myTeam == null)
			{
				return;
			}
			Role[] roles = myTeam.Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				Role role = roles[i];
				if (role != null)
				{
					fightRoot.heroPositions[role.Pos].ShowReadyFx1(false);
					fightRoot.heroPositions[role.Pos].ShowReadyFx2(false);
				}
			}
			FmodComponent.Instance.StopAudio(_curPlayAudioID, FMOD.Studio.STOP_MODE.IMMEDIATE);
		}

		public void CheckCardPower()
		{
			if (mPvpSceneModel.CheckTurnMe())
			{
				UITools.DispatchMessage(CardEvent.CardPowerFull, Array.Empty<object>());
			}
		}

		public void HideCardPower()
		{
			UITools.DispatchMessage("PVP.CardEvent.CardPowerHide", Array.Empty<object>());
		}

		public void DoScriptMethod(GameObject targer, string method, object value)
		{
			if (targer == null)
			{
				return;
			}
			targer.SendMessage(method, value);
		}

		public void DoScriptMethod(GameObject targer, string method)
		{
			DoScriptMethod(targer, method, null);
		}
	}
}
