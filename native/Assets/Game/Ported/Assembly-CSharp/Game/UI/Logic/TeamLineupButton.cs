// Ported from the 2.1 arm64 build (Game.UI.Logic.TeamLineupButton incl. <>c). All methods ported.
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class TeamLineupButton : MonoBehaviour
	{
		public GameObject BtnLock;

		public GameObject RedPoint;

		public GameObject Lable;

		public int BtnIndex;

		private string _teamLineUpRedPointKey;

		private TeamLineupModel.TeamLineupChooseType _battleType;

		private void Awake()
		{
			Register();
			_teamLineUpRedPointKey = string.Format("teamLineUpRedPoint_{0}_{1}", Singleton<PlayerModel>.Ref().AccountInfo.userId, BtnIndex);
		}

		private void Start()
		{
			CheckShowLock();
			CheckShowRedPoint();
		}

		public void SetBattleType(TeamLineupModel.TeamLineupChooseType battleType)
		{
			_battleType = battleType;
		}

		private void OnDestroy()
		{
			UnRegister();
		}

		private void Register()
		{
			UITools.ReceiveMessage("Rsp2066", OnRefreshUI);
			UITools.ReceiveMessage("Rsp2061", OnRefreshUI);
		}

		private void UnRegister()
		{
			UITools.RemoveMessage("Rsp2066", OnRefreshUI);
			UITools.RemoveMessage("Rsp2061", OnRefreshUI);
		}

		private void OnRefreshUI(object[] param)
		{
			CheckShowLock();
			CheckShowRedPoint();
		}

		private void RefreshUI()
		{
			CheckShowLock();
			CheckShowRedPoint();
		}

		public bool IsVip()
		{
			return Singleton<ActiveTaskModel>.Ref().curActive.pState;
		}

		private void CheckShowLock()
		{
			Debug.Log(string.Format("IsVip()=={0}", IsVip()));
			BtnLock.SetActive(!IsVip());
			Lable.SetActive(IsVip());
		}

		private void CheckShowRedPoint()
		{
			RedPoint.SetActive(IsVip() && PlayerPrefs.GetInt(_teamLineUpRedPointKey, 0) == 0);
		}

		public void TeamLineupButtonRedPoint()
		{
			if (RedPoint.activeSelf)
			{
				PlayerPrefs.SetInt(_teamLineUpRedPointKey, 1);
				RedPoint.SetActive(false);
			}
		}

		public void OnClickTeamLineupButton()
		{
			if (_battleType == TeamLineupModel.TeamLineupChooseType.Exchange)
			{
				return;
			}
			UITools.ShowConfirmBlock(LanguageMgr.LanguageUI("ui_lobby_teamlineup_39"), delegate
			{
				Singleton<ActiveTaskController>.Ref().ShowBattlePassBuyToast();
			});
		}
	}
}
