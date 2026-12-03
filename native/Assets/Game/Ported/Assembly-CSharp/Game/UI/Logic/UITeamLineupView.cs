// Ported from the 2.1 arm64 build (Game.UI.Logic.UITeamLineupView). All methods ported, incl. the lambda
// <>c__DisplayClass17_0.<SaveCurTeamLineup>b__0. Ctor initializers: _colorAry = { "#F5CFA9", "#794C3D" },
// _isAutoTouchToggle = true. OnRsp1441's EventMethod string ("Rsp1441") read from the .so.
using Tools;
using System;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Protocol;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_TeamLineup")]
	public class UITeamLineupView : UIView<UITeamLineupView>
	{
		public Toggle[] Toggles;

		public RectTransform[] PanelItems;

		public RectTransform[] PanelHeros;

		public RectTransform[] PanelEquips;

		private TeamLineupModel _teamLineupModel;

		private string[] _colorAry = new string[2] { "#F5CFA9", "#794C3D" };

		private bool _isAutoTouchToggle = true;

		private int _battleType;

		protected override void Awake()
		{
			base.Awake();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_battleType = bundle.GetInt("SelectPVPMods");
			if (_teamLineupModel == null)
			{
				_teamLineupModel = Singleton<TeamLineupModel>.Ref();
			}
			FullUI();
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
			_teamLineupModel.SwitchTeamLineupByBattleType(_battleType);
			_teamLineupModel.ResetCurTeamLineup();
			RefreshLineup();
		}

		private void ResetToggles()
		{
			for (int i = 0; i < Toggles.Length; i++)
			{
				Toggles[i].isOn = false;
			}
		}

		private void RefreshLineup()
		{
			InitLineup();
			ResetToggles();
			_isAutoTouchToggle = true;
			Toggles[_teamLineupModel.GetCurTeamLineup().id].isOn = true;
		}

		private void ClearTeamLineup(RectTransform[] panels)
		{
			for (int i = 0; i < panels.Length; i++)
			{
				CommonCardSimple card = panels[i].GetComponentInChildren<CommonCardSimple>();
				if (card != null)
				{
					card.DoRecycle();
				}
			}
		}

		private void InitLineup()
		{
			ClearTeamLineup(PanelItems);
			ClearTeamLineup(PanelHeros);
			ClearTeamLineup(PanelEquips);
			TeamLineupModel.TeamLineup curTeamLineup = _teamLineupModel.GetCurTeamLineup();
			if (curTeamLineup == null)
			{
				return;
			}
			System.Collections.Generic.List<int> itemIDs = curTeamLineup.itemIDs;
			for (int i = 0; i < itemIDs.Count; i++)
			{
				if (itemIDs[i] != 0)
				{
					CommonCardSimple item = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", PanelItems[i]);
					item.Init(itemIDs[i], -1, -1, -1, -1);
					item.HideRarity(true);
					item.ShowStar();
				}
			}
			for (int j = curTeamLineup.teamLineupMembers.Count - 1; j >= 0; j--)
			{
				if (!string.IsNullOrEmpty(curTeamLineup.teamLineupMembers[j].roleUid))
				{
					CommonCardSimple hero = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", PanelHeros[j]);
					hero.Init(curTeamLineup.teamLineupMembers[j].roleUid, -1, -1, -1, -1);
					hero.ShowStar();
				}
				if (curTeamLineup.teamLineupMembers[j].equipID != 0)
				{
					CommonCardSimple equip = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", PanelEquips[j]);
					equip.Init(curTeamLineup.teamLineupMembers[j].equipID, -1, -1, -1, -1);
					equip.ShowStar();
				}
			}
			RefreshEquipCardColor();
		}

		private void RefreshEquipCardColor()
		{
			if (PanelEquips == null)
			{
				return;
			}
			for (int i = 0; i < PanelEquips.Length; i++)
			{
				CommonCardSimple equip = PanelEquips[i].GetComponentInChildren<CommonCardSimple>();
				if (!(equip != null))
				{
					continue;
				}
				CommonCardSimple hero = PanelHeros[i].GetComponentInChildren<CommonCardSimple>();
				if (hero != null)
				{
					CardModel.HeroCard heroCard = hero.GetBaseCard() as CardModel.HeroCard;
					if (heroCard != null)
					{
						equip.RefreshImgFrameBg(heroCard.colorTy);
					}
				}
				else
				{
					equip.RefreshImgFrameBg(0);
				}
			}
		}

		private void SaveCurTeamLineup(int index, Action callback)
		{
			if (index < 0)
			{
				return;
			}
			TeamLineupModel.TeamLineup teamLineup = _teamLineupModel.Get(_battleType, index);
			if (teamLineup != null)
			{
				Lineup lineup = _teamLineupModel.ChangeTeamLineup2Protocol(teamLineup);
				Singleton<TeamLineupController>.Ref().OnReq1201(lineup, delegate
				{
					if (callback != null)
					{
						callback();
					}
				}, true);
			}
		}

		public void OnClickTeamlineup()
		{
			Singleton<TutorialController>.Ref().CloseTutorial(true);
			Singleton<TeamLineupController>.Ref().ShowTeamLineupMainLayer(_battleType, "");
		}

		public void OnClickSwitchTeam(int index)
		{
			ChangeToggleTextColor(index);
			if (_isAutoTouchToggle)
			{
				_isAutoTouchToggle = false;
			}
			else if (Toggles[index].isOn)
			{
				PlayToggleAudio();
				SaveCurTeamLineup(index, InitLineup);
			}
		}

		private void PlayToggleAudio()
		{
			AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.Btn001.ToString(), null, false, true);
		}

		private void ChangeToggleTextColor(int index)
		{
			Color color = default(Color);
			Toggle toggle = Toggles[index];
			ColorUtility.TryParseHtmlString(toggle.isOn ? _colorAry[0] : _colorAry[1], out color);
			toggle.GetComponentInChildren<Text>().color = color;
		}

		[EventMethod("TeamLineupModel.OnEventExitAndSaveTeamLineup")]
		private void OnRefreshTeamLineup(params object[] Params)
		{
			RefreshLineup();
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void ReconnectEvent(object[] param)
		{
			RefreshLineup();
		}

		[EventMethod("Rsp1441")]
		private void OnRsp1441(params object[] param)
		{
			RefreshLineup();
		}
	}
}
