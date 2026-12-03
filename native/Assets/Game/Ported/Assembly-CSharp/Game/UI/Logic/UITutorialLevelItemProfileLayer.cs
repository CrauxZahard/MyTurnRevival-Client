// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelItemProfileLayer incl. <>c and <InitUI>b__4_0 as lambdas).
// All methods ported, ctor initializer (CardSize 308x464) included. Revival: none needed.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;

namespace Game.UI.Logic
{
	public class UITutorialLevelItemProfileLayer : UITutorialLevelProfileBaseLayer
	{
		public RectTransform LayoutTrans;

		public Vector2 CardSize = new Vector2(308f, 464f);

		private const string CARD_ITEM_PATH = "UI_Common_CardCell_Prefab";

		public override void OnExit()
		{
			base.OnExit();
			RecycleAsset[] componentsInChildren = LayoutTrans.GetComponentsInChildren<RecycleAsset>();
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				Array.ForEach(componentsInChildren, delegate(RecycleAsset asset)
				{
					asset.DoRecycle();
				});
			}
		}

		protected override void InitUI()
		{
			if (_cardDetailList.Count > 0)
			{
				_cardDetailList.ForEach(delegate(CardModel.CardDetail c)
				{
					CreateCardItem(c);
				});
			}
		}

		private GameObject CreateCardItem(CardModel.CardDetail cardDetail)
		{
			RecycleAsset recycleAsset = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(LoadConfigMgr.GetResourceCode("UI_Common_CardCell_Prefab"));
			if (recycleAsset != null)
			{
				UITools.AddChildToParent(LayoutTrans, recycleAsset.transform);
				RectTransform component = recycleAsset.GetComponent<RectTransform>();
				if (component != null)
				{
					component.sizeDelta = CardSize;
				}
				UICardDetailCell component2 = recycleAsset.GetComponent<UICardDetailCell>();
				component2.Init(cardDetail, true, false);
				component2.SetClickAction(OnCardItemClicked);
			}
			// The original tests the reference itself here (not Unity's == null).
			return ((object)recycleAsset == null) ? null : recycleAsset.gameObject;
		}

		protected void OnCardItemClicked(UICardDetailCell cardDetailCell)
		{
			if (base.IsTouchEnabled)
			{
				OnClose();
			}
		}

		protected override LayerType LayerType()
		{
			return Game.UI.UIMgr.LayerType.UI_TutorialLevel_Item_Profile;
		}

		public override void OnClose()
		{
			OnCloseLayer();
			TutorialController.Log(11, Singleton<TutorialModel>.Ref().CurTutorialLevel() - 1);
		}
	}
}
