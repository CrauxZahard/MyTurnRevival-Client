// Ported from the 2.1 arm64 build (Game.Controller.PvpNCardController incl. <>c, <>c__DisplayClass37_0, 39_0, 41_0, 42_0, 44_0,
// 50_0, 52_0, 58_0, 59_0, 72_0, 73_0, 75_0, 78_0 as lambdas). All methods ported. Revival: none needed (the card sound in
// DoIninNewCard goes through FmodComponent as in 2.1, which is a no-op in the revival).
using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.Logic;
using Protocol;
using Tools;
using UnityEngine;
using Card = Game.Model.PVP.Card;
using Role = Game.Model.PVP.Role;

namespace Game.Controller
{
	public class PvpNCardController
	{
		private PvpCardModel _cardModel;

		private PvpCardBuffController _cardBuffController;

		private bool _isCardPlaying;

		private bool _isRun;

		private Queue<CardCache> _cardDataCaches = new Queue<CardCache>();

		public RectTransform MyCardEffectArea;

		private RectTransform MyCardArea;

		private Vector3 MyCardStartPos;

		private Vector3 MyCardEndPos;

		public Vector3 MyCardShowPos;

		public RectTransform EnemyCardEffectArea;

		private RectTransform EnemyCardArea;

		private Vector3 EnemyCardStartPos;

		private Vector3 EnemyCardEndPos;

		public Vector3 EnemyCardShowPos;

		private Dictionary<string, int> _cardSkinData = new Dictionary<string, int>(1);

		public PvpNCardController()
		{
			_cardModel = Singleton<PvpCardModel>.Ref();
			_cardBuffController = Singleton<PvpCardBuffController>.Ref();
		}

		public void InitMyCardAnimPos(RectTransform myCardArea, RectTransform myCardEffectArea, Vector3 myCardStartPos, Vector3 myCardEndPos, Vector3 myCardShowPos)
		{
			MyCardEffectArea = myCardEffectArea;
			MyCardArea = myCardArea;
			MyCardStartPos = myCardStartPos;
			MyCardEndPos = myCardEndPos;
			MyCardShowPos = myCardShowPos;
			if (myCardArea != null)
			{
				MyCardArea.gameObject.SetActive(Singleton<DebugModel>.Ref().IsShowCard);
			}
		}

		public void InitEnemyCardAnimPos(RectTransform enemyCardArea, RectTransform enemyCardEffectArea, Vector3 enemyCardStartPos, Vector3 enemyCardEndPos, Vector3 enemyCardShowPos)
		{
			EnemyCardEffectArea = enemyCardEffectArea;
			EnemyCardArea = enemyCardArea;
			EnemyCardStartPos = enemyCardStartPos;
			EnemyCardEndPos = enemyCardEndPos;
			EnemyCardShowPos = enemyCardShowPos;
			if (enemyCardArea != null)
			{
				EnemyCardArea.gameObject.SetActive(Singleton<DebugModel>.Ref().IsShowCard);
			}
		}

		public void AddCard2Cache(List<BCard> cards, string uid, TeamType eType)
		{
			if (cards != null && cards.Count >= 2)
			{
				cards.ForEach(delegate(BCard card)
				{
					int result = 0;
					int num = card.Cellid.LastIndexOf("@");
					if (num >= 0)
					{
						int.TryParse(card.Cellid.Substring(num + 1), out result);
						card.Revol = result;
					}
					else
					{
						card.Revol = 0;
					}
				});
				cards.Sort(delegate(BCard a, BCard b)
				{
					int num = b.Revol.CompareTo(a.Revol);
					if (num == 0)
					{
						return a.Cardid.CompareTo(b.Cardid);
					}
					return num;
				});
			}
			_cardDataCaches.Enqueue(new CardCache
			{
				Ty = eType,
				Cards = cards,
				CardNum = cards.Count,
				SkillUID = uid
			});
		}

		public void AddStartFightCache(StartFightEvent pevent)
		{
			CardCache cardCache = new CardCache();
			List<BCard> list = new List<BCard>();
			BCard bCard = new BCard();
			bCard.Ty = -1;
			list.Add(bCard);
			cardCache.Cards = list;
			_cardDataCaches.Enqueue(cardCache);
			_cardModel.ParseInitFinishCardData(pevent);
		}

		public void Start()
		{
			_isRun = true;
		}

		public void Clear()
		{
			_cardDataCaches.Clear();
			_cardSkinData.Clear();
			_isCardPlaying = false;
			_isRun = false;
		}

		public CardCache NextCardCache()
		{
			if (_cardDataCaches.Count != 0)
			{
				return _cardDataCaches.Dequeue();
			}
			return null;
		}

		public CardCache PeekNextCardCache()
		{
			if (_cardDataCaches.Count != 0)
			{
				return _cardDataCaches.Peek();
			}
			return null;
		}

		public Queue<CardCache> GetCardCaches()
		{
			return _cardDataCaches;
		}

		public void AddCardData()
		{
		}

		public void UnLockCard(TeamType eType)
		{
			// REVIVAL: not while my "Choose" is open; closing it unlocks the hand (PvpChooseCardController.AwaitMyChoice)
			if (eType == TeamType.My && !Singleton<PvpChooseCardController>.Ref().AwaitingMyChoice)
			{
				Singleton<PvpCardController>.Ref().UnLockTouchCard();
				Singleton<PvpCardController>.Ref().UnLockTouchDrag();
			}
		}

		public void LockCard(TeamType eType)
		{
			if (eType == TeamType.My)
			{
				Singleton<PvpCardController>.Ref().LockTouchCard();
				Singleton<PvpCardController>.Ref().LockTouchDrag();
			}
		}

		public void ClearCardArea()
		{
			List<Card>[] cardInHandList = Singleton<PvpCardModel>.Ref().CardInHandList;
			foreach (List<Card> list in cardInHandList)
			{
				foreach (Card item in list)
				{
					// The original tests the reference only (no UnityEngine.Object null check).
					item.CardView?.DestoryCardView(true);
				}
			}
		}

		public void HideCardArea(bool isHide)
		{
			if (!(MyCardArea == null))
			{
				MyCardArea.gameObject.SetActive(!isHide && Singleton<DebugModel>.Ref().IsShowCard);
			}
		}

		public void HideEnemyCardArea(bool isHide)
		{
			if (!(EnemyCardArea == null))
			{
				EnemyCardArea.gameObject.SetActive(!isHide && Singleton<DebugModel>.Ref().IsShowCard);
			}
		}

		public bool CreateCardView(Game.Model.PVP.Card card, TeamType eType)
		{
			if (eType != TeamType.My)
			{
				return CreateCardView(card, eType, EnemyCardArea, EnemyCardStartPos, EnemyCardEndPos);
			}
			return CreateCardView(card, eType, MyCardArea, MyCardStartPos, MyCardEndPos);
		}

		public bool CreateCardView(Game.Model.PVP.Card card, TeamType eType, Transform parent, Vector3 startPos, Vector3 EndPos)
		{
			if (card.CardView != null)
			{
				return false;
			}
			Vector3 localEulerAngles = Vector3.zero;
			PvpBaseCardView pvpBaseCardView;
			if (eType != TeamType.My)
			{
				pvpBaseCardView = AssetBundleManager.Instance.LoadPrefab<PvpEnemyCardView>(LoadConfigMgr.GetResourceCode(PvpCardModel.EnemyCardPrefabPath));
				localEulerAngles = new Vector3(0f, 0f, 180f);
			}
			else
			{
				pvpBaseCardView = AssetBundleManager.Instance.LoadPrefab<PvpCardView>(LoadConfigMgr.GetResourceCode(PvpCardModel.CardPrefabPath));
			}
			GameObject gameObject = pvpBaseCardView.gameObject;
			gameObject.name = "card_" + card.Id;
			gameObject.transform.SetParent(parent);
			gameObject.transform.position = startPos;
			gameObject.transform.localScale = Vector3.zero;
			gameObject.transform.localEulerAngles = localEulerAngles;
			card.CardView = pvpBaseCardView;
			pvpBaseCardView.Init(card);
			card.CardView.SetAddCardMovePos(EndPos);
			return true;
		}

		public void ReOrderCardSibling(TeamType eType)
		{
			int num = 0;
			foreach (Card card in _cardModel.GetCards(eType))
			{
				if (card.CardView != null)
				{
					card.CardView.transform.SetSiblingIndex(num++);
				}
			}
		}

		public void PlayNextCard()
		{
			CardCache cardCache = NextCardCache();
			if (cardCache != null)
			{
				_isCardPlaying = true;
				StartFightStateForCard();
				GetCardDataFromCache(cardCache);
			}
			else
			{
				_isCardPlaying = false;
				EndFightStateForCard();
			}
		}

		public void PlayCard()
		{
			if (_isRun && !_isCardPlaying && _cardModel.GetChooseCard(TeamType.Other) == null)
			{
				PlayNextCard();
			}
		}

		private void GetCardDataFromCache(CardCache cardCache)
		{
			// The 2.1 build runs the self-calls below as a loop (tail calls); recursion is the same behaviour.
			TeamType eType = cardCache.Ty;
			if (cardCache.Cards.Count == 0)
			{
				PlayNextCard();
				return;
			}
			BCard card = cardCache.Cards[0];
			if (card.Ty == 8)
			{
				ShowCardInLibAction(cardCache);
				cardCache.Cards.Clear();
			}
			else
			{
				if (DoMultiCardCardCache(cardCache, eType) || DoCardOverfollCardCache(cardCache, eType))
				{
					return;
				}
				cardCache.Cards.RemoveAt(0);
				Card pcard = null;
				switch ((CardEventType)card.Ty)
				{
				case CardEventType.StartFight:
					InitCardFinish(cardCache);
					break;
				case CardEventType.NewCard:
					DoNewCardCache(cardCache, eType, card);
					break;
				case CardEventType.RemoveCard:
					Singleton<HeroVoiceTipsController>.Ref().ResetTime();
					CheckRemoveCardSkin(card);
					PlayRemoveCard(cardCache, card, eType, cardCache.SkillUID, delegate
					{
						RemoveCardFunc(cardCache, eType, card);
					});
					break;
				case CardEventType.ReplaceCard:
					if (GetSkillType(card.Cardid) == 3)
					{
						Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.Cellid);
						if (role != null)
						{
							role.ReplaceSuperskillData(card);
						}
						GetCardDataFromCache(cardCache);
						break;
					}
					pcard = _cardModel.ReplaceCard(card, eType);
					if (pcard != null && pcard.CardView != null)
					{
						pcard.CardView.PlayReplaceCardAnim(pcard, eType, delegate
						{
							if (cardCache.Cards.Count == 0)
							{
								pcard.CardView.PlaySortCardAnim(eType, false, delegate
								{
									ReOrderCardSibling(eType);
									GetCardDataFromCache(cardCache);
								});
							}
						});
					}
					else
					{
						GetCardDataFromCache(cardCache);
					}
					break;
				case CardEventType.InitCardBegin:
				case CardEventType.InitCardFinish:
					AddInitCardFunc(cardCache, eType, card);
					break;
				case CardEventType.DeadCard:
					ShowCardDeadAction(cardCache, card);
					break;
				}
			}
		}

		private void RepairInitSelectCard(CardEventType ty)
		{
		}

		private void DoIninNewCard(CardCache cardCache, TeamType eType, BCard card)
		{
			cardCache.Cards.Add(card);
			int count = cardCache.Cards.Count;
			Card card2 = null;
			int num = 0;
			foreach (BCard card3 in cardCache.Cards)
			{
				card2 = _cardModel.AddCard(card3, eType);
				CreateCardView(card2, eType);
				// FMOD is a no-op in the revival (FmodComponent).
				FmodComponent.Instance.PlayAudioByKeyDelay(UIPlaySound.CommonSoundType.UiCard.ToString(), (float)num * 0.2f);
				num++;
			}
			cardCache.Cards.Clear();
			card2.CardView.PlayCardFlyAnim(count, eType, delegate
			{
				ReOrderCardSibling(eType);
				GetCardDataFromCache(cardCache);
			});
		}

		private void DoNewCardCache(CardCache cardCache, TeamType eType, BCard card)
		{
			Card card2 = _cardModel.AddCard(card, eType);
			if (CreateCardView(card2, eType))
			{
				AddCardFunc(cardCache, eType, card2);
			}
			else
			{
				GetCardDataFromCache(cardCache);
			}
		}

		private bool DoCardOverfollCardCache(CardCache cardCache, TeamType eType)
		{
			List<BCard> list = cardCache.Cards.FindAll((BCard c) => c.Ty == 9);
			if (list == null || list.Count == 0)
			{
				return false;
			}
			int count = list.Count;
			List<Card> list2 = new List<Card>(count);
			for (int i = 0; i < count; i++)
			{
				Card card = PvpCardModel.ParseCardData(list[i], eType);
				list2.Add(card);
				CreateCardView(card, eType);
			}
			PvpCardAnimTool.PlayCardFlyAnim(eType, list2, delegate(Card tcard)
			{
				if (tcard != null && tcard.CardView != null)
				{
					tcard.CardView.PlayRemoveOverfollCardEffect((eType == TeamType.My) ? MyCardEffectArea : EnemyCardEffectArea, eType, null);
				}
			}, delegate
			{
				GetCardDataFromCache(cardCache);
			}, delegate(Card tcard)
			{
				if (tcard != null && tcard.CardView != null && eType == TeamType.Other)
				{
					tcard.CardView.FlipCard();
				}
			});
			foreach (BCard item in list)
			{
				cardCache.Cards.Remove(item);
			}
			list2.Clear();
			return true;
		}

		private bool DoMultiCardCardCache(CardCache cardCache, TeamType eType)
		{
			List<BCard> list = cardCache.Cards.FindAll((BCard c) => c.Ty == 1);
			if (list == null || list.Count == 0)
			{
				return false;
			}
			if (!_cardBuffController.CheckBuffByTypes(list[0].States, "LE104"))
			{
				return false;
			}
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Card card = _cardModel.AddCard(list[i], eType);
				CreateCardView(card, eType);
				if (i == 0)
				{
					card.CardView.StopCardSortAnim(eType);
				}
				card.CardView.PlayNoMoveAddCardAnim(i == count - 1, eType, delegate(bool isFinish)
				{
					if (isFinish)
					{
						ReOrderCardSibling(eType);
						RefreshCurCardNum();
						GetCardDataFromCache(cardCache);
					}
				});
			}
			foreach (BCard item in list)
			{
				cardCache.Cards.Remove(item);
			}
			return true;
		}

		private int GetSkillType(int cardid)
		{
			Cfg_SkillDefine_JsonData value = null;
			(Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillDefine_Json.json") as Cfg_SkillDefine_JsonReader).DataInFile.TryGetValue(cardid, out value);
			if (value != null)
			{
				return value.skill_type;
			}
			return 0;
		}

		public void JustSortCard(TeamType eType)
		{
			List<Card> cards = _cardModel.GetCards(eType);
			if (cards == null || cards.Count < 1)
			{
				return;
			}
			Singleton<PvpCardController>.Ref().LockTouchCard();
			Singleton<PvpCardController>.Ref().LockTouchDrag();
			foreach (Card item in cards)
			{
				Role role = Singleton<PvpSceneModel>.Ref().GetRole(item.OwnerCellId);
				item.OwnerPos = (role != null) ? role.Pos : (-1);
			}
			Card card = cards[0];
			_cardModel.SortCard(eType);
			card.CardView.PlaySortCardAnim(eType, delegate
			{
				ReOrderCardSibling(eType);
				Singleton<PvpCardController>.Ref().UnLockTouchCard();
				Singleton<PvpCardController>.Ref().UnLockTouchDrag();
			});
		}

		private void RemoveCardFunc(CardCache cardCache, TeamType eType, BCard card)
		{
			bool flag = _cardBuffController.CheckBuffByTypesJustOne(eType, card.Uid, "LE102");
			bool flag2 = _cardBuffController.CheckBuffByTypesJustOne(eType, card.Uid, "LE105");
			bool flag3 = _cardBuffController.CheckBuffByTypesJustOne(eType, card.Uid, "LE115");
			Card card2 = _cardModel.RemoveCard(card, eType);
			if (card2 != null && card2.CardView != null)
			{
				PvpBaseCardView cardView = card2.CardView;
				if (flag)
				{
					cardView.PlayRemoveCardWithEffectAnim("LE102", (eType == TeamType.My) ? MyCardEffectArea : EnemyCardEffectArea, eType, null);
				}
				else if (flag2)
				{
					cardView.PlayRemoveCardWithEffectAnim("LE105", (eType == TeamType.My) ? MyCardEffectArea : EnemyCardEffectArea, eType, null);
				}
				else if (flag3)
				{
					cardView.PlaySpecialRemoveCardAnim(cardCache.CardNum - 1 - cardCache.Cards.Count, cardCache.CardNum, (eType == TeamType.My) ? MyCardEffectArea : EnemyCardEffectArea, eType, null);
				}
				else
				{
					cardView.PlayRemoveCardAnim(eType, null);
				}
			}
			RefreshCurCardNum();
			GetCardDataFromCache(cardCache);
		}

		private bool RemoveInitCardViewInWatch(CardCache cardCache, BCard bCard, TeamType eType)
		{
			if (eType != TeamType.My)
			{
				return false;
			}
			if ((_cardModel.InitCards[0] != null && _cardModel.InitCards[0].Count > 0) || (_cardModel.InitCards[1] != null && _cardModel.InitCards[1].Count >= 1))
			{
				Card card = _cardModel.GetCard(bCard.Uid);
				if (card != null && card.CardView != null)
				{
					_cardModel.RemoveCardByClient(bCard.Uid, TeamType.My);
					card.CardView.CardDispearAnim(MyCardEffectArea, 1.8f);
					card.CardView.DestoryCardView();
				}
				GetCardDataFromCache(cardCache);
				return true;
			}
			return false;
		}

		private void CheckRemoveCardSkin(BCard bCard)
		{
			int num = (int)PvpBuffController.GetBuffValueByType(bCard.States, "LE117");
			if (num >= 1 && !_cardSkinData.ContainsKey(bCard.Uid))
			{
				_cardSkinData[bCard.Uid] = num;
			}
		}

		public int GetRemoveCardSkin(string skillUID)
		{
			int value = 0;
			_cardSkinData.TryGetValue(skillUID, out value);
			return value;
		}

		private bool PlayRemoveCard(CardCache cardCache, BCard bCard, TeamType eType, string id, Action callback)
		{
			if (RemoveInitCardViewInWatch(cardCache, bCard, eType))
			{
				return false;
			}
			Card card = _cardModel.GetCard(eType, id);
			if (card != null)
			{
				_cardModel.ResetCardState(card, bCard.States);
				Singleton<PvpHistoryCardController>.Ref().AddHistoryCardForWait(bCard, eType);
				if (card.CardView != null)
				{
					card.CardView.PlayFlopCardAnim((eType == TeamType.My) ? MyCardEffectArea : EnemyCardEffectArea, callback);
					return true;
				}
			}
			else if (eType == TeamType.Other)
			{
				if (EnemyPlaySuperSkillCard(cardCache, bCard))
				{
					return true;
				}
			}
			else
			{
				PlaySuperSkillCard(cardCache, bCard);
			}
			callback?.Invoke();
			return false;
		}

		private bool EnemyPlaySuperSkillCard(CardCache cardCache, BCard bCard)
		{
			Card card = PvpCardModel.ParseCardData(bCard, TeamType.Other);
			// 3 = SkillType.SUPER_SKILL
			if (card.CfgSkillType != 3)
			{
				return false;
			}
			CreateCardView(card, TeamType.Other);
			card.CardView.PlayFlopCardAnim(EnemyCardEffectArea, delegate
			{
				card.CardView.PlayRemoveCardAnim(TeamType.Other, null);
				Singleton<PvpHistoryCardController>.Ref().AddHistoryCardForWait(bCard, TeamType.Other, card);
				GetCardDataFromCache(cardCache);
			});
			return true;
		}

		private bool PlaySuperSkillCard(CardCache cardCache, BCard bCard)
		{
			Card card = PvpCardModel.ParseCardData(bCard);
			// 3 = SkillType.SUPER_SKILL
			if (card.CfgSkillType != 3)
			{
				return false;
			}
			CreateCardView(card, TeamType.My);
			if (card.CardView != null)
			{
				card.CardView.DestoryCardView();
				Singleton<PvpHistoryCardController>.Ref().AddHistoryCardForWait(bCard, TeamType.My, card);
			}
			return true;
		}

		private void AddCardFunc(CardCache cardCache, TeamType eType, Game.Model.PVP.Card pcard)
		{
			bool flag = _cardBuffController.CheckBuffByTypesJustOne(eType, pcard.Id, "LE102", "LE104");
			bool flag2 = _cardBuffController.CheckBuffByTypesJustOne(eType, pcard.Id, "LE108");
			if (flag)
			{
				pcard.CardView.StopCardSortAnim(eType);
				pcard.CardView.PlayNoMoveAddCardAnim(eType, delegate
				{
					ReOrderCardSibling(eType);
					RefreshCurCardNum();
					GetCardDataFromCache(cardCache);
				});
			}
			else if (flag2 && eType == TeamType.My)
			{
				pcard.CardView.PlayChangeCardAnim(TeamType.My, delegate
				{
					RefreshLeftCardNum(eType);
					ReOrderCardSibling(eType);
					RefreshCurCardNum();
					GetCardDataFromCache(cardCache);
				});
			}
			else
			{
				pcard.CardView.PlayAddCardAnim(eType, delegate
				{
					RefreshLeftCardNum(eType);
					ReOrderCardSibling(eType);
					RefreshCurCardNum();
					GetCardDataFromCache(cardCache);
				});
			}
		}

		private void RefreshLeftCardNum(TeamType eType)
		{
			Team team = Singleton<PvpSceneModel>.Ref().GetTeam(eType);
			if (team != null)
			{
				int num = team.CardNum - 1;
				// REVIVAL: never below the server's count. CardLibEvent has the number after the draw, so counting every new card down
				// from it took them off twice, and cards that were created instead of drawn as well (3 cards left showed 0).
				if (num >= team.CardLibraryNum)
				{
					team.CardNum = num;
					UITools.DispatchMessage("RoleEvent.UpdateUIState");
				}
			}
		}

		public void StartFightStateForCard()
		{
			if (!(PvpScene.Instance == null) && PvpScene.Instance.GetState() != PvpScene.SceneState.CardShow)
			{
				PvpScene.Instance.SetState(PvpScene.SceneState.CardShow);
			}
		}

		public void EndFightStateForCard()
		{
			if (PvpScene.Instance != null && PvpScene.Instance.GetState() == PvpScene.SceneState.CardShow)
			{
				PvpScene.Instance.PopState();
			}
		}

		public void RefreshCurCardNum()
		{
			UITools.DispatchMessage("CardEvent.EventRefreshCurCardNum");
		}

		private void AddInitCardFunc(CardCache cardCache, TeamType eType, BCard card)
		{
			if (eType != TeamType.My)
			{
				DoNewCardCache(cardCache, eType, card);
			}
			else
			{
				DoIninNewCard(cardCache, eType, card);
			}
		}

		private void InitCardFinish(CardCache cardCache)
		{
			List<Card> cards = _cardModel.GetCards(TeamType.My);
			if (cards != null && cards.Count >= 1)
			{
				cards[0].CardView.PlaySortCardAnim(TeamType.My, true, 0.85f, 0.4f, delegate
				{
					ReOrderCardSibling(TeamType.My);
					PvpInitCardController pvpInitCardController = Singleton<PvpInitCardController>.Ref();
					pvpInitCardController.ResetCardEventType(TeamType.My);
					pvpInitCardController.ResetCardEventType(TeamType.Other);
					Singleton<PvpInitCardController>.Ref().ClearInitCard();
					CheckDiffInitCard();
					RefreshCurCardNum();
					Singleton<PvpCardController>.Ref().CheckCardPower();
					GetCardDataFromCache(cardCache);
				});
			}
			else
			{
				GetCardDataFromCache(cardCache);
			}
		}

		private void CheckDiffInitCard()
		{
			List<BCard>[] array = _cardModel.CheckInitCardDiff();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == null || array[i].Count == 0)
				{
					continue;
				}
				foreach (BCard item in array[i])
				{
					TeamType eType = (TeamType)i;
					Card card = _cardModel.AddCard(item, eType);
					if (CreateCardView(card, eType))
					{
						card.CardView.PlayNoMoveAddCardAnim(eType, delegate
						{
							ReOrderCardSibling(eType);
						});
					}
				}
			}
		}

		public float GetDamageBuffValue(Game.Model.PVP.Card card)
		{
			// The 2.1 build looks the owner up and ignores the result.
			Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			float num = (PvpBuffController.GetStateTypeCount(card.Buffs, "LE103") > 0) ? 2f : 1f;
			float buffValue = GetBuffValue(card, StateType.AddSuffix("LE5", card.CfgSkillType));
			float buffValue2 = GetBuffValue(card, StateType.AddSuffix("LE5", 0));
			float buffValue3 = GetBuffValue(card, StateType.AddSuffix("LE34", card.CfgSkillType));
			float buffValue4 = GetBuffValue(card, StateType.AddSuffix("LE34", 0));
			float buffValue5 = GetBuffValue(card, StateType.AddSuffix("LE35", card.CfgSkillType));
			float buffValue6 = GetBuffValue(card, StateType.AddSuffix("LE35", 0));
			float num2 = Mathf.Clamp(buffValue2 + 1f, 0f, buffValue2 + 1f);
			float num3 = Mathf.Clamp(buffValue + 1f, 0f, buffValue + 1f);
			float num4 = Mathf.Clamp(buffValue4 + 1f, 0f, buffValue4 + 1f);
			float num5 = Mathf.Clamp(buffValue3 + 1f, 0f, buffValue3 + 1f);
			float num6 = Mathf.Clamp(buffValue6 + 1f, 0f, buffValue6 + 1f);
			float num7 = Mathf.Clamp(buffValue5 + 1f, 0f, buffValue5 + 1f);
			float num8 = num2 * num3 * num4 * num5 * num6 * num7;
			return num * num8;
		}

		public float GetEnergyBuffValue(Game.Model.PVP.Card card)
		{
			return 1f;
		}

		public float GetHealBuffValue(Game.Model.PVP.Card card)
		{
			float buffValue = GetBuffValue(card, StateType.AddSuffix("LE9", card.CfgSkillType));
			float buffValue2 = GetBuffValue(card, StateType.AddSuffix("LE9", 0));
			float buffValue3 = GetBuffValue(card, StateType.AddSuffix("LE35", card.CfgSkillType));
			float buffValue4 = GetBuffValue(card, StateType.AddSuffix("LE35", 0));
			float num = Mathf.Clamp(buffValue2 + 1f, 0f, buffValue2 + 1f);
			float num2 = Mathf.Clamp(buffValue + 1f, 0f, buffValue + 1f);
			float num3 = Mathf.Clamp(buffValue4 + 1f, 0f, buffValue4 + 1f);
			float num4 = Mathf.Clamp(buffValue3 + 1f, 0f, buffValue3 + 1f);
			return num * num2 * num3 * num4;
		}

		public float GetShieldBuffValue(Game.Model.PVP.Card card)
		{
			float buffValue = GetBuffValue(card, StateType.AddSuffix("LE31", card.CfgSkillType));
			float buffValue2 = GetBuffValue(card, StateType.AddSuffix("LE31", 0));
			float buffValue3 = GetBuffValue(card, StateType.AddSuffix("LE35", card.CfgSkillType));
			float buffValue4 = GetBuffValue(card, StateType.AddSuffix("LE35", 0));
			float num = Mathf.Clamp(buffValue2 + 1f, 0f, buffValue2 + 1f);
			float num2 = Mathf.Clamp(buffValue + 1f, 0f, buffValue + 1f);
			float num3 = Mathf.Clamp(buffValue4 + 1f, 0f, buffValue4 + 1f);
			float num4 = Mathf.Clamp(buffValue3 + 1f, 0f, buffValue3 + 1f);
			return num * num2 * num3 * num4;
		}

		public float GetBuffValue(Game.Model.PVP.Card card, string stateType)
		{
			bool isEnemy = card.IsEnemy;
			PvpSceneModel pvpSceneModel = Singleton<PvpSceneModel>.Ref();
			Team team = isEnemy ? pvpSceneModel.GetOtherTeam() : pvpSceneModel.GetMyTeam();
			if (team == null)
			{
				return 0f;
			}
			float buffValueAdd = team.GetBuffValueAdd(stateType);
			Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
			float num = (role != null) ? role.GetBuffValueAdd(stateType) : 0f;
			float buffValueAdd2 = PvpBuffController.GetBuffValueAdd(card.Buffs, stateType);
			return buffValueAdd + num + buffValueAdd2;
		}

		public float GetTiredValues()
		{
			return Singleton<PvpSceneModel>.Ref().GetTiredRound() / -100f + 1f;
		}

		public int GetAtkValueAdd(int baseAtk, Game.Model.PVP.Card card)
		{
			return valueAddFunc(baseAtk, GetBuffValue(card, "LE1"), GetBuffValue(card, "LE2"));
		}

		public int GetAtkValueAdd(int baseAtk, Game.Model.PVP.Role role)
		{
			return valueAddFunc(baseAtk, role.GetBuffValueAdd("LE1"), role.GetBuffValueAdd("LE2"));
		}

		public int GetMaxHpValueAdd(int baseMaxHp, Game.Model.PVP.Card card)
		{
			return valueAddFunc(baseMaxHp, GetBuffValue(card, "LE3"), GetBuffValue(card, "LE4"));
		}

		public int GetMaxHpValueAdd(int baseMaxHp, Game.Model.PVP.Role role)
		{
			return valueAddFunc(baseMaxHp, role.GetBuffValueAdd("LE3"), role.GetBuffValueAdd("LE4"));
		}

		private int valueAddFunc(float a, float b, float c)
		{
			int num = Mathf.FloorToInt((b + 1f) * a + c);
			return Mathf.Clamp(num, 1, num);
		}

		public void AddCardInLibCardCache(ShowCardInLibEvent pevent)
		{
			if (pevent == null || pevent.Cards == null)
			{
				return;
			}
			TeamType ty = PlayerModel.IsMyTeam(pevent.Teamid) ? TeamType.My : TeamType.Other;
			foreach (BCard card in pevent.Cards)
			{
				card.Ty = 8;
			}
			CardCache cardCache = new CardCache();
			cardCache.Ty = ty;
			cardCache.Cards = pevent.Cards.ToList();
			_cardDataCaches.Enqueue(cardCache);
			PlayCard();
		}

		public void ShowCardInLibAction(CardCache cardCache)
		{
			TeamType teamTy = cardCache.Ty;
			UITools.DispatchMessage("PVP.CardEvent.ExitCard");
			List<Card> list = new List<Card>();
			foreach (BCard card2 in cardCache.Cards)
			{
				Card card3 = PvpCardAnimTool.CloneCardFromBuff(teamTy, PvpCardModel.ParseCardData(card2), "LE108");
				card3.Cety = CardEventType.CloneCard;
				list.Add(card3);
			}
			PvpCardAnimTool.PlayCardFlyAnim(teamTy, list, delegate(Card card)
			{
				PlayCardFlyToLibAnim(teamTy, card);
			}, delegate
			{
				GetCardDataFromCache(cardCache);
			});
		}

		private void PlayCardFlyToLibAnim(TeamType eType, Game.Model.PVP.Card card)
		{
			Vector3 endValue = (eType == TeamType.My) ? MyCardStartPos : EnemyCardStartPos;
			Vector3 endValue2 = new Vector3(53f, -7.5f, 10f);
			RectTransform rootTransform = card.CardView.RootTransform;
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.CardReturn.ToString(), null, false, true);
			if (eType == TeamType.Other)
			{
				// The 2.1 build reads localEulerAngles and ignores the value.
				Vector3 localEulerAngles = rootTransform.localEulerAngles;
				endValue2 = new Vector3(0f, -90f, 10f);
			}
			DOTween.Sequence().SetEase(Ease.InQuad).Append(rootTransform.DOMove(endValue, 0.55f))
				.Insert(0f, card.CardView.transform.DOLocalRotate(endValue2, 0.55f))
				.Insert(0f, card.CardView.transform.DOScale(Vector3.zero * 0.2f, 0.55f))
				.SetDelay(0.45f)
				.OnComplete(delegate
				{
					card.CardView.DestoryCardView();
				});
		}

		public void AddDeadCardCache(ShowCardDeadEvent pevent)
		{
			if (pevent == null || pevent.Cards == null)
			{
				return;
			}
			TeamType ty = PlayerModel.IsMyTeam(pevent.Teamid) ? TeamType.My : TeamType.Other;
			foreach (BCard card in pevent.Cards)
			{
				card.Ty = 6;
			}
			CardCache cardCache = new CardCache();
			cardCache.Ty = ty;
			cardCache.Cards = pevent.Cards.ToList();
			_cardDataCaches.Enqueue(cardCache);
		}

		public void ShowCardDeadAction(CardCache cardCache, BCard bcard)
		{
			TeamType ty = cardCache.Ty;
			RectTransform cardEffectArea = (ty != TeamType.My) ? EnemyCardEffectArea : MyCardEffectArea;
			Card card = PvpCardModel.ParseCardData(bcard);
			card.Cety = CardEventType.DeadCard;
			CreateCardView(card, ty);
			if (ty == TeamType.My)
			{
				Role role = Singleton<PvpSceneModel>.Ref().GetRole(card.OwnerCellId);
				card.CardView.transform.position = role.heroPos.heroMainTransform.position;
			}
			card.CardView.PlayFlopCardAnim(cardEffectArea, delegate
			{
				card.CardView.DestoryCardView(false, 0.55f);
				GetCardDataFromCache(cardCache);
			});
		}

		public void DoEnableSkillAction()
		{
			if (!_isCardPlaying && Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				UITools.DispatchMessage("CardEvent.EnableSkillActionEvent", CheckEnableSkillAction());
			}
		}

		public bool CheckEnableSuperSkillAction(out int heroIndex)
		{
			heroIndex = 0;
			Role[] roles = Singleton<PvpSceneModel>.Ref().GetMyTeam().Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				if (roles[i].IsAngerFull() && roles[i].CanActionSuperskill)
				{
					heroIndex = roles[i].Pos;
					return true;
				}
			}
			return false;
		}

		public bool CheckEnableCardSkillAction(params SkillType[] skillTypes)
		{
			if (skillTypes == null)
			{
				return false;
			}
			foreach (Card card in _cardModel.GetCards(TeamType.My))
			{
				if (card.CanAcion && Array.Exists(skillTypes, (SkillType s) => card.CfgSkillType == (int)s))
				{
					return true;
				}
			}
			return false;
		}

		public bool CheckEnableCardSkillAction()
		{
			foreach (Card card in _cardModel.GetCards(TeamType.My))
			{
				if (card.CanAcion)
				{
					return true;
				}
			}
			return false;
		}

		public bool CheckEnableSkillAction()
		{
			Role[] roles = Singleton<PvpSceneModel>.Ref().GetMyTeam().Roles;
			for (int i = 0; i < roles.Length; i++)
			{
				if (roles[i].IsAngerFull() && roles[i].CanActionSuperskill)
				{
					return true;
				}
			}
			foreach (Card card in _cardModel.GetCards(TeamType.My))
			{
				if (card.CanAcion)
				{
					return true;
				}
			}
			return false;
		}

		private bool CheckHaveOutlineFx(Game.Model.PVP.Card card)
		{
			if (card.CardView != null && card.CardView.OutLineEffect != null)
			{
				return card.CardView.OutLineEffect.activeSelf;
			}
			return false;
		}
	}
}
