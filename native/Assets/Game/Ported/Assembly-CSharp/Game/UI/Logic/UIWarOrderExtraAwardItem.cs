// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIWarOrderExtraAwardItem). All ported.
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIWarOrderExtraAwardItem : MonoBehaviour
	{
		public GameObject ReceiveAwardObj;

		public RectTransform AwardRedPointTran;

		private ActiveTaskModel _activeTaskModel;

		public void Awake()
		{
			_activeTaskModel = Singleton<ActiveTaskModel>.Ref();
		}

		public void OnInit()
		{
			if (_activeTaskModel != null && _activeTaskModel.curActive != null)
			{
				ReceiveAwardObj.SetActive(_activeTaskModel.curActive.extraAwardNum > 0);
				RefreshAwardRedPoint();
			}
		}

		private void RefreshAwardRedPoint()
		{
			int extraAwardNum = _activeTaskModel.curActive.extraAwardNum;
			Singleton<RedPointController>.Ref().CreateRedPoint(AwardRedPointTran, RedPointType.RedImgAndNum, extraAwardNum);
		}

		private bool GetPrelevelFinishAward()
		{
			if (Singleton<ActiveTaskModel>.Ref().ExistsAwardItem(_activeTaskModel.curActive.level, ActiveTaskModel.AwardType.Normal))
			{
				return false;
			}
			if (!_activeTaskModel.curActive.pState)
			{
				return true;
			}
			return !Singleton<ActiveTaskModel>.Ref().ExistsAwardItem(_activeTaskModel.curActive.level, ActiveTaskModel.AwardType.ForPay);
		}

		public void OnClickExtraAward()
		{
			if (_activeTaskModel == null || _activeTaskModel.curActive == null)
			{
				return;
			}
			if (!GetPrelevelFinishAward())
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_BattlePass_Tips05"));
			}
			else if (_activeTaskModel.curActive.extraAwardNum >= 1)
			{
				Singleton<ActiveTaskController>.Ref().OnReq2071();
			}
			else
			{
				PopupRewardTips(LanguageMgr.LanguageUI("UI_BattlePass_Tips08"));
			}
		}

		private void PopupRewardTips(string str)
		{
			RectTransform component = ReceiveAwardObj.transform.GetComponent<RectTransform>();
			UITools.ShowAwardTips(str, component.position, FixedTipsPos(component));
		}

		private Vector2 FixedTipsPos(RectTransform rectTrans)
		{
			if (rectTrans == null)
			{
				return Vector2.zero;
			}
			float y;
			if (rectTrans.pivot.y >= 1f)
			{
				y = 0.5f * rectTrans.sizeDelta.y;
			}
			else if (rectTrans.pivot.y > 0f)
			{
				y = 0f;
			}
			else
			{
				y = -0.5f * rectTrans.sizeDelta.y;
			}
			return new Vector2(rectTrans.sizeDelta.x * 0.5f, y);
		}
	}
}
