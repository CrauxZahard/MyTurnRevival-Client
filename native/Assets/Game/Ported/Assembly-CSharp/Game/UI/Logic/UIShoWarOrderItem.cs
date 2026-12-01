// Ported from the 2.1 arm64 build (Game.UI.Logic.UIShoWarOrderItem). All methods ported.
// Revival: none.
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIShoWarOrderItem : MonoBehaviour
	{
		public Text Name;

		public Text Price;

		private Active _curActive;

		private void Awake()
		{
			UITools.ReceiveMessage("MainUIController.RefreshWarOrderEvent", RefreshUI);
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("MainUIController.RefreshWarOrderEvent", RefreshUI);
		}

		private void Start()
		{
			InitUI();
		}

		private void InitUI()
		{
			_curActive = Singleton<ActiveTaskModel>.Ref().curActive;
			SetTxtStr(Name, LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_10"));
			SetTxtStr(Price, LanguageMgr.LanguageUI(_curActive.pState ? "UI_Shop_UIShoWarOrderItem_1" : "UI_Shop_UIShoWarOrderItem_2"));
		}

		private void RefreshUI(params object[] param)
		{
			InitUI();
		}

		private void SetTxtStr(Text txt, string str)
		{
			if (txt != null)
			{
				txt.text = str;
			}
		}

		public void OnBuyClicked()
		{
			if (_curActive.pState)
			{
				UITools.ShowAlert(LanguageMgr.LanguageUI("UI_Shop_UIShoWarOrderItem_3"), null, "");
				return;
			}
			Intent intent = new Intent(LayerType.UI_BuyWarOrder_Prefab);
			intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
			Bundle bundle = new Bundle();
			bundle.PutInt("WarOrderSeasonID", _curActive.month);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}
	}
}
