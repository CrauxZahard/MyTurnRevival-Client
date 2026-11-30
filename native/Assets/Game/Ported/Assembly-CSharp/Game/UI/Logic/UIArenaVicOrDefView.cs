// Ported from the 2.1 arm64 build (Game.UI.Logic.UIArenaVicOrDefView incl. <>c lambdas). All methods ported. Revival: none.
using System;
using System.Linq;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_VicOrDef_View")]
	public class UIArenaVicOrDefView : UIView<UIArenaVicOrDefView>
	{
		public GameObject StarChangeObj;

		public Color DefaulColor;

		public Color HighlightColor;

		public GameObject[] HighlightVictories;

		public Text[] HighlightVictoriesTxt;

		public GameObject VictoryEffect;

		public Text VictoryEffectTxt;

		public GameObject[] HighlightDefeats;

		public Text[] HighlightDefeatsTxt;

		public GameObject DefeatEffect;

		public GameObject WinBgObj;

		public Text WinTitleTxt;

		public Text WinNumTxt;

		public UIArenaAwardPreview AwardPreview;

		private bool _showEffect;

		private NewPeak _peak
		{
			get
			{
				return Singleton<PeakModel>.Ref().NewPeak;
			}
		}

		protected override void Awake()
		{
			base.Awake();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			Refresh();
			if (!base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(true);
			}
		}

		public override void OnLeave()
		{
			base.OnLeave();
			if (base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(false);
			}
		}

		private void FullUI()
		{
			Refresh();
		}

		private void Refresh()
		{
			SetAwardPreview();
			SetFightingStatistics();
			SetWinBgShow();
			SetMonthTotalWinNum();
		}

		private void SetWinBgShow()
		{
			bool flag = _peak == null || _peak.CurrState == 1 || _peak.CurrState == 0;
			WinBgObj.gameObject.SetActive(flag);
			StarChangeObj.gameObject.SetActive(!flag);
		}

		private void SetMonthTotalWinNum()
		{
			WinNumTxt.text = (_peak != null) ? _peak.MonthTotalWins.ToString() : "0";
		}

		private void SetAwardPreview()
		{
			int[] array = _peak.BattleResult.ToArray();
			int winNum = 0;
			if (array != null && array.Length != 0)
			{
				int[] array2 = Array.FindAll(array, (int x) => x == 0);
				winNum = array.Length - ((array2 != null) ? array2.Length : 0);
			}
			AwardPreview.OnInit(winNum);
		}

		private void SetFightingStatistics()
		{
			int num = 0;
			ResetFightingStatistics();
			if (_peak == null)
			{
				return;
			}
			int[] array = _peak.BattleResult.ToArray();
			if (array == null || array.Length == 0)
			{
				return;
			}
			int num2 = array[array.Length - 1];
			int[] array2 = Array.FindAll(array, (int x) => x == 0);
			int num3 = (array2 != null) ? array2.Length : 0;
			num = array.Length - num3;
			if (_showEffect)
			{
				if (num2 != 0)
				{
					VictoryEffect.transform.position = HighlightVictories[num - 1].transform.position;
					VictoryEffectTxt.text = num.ToString();
					VictoryEffect.SetActive(true);
					num--;
				}
				else
				{
					DefeatEffect.transform.position = HighlightDefeats[num3 - 1].transform.position;
					DefeatEffect.SetActive(true);
					num3--;
				}
			}
			for (int i = 0; i < num; i++)
			{
				HighlightVictories[i].SetActive(true);
				HighlightVictoriesTxt[i].color = HighlightColor;
			}
			for (int j = 0; j < num3; j++)
			{
				HighlightDefeats[j].SetActive(true);
				Color color = HighlightDefeatsTxt[j].color;
				HighlightDefeatsTxt[j].color = new Color(color.r, color.g, color.b, 0f);
			}
		}

		private void ResetFightingStatistics()
		{
			for (int i = 0; i < HighlightVictories.Length; i++)
			{
				HighlightVictories[i].SetActive(false);
				HighlightVictoriesTxt[i].color = DefaulColor;
			}
			for (int j = 0; j < HighlightDefeats.Length; j++)
			{
				HighlightDefeats[j].SetActive(false);
				Color color = HighlightDefeatsTxt[j].color;
				HighlightDefeatsTxt[j].color = new Color(color.r, color.g, color.b, 1f);
			}
			VictoryEffect.SetActive(false);
			DefeatEffect.SetActive(false);
		}

		[EventMethod("Rsp1441", "Rsp1452", "Rsp1451")]
		private void OnRsp1441(params object[] Params)
		{
			Refresh();
		}
	}
}
