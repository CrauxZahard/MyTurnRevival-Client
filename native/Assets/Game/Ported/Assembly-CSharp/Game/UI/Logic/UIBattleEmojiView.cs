// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleEmojiView). All methods ported, incl. <>c__DisplayClass17_0
// (TweenEnemyEmojiState's OnComplete) and the <SetEmojisInteractable>d__18 iterator.
// Tween floats read from the .so: scales 0.705 / 0.648 / 0.6, durations 0.2 / 0.15, delay 1.5; Ease 6 = OutQuad, 18 = OutExpo.
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleEmojiView : MonoBehaviour
	{
		public RectTransform Grid;

		public GameObject EmojiMask;

		public RectTransform EnemyEmojiState;

		public GameObject EnemyEmojiNormal;

		public GameObject EnemyEmojiDisabled;

		public GameObject EnemyEmojiButton;

		public Text EnemyEmojiButtonText;

		public EmojiTips MyEmojiTips;

		public EmojiTips EnemyEmojiTips;

		private const string EMOJI_ICON_ITEM_PATH = "UI_Battle_Emoji_Icon";

		private UIBattleEmojiIcon[] _emojiIconArr;

		private bool IsEmojiForbidden
		{
			get
			{
				if (Singleton<PvpSceneModel>.Ref().IsWatch)
				{
					return true;
				}
				return Singleton<PvpSceneModel>.Ref().IsTv;
			}
		}

		private void Awake()
		{
			UITools.ReceiveMessage("CollectingController.PlayEmojiEvent", OnPlayEmojiEvent);
			UITools.ReceiveMessage("RoleEvent.BattleEndEvent", OnBattleEndEvent);
			Init();
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage("CollectingController.PlayEmojiEvent", OnPlayEmojiEvent);
			UITools.RemoveMessage("RoleEvent.BattleEndEvent", OnBattleEndEvent);
			if (_emojiIconArr != null)
			{
				for (int i = 0; i < _emojiIconArr.Length; i++)
				{
					_emojiIconArr[i] = null;
				}
				_emojiIconArr = null;
			}
		}

		private void Init()
		{
			InitEmojiList();
			ShowEmojiList(false);
			EnemyEmojiButton.SetActive(false);
			EnemyEmojiState.gameObject.SetActive(false);
			EnemyEmojiButtonText.text = LanguageMgr.LanguageUI("ui_battle_39");
		}

		private void InitEmojiList()
		{
			List<CollectingModel.EmojiIcon> battleEmojis = Singleton<CollectingModel>.Ref().BattleEmojis;
			if (battleEmojis == null || battleEmojis.Count < 1)
			{
				return;
			}
			int num = Mathf.Min(battleEmojis.Count, 16);
			if (_emojiIconArr == null)
			{
				_emojiIconArr = new UIBattleEmojiIcon[num];
			}
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = UITools.LoadPrefab(LoadConfigMgr.GetResourceCode("UI_Battle_Emoji_Icon"), null, true);
				if (gameObject != null)
				{
					UITools.AddChildToParent(Grid, gameObject.transform);
					UIBattleEmojiIcon component = gameObject.GetComponent<UIBattleEmojiIcon>();
					if (component != null)
					{
						component.emoji = battleEmojis[i];
						component.OnSelectedEvent = OnSelectedEvent;
					}
					_emojiIconArr[i] = component;
				}
			}
		}

		private void ShowEmojiList(bool show)
		{
			EmojiMask.SetActive(show);
		}

		private void SetEnemyEmojiState(bool disable)
		{
			EnemyEmojiState.gameObject.SetActive(true);
			EnemyEmojiNormal.SetActive(!disable);
			EnemyEmojiDisabled.SetActive(disable);
			EnemyEmojiButtonText.text = LanguageMgr.LanguageUI(disable ? "ui_battle_40" : "ui_battle_39");
		}

		private void TweenEnemyEmojiState(bool fadeOut = true)
		{
			EnemyEmojiState.localScale = Vector3.zero;
			DOTween.Kill("TweenEnemyEmojiState");
			DOTween.Sequence().Append(EnemyEmojiState.DOScale(0.705f, 0.2f)).Append(EnemyEmojiState.DOScale(0.648f, 0.15f))
				.Append(EnemyEmojiState.DOScale(0.6f, 0.15f))
				.SetEase(Ease.OutQuad)
				.SetId("TweenEnemyEmojiState")
				.OnComplete(delegate
				{
					if (fadeOut)
					{
						DOTween.Sequence().SetDelay(1.5f).Append(EnemyEmojiState.DOScale(0.705f, 0.2f).SetEase(Ease.OutQuad))
							.Append(EnemyEmojiState.DOScale(0f, 0.15f).SetEase(Ease.OutExpo))
							.SetId("TweenEnemyEmojiState");
					}
				});
		}

		private IEnumerator SetEmojisInteractable()
		{
			yield return Constant.WaitSec3;
			SetEmojisInteractable(true);
		}

		private void SetEmojisInteractable(bool interactable)
		{
			for (int i = 0; i < _emojiIconArr.Length; i++)
			{
				UIBattleEmojiIcon uIBattleEmojiIcon = _emojiIconArr[i];
				if (!(uIBattleEmojiIcon == null))
				{
					uIBattleEmojiIcon.Interactable = interactable;
				}
			}
		}

		public void PlayEmoji(CollectingModel.EmojiIcon emojiIcon, bool isMyTeam)
		{
			if (Singleton<PvpSceneModel>.Ref().battleStatus == BattleStatus.None)
			{
				StopEmoji(isMyTeam);
				EmojiTips emojiTips = EmojiTips(isMyTeam);
				if (emojiTips != null)
				{
					emojiTips.Init(emojiIcon);
				}
			}
		}

		private void StopEmoji(bool isMyTeam)
		{
			EmojiTips emojiTips = EmojiTips(isMyTeam);
			if (emojiTips != null)
			{
				emojiTips.Stop();
			}
		}

		private EmojiTips EmojiTips(bool isMyTeam)
		{
			if (!isMyTeam)
			{
				return EnemyEmojiTips;
			}
			return MyEmojiTips;
		}

		public void OnEmojiClicked()
		{
			if (!IsEmojiForbidden)
			{
				ShowEmojiList(true);
				EnemyEmojiButton.SetActive(true);
			}
		}

		public void OnEmojiMaskClicked()
		{
			ShowEmojiList(false);
			EnemyEmojiButton.SetActive(false);
		}

		public void OnEnemyEmojiToggleClicked()
		{
			if (!IsEmojiForbidden)
			{
				bool forbidEmoji = Singleton<CollectingModel>.Ref().ForbidEmoji;
				Singleton<CollectingModel>.Ref().ForbidEmoji = !forbidEmoji;
				SetEnemyEmojiState(!forbidEmoji);
				TweenEnemyEmojiState(forbidEmoji);
			}
		}

		private void OnSelectedEvent(CollectingModel.EmojiIcon emoji)
		{
			SetEmojisInteractable(false);
			ShowEmojiList(false);
			EnemyEmojiButton.SetActive(false);
			StopCoroutine("SetEmojisInteractable");
			StartCoroutine("SetEmojisInteractable");
			if (emoji != null)
			{
				Singleton<CollectingController>.Ref().Req1121(emoji.ID);
			}
		}

		private void OnPlayEmojiEvent(params object[] param)
		{
			CollectingModel.EmojiIcon emojiIcon = param[0] as CollectingModel.EmojiIcon;
			if (emojiIcon != null)
			{
				bool flag = (bool)param[1];
				if (flag || emojiIcon.ID == 0 || !Singleton<CollectingModel>.Ref().ForbidEmoji)
				{
					PlayEmoji(emojiIcon, flag);
				}
			}
		}

		private void OnBattleEndEvent(params object[] param)
		{
			ShowEmojiList(false);
			EnemyEmojiButton.SetActive(false);
		}
	}
}
