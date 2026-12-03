// Ported from the 2.1 arm64 build (Game.UI.Logic.PvpEnemyCardView incl. <>c__DisplayClass18_0/20_0/21_0/22_0/24_0/26_0/
// 30_0 as lambdas). All methods ported.
// Note: as in the original, the cloneCard parameter of AnimResetChangeCard is unused, and RMax/RMin are both 560.
using System;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class PvpEnemyCardView : PvpBaseCardView
	{
		public Image CardBack;

		public GameObject ImageFront;

		public GameObject BattleEffectLight2;

		private bool _mIsZoom;

		private bool _isPlayFlopCardAnim;

		private void Awake()
		{
			_cardModel = Singleton<PvpCardModel>.Ref();
			_cardBuffController = Singleton<PvpCardBuffController>.Ref();
		}

		public override void OnReset()
		{
			base.OnReset();
			if (RootTransform != null)
			{
				RootTransform.localEulerAngles = new Vector3(0f, 0f, 180f);
				RootTransform.localScale = Vector3.one * 0.05f;
				RootTransform.anchorMin = new Vector2(0.5f, 1f);
				RootTransform.anchorMax = new Vector2(0.5f, 1f);
				RootTransform.pivot = new Vector2(0.5f, 1f);
			}
			CardBack.gameObject.SetActive(true);
			ImageFront.SetActive(false);
			BattleEffectLight2.SetActive(false);
			_mIsZoom = false;
			_isPlayFlopCardAnim = false;
			IsFly = false;
		}

		public override void OnRecycle()
		{
			base.OnRecycle();
			_mIsZoom = false;
			_isPlayFlopCardAnim = false;
			IsFly = false;
			UITools.RemoveMessage("PVP.CardEvent.ExitCard", ExitCard);
		}

		public override void Init(Card card, bool isHistoryCard = false)
		{
			InitCardInfo();
			base.Init(card, isHistoryCard);
			CardBack.sprite = UITools.LoadObject<Sprite>(Singleton<PvpSceneModel>.Ref().GetCardBackAssetPath(false));
			UITools.ReceiveMessage("PVP.CardEvent.ExitCard", ExitCard);
		}

		private void InitCardInfo()
		{
			_cardDefaultScale = Vector3.one * 0.2f;
			_cardAddAnimScale = Vector3.one * 0.21f;
			maxAngle = 32;
			oc.x = 260f;
			RMax = 560f;
			RMin = 560f;
			_mCarPosYOffset = 65f;
		}

		private void ExitCard(params object[] param)
		{
			if (_mIsZoom || IsAnimDrag)
			{
				ReZoom();
			}
		}

		public void FlipStart(Card card)
		{
			IsFly = true;
			RefreshSkillConfigData();
			RefreshCard();
			RefreshCardImg();
			UpdateBuffEvent(card);
			ImageFront.SetActive(true);
		}

		public void FlipFinish()
		{
			CardBack.gameObject.SetActive(false);
		}

		public override void FlipCard()
		{
			FlipStart(_card);
			FlipFinish();
		}

		public override void DoReplaceCard(Card newCard)
		{
			_card = newCard;
			RefreshSkillConfigData();
			SetTalent(_card);
		}

		public void ReOrderSibling()
		{
			Singleton<PvpNCardController>.Ref().ReOrderCardSibling(TeamType.Other);
		}

		private void UpdateBuffEvent(Card card)
		{
			int newVal = _cardBuffController.ResetCardPower(card, TeamType.Other);
			ChangeColor(_card.ServerPower, newVal);
		}

		public override void PlayFlopCardAnim(RectTransform cardEffectArea, Action callback)
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.ShowCard.ToString());
			BattleEffectLight2.SetActive(false);
			_isPlayFlopCardAnim = true;
			_cardModel.ClearSortCardData();
			FlipStart(_card);
			Vector3 animPlayCardEnemyTeamPos = AnimPlayCardEnemyTeamPos;
			if (CheckHaveChangeCardBuff())
			{
				PlayChangeCardAnim(cardEffectArea, animPlayCardEnemyTeamPos, 0.15f, Ease.OutQuad, 0.7f, callback);
			}
			else
			{
				PlayCardAnim(cardEffectArea, animPlayCardEnemyTeamPos, 0.15f, Ease.OutQuad, 0.7f, callback);
			}
		}

		public void PlayCardAnim(Transform tran, Vector3 flyToPos, float fFlyTime, Ease ease, float fDisplayTime, Action callback)
		{
			DOTween.Kill("playSortCardAnim_" + _card.Id);
			DOTween.Kill("EnemyZoom" + _card.Id, true);
			DOTween.Kill("EnemyReZoom" + _card.Id, true);
			DOTween.Kill("EnemyAnimDrag" + _card.Id, true);
			Sequence sequence = DOTween.Sequence();
			sequence.Append(base.transform.DOLocalRotate(new Vector3(0f, 180f, 180f), 0f));
			sequence.Append(DOTween.Sequence().Insert(0f, base.transform.DOMove(flyToPos, fFlyTime).SetEase(ease)).Insert(0f, base.transform.DOScale(Vector3.one * AnimPlayCardScale, fFlyTime).SetEase(ease))
				.InsertCallback(0f, delegate
				{
					FlipFinish();
				}));
			sequence.Append(DOTween.Sequence().PrependInterval(fDisplayTime).AppendCallback(delegate
			{
				IsFly = false;
				if (PvpBuffController.CheckBuffByTypesJustOne(_card.Buffs, "LE115"))
				{
					CardDispearAnim(LoadConfigMgr.GetResourceCode(PvpCardModel.CardDestructionEffectPath), tran, AnimPlayCardDispearEnemyTeamPos, new Vector3(180f, 0f, 0f));
				}
				else
				{
					CardDispearAnim(tran, AnimPlayCardDispearEnemyTeamPos, new Vector3(180f, 0f, 0f));
				}
				callback?.Invoke();
			}));
		}

		private bool CheckHaveChangeCardBuff()
		{
			return _cardBuffController.CheckBuffByTypesJustOne(TeamType.Other, _card.Id, "LE108");
		}

		private void PlayChangeCardAnim(Transform cardEffectArea, Vector3 flyToPos, float fFlyTime, Ease ease, float fNewCardDelayTime, Action callback)
		{
			float fCloneCardDelayTime = 0.5f;
			RootCanvasGroup.alpha = 0f;
			Card cloneCard = PvpCardAnimTool.CloneCardFromBuff(TeamType.Other, _card, "LE108");
			RectTransform rootTransform = cloneCard.CardView.RootTransform;
			rootTransform.localScale = RootTransform.localScale;
			rootTransform.localPosition = RootTransform.localPosition;
			rootTransform.localEulerAngles = new Vector3(0f, 180f, 180f);
			cloneCard.CardView.FlipCard();
			DOTween.Sequence().SetEase(ease).Insert(0f, rootTransform.DOMove(flyToPos, fFlyTime)).Insert(0f, rootTransform.DOScale(AnimPlayCardScale, fFlyTime))
				.OnComplete(delegate
				{
					ReplaceCloneCard(cardEffectArea, RootTransform, cloneCard, fCloneCardDelayTime, delegate
					{
						AnimResetChangeCard(cardEffectArea, cloneCard, fNewCardDelayTime, callback);
					});
				});
		}

		private void ReplaceCloneCard(Transform cardEffectArea, RectTransform pRootTransform, Card cloneCard, float fCloneCardDelayTime, Action callback)
		{
			DOTween.Sequence().SetDelay(fCloneCardDelayTime).OnComplete(delegate
			{
				RectTransform rootTransform = cloneCard.CardView.RootTransform;
				pRootTransform.localPosition = rootTransform.localPosition;
				pRootTransform.localEulerAngles = new Vector3(0f, 180f, 180f);
				pRootTransform.localScale = rootTransform.localScale;
				FlipCard();
				cloneCard.CardView.CardDispearAnim(cardEffectArea, AnimPlayCardDispearEnemyTeamPos, new Vector3(180f, 0f, 0f));
				cloneCard.CardView.DestoryCardView();
				callback?.Invoke();
			});
		}

		private void AnimResetChangeCard(Transform cardEffectArea, Card cloneCard, float fNewCardDelayTime, Action callback)
		{
			RootCanvasGroup.alpha = 1f;
			DOTween.Sequence().SetDelay(fNewCardDelayTime).OnComplete(delegate
			{
				IsFly = false;
				CardDispearAnim(cardEffectArea, AnimPlayCardDispearEnemyTeamPos, new Vector3(180f, 0f, 0f));
				callback?.Invoke();
			});
		}

		public override void Zoom(Action callback)
		{
			Zoom(SortCardType.Auto, callback);
		}

		public override void Zoom(SortCardType sortCardType, Action callback = null)
		{
			if (this == null || IsFly || _mIsZoom || _isPlayFlopCardAnim || IsPlaySortCardAnim)
			{
				callback?.Invoke();
				return;
			}
			IsAnimDrag = false;
			_mIsZoom = true;
			DOTween.Kill("EnemyZoom" + _card.Id);
			DOTween.Kill("EnemyReZoom" + _card.Id);
			DOTween.Kill("EnemyAnimDrag" + _card.Id);
			Sequence sequence = DOTween.Sequence().SetId("EnemyZoom" + _card.Id);
			sequence.Insert(0f, RootTransform.DOLocalRotate(_mEulerAngles, 0.6f));
			sequence.Insert(0f, RootTransform.DOLocalMove(new Vector2(_mLocalPosition.x, _mLocalPosition.y + -20f), 0.6f));
			sequence.SetEase(Ease.OutQuad);
			sequence.OnComplete(delegate
			{
				if (sortCardType == SortCardType.Auto)
				{
					ReZoom();
				}
				callback?.Invoke();
			});
			BattleEffectLight2.SetActive(true);
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.CardCheck.ToString());
		}

		public override void ReZoom()
		{
			BattleEffectLight2.SetActive(false);
			if (!_isPlayFlopCardAnim)
			{
				_mIsZoom = false;
				IsAnimDrag = false;
				DOTween.Kill("EnemyZoom" + _card.Id);
				DOTween.Kill("EnemyAnimDrag" + _card.Id);
				DOTween.Kill("EnemyReZoom" + _card.Id);
				Sequence sequence = DOTween.Sequence().SetId("EnemyReZoom" + _card.Id);
				sequence.Insert(0f, RootTransform.DOLocalRotate(_mEulerAngles, 0.3f));
				sequence.Insert(0f, RootTransform.DOLocalMove(_mLocalPosition, 0.3f));
				sequence.SetEase(Ease.OutQuad);
			}
		}

		public override void AnimDrag(Action callback)
		{
			if (_cardModel.IsPlayEnemyCard())
			{
				_cardModel.ClearReleaseSortCard(SortCardType.Drag);
				ReZoom();
				callback?.Invoke();
				return;
			}
			_mIsZoom = false;
			IsAnimDrag = true;
			DOTween.Kill("EnemyZoom" + _card.Id);
			DOTween.Kill("EnemyAnimDrag" + _card.Id);
			DOTween.Kill("EnemyReZoom" + _card.Id);
			Sequence sequence = DOTween.Sequence().SetId("EnemyAnimDrag" + _card.Id);
			sequence.Insert(0f, RootTransform.DOLocalRotate(new Vector3(0f, 0f, -180f), 0.3f));
			sequence.Insert(0f, RootTransform.DOLocalMove(new Vector3(-480f, -200f, 0f), 0.3f));
			sequence.SetEase(Ease.OutQuad);
			sequence.OnComplete(delegate
			{
				callback?.Invoke();
			});
		}

		protected override int ResetMaxAngle(int num)
		{
			if (num > 4)
			{
				return maxAngle;
			}
			if (num == 4)
			{
				return (int)((float)maxAngle * 0.85f);
			}
			if (num >= 3)
			{
				return (int)((float)maxAngle * 0.75f);
			}
			if (num == 2)
			{
				return (int)((float)maxAngle * 0.6f);
			}
			return maxAngle;
		}

		public override void PlayRemoveOverfollCardEffect(Transform effectTransform, TeamType eType, Action callback)
		{
			CardDispearAnim(LoadConfigMgr.GetResourceCode(PvpCardModel.CardDestructionEffectPath), effectTransform, AnimPlayCardDispearEnemyTeamPos - new Vector3(0f, 40f, 0f), new Vector3(0f, 0f, 180f));
			PlayRemoveCardAnim(eType, callback, 0.55f);
		}

		public override void PlayRemoveCardWithEffectAnim(string stateType, Transform effectTransform, TeamType eType, Action callback)
		{
			if (stateType == "LE115")
			{
				CardDispearAnim(LoadConfigMgr.GetResourceCode(PvpCardModel.CardDestructionEffectPath), effectTransform, AnimPlayCardDispearEnemyTeamPos - new Vector3(0f, 80f, 0f), new Vector3(0f, 0f, 0f));
				PlayRemoveCardAnim(eType, callback, 0.55f);
			}
			else
			{
				CardDispearAnim(effectTransform, AnimPlayCardDispearEnemyTeamPos - new Vector3(0f, 80f, 0f), new Vector3(0f, 0f, 180f));
				PlayRemoveCardAnim(eType, callback);
			}
		}

		public override void PlaySpecialRemoveCardAnim(int curCardIndex, int CardCount, Transform effectTransform, TeamType eType, Action callback)
		{
			float num = ((CardCount % 2 == 0) ? 1f : 0f);
			int num2 = Mathf.FloorToInt(CardCount / 2);
			float num3 = RootTransform.rect.width * 0.5f + 10f;
			int width = Screen.width;
			DOTween.Kill(string.Concat(new string[1] { "Zoom_" + _card.Id }));
			float num4 = num3 * 0.5f;
			float x = num3 * (float)(curCardIndex - num2) + num * num4 - (float)(width / 2);
			DOTween.Kill(string.Concat(new string[1] { "playSortCardAnim_" + _card.Id }));
			RootTransform.localEulerAngles = new Vector3(0f, 180f, 180f);
			FlipCard();
			DOTween.Sequence().SetEase(Ease.OutQuad).Insert(0f, RootTransform.DOLocalMove(new Vector3(x, -320f, 0f), 0.5f)).Insert(0f, RootTransform.DOScale(new Vector3(0.5f, 0.5f, 0.5f), 0.5f))
				.Insert(0.5f, RootTransform.DOLocalMove(new Vector3(x, -319.99f, 0f), 0.5f))
				.OnComplete(delegate
				{
					CardDispearAnim(LoadConfigMgr.GetResourceCode(PvpCardModel.CardDestructionEffectPath), effectTransform, AnimPlayCardDispearEnemyTeamPos - new Vector3(0f, 40f, 0f), new Vector3(0f, 0f, 180f));
					PlayRemoveCardAnim(eType, callback, 0.55f);
				});
		}
	}
}
