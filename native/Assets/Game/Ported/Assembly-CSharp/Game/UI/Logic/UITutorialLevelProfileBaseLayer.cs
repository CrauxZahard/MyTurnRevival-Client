// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelProfileBaseLayer). All methods ported. Revival: none needed.
using Tools;
using System;
using System.Collections.Generic;
using Game.Model;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public abstract class UITutorialLevelProfileBaseLayer : BaseDialogLayer
	{
		public GameObject ClickeToContinue;

		public Button ClickeToContinueButton;

		public const string CardDetailListKey = "CardDetailListKey";

		public const string CallbackKey = "Callback";

		private const float TOUCHABLE_INTERVAL = 2f;

		private const string AUTO_TOUCHABLE_FUNC = "AutoTouchable";

		protected List<CardModel.CardDetail> _cardDetailList;

		protected Action _callback;

		protected bool IsTouchEnabled
		{
			get
			{
				return ClickeToContinueButton.enabled;
			}
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				_cardDetailList = extras.GetObject("CardDetailListKey") as List<CardModel.CardDetail>;
				_callback = extras.GetObject<Action>("Callback");
			}
			SetTouchEnabled(false);
			InitUI();
			Invoke("AutoTouchable", 2f);
		}

		protected abstract void InitUI();

		protected abstract LayerType LayerType();

		protected void OnCloseLayer()
		{
			CancelInvoke("AutoTouchable");
			if (_callback != null)
			{
				_callback();
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType()), true);
		}

		private void AutoTouchable()
		{
			SetTouchEnabled(true);
		}

		protected void SetTouchEnabled(bool enabled = true)
		{
			ClickeToContinueButton.enabled = enabled;
			ClickeToContinue.SetActive(enabled);
		}

		public virtual void OnClose()
		{
			OnCloseLayer();
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			OnCloseLayer();
		}
	}
}
