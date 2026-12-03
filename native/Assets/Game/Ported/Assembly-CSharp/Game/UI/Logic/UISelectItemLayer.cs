// Ported from the 2.1 arm64 build (Game.UI.Logic.UISelectItemLayer, incl. <>c, <>c__DisplayClass43_0 and
// <>c__DisplayClass44_0). All methods ported.
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UISelectItemLayer : BaseDialogLayer
	{
		public const string ItemRecordInfoKey = "ItemRecord";

		public const string CallbackKey = "callback";

		public const string NoReceivedTips = "noreceiveTips";

		public const string BottomTipsVisible = "bottonTipsVisible";

		[Header("Bind UI Object")]
		public GameObject CloseBtn;

		public Button ReceiveAwardBtn;

		[Header("Grid Info")]
		public float CellWidth = 184f;

		public float Spacing = 120f;

		public Transform AwardsRoot;

		[Header("Effect")]
		public CanvasGroup CanvasGrp;

		public GameObject TitleEffectObj;

		public GameObject HighlightBgEffectObj;

		public GameObject[] BackRareEffects;

		public GameObject[] FrontRareEffects;

		public Transform CardRarityFrontEffectTrans;

		public CanvasGroup TouchCanvasGrp;

		public Text BottomTipsTxt;

		private const float SCALE_TIME = 0.25f;

		private const float SCALE_OUT_EXPO = 0.03f;

		private const float SCALE_IN_EXPO = 0.04f;

		private Vector3 SCALE_MIN = new Vector3(0.001f, 0.001f, 0.001f);

		private bool _bottomTipsVisible;

		private string _noReceiveTips = "";

		private bool touchEnabled;

		private List<ItemRecord> itemRecords;

		private bool notShowAnim;

		private int selectedIndex = -1;

		private Action<int> callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			if (extras != null)
			{
				itemRecords = extras.GetObject("ItemRecord") as List<ItemRecord>;
				callback = extras.GetObject("callback") as Action<int>;
				_noReceiveTips = extras.GetString("noreceiveTips");
				_bottomTipsVisible = extras.GetBool("bottonTipsVisible");
			}
			InitUI();
		}

		public override void OnExit()
		{
			base.OnExit();
			UITools.AddChildToParent(transform, HighlightBgEffectObj.transform);
			DoRecycle();
		}

		private void Reset()
		{
			if (HighlightBgEffectObj != null)
			{
				HighlightBgEffectObj.SetActive(false);
			}
			if (CloseBtn != null)
			{
				CloseBtn.SetActive(false);
			}
			if (ReceiveAwardBtn != null)
			{
				ReceiveAwardBtn.interactable = false;
				ReceiveAwardBtn.gameObject.SetActive(false);
			}
			if (BottomTipsTxt != null)
			{
				BottomTipsTxt.transform.gameObject.SetActive(_bottomTipsVisible);
			}
		}

		private void DoRecycle()
		{
			CommonCardItem[] cardItems = AwardsRoot.GetComponentsInChildren<CommonCardItem>();
			if (cardItems != null)
			{
				Array.ForEach(cardItems, delegate(CommonCardItem item)
				{
					item.DoRecycle();
				});
			}
			CommonAwardItem[] awardItems = AwardsRoot.GetComponentsInChildren<CommonAwardItem>();
			if (awardItems != null)
			{
				Array.ForEach(awardItems, delegate(CommonAwardItem item)
				{
					item.DoRecycle();
				});
			}
		}

		private void InitUI()
		{
			Reset();
			SetEffectLayer();
			CreateItems();
		}

		public void OnClickCloseBtn()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_SelectItemLayer_Prefab), true);
		}

		public void OnClickReceiveAwardBtn()
		{
			touchEnabled = false;
			OnClose();
		}

		private void OnClickAward(CommonHeroAndEquipAward cardItem)
		{
			int index = cardItem.ExtraData;
			if (selectedIndex == index)
			{
				return;
			}
			selectedIndex = index;
			ShowEffect(cardItem);
			bool isItemCard = cardItem != null && cardItem.ItemType == CardModel.CardItemType.ItemCard;
			HighlightBgEffectObj.transform.localPosition = new Vector3(0f, isItemCard ? 4f : -14f, 0f);
			HighlightBgEffectObj.transform.localScale = new Vector3(1f, isItemCard ? 1f : 1.1f, 1f);
		}

		private void OnClickAward(CommonAwardItem awardItem)
		{
			if (awardItem.NotCanSelected)
			{
				return;
			}
			int index = awardItem.ExtraData;
			if (selectedIndex != index)
			{
				selectedIndex = index;
				ShowEffect(awardItem);
			}
		}

		private void OnLongClick(CommonHeroAndEquipAward cardItem)
		{
			if (touchEnabled)
			{
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCardByItemID(cardItem.ItemID);
				Singleton<CardController>.Ref().ShowCardDetailInfoLayer(baseCard);
			}
		}

		private void OnLongClick(CommonAwardItem awardItem)
		{
			if (touchEnabled)
			{
				awardItem.ShowItemTips();
			}
		}

		private void ShowEffect(Component component)
		{
			component.DOKill(false);
			HighlightBgEffectObj.SetActive(false);
			HighlightBgEffectObj.SetActive(true);
			UITools.AddChildToParent(component.transform, HighlightBgEffectObj.transform);
			HighlightBgEffectObj.transform.SetAsFirstSibling();
			if (ReceiveAwardBtn != null)
			{
				ReceiveAwardBtn.interactable = true;
			}
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
		}

		private void OnClose()
		{
			if (string.IsNullOrEmpty(_noReceiveTips))
			{
				if (callback != null)
				{
					LayerManager.CloseLayerJustName(new Intent(LayerType.UI_SelectItemLayer_Prefab), true);
					int itemId = (selectedIndex >= 0 && selectedIndex < itemRecords.Count) ? itemRecords[selectedIndex].ItemId : 0;
					if (callback != null)
					{
						callback(itemId);
					}
				}
			}
			else
			{
				ToastManage.MakeUIText(_noReceiveTips);
			}
		}

		private Transform CreateItem(ItemRecord awardRecord, int index)
		{
			GameObject award = UxShareManager.CreateAward(awardRecord.ItemId, awardRecord.ItemNum, AwardsRoot, false, false, true);
			if (award == null)
			{
				return null;
			}
			CommonAwardItem awardItem = award.GetComponent<CommonAwardItem>();
			if (awardItem != null)
			{
				awardItem.ExtraData = index - 1;
				awardItem.SetClickAction(OnClickAward);
				awardItem.SetLongClickAction(OnLongClick);
			}
			CommonHeroAndEquipAward cardAward = award.GetComponent<CommonHeroAndEquipAward>();
			if (cardAward != null)
			{
				cardAward.ExtraData = index - 1;
				cardAward.SetClickAction(OnClickAward);
				cardAward.SetLongClickAction(OnLongClick);
			}
			return award != null ? award.transform : null;
		}

		private void SetEffectLayer()
		{
			if (TitleEffectObj != null)
			{
				int sortingOrder = transform.GetComponent<Canvas>().sortingOrder;
				SpriteRenderer[] renderers = TitleEffectObj.GetComponentsInChildren<SpriteRenderer>();
				for (int i = 0; i < renderers.Length; i++)
				{
					renderers[i].sortingOrder = sortingOrder + 1;
				}
			}
		}

		private void SetEffectLayer(Transform trans)
		{
			if (trans == null)
			{
				return;
			}
			int soringOrder = transform.GetComponent<Canvas>().sortingOrder;
			Renderer[] renderers = trans.GetComponentsInChildren<Renderer>();
			if (renderers != null)
			{
				Array.ForEach(renderers, delegate(Renderer r)
				{
					r.sortingOrder = soringOrder + 1;
				});
			}
		}

		private void CreateItems()
		{
			if (itemRecords != null && itemRecords.Count >= 1)
			{
				int rarity;
				Cfg_Award_JsonReader reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_Award_Json.json") as Cfg_Award_JsonReader;
				Cfg_Award_JsonData awardCfg;
				if (reader != null && reader.DataInFile.TryGetValue(itemRecords[0].Awardid, out awardCfg))
				{
					rarity = awardCfg.rare;
				}
				else
				{
					rarity = 0;
				}
				int siblingIndex = 0;
				for (int i = 0; i < itemRecords.Count; i++)
				{
					Vector3 position = new Vector3((Spacing + CellWidth) * (float)(i - 1), 0f, 0f);
					Transform effectTrans = InitCardRarityBackEffect(rarity, position);
					if (effectTrans != null)
					{
						effectTrans.SetSiblingIndex(siblingIndex++);
					}
					Transform trans = CreateItem(itemRecords[i], i + 1);
					if (trans.GetComponent<CommonCardItem>() == null && effectTrans != null)
					{
						effectTrans.gameObject.SetActive(false);
					}
					if (trans == null)
					{
						if (effectTrans != null)
						{
							GameObjectExpand.DestroyImmediate(effectTrans);
						}
						continue;
					}
					trans.localPosition = position;
					trans.SetSiblingIndex(siblingIndex++);
					Sequence sequence = DOTween.Sequence();
					sequence = sequence.Append(TweenToScale(trans, SCALE_MIN, Vector3.one, Ease.InExpo, 0.25f));
					sequence = sequence.Append(TweenToScale(trans, trans.localScale, new Vector3(1.1f, 1.1f, 1.1f), Ease.InExpo, 0.03f).SetDelay(0.01f));
					sequence = sequence.Append(TweenToScale(trans, trans.localScale, Vector3.one, Ease.InExpo, 0.04f));
					if (effectTrans != null)
					{
						sequence.OnUpdate(delegate
						{
							effectTrans.localScale = trans.localScale;
						});
					}
				}
				InitCardRarityFrontEffect(rarity);
			}
			touchEnabled = true;
			TouchCanvasGrp.enabled = true;
			CloseBtn.SetActive(true);
			TweenToScale(CloseBtn.transform, SCALE_MIN, Vector3.one, Ease.Linear, 0.25f);
			ReceiveAwardBtn.gameObject.SetActive(true);
			TweenToScale(ReceiveAwardBtn.transform, SCALE_MIN, Vector3.one, Ease.Linear, 0.25f);
		}

		private Transform InitCardRarityBackEffect(int rarity, Vector3 position)
		{
			if (rarity < 2 || AwardsRoot == null)
			{
				return null;
			}
			GameObject effect = UnityEngine.Object.Instantiate(BackRareEffects[rarity - 2]);
			UITools.AddChildToParent(AwardsRoot, effect.transform);
			effect.transform.localPosition = position;
			return effect.transform;
		}

		private void InitCardRarityFrontEffect(int rarity)
		{
			if (rarity < 2 || AwardsRoot == null)
			{
				return;
			}
			GameObject effect = UnityEngine.Object.Instantiate(FrontRareEffects[rarity - 2]);
			UITools.AddChildToParent(CardRarityFrontEffectTrans, effect.transform);
			effect.transform.localPosition = Vector3.zero;
			effect.transform.SetAsLastSibling();
			SetEffectLayer(effect.transform);
		}

		private Tweener TweenToScale(Transform trans, Vector3 from, Vector3 to, Ease easeType = Ease.Linear, float time = 0.25f)
		{
			trans.localScale = from;
			return trans.DOScale(to, time).SetEase(easeType);
		}
	}
}
