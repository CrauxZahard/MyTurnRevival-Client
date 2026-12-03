// Ported from the 2.1 arm64 build (Game.UI.Logic.UIItemActivating). All methods ported.
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIItemActivating : UINewCardActivating
	{
		public Transform CardItemTrans;

		public Image CardBack;

		protected CommonCardDetail _commonCardDetail;

		protected override void InitUI()
		{
			base.InitUI();
			InitCardBack();
			if (_cardItem == null)
			{
				return;
			}
			CardModel.CardDetail cardDetail = Singleton<CardModel>.Ref().CreateSingleCardDetail(_cardItem.ID, 0, -1, 0, 1);
			_commonCardDetail = UxShareManager.CreateShareUI<CommonCardDetail>("CommonCardDetail", CardItemTrans);
			_commonCardDetail.Init(cardDetail, false, false);
			_commonCardDetail.transform.SetAsFirstSibling();
		}

		protected void InitCardBack()
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(Singleton<CollectingModel>.Ref().GetInUsingID(CollectingType.CardBack));
			Cfg_CardBack_JsonData cardBackConfig = CollectingModel.GetCardBackConfig((config != null) ? config.para1 : 0);
			CardBack.sprite = UITools.LoadObject<Sprite>((cardBackConfig != null) ? cardBackConfig.cardBack : null);
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_commonCardDetail != null)
			{
				_commonCardDetail.DoRecycle();
				_commonCardDetail = null;
			}
		}

		public override void OnClose()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Item_Activating_Prefab), true);
		}
	}
}
