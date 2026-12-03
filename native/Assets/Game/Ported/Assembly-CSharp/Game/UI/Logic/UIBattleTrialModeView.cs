// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleTrialModeView incl. <>c, <>c__DisplayClass23_0 and the
// <Init>b__19_0 lambda). All methods ported.
// Revival: none needed.
using System;
using Game.Controller;
using Game.Model;
using Game.Model.PVP;
using Game.UI.UIMgr;
using Google.Protobuf.Collections;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Battle_TrialMode_View")]
	public class UIBattleTrialModeView : UIView<UIBattleTrialModeView>
	{
		public RectTransform MenuItems;

		public Button[] MenuButtons;

		public Text[] MenuButtonTxts;

		public Material GrayMaterial;

		public Color MaterialColor = Color.white;

		public Color NormalColor = Color.white;

		public Color GrayColor = Color.gray;

		public GameObject HeroPositionIndicator;

		public RectTransform LeftArrow;

		public RectTransform RightArrow;

		public Vector2 Offset = Vector2.zero;

		private const int MAX_HERO_POSITIONS = 4;

		private const float HERO_POSITION_INDICATOR_DURATION_TIME = 5f;

		private bool _popOut;

		private string[] _roleuidArr = new string[4];

		private string _roleuid = string.Empty;

		private int _posIndex;

		protected override void Awake()
		{
			base.Awake();
			Init();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			Singleton<TalentModel>.Ref().SetTrialModeInUseTalentId(0);
			CancelInvoke("AutoHideHeroPositionIndicator");
			for (int i = 0; i < _roleuidArr.Length; i++)
			{
				_roleuidArr[i] = null;
			}
			_roleuidArr = null;
		}

		private void Init()
		{
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null && myTeam.Roles != null && myTeam.Roles.Length == MAX_HERO_POSITIONS)
			{
				Array.ForEach(myTeam.Roles, delegate(Role r)
				{
					_roleuidArr[r.Pos] = r.UID;
				});
				Role role = Array.Find(myTeam.Roles, (Role r) => r.Cfg != null && r.Cfg.selectable == 1);
				_roleuid = ((role != null) ? role : myTeam.Roles[0]).UID;
				if (role != null)
				{
					_posIndex = role.Pos;
					Singleton<TalentModel>.Ref().SetTrialModeInUseTalentId(role.TalentID);
				}
				else
				{
					_posIndex = myTeam.Roles[0].Pos;
				}
			}
			SetMenuPopOut();
			SetMenuEnabled(false);
		}

		private void LayoutHeroPositionIndicator()
		{
			if (HeroPositionIndicator == null)
			{
				return;
			}
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null && myTeam.Roles != null && myTeam.Roles.Length == MAX_HERO_POSITIONS)
			{
				CalculatePosition(RightArrow, Array.Find(myTeam.Roles, (Role r) => r.Pos == 0), 1);
				CalculatePosition(LeftArrow, Array.Find(myTeam.Roles, (Role r) => r.Pos == 3), -1);
			}
		}

		private void CalculatePosition(RectTransform target, Role role, int direction)
		{
			if (!(target == null) && role != null && !(role.heroPos == null) && !(role.heroPos.Target == null))
			{
				Transform heroTarget = role.heroPos.Target;
				Vector3 screenPoint = PvpScene.Instance.SceneCamera.WorldToScreenPoint(heroTarget.position);
				Vector2 vector = ScreenPointToLocalPointInRectangle(HeroPositionIndicator.GetComponent<RectTransform>(), screenPoint);
				target.anchoredPosition = vector + new Vector2(Offset.x * (float)direction, Offset.y);
			}
		}

		private void SetMenuPopOut(bool popOut = true)
		{
			_popOut = popOut;
			if (MenuItems != null)
			{
				MenuItems.gameObject.SetActive(_popOut);
			}
			if (!popOut)
			{
				SetHeroPositionIndicator(false);
			}
		}

		private void SetMenuEnabled(bool enabled = true)
		{
			Array.ForEach(MenuButtons, delegate(Button button)
			{
				button.enabled = enabled;
				button.image.material = (enabled ? null : GrayMaterial);
				button.image.color = (enabled ? Color.white : MaterialColor);
			});
			Array.ForEach(MenuButtonTxts, delegate(Text text)
			{
				text.color = (enabled ? NormalColor : GrayColor);
			});
		}

		private void SetHeroPositionIndicator(bool enabled = true)
		{
			if (HeroPositionIndicator != null && HeroPositionIndicator.activeSelf != enabled)
			{
				HeroPositionIndicator.SetActive(enabled);
			}
		}

		private void AutoHideHeroPositionIndicator()
		{
			SetHeroPositionIndicator(false);
		}

		private static Vector2 ScreenPointToLocalPointInRectangle(RectTransform rect, Vector3 screenPoint)
		{
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, PvpScene.Instance.UICamera, out localPoint);
			return localPoint;
		}

		public void OnMenuClicked()
		{
			SetMenuPopOut(!_popOut);
		}

		public void OnResetClicked()
		{
			Singleton<PvpSceneController>.Ref().Req1504();
		}

		public void OnCustomTalentClicked()
		{
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam == null)
			{
				return;
			}
			Role role = Array.Find(myTeam.Roles, (Role r) => r.Cfg != null && r.Cfg.selectable == 1);
			if (role != null)
			{
				CardModel.BaseCard baseCard = Singleton<CardModel>.Ref().GetBaseCard(role.Id);
				if (baseCard != null)
				{
					Intent intent = new Intent(LayerType.UI_Common_Hero_Talent_Layer);
					intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
					Bundle bundle = new Bundle();
					bundle.PutObject("UICollectionOverviewLayer.BaseCard", baseCard);
					bundle.PutObject<Action<CardDetailModel.CollectingItem>>("UICollectionOverviewLayer.UseItemCallback", OnUseTalent);
					bundle.PutBool("UITalentOverviewLayer.TrialMode", true);
					bundle.PutObject("UITalentOverviewLayer.TelentUIMode", TalentModel.TelentUIType.Trial);
					intent.PutExtras(bundle);
					LayerManager.ShowLayer(intent);
				}
			}
		}

		public void OnCustomItemClicked(int type)
		{
			Intent intent = new Intent(LayerType.UIBattleTrialModeCustomItems);
			intent.SetAction(Intent.ACTION_TOUCH_CLOSE | Intent.ACTION_BG_GRAY | Intent.ACTION_ANIM_SCALE);
			Bundle bundle = new Bundle();
			bundle.PutInt("FilterType", type);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void OnMovePositionClicked()
		{
			SetHeroPositionIndicator();
			CancelInvoke("AutoHideHeroPositionIndicator");
			Invoke("AutoHideHeroPositionIndicator", HERO_POSITION_INDICATOR_DURATION_TIME);
		}

		public void OnMovePosition(int direction)
		{
			if (_roleuidArr != null && !string.IsNullOrEmpty(_roleuid))
			{
				int num = (direction + _posIndex + MAX_HERO_POSITIONS) % MAX_HERO_POSITIONS;
				_roleuidArr[_posIndex] = _roleuidArr[num];
				_roleuidArr[num] = _roleuid;
				Singleton<PvpSceneController>.Ref().Req1506(in _roleuidArr);
				CancelInvoke("AutoHideHeroPositionIndicator");
				Invoke("AutoHideHeroPositionIndicator", HERO_POSITION_INDICATOR_DURATION_TIME);
				Singleton<PvpSceneController>.Ref().StopAllHeroChatTips();
			}
		}

		protected void OnUseTalent(CardDetailModel.CollectingItem collectingItem)
		{
			if (collectingItem != null)
			{
				CardDetailModel.TalentItem talentItem = collectingItem as CardDetailModel.TalentItem;
				Singleton<PvpSceneController>.Ref().Req1507(collectingItem.ID, talentItem.HeroID, delegate
				{
					LayerManager.CloseLayerJustName(new Intent(LayerType.UI_Common_Hero_Talent_Layer));
				});
			}
		}

		[EventMethod("PvpSceneController.HeroPositionChangedEvent")]
		private void OnHeroPositionChangedEvent(params object[] param)
		{
			if (param == null || _roleuidArr == null || param.Length == 0 || !(param[0] is RepeatedField<string> repeatedField) || repeatedField.Count != MAX_HERO_POSITIONS)
			{
				return;
			}
			for (int i = 0; i < repeatedField.Count; i++)
			{
				string text = repeatedField[i];
				_roleuidArr[i] = text;
				if (!string.IsNullOrEmpty(_roleuid) && _roleuid.Equals(text))
				{
					_posIndex = i;
				}
			}
			PvpScene.Instance.fightRoot.MovePosition(repeatedField);
			Team myTeam = Singleton<PvpSceneModel>.Ref().GetMyTeam();
			if (myTeam != null && myTeam.Roles != null)
			{
				Array.ForEach(myTeam.Roles, delegate(Role role)
				{
					role.Buffs.ForEach(delegate(State buff)
					{
						PvpBuffController.CreateStateEffect4Role(buff);
						PvpBuffController.CreateStateEffect4CardOfRole(buff);
					});
				});
			}
		}

		[EventMethod("PvpSceneController.PlayMyTurnAnimEvent")]
		private void OnPlayMyTurnAnimEvent(params object[] param)
		{
			SetMenuEnabled();
			LayoutHeroPositionIndicator();
		}

		[EventMethod("CardEvent.TurnEvent")]
		private void OnTurnEvent(params object[] param)
		{
			if (!Singleton<PvpSceneModel>.Ref().CheckTurnMe())
			{
				SetMenuEnabled(false);
				SetHeroPositionIndicator(false);
			}
		}

		[EventMethod("PvpSceneController.ClickEndTurnEvent")]
		private void OnClickEndTurnEvent(params object[] param)
		{
			SetMenuEnabled(false);
			SetHeroPositionIndicator(false);
		}

		[EventMethod("BattleReconnectController.ReconnectEvent")]
		private void OnReconnectEvent(params object[] param)
		{
			SetMenuEnabled(!Singleton<PvpSceneModel>.Ref().CheckTurnMe());
			SetHeroPositionIndicator(false);
		}

		[EventMethod("RoleEvent.BattleEndEvent")]
		private void OnBattleEndEvent(params object[] param)
		{
			SetMenuPopOut(false);
			SetHeroPositionIndicator(false);
		}
	}
}
