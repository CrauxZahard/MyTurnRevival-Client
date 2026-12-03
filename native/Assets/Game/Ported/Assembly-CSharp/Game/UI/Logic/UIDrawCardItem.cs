// Ported from the 2.1 arm64 build (Game.UI.Logic.UIDrawCardItem, incl. its <>c__DisplayClass closures). All methods ported.
// Revival: none needed.
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIDrawCardItem : MonoBehaviour
	{
		public Image CardBack;

		public Animator UICardAnimator;

		public UICardDetailCell UICardDetailCell;

		public Button DrawCardButton;

		public Image CardRarityIcon;

		public Text CardNumTxt;

		public Transform BackEffectTrans;

		public Transform FrontEffectTrans;

		public Transform TipsTrans;

		public GameObject[] BackRareEffects;

		public GameObject[] FrontRareEffects;

		public GameObject[] TipsEffects;

		public const string DEFAULT_ANIM_STATE = "Idle";

		public const string DRAW_CARD_ANIM_STATE = "DrawCard";

		private const float SCALE_TO = 0.95f;

		private const float SCALE_TIME = 0.1f;

		private const float DELAY_TIME = 0.4f;

		public AwardDetail AwardDetail;

		private int _rarity;

		private Action _onPrepareNextAnimEvent;

		private Action<UIDrawCardItem> _onDrawCardEvent;

		private Action _onDrawCardAnimFinishedEvent;

		private void Awake()
		{
			InitCardBack();
		}

		public void Init(AwardDetail awardDetail, Action onPrepareNextAnimEvent, Action<UIDrawCardItem> onDrawCardEvent, Action onDrawCardAnimFinishedEvent)
		{
			AwardDetail = awardDetail;
			_onPrepareNextAnimEvent = onPrepareNextAnimEvent;
			_onDrawCardEvent = onDrawCardEvent;
			_onDrawCardAnimFinishedEvent = onDrawCardAnimFinishedEvent;
		}

		public void Init(AwardDetail awardDetail, int rarity, Action onPrepareNextAnimEvent, Action<UIDrawCardItem> onDrawCardEvent, Action onDrawCardAnimFinishedEvent)
		{
			_rarity = rarity;
			AwardDetail = awardDetail;
			_onPrepareNextAnimEvent = onPrepareNextAnimEvent;
			_onDrawCardEvent = onDrawCardEvent;
			_onDrawCardAnimFinishedEvent = onDrawCardAnimFinishedEvent;
		}

		public void PlayAnim(string animState)
		{
			if (UICardAnimator != null)
			{
				if (!UICardAnimator.gameObject.activeSelf)
				{
					UICardAnimator.gameObject.SetActive(true);
				}
				UICardAnimator.enabled = true;
				UICardAnimator.Play(animState);
			}
		}

		private void InitCardItem(CardModel.CardDetail cardDetailData)
		{
			if (UICardDetailCell != null)
			{
				UICardDetailCell.Init(cardDetailData, true, false);
			}
			InitCardRarityIcon(GetCardRarity(cardDetailData.id));
			InitCardNum(cardDetailData.num);
		}

		private void InitCardNum(int num)
		{
			if (CardNumTxt != null)
			{
				CardNumTxt.text = string.Format(LanguageMgr.LanguageUI("UI_Lobby_Basic_DrawCards_Prefab_3"), num.ToString());
			}
		}

		private void InitCardBack()
		{
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(Singleton<CollectingModel>.Ref().GetInUsingID(CollectingType.CardBack));
			Cfg_CardBack_JsonData cardBackConfig = CollectingModel.GetCardBackConfig((config != null) ? config.para1 : 0);
			CardBack.sprite = UITools.LoadObject<Sprite>((cardBackConfig != null) ? cardBackConfig.cardBack : null);
		}

		private void InitCardRarityIcon(int rarity)
		{
			if (rarity - 1 >= 0 && CardRarityIcon != null)
			{
				CardRarityIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(Constant.ImgCardRarePaths[rarity - 1]));
			}
		}

		private void UpdateCardRarityEffect(int rarity)
		{
			if (rarity >= 2)
			{
				base.transform.DOLocalMoveZ(0.1f, DELAY_TIME).OnComplete(delegate
				{
					GameObject backEffect = UnityEngine.Object.Instantiate(BackRareEffects[rarity - 2]);
					UITools.AddChildToParent(BackEffectTrans, backEffect.transform);
					GameObject frontEffect = UnityEngine.Object.Instantiate(FrontRareEffects[rarity - 2]);
					UITools.AddChildToParent(FrontEffectTrans, frontEffect.transform);
				});
			}
		}

		private void UpdateTipsEffect(int rarity)
		{
			GameObject tipsEffect;
			if (rarity - 2 < 0)
			{
				return;
			}
			tipsEffect = UnityEngine.Object.Instantiate(TipsEffects[rarity - 2]);
			if (tipsEffect != null)
			{
				tipsEffect.SetActive(false);
				UITools.AddChildToParent(TipsTrans, tipsEffect.transform);
				tipsEffect.transform.DOLocalMoveZ(0.1f, DELAY_TIME).OnComplete(delegate
				{
					tipsEffect.SetActive(true);
				});
			}
		}

		private static int GetCardRarity(int cardId)
		{
			CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().Get(cardId) ?? Singleton<CardModel>.Ref().GetUnActive(cardId);
			if (baseCard != null && (baseCard.ty == CardModel.CardItemType.HeroCard || baseCard.ty == CardModel.CardItemType.EquipCard))
			{
				return baseCard.rare;
			}
			return 0;
		}

		private static int GetAwardRarity(int awardId)
		{
			Cfg_Award_JsonData value = null;
			if (Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") is Cfg_Award_JsonReader cfg_Award_JsonReader)
			{
				cfg_Award_JsonReader.DataInFile.TryGetValue(awardId, out value);
				if (value != null)
				{
					return value.rare;
				}
			}
			return 0;
		}

		public void OnPrepareNextAnim()
		{
			if (_onPrepareNextAnimEvent != null)
			{
				_onPrepareNextAnimEvent();
			}
		}

		public void OnPrepareAnimFinished()
		{
			if (UICardAnimator != null)
			{
				UICardAnimator.enabled = false;
			}
			if (DrawCardButton != null)
			{
				DrawCardButton.enabled = true;
			}
		}

		public void OnDrawCardAnimFinished()
		{
			if (_onDrawCardAnimFinishedEvent != null)
			{
				_onDrawCardAnimFinishedEvent();
			}
		}

		public void OnDrawCardClicked()
		{
			DrawCardButton.enabled = false;
			if (_onDrawCardEvent != null)
			{
				_onDrawCardEvent(this);
			}
		}

		public void PlayDrawCardAnim(bool skipScale = false)
		{
			CardBack.transform.DOScale(SCALE_TO, skipScale ? 0f : SCALE_TIME).OnComplete(delegate
			{
				if (AwardDetail != null)
				{
					InitCardItem(AwardDetail.CardDetail);
					int rarity = Mathf.Max(GetAwardRarity(AwardDetail.AwardId), _rarity);
					UpdateCardRarityEffect(rarity);
					UpdateTipsEffect(rarity);
				}
				PlayAnim(DRAW_CARD_ANIM_STATE);
			});
		}
	}
}
