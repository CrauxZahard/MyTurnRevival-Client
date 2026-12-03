// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleCardHistoryDialog). All methods ported (Awake, Start and
// OnAddHistoryCard are empty in the original).
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UIBattleCardHistoryDialog : BaseDialogLayer
	{
		public RectTransform TranRoot;

		public RectTransform TranPreview;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage("RoleEvent.AddHistoryCard", OnAddHistoryCard);
		}

		private void OnAddHistoryCard(object[] param)
		{
		}
	}
}
