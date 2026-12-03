// Ported from the 2.1 arm64 build (Game.UI.Logic.UIFriendGroupCardExchangeRarityItem incl. <PlayLimitedAnimation>b__20_0
// as a lambda). All methods ported (incl. ctor field initializers).
// Note: as in the original, OnDestroy kills the bare TWEEN_ID while PlayLimitedAnimation ids its sequence
// TWEEN_ID + Rarity; the button shows SpriteState.pressedSprite while exchanges are left, disabledSprite otherwise.
using System;
using DG.Tweening;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIFriendGroupCardExchangeRarityItem : MonoBehaviour
	{
		public Constant.CardRarity Rarity = Constant.CardRarity.Gold;

		public Button ItemButton;

		public Text ExchangeNumTxt;

		public Text LeftCountTxt;

		public RectTransform HighlightTrans;

		private const string TWEEN_ID = "UIFriendGroupCardExchangeRarityItem.TWEEN_ID";

		private const float SCALE_TIME = 0.4f;

		private int _exchangeNum;

		private int _leftCount;

		private int _limitCount;

		private Action<Constant.CardRarity> _onSelected;

		private void OnDestroy()
		{
			DOTween.Kill(TWEEN_ID);
		}

		public void Init(int exchangeNum, int leftCount, int limitCount, bool highlight = false, Action<Constant.CardRarity> onSelected = null)
		{
			_exchangeNum = exchangeNum;
			_leftCount = leftCount;
			_limitCount = limitCount;
			_onSelected = onSelected;
			InitUI();
			if (highlight)
			{
				SetHighlight();
			}
		}

		public void OnItemSelected()
		{
			if (CheckLimited())
			{
				PlayLimitedAnimation();
				return;
			}
			SetHighlight();
			if (_onSelected != null)
			{
				_onSelected(Rarity);
			}
		}

		private void InitUI()
		{
			InitExchangeNum();
			SetButtonState();
			RefreshLeftCount();
		}

		private void InitExchangeNum()
		{
			ExchangeNumTxt.text = "x" + _exchangeNum.ToString();
		}

		private void SetButtonState()
		{
			ItemButton.image.sprite = (_leftCount > 0) ? ItemButton.spriteState.pressedSprite : ItemButton.spriteState.disabledSprite;
		}

		private void RefreshLeftCount()
		{
			string text;
			if (_leftCount >= 1)
			{
				text = _leftCount + "/" + _limitCount;
			}
			else
			{
				text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_FriendGroup_CardExchange_Prefab_14"), _leftCount, _limitCount);
			}
			LeftCountTxt.text = text;
		}

		private void SetHighlight()
		{
			UITools.AddChildToParent(transform, HighlightTrans);
			HighlightTrans.SetAsFirstSibling();
			HighlightTrans.anchoredPosition = Vector2.zero;
		}

		private bool CheckLimited(bool withTips = true)
		{
			if (_leftCount <= 0 && withTips)
			{
				string key;
				switch (Rarity)
				{
				case Constant.CardRarity.Copper:
					key = "UI_Lobby_FriendGroup_CardExchange_Prefab_13";
					break;
				case Constant.CardRarity.Silver:
					key = "UI_Lobby_FriendGroup_CardExchange_Prefab_12";
					break;
				case Constant.CardRarity.Gold:
					key = "UI_Lobby_FriendGroup_CardExchange_Prefab_11";
					break;
				default:
					key = string.Empty;
					break;
				}
				ToastManage.MakeUIText(LanguageMgr.LanguageUI(key));
			}
			return _leftCount < 1;
		}

		private void PlayLimitedAnimation()
		{
			string id = TWEEN_ID + Rarity.ToString();
			DOTween.Kill(id);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(LeftCountTxt.transform.DOScale(Vector3.one * 1.5f, SCALE_TIME).SetEase(Ease.OutExpo));
			sequence.Append(LeftCountTxt.transform.DOScale(Vector3.one, SCALE_TIME).SetEase(Ease.InExpo));
			sequence.OnComplete(delegate
			{
				LeftCountTxt.transform.localScale = Vector3.one;
			}).SetId(id);
		}
	}
}
