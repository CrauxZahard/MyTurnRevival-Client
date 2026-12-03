// Ported from the 2.1 arm64 build (Game.UI.Logic.UIItemListLayer). All methods ported.
using System;
using System.Collections.Generic;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIItemListLayer : BaseDialogLayer
	{
		public const string TitleKey = "Title";

		public const string AwardKey = "Award";

		public const string OnClickCallBackKey = "OnClickCallBack";

		public Text Title;

		public Text TextInfo;

		public ScrollRect ItemScrollRect;

		public RectTransform ContentTrans;

		public GridLayoutGroup Grid;

		public Transform EffectTrans;

		private const string EFFECT_ITEM = "GetItemEffect";

		private Action _onClickCallBack;

		private Transform _scrollTrans;

		private const float POS_Y = 35f;

		private Vector2 _defaultPos = Vector2.zero;

		private AwardModel _awardModel;

		private void Awake()
		{
			_scrollTrans = ItemScrollRect.transform;
			_defaultPos = _scrollTrans.localPosition;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_awardModel = extras.GetObject<AwardModel>("Award");
				_onClickCallBack = (Action)extras.GetObject("OnClickCallBack");
				string title = extras.GetString("Title");
				if (Title.text != null)
				{
					Title.text = string.IsNullOrEmpty(title) ? LanguageMgr.LanguageUI("common_title_awards") : title;
				}
			}
			if (_awardModel == null || ItemScrollRect == null)
			{
				return;
			}
			List<CardModel.ItemCard> items = _awardModel.OverviewItemList;
			if (items == null || items.Count < 1)
			{
				return;
			}
			foreach (CardModel.ItemCard item in items)
			{
				ShowInfoText(item.id);
				GameObject award = UxShareManager.CreateAward(item.id, item.num, ItemScrollRect.content.transform, false, false, false);
				if (award != null)
				{
					AddEffect(EffectTrans);
				}
			}
			int columns = Mathf.Min(Grid.constraintCount, items.Count);
			int rows = (columns + items.Count - 1) / columns;
			ContentTrans.sizeDelta = new Vector2(ContentTrans.sizeDelta.x, (Grid.cellSize.y + Grid.spacing.y) * (float)rows + (float)Grid.padding.top + (float)Grid.padding.bottom);
			_scrollTrans.localPosition = new Vector3(_defaultPos.x, rows < 2 ? 35f : _defaultPos.y);
			ItemScrollRect.movementType = rows <= 1 ? ScrollRect.MovementType.Clamped : ScrollRect.MovementType.Elastic;
			Grid.childAlignment = rows <= 1 ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter;
		}

		public override void OnResume()
		{
			base.OnResume();
		}

		protected override void OnLayerResult(int requestCode, int resultCode, Intent data)
		{
			base.OnLayerResult(requestCode, resultCode, data);
		}

		public override void OnExit()
		{
			base.OnExit();
			if (_onClickCallBack != null)
			{
				_onClickCallBack();
			}
		}

		public void OnClickConfirm()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_ItemList_Prefab), true);
		}

		public void OnClickNext()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_ItemList_Prefab), true);
		}

		private void AddEffect(Transform parent)
		{
			UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("GetItemEffect"), parent, false);
		}

		private void ShowInfoText(int itemID)
		{
			if (TextInfo == null)
			{
				return;
			}
			Cfg_Item_JsonData cfg = Cfg_Item_JsonReader.GetConfig(itemID);
			if (cfg != null)
			{
				// The original only evaluates the item type here (the rest of the body was compiled away).
				cfg.GetItemType();
			}
		}
	}
}
