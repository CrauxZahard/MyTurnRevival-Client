// Ported from the 2.1 arm64 build (Game.UI.Logic.UILobbyPeakCardPool). All methods ported. CreateCardList inlines
// GetCardParentTransform in the original (written as the call). FillUI: DateTime - DateTime, then TimeSpan.Hours
// (0x14202b0 = ticks / TicksPerHour % 24). The card scale 0.8f is read from the .so.
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UILobbyPeakCardPool : BaseDialogLayer
	{
		public RectTransform TranHeroCardList;

		public RectTransform TranEquipCardList;

		public RectTransform TranItemCardList;

		public Text TextInfo;

		private PeakModel _peakModel;

		private void Awake()
		{
			_peakModel = Singleton<PeakModel>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Singleton<PeakController>.Ref().OnReq1453();
		}

		public override void OnRegisterEvent()
		{
			base.OnRegisterEvent();
			UITools.ReceiveMessage(PeakController.ProtRsp1453, OnRsp1453);
		}

		private void FillUI(int refreshTime)
		{
			TimeSpan timeSpan = TimeTools.ConvertToDateTime(refreshTime) - TimeTools.ConvertToDateTime(Singleton<TimeTools>.Ref().GetServerTime());
			TextInfo.text = string.Format(LanguageMgr.LanguageUI("UI_RankDes_5"), timeSpan.Hours);
		}

		private void CreateCardList()
		{
			int num = _peakModel.heroPeakCards.Count + _peakModel.equipPeakCards.Count + _peakModel.itemPeakCards.Count;
			for (int i = 0; i < num; i++)
			{
				PeakModel.PeakCard peakCard = _peakModel.GetPeakCard(i);
				CreateCard(GetCardParentTransform(peakCard.ty), peakCard.id, peakCard.lv, peakCard.talentId).SetClickAction(ShowCardDetail);
			}
		}

		private void ShowCardDetail(CommonCardSimple commonCardSimple)
		{
			Singleton<CardController>.Ref().ShowCardDetailInfoLayer(commonCardSimple.GetBaseCard());
		}

		private CommonCardSimple CreateCard(Transform parent, int id, int lv, int talentId = 0)
		{
			CommonCardSimple commonCardSimple = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", parent);
			commonCardSimple.Init(id, lv, 0, 0, talentId);
			commonCardSimple.HideLv(true);
			commonCardSimple.HideRarity(true);
			if (!PeakController.IsRandomCardPool())
			{
				commonCardSimple.HideTalentIcon();
			}
			commonCardSimple.SetTalentPositionOffset(new Vector2(13f, -6f), 1f);
			commonCardSimple.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			return commonCardSimple;
		}

		private Transform GetCardParentTransform(CardModel.CardItemType ty)
		{
			switch (ty)
			{
			case CardModel.CardItemType.ItemCard:
				return TranItemCardList;
			case CardModel.CardItemType.EquipCard:
				return TranEquipCardList;
			default:
				return TranHeroCardList;
			}
		}

		private void OnRsp1453(object[] param)
		{
			FillUI((int)param[0]);
			CreateCardList();
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}
	}
}
