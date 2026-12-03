// Ported from the 2.1 arm64 build (Game.UI.Logic.UICommonRewardOverviewLayer, incl. <>c__DisplayClass16_0). All methods
// ported, incl. the ctor field initializers.
using System.Collections.Generic;
using DG.Tweening;
using Game.Model;
using Game.UI.UIMgr;
using Mosframe;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICommonRewardOverviewLayer : BaseDialogLayer
	{
		public const string ItemCardListKey = "ItemCardListKey";

		public const string ConstraintColumnCountKey = "ConstraintColumnCountKey";

		public CanvasGroup TitleCanvasGrp;

		public DynamicScrollView ScrollView;

		public Transform TitleTrans;

		public Button CloseButton;

		private const float DELAY_TIME = 0.1f;

		private const float TITLE_ANIM_TIME = 0.22f;

		private const float ITEM_ANIM_TIME = 0.25f;

		private const int MAX_LINES = 4;

		private int _constraintColumnCount = 5;

		private Vector3 _titleTransInitPos = Vector3.zero;

		private const float TitleOffsetY = 30f;

		private List<CardModel.ItemCard> _itemCardList = new List<CardModel.ItemCard>();

		private void Awake()
		{
			_titleTransInitPos = TitleTrans.transform.localPosition;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_itemCardList = extras.GetObject("ItemCardListKey") as List<CardModel.ItemCard>;
				_constraintColumnCount = extras.GetInt("ConstraintColumnCountKey");
			}
			InitUI();
		}

		private void InitUI()
		{
			TitleTrans.localPosition = new Vector3(_titleTransInitPos.x, _titleTransInitPos.y - 30f, 0f);
			TitleTrans.DOLocalMoveY(_titleTransInitPos.y, 0.22f);
			TitleCanvasGrp.alpha = 0f;
			TitleCanvasGrp.DOFade(1f, 0.22f);
			ScrollView.scrollRect.enabled = false;
			CloseButton.enabled = false;
			int columns = Mathf.Min(_constraintColumnCount, _itemCardList.Count);
			int lines = (columns + _itemCardList.Count - 1) / columns;
			DOTween.Sequence().SetDelay(0.1f).Append(TitleTrans.DOLocalMoveY(_titleTransInitPos.y, 0.22f)).Insert(0f, TitleCanvasGrp.DOFade(1f, 0.22f))
				.OnComplete(delegate
				{
					ScrollView.Data = _itemCardList;
					ScrollView.SetTotalItemCount(lines);
				});
			Invoke("SetTouchEnabled", (float)Mathf.Min(lines, 4) * 0.25f);
		}

		private void SetTouchEnabled()
		{
			ScrollView.scrollRect.enabled = true;
			CloseButton.enabled = true;
		}

		public void OnClose()
		{
			LayerManager.CloseLayer();
		}
	}
}
