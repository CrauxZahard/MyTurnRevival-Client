// Ported from the 2.1 arm64 build (Game.UI.Logic.UxMainQuestionnaireLayer). All methods ported.
using System.Collections.Generic;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UxMainQuestionnaireLayer : BaseDialogLayer
	{
		public RectTransform ItemTran;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			int awardId = int.Parse(LoadConfigMgr.GetGlobalConfig("battleCountAward").value);
			Cfg_Award_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader;
			List<ItemModel.Item> items = reader.BuildAwardItemList(awardId);
			foreach (ItemModel.Item item in items)
			{
				UICommonItemIcon icon = UxShareManager.CreateShareUI<UICommonItemIcon>("ItemIcon", ItemTran.transform);
				icon.Init(item.id, item.num);
			}
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		public void OnClickConfirm()
		{
			Singleton<PlayerController>.Ref().OnReq1603();
			LayerManager.CloseLayer();
		}
	}
}
