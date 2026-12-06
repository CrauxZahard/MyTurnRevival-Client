// Ported from the 2.1 arm64 build (Game.UI.Logic.Buy2DialogLayer, incl. <>c and <>c__DisplayClass40_0). All methods ported.
using System;
using System.Collections.Generic;
using System.Linq;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class Buy2DialogLayer : BaseDialogLayer
	{
		public Text TextMsg;

		public Text TextTitle;

		public Text ButtonTextGold;

		public Text ButtonTextDiamond;

		public Text TextTicket;

		public Button BtnGold;

		public Button BtnDiamond;

		public Button BtnFree;

		public Button BtnTicket;

		public Dropdown DropdownObj;

		public GameObject ObjFreeInfo;

		public Text TxtAwardTips;

		private Action _callbackCancel;

		public const string KeyMsg = "KeyMsg";

		public const string KeyTitle = "KeyTitle";

		public const string KeyValue1 = "KeyValue1";

		public const string KeyValue2 = "KeyValue2";

		public const string KeyClickClose = "KeyClickClose";

		public const string KeyClickLeft = "KeyClickLeft";

		public const string KeyClickRight = "KeyClickRight";

		private int _value1;

		private int _value2;

		private int _duelModeMultiplyGoldAllow = 1;

		private int _maxMultiple = 5;

		private int _selectMultipleValueIndex = 1;

		private int _multipleValue = 1;

		private int _needTicket;

		private string defaultColorStr = "#FAD6BB";

		private Color defaultColor;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			TextMsg.text = extras.GetString("KeyMsg");
			TextTitle.text = extras.GetString("KeyTitle");
			_value1 = extras.GetInt("KeyValue1");
			_value2 = extras.GetInt("KeyValue2");
			_callbackCancel = (Action)extras.GetObject("KeyClickClose");
			ColorUtility.TryParseHtmlString(defaultColorStr, out defaultColor);
			InitMultiplyGoldAllow();
			RefreshDropdown();
			CheckShowFreeText();
			CheckShowButton();
			CheckShowAwardTips();
		}

		private void InitMultiplyGoldAllow()
		{
			string value = LoadConfigMgr.GetGlobalConfig("duelModeMultiplyGoldAllow").value;
			if (!string.IsNullOrEmpty(value))
			{
				List<string> list = value.Split(';').ToList();
				List<string> allowed = list.FindAll((string s) => s == "1");
				if (allowed != null)
				{
					_duelModeMultiplyGoldAllow = allowed.Count;
				}
				_maxMultiple = list.Count;
			}
		}

		private void CheckShowAwardTips()
		{
			int currState = Singleton<PeakModel>.Ref().NewPeak.CurrState;
			TxtAwardTips.text = LanguageMgr.LanguageUI(currState != 0 ? "ui_lobby_peak_15" : "ui_lobby_peak_14");
		}

		private void CheckShowFreeText()
		{
			ObjFreeInfo.SetActive(Singleton<PeakModel>.Ref().NewPeak.CurrState == 0);
		}

		private void CheckShowButton()
		{
			int currState = Singleton<PeakModel>.Ref().NewPeak.CurrState;
			int tick = Singleton<ItemModel>.Ref().GetMyArenaTick();
			_multipleValue = _selectMultipleValueIndex - (currState == 0 ? 1 : 0);
			if (_selectMultipleValueIndex == 1)
			{
				if (currState == 0)
				{
					ShowFreeButton();
				}
				else if (tick >= 1)
				{
					ShowTicketButton(1);
				}
				else
				{
					ShowGoldButton(1);
				}
			}
			else if (tick >= _multipleValue)
			{
				ShowTicketButton(_multipleValue);
			}
			else if (_selectMultipleValueIndex <= _duelModeMultiplyGoldAllow)
			{
				ShowGoldAndDiamondButton(_multipleValue);
			}
			else
			{
				ShowDiamondButton(_multipleValue);
			}
		}

		private void ShowFreeButton()
		{
			BtnFree.gameObject.SetActive(true);
			BtnGold.gameObject.SetActive(false);
			BtnDiamond.gameObject.SetActive(false);
			BtnTicket.gameObject.SetActive(false);
		}

		private void ShowTicketButton(int tick)
		{
			_needTicket = tick;
			BtnFree.gameObject.SetActive(false);
			BtnGold.gameObject.SetActive(false);
			BtnDiamond.gameObject.SetActive(false);
			BtnTicket.gameObject.SetActive(true);
			TextTicket.text = tick.ToString();
		}

		private void ShowDiamondButton(int multiplyValue)
		{
			BtnFree.gameObject.SetActive(false);
			BtnGold.gameObject.SetActive(false);
			BtnDiamond.gameObject.SetActive(true);
			BtnTicket.gameObject.SetActive(false);
			ButtonTextDiamond.text = (_value2 * multiplyValue).ToString();
			CheckEnoughMoney(PeakModel.BuyType.Diamond, _value2 * multiplyValue, ButtonTextDiamond);
		}

		private void ShowGoldButton(int multiplyValue)
		{
			BtnFree.gameObject.SetActive(false);
			BtnGold.gameObject.SetActive(true);
			BtnDiamond.gameObject.SetActive(false);
			BtnTicket.gameObject.SetActive(false);
			ButtonTextGold.text = (_value1 * multiplyValue).ToString();
			CheckEnoughMoney(PeakModel.BuyType.Coin, _value1 * multiplyValue, ButtonTextGold);
		}

		private void ShowGoldAndDiamondButton(int multiplyValue)
		{
			BtnFree.gameObject.SetActive(false);
			BtnGold.gameObject.SetActive(true);
			BtnDiamond.gameObject.SetActive(true);
			BtnTicket.gameObject.SetActive(false);
			ButtonTextGold.text = (_value1 * multiplyValue).ToString();
			ButtonTextDiamond.text = (_value2 * multiplyValue).ToString();
			CheckEnoughMoney(PeakModel.BuyType.Coin, _value1 * multiplyValue, ButtonTextGold);
			CheckEnoughMoney(PeakModel.BuyType.Diamond, _value2 * multiplyValue, ButtonTextDiamond);
		}

		private void CheckEnoughMoney(PeakModel.BuyType buyType, int value, Text text)
		{
			ItemModel itemModel = Singleton<ItemModel>.Ref();
			int have = buyType == PeakModel.BuyType.Coin ? itemModel.GetMyCoin() : itemModel.GetMyDiamond();
			text.color = have < value ? Color.red : defaultColor;
		}

		private bool CheckEnoughMoney2(PeakModel.BuyType buyType, int value)
		{
			ItemModel itemModel = Singleton<ItemModel>.Ref();
			int have = buyType == PeakModel.BuyType.Coin ? itemModel.GetMyCoin() : itemModel.GetMyDiamond();
			if (have >= value)
			{
				return true;
			}
			CurrencyType currencyType = buyType != PeakModel.BuyType.Coin ? CurrencyType.Diamond : CurrencyType.Coin;
			UITools.ShowConfirm(LanguageMgr.LanguageUI(buyType != PeakModel.BuyType.Coin ? "common_go_to_recharge" : "common_go_to_buy_coins"), delegate
			{
				UITools.ShowBuyCurrencyDialog(currencyType);
			}, null, null, "");
			return false;
		}

		public void OnClickFree()
		{
			Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, BattleType.Peak);
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Peak_Buy2_Dialog_Prefab), true);
		}

		public void OnClickTicket()
		{
			Singleton<PeakController>.Ref().OnReq1451(PeakModel.BuyType.Ticket, _selectMultipleValueIndex, delegate
			{
				Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, BattleType.Peak);
			});
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Peak_Buy2_Dialog_Prefab), true);
		}

		public void OnClickLeft()
		{
			if (CheckEnoughMoney2(PeakModel.BuyType.Coin, _multipleValue * _value1))
			{
				Singleton<PeakController>.Ref().OnReq1451(PeakModel.BuyType.Coin, _selectMultipleValueIndex, delegate
				{
					Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, BattleType.Peak);
				});
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Peak_Buy2_Dialog_Prefab), true);
		}

		public void OnClickRight()
		{
			if (CheckEnoughMoney2(PeakModel.BuyType.Diamond, _multipleValue * _value2))
			{
				Singleton<PeakController>.Ref().OnReq1451(PeakModel.BuyType.Diamond, _selectMultipleValueIndex, delegate
				{
					Singleton<NewArenaController>.Ref().OnReq1443(NewArenaModel.MatchType.BeginMatch, BattleType.Peak);
				});
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Peak_Buy2_Dialog_Prefab), true);
		}

		public void OnClickCancel()
		{
			if (_callbackCancel != null)
			{
				_callbackCancel();
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Lobby_Peak_Buy2_Dialog_Prefab), true);
		}

		public void OnValueChange()
		{
			Debug.Log(string.Format("{0}, {1}", DropdownObj.captionText.text, DropdownObj.value));
			if (!string.IsNullOrEmpty(DropdownObj.captionText.text))
			{
				_selectMultipleValueIndex = DropdownObj.value + 1;
				CheckShowButton();
			}
		}

		private void RefreshDropdown()
		{
			DropdownObj.ClearOptions();
			List<string> options = new List<string>(_maxMultiple);
			int i = 0;
			while (i < _maxMultiple)
			{
				i++;
				options.Add(string.Format("{0}{1}", i, LanguageMgr.LanguageUI("ui_lobby_peak_8")));
			}
			DropdownObj.AddOptions(options);
			Revival.Game.DropdownFit.Apply(DropdownObj);   // REVIVAL: the list showed no rows (Revival.Game.DropdownFit)
		}
	}
}
