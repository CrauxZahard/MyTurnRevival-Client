// Ported from the 2.1 arm64 build (PvpCardAnimTool incl. <>c__DisplayClass4_0 / <>c__DisplayClass4_1, written as the
// lambdas they were compiled from). All methods ported; float literals read from the .so.
// Revival: none needed (the card sound goes through FmodComponent like everywhere else).
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model.PVP;
using Tools;
using UnityEngine;

public class PvpCardAnimTool
{
	public static Card CloneCardFromBuff(TeamType eType, Card card, string stateType)
	{
		return CloneCard(eType, card, PvpBuffController.GetBuffValueByType(card.Buffs, stateType).ToString());
	}

	public static Card CloneCard(TeamType eType, Card card, string cloneSkillCfgID)
	{
		Card newCard = card.Clone();
		if (string.IsNullOrEmpty(cloneSkillCfgID) || "0".Equals(cloneSkillCfgID))
		{
			newCard.SkillId = card.SkillId;
		}
		else
		{
			newCard.SkillId = cloneSkillCfgID;
		}
		newCard.CardView = null;
		Singleton<PvpNCardController>.Ref().CreateCardView(newCard, eType);
		if (newCard.CardView != null)
		{
			newCard.CfgSkillType = newCard.CardView.CFGSkill.skill_type;
			newCard.Name = newCard.CardView.CFGSkill.name;
			newCard.Power = newCard.CardView.CFGSkill.mp;
		}
		newCard.Cety = CardEventType.InitCardBegin;
		return newCard;
	}

	public static void DestoryCardWithDispearAnim(TeamType eType, Card card, float animScaleSize = 2.4f)
	{
		DestoryCardWithDispearAnim(eType, card, Vector3.zero, animScaleSize);
	}

	public static void DestoryCardWithDispearAnim(TeamType eType, Card card, Vector3 rotationOffset, float animScaleSize = 2.4f)
	{
		if (card == null || card.CardView == null)
		{
			return;
		}
		PvpNCardController cardController = Singleton<PvpNCardController>.Ref();
		Transform parent = (eType == TeamType.My) ? cardController.MyCardEffectArea : cardController.EnemyCardEffectArea;
		// The original ignores rotationOffset: it calls the (Transform, float) overload.
		card.CardView.CardDispearAnim(parent, animScaleSize);
		card.CardView.DestoryCardView(false, 0f);
	}

	public static void PlayCardFlyAnim(TeamType eType, List<Card> cards, Action<Card> oneFinish = null, Action allFinish = null, Action<Card> preAction = null)
	{
		if (cards == null || cards.Count == 0)
		{
			if (allFinish != null)
			{
				allFinish();
			}
			return;
		}
		Vector3 one = Vector3.one;
		Vector2 startPos = Vector2.zero;
		float space;
		float scale;
		float angle;
		if (eType != TeamType.My)
		{
			startPos.x = 300f;
			startPos.y = -280f;
			space = 10f;
			scale = 0.4f;
			angle = 180f;
		}
		else
		{
			startPos.y = 400f;
			space = 40f;
			scale = 0.65f;
			angle = 0f;
		}
		Vector3 targetScale = one * scale;
		DOTween.Kill("CardDragEffect");
		int count = cards.Count;
		float evenOffset = (count % 2 == 0) ? 1f : 0f;
		int half = Mathf.FloorToInt(count / 2);
		for (int i = 0; i < count; i++)
		{
			FmodComponent.Instance.PlayAudioByKeyDelay(UIPlaySound.CommonSoundType.CardCreate.ToString(), 0.2f);
			Card card = cards[i];
			if (preAction != null)
			{
				preAction(card);
			}
			float cardWidth = space + targetScale.x * card.CardView.RootTransform.rect.width;
			float x = startPos.x + (cardWidth * (i - half) + evenOffset * (cardWidth * 0.5f));
			RectTransform rootTransform = card.CardView.RootTransform;
			rootTransform.anchoredPosition = new Vector2(x, startPos.y);
			rootTransform.localEulerAngles = new Vector3(0f, angle, angle);
			Sequence sequence = DOTween.Sequence().SetEase(Ease.OutExpo);
			Sequence s = sequence.Append(rootTransform.DOScale(targetScale, 0.5f));
			if (i == count - 1)
			{
				s.OnComplete(delegate
				{
					if (oneFinish != null)
					{
						oneFinish(card);
					}
					if (allFinish != null)
					{
						allFinish();
					}
				});
			}
			else
			{
				s.OnComplete(delegate
				{
					if (oneFinish != null)
					{
						oneFinish(card);
					}
				});
			}
		}
	}
}
