// Ported from the 2.1 arm64 build (Game.UI.Logic.UICardInfoItem). All methods ported.
using System;
using Game.Manager;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UICardInfoItem : RecycleAsset
	{
		public GameObject ImgNumBg;

		public Text TxtNum;

		public GameObject ImgEX;

		public Image ImgIcon;

		public Text TxtName;

		public Text TxtContent;

		public GameObject NormalTipsIcon;

		public GameObject HighlightTipsIcon;

		public GameObject CardUpgradeEffect;

		private Action<UICardInfoItem> _callback;

		private CardModel.CardDetail _cardDetail;

		private bool _highlight;

		public CardModel.CardDetail cardDetail
		{
			get
			{
				return _cardDetail;
			}
			set
			{
				_cardDetail = value;
				OnReset();
				InitUI();
			}
		}

		public bool highlight
		{
			get
			{
				return _highlight;
			}
			set
			{
				_highlight = value;
				SetHighlightTipsIcon(value);
			}
		}

		public override void OnReset()
		{
			TxtContent.text = string.Empty;
			TxtName.text = string.Empty;
			NormalTipsIcon.SetActive(false);
			ImgNumBg.SetActive(false);
			ImgEX.SetActive(false);
			TxtNum.text = string.Empty;
			_highlight = false;
			SetHighlightTipsIcon(false);
			CardUpgradeEffect.SetActive(false);
		}

		public void InitUI(CardModel.CardDetail cardDetail, Action<UICardInfoItem> callback)
		{
			_cardDetail = cardDetail;
			OnReset();
			InitUI();
			_callback = callback;
		}

		private void InitUI()
		{
			if (_cardDetail == null)
			{
				return;
			}
			TxtContent.text = _cardDetail.desc;
			TxtName.text = _cardDetail.name;
			ImgIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(_cardDetail.icon);
			var keyWords = _cardDetail.cfgSkillDefine.GetKeyWords();
			if (keyWords != null && keyWords.Count >= 1)
			{
				NormalTipsIcon.SetActive(true);
			}
			if (_cardDetail.ty == CardModel.CardDetailType.SuperCard)
			{
				ImgEX.SetActive(true);
			}
			else if (_cardDetail.ty == CardModel.CardDetailType.SkillCard || _cardDetail.ty == CardModel.CardDetailType.ExtCard)
			{
				ImgNumBg.SetActive(true);
				TxtNum.text = _cardDetail.mp.ToString();
			}
		}

		private void SetHighlightTipsIcon(bool highlight)
		{
			if (HighlightTipsIcon.activeSelf != highlight)
			{
				HighlightTipsIcon.SetActive(highlight);
			}
		}

		public void OnShowTips()
		{
			_highlight = true;
			SetHighlightTipsIcon(true);
			if (_callback != null)
			{
				_callback(this);
			}
		}
	}
}
