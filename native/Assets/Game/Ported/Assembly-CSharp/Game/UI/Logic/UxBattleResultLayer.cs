// Ported from the 2.1 arm64 build (Game.UI.Logic.UxBattleResultLayer). All methods ported, incl. the coroutine
// <RewardInfoCo>d__76, the lambdas <PlayLvProgressAnim>b__92_0..3, <>c__DisplayClass88_0 (PlayAduio end sound) and
// <>c__DisplayClass93_0 (PlayLvUpAnim callback), and the .ctor initializers (floats read from the .so).
// IsNeedShowRewardInfo's / OnExit's battle-type bit tests are written as the sets of BattleType they encode.
// REVIVAL: a "+N Crystal" row under the totals when the battle gave crystals (push 9104, Revival.Game.RankedMode): ShowCrystalRow.
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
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
	public class UxBattleResultLayer : BaseDialogLayer
	{
		public const string BattleTypeKey = "BattleType";

		public const string IsWinKey = "IsWin";

		public const string ResultExternDataKey = "ResultExternData";

		public GameObject WinRoot;

		public GameObject FailedRoot;

		public UI_Battle_Result_WinFailAnim Win_UI_Battle_Result_WinFailAnim;

		public UI_Battle_Result_WinFailAnim Failed_UI_Battle_Result_WinFailAnim;

		public RectTransform PanelRewardInfo;

		public Image ImgCheese;

		public Image ImgProgress;

		public Image ImgStar;

		public Image ImgLvBg;

		public GameObject ImgLvUpFx;

		public Text TextLv;

		public Text TextCheeseReward;

		public Text TextExpKillText;

		public Text TextGoldResultText;

		public Text TextExpKill;

		public Text TextExpCheese;

		public GameObject ExpObj;

		public Text TextExpTotal;

		public GameObject MaxExpObj;

		public GameObject GoldenPassObj;

		public Text GoldenPassAddValue;

		public Text TextGoldResult;

		public GameObject FirstWinObj;

		public Text FirstWinAddValue;

		public Text TextGoldTotal;

		public UINumberAnim AnimTextExpKill;

		public UINumberAnim AnimTextExpCheese;

		public UINumberAnim AnimTextExpTotal;

		public UINumberAnim AnimTextGoldenPass;

		public UINumberAnim AnimTextGoldResult;

		public UINumberAnim AnimTextGoldStyle;

		public UINumberAnim AnimTextGoldTotal;

		public GameObject RewardInfoObj;

		public Text GoldNumTxt;

		public UINumberAnim GoldNumAnim;

		public Text BattlePassTxt;

		public UINumberAnim BattlePassNumAnim;

		public GameObject TriplePoolObj;

		public Text TriplePoolTxt;

		public UINumberAnim TriplePoolNumAnim;

		public float ShowGameResultInfoDelayTime = 1f;

		public float AnimTime = 1f;

		public float AnimDelayInterval = 0.5f;

		public float TriplePoolDelayTime = 1f;

		public GameObject DiffictBattleObj;

		public Text DiffictAddGoldTxt;

		public UINumberAnim AnimDiffictBattleAnim;

		private const string WEEKLY_EXP_LIMIT_CONFIG_FIELD = "cheeseWeeklyLimit";

		private Animator _animator;

		private int _lastLv;

		private int _curLv;

		private int _cheeseLv;

		private float _lastLvProgress = 0.5f;

		private float _curLvProgress = 0.6f;

		private float _cheeseLvProgress = 0.2f;

		private bool _isCheese;

		private bool _isNeedShowProgress;

		private int _expA;

		private int _expB;

		private const string audioA1 = "CheeseRaise";

		private const string audioA2 = "CheeseRaiseEnd";

		private const string audioB1 = "GoldCoinRaise";

		private const string audioB2 = "GoldCoinRaiseEnd";

		private float soundInterval = 0.062f;

		private BattleType m_BattleType = BattleType.Training;

		private bool m_IsWin;

		private object m_ResultExternData;

		private PvpSceneModel _pvpSceneModel;

		private float _playTime1 = 0.35f;

		private float _playTime2 = 0.5f;

		private void Awake()
		{
			_pvpSceneModel = Singleton<PvpSceneModel>.Ref();
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			ResetTimeScale();
			Bundle extras = intent.GetExtras();
			if (extras == null)
			{
				return;
			}
			m_BattleType = (BattleType)extras.GetObject("BattleType");
			m_IsWin = extras.GetBool("IsWin");
			m_ResultExternData = extras.GetObject("ResultExternData");
			_animator = GetComponent<Animator>();
			FmodComponent.Instance.StopBGM();
			if (WinRoot != null)
			{
				WinRoot.SetActive(m_IsWin);
			}
			if (FailedRoot != null)
			{
				FailedRoot.SetActive(!m_IsWin);
			}
			AudioMgr.PlayEffect((m_IsWin ? UIPlaySound.CommonSoundType.FightVictory : UIPlaySound.CommonSoundType.FightFail).ToString(), null, false, true);
			InitRewardInfo();
			if (m_BattleType == BattleType.PVPTutorial)
			{
				TutorialController.Log(m_IsWin ? 7 : 8, Singleton<TutorialModel>.Ref().CurTutorialLevel() - 1);
			}
		}

		private void InitData()
		{
			int curLv = 0;
			int cheeseLv = 0;
			int exExp = 0;
			int inExp = 0;
			global::Protocol.GameResult gameResult = _pvpSceneModel.battleResult.GameResult;
			foreach (KeyValuePair<int, int> exCA in gameResult.ExCAs)
			{
				curLv = Singleton<ActiveTaskModel>.Ref().GetLevelFromExp(exCA.Key);
				exExp = exCA.Value;
			}
			foreach (KeyValuePair<int, int> inCA in gameResult.InCAs)
			{
				cheeseLv = Singleton<ActiveTaskModel>.Ref().GetLevelFromExp(inCA.Key);
				inExp = inCA.Value;
			}
			foreach (KeyValuePair<int, int> exCA2 in _pvpSceneModel.battleResult.GameResult.ExCAs)
			{
				_expA = exCA2.Value;
			}
			foreach (KeyValuePair<int, int> inCA2 in _pvpSceneModel.battleResult.GameResult.InCAs)
			{
				_expB = inCA2.Value;
			}
			_curLv = curLv;
			_cheeseLv = cheeseLv;
			_lastLv = _pvpSceneModel.battleResult.lastLv;
			int preTotalExp = 0;
			int lastExp = _pvpSceneModel.battleResult.lastExp;
			int curExp = _pvpSceneModel.battleResult.lastExp + exExp;
			_lastLvProgress = Singleton<ActiveTaskModel>.Ref().GetActiveProgress(_pvpSceneModel.battleResult.lastLv, ref lastExp, ref preTotalExp);
			_curLvProgress = Singleton<ActiveTaskModel>.Ref().GetActiveProgress(curLv, ref curExp, ref preTotalExp);
			if (_expB >= 1)
			{
				int cheeseExp = curExp + inExp;
				_cheeseLvProgress = Singleton<ActiveTaskModel>.Ref().GetActiveProgress(cheeseLv, ref cheeseExp, ref preTotalExp);
				_isCheese = true;
			}
			if (_expA > 0 || _expB >= 1)
			{
				_isNeedShowProgress = true;
			}
			int weeklyLimit = 0;
			int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseWeeklyLimit").value, out weeklyLimit);
			int weekExp = Singleton<ActiveTaskModel>.Ref().curActive.weekExp - _expA - _expB;
			if (ExpObj != null)
			{
				ExpObj.SetActive(weekExp < weeklyLimit);
			}
			if (MaxExpObj != null)
			{
				MaxExpObj.SetActive(weekExp >= weeklyLimit);
			}
			GoldenPassObj.SetActive(_pvpSceneModel.battleResult.GameResult.GoldenPassGold > 0);
			FirstWinObj.SetActive(_pvpSceneModel.battleResult.GameResult.FirstWinGold > 0);
			DiffictBattleObj.SetActive(_pvpSceneModel.battleResult.GameResult.BattleBonusGold > 0);
		}

		private UI_Battle_Result_WinFailAnim GetWinFailAnim()
		{
			return m_IsWin ? Win_UI_Battle_Result_WinFailAnim : Failed_UI_Battle_Result_WinFailAnim;
		}

		private void InitRewardInfo()
		{
			HideCrystalRow();   // REVIVAL: a reused result screen shows no crystals until this battle's are known
			bool isNeedShowRewardInfo = IsNeedShowRewardInfo();
			UI_Battle_Result_WinFailAnim winFailAnim = GetWinFailAnim();
			if (isNeedShowRewardInfo)
			{
				winFailAnim.PlayLongAnim();
				InitData();
				StartCoroutine(RewardInfoCo());
			}
			else
			{
				winFailAnim.PlayShortAnim();
				PanelRewardInfo.gameObject.SetActive(false);
			}
		}

		private IEnumerator RewardInfoCo()
		{
			yield return new WaitForSeconds(ShowGameResultInfoDelayTime);
			PanelRewardInfo.gameObject.SetActive(true);
			ShowRewards();
			PlayCheeseAnim();
		}

		private void FullRewardInfo()
		{
			ShowRewards();
			PlayCheeseAnim();
		}

		private bool IsNeedShowRewardInfo()
		{
			if (_pvpSceneModel.battleResult.GameResult == null)
			{
				return false;
			}
			if (Singleton<PvpSceneModel>.Ref().IsTv || Singleton<PvpSceneModel>.Ref().IsWatch)
			{
				return false;
			}
			switch (m_BattleType)
			{
			case BattleType.Training:
			case BattleType.Standard:
			case BattleType.Peak:
			case BattleType.Ranking:
				return true;
			default:
				return false;
			}
		}

		private void ShowRewards()
		{
			TextExpKillText.text = string.Format(LanguageMgr.LanguageUI("UI_Battle_ResultLayer_Prefab_3"), _pvpSceneModel.battleResult.GameResult.KillRoles);
		}

		private void DelayShowTriplePoolReward()
		{
			ShowTriplePoolReward(true);
		}

		private void ShowTriplePoolReward(bool active = true)
		{
			if (TriplePoolObj != null)
			{
				TriplePoolObj.SetActive(active);
			}
			SetTriplePoolText();
		}

		private void SetTriplePoolText()
		{
			int num = 0;
			if (TriplePoolTxt == null)
			{
				return;
			}
			ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(120604);
			if (item != null)
			{
				num = (_expB >= 1) ? Mathf.Max(_expB + item.num, 0) : 0;
			}
			TriplePoolTxt.text = num.ToString();
		}

		private void PlayBattlePassNumAnim()
		{
			if (BattlePassNumAnim != null)
			{
				BattlePassNumAnim.Do(BattlePassTxt, AnimTime, _expB + _expA, false, 0f);
			}
		}

		private void PlayRewardAnim()
		{
			PlayBattlePassNumAnim();
			if (TriplePoolNumAnim != null && TriplePoolNumAnim.isActiveAndEnabled)
			{
				ItemModel.Item item = Singleton<ItemModel>.Ref().GetItem(120604);
				int num = (item != null) ? item.num : 0;
				TriplePoolNumAnim.Do(TriplePoolTxt, AnimTime, num, false, 0f);
			}
		}

		public void AnimShowLineA()
		{
			AnimTextGoldResult.Do(TextGoldResult, AnimTime, _pvpSceneModel.battleResult.GameResult.WinGold, false, 0f);
			AnimTextExpKill.Do(TextExpKill, AnimTime, _expA, false, 0f);
		}

		public void AnimShowLineB()
		{
			AnimTextExpCheese.Do(TextExpCheese, AnimTime, _expB, false, 0f);
			int goldenPassGold = _pvpSceneModel.battleResult.GameResult.GoldenPassGold;
			if (goldenPassGold >= 1)
			{
				GoldenPassObj.SetActive(true);
				AnimTextGoldenPass.Do(GoldenPassAddValue, AnimTime, goldenPassGold, false, 0f);
			}
			if (_pvpSceneModel.battleResult.GameResult.FirstWinGold >= 1)
			{
				FirstWinObj.SetActive(true);
				AnimTextGoldStyle.Do(FirstWinAddValue, AnimTime, _pvpSceneModel.battleResult.GameResult.FirstWinGold, false, 0f);
			}
			if (_pvpSceneModel.battleResult.GameResult.BattleBonusGold >= 1)
			{
				DiffictBattleObj.SetActive(true);
				AnimDiffictBattleAnim.Do(DiffictAddGoldTxt, AnimTime, _pvpSceneModel.battleResult.GameResult.BattleBonusGold, false, 0f);
			}
			UITools.ForceRebuildLayoutImmediate(PanelRewardInfo);
		}

		public void AnimShowLineC()
		{
			int winGold = _pvpSceneModel.battleResult.GameResult.WinGold;
			int fsGold = _pvpSceneModel.battleResult.GameResult.FsGold;
			int goldenPassGold = _pvpSceneModel.battleResult.GameResult.GoldenPassGold;
			int firstWinGold = _pvpSceneModel.battleResult.GameResult.FirstWinGold;
			int battleBonusGold = _pvpSceneModel.battleResult.GameResult.BattleBonusGold;
			int goldTotal = fsGold + winGold + goldenPassGold + firstWinGold + battleBonusGold;
			if (goldTotal >= 1)
			{
				AnimTextGoldTotal.Do(TextGoldTotal, AnimTime, goldTotal, false, 0f);
				PlayAduio(AnimTime, soundInterval, "GoldCoinRaise", "GoldCoinRaiseEnd");
			}
			else
			{
				TextGoldTotal.text = "0";
			}
			int expTotal = _expB + _expA;
			if (expTotal >= 1)
			{
				AnimTextExpTotal.Do(TextExpTotal, AnimTime, expTotal, false, 0f);
				PlayAduio(AnimTime, soundInterval, "CheeseRaise", "CheeseRaiseEnd");
			}
			else
			{
				TextExpTotal.text = "0";
			}
			ShowCrystalRow();   // REVIVAL
		}

		// REVIVAL: the totals row (Panel/PanelRewardInfo/AddLayout: Exp and Gold, "+N Gold"; switched on by the animation that
		// calls AnimShowLineC) has nothing for crystals. When the battle gave crystals, a copy of it with only the Gold entry goes
		// right under it (PanelRewardInfo is a VerticalLayoutGroup), with the crystal icon and "+N Crystal". The copy is not
		// animated: number animation and language components off, shown as the row ends.
		private const string CrystalRowName = "RevivalCrystals";

		private const string CrystalIcon = "Assets/HotRes/UI/UI_Common/UI_Common_Icon/UI_Common_Icon_Diamond.png";

		private void HideCrystalRow()
		{
			Transform c = (PanelRewardInfo != null) ? PanelRewardInfo.Find(CrystalRowName) : null;
			if (c != null)
			{
				c.gameObject.SetActive(false);
			}
		}

		private void ShowCrystalRow()
		{
			int crystals = Revival.Game.RankedMode.LastCrystals;
			if (crystals <= 0 || PanelRewardInfo == null || TextGoldTotal == null)
			{
				HideCrystalRow();
				return;
			}
			// the totals row and its Gold entry: the ancestors of TextGoldTotal under PanelRewardInfo
			Transform row = null;
			Transform entry = null;
			for (Transform t = TextGoldTotal.transform; t != null && t != PanelRewardInfo; t = t.parent)
			{
				if (t.parent == PanelRewardInfo)
				{
					row = t;
				}
				else if (t.parent != null && t.parent.parent == PanelRewardInfo)
				{
					entry = t;
				}
			}
			if (row == null || entry == null)
			{
				return;
			}
			string valuePath = RelativePath(row, TextGoldTotal.transform);
			Transform copy = PanelRewardInfo.Find(CrystalRowName);
			if (copy == null)
			{
				GameObject go = Instantiate(row.gameObject, PanelRewardInfo, false);
				go.name = CrystalRowName;
				copy = go.transform;
				foreach (UINumberAnim anim in go.GetComponentsInChildren<UINumberAnim>(true))
				{
					DestroyImmediate(anim);
				}
				foreach (LanguageTextTools tools in go.GetComponentsInChildren<LanguageTextTools>(true))
				{
					DestroyImmediate(tools);
				}
				foreach (Animator animator in go.GetComponentsInChildren<Animator>(true))
				{
					animator.enabled = false;
				}
				for (int k = 0; k < copy.childCount; k++)
				{
					Transform x = copy.GetChild(k);
					x.gameObject.SetActive(x.name == entry.name);
				}
				Transform icon = copy.Find(entry.name + "/Icon");
				Image img = (icon != null) ? icon.GetComponent<Image>() : null;
				Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(CrystalIcon);
				if (img != null && sprite != null)
				{
					img.sprite = sprite;
				}
			}
			copy.SetSiblingIndex(row.GetSiblingIndex() + 1);
			foreach (CanvasGroup group in copy.GetComponentsInChildren<CanvasGroup>(true))
			{
				group.alpha = 1f;
			}
			copy.gameObject.SetActive(true);
			Transform value = copy.Find(valuePath);
			Text valueText = (value != null) ? value.GetComponent<Text>() : null;
			if (valueText != null)
			{
				valueText.text = crystals.ToString();
				// the item name next to it ("TextActive", or "TextActive_AutoReSize" once the client's auto-fit renamed it)
				for (int k = 0; k < value.parent.childCount; k++)
				{
					Transform label = value.parent.GetChild(k);
					Text labelText = label.GetComponent<Text>();
					if (labelText != null && (label.name == "TextActive" || label.name.StartsWith("TextActive_")))
					{
						labelText.text = Revival.Game.RankedTexts.Crystal;
					}
				}
			}
			UITools.ForceRebuildLayoutImmediate(PanelRewardInfo);
		}

		private static string RelativePath(Transform root, Transform t)
		{
			string path = t.name;
			for (Transform p = t.parent; p != null && p != root; p = p.parent)
			{
				path = p.name + "/" + path;
			}
			return path;
		}

		private void PlayAduio(float animTime, float soundInterval, string loopAudio, string endAudio)
		{
			FmodComponent.Instance.PlayLoopAudioByKey(loopAudio, animTime - soundInterval, delegate
			{
				FmodComponent.Instance.PlayAudioByKey(endAudio);
			});
		}

		private void ShowLvProgress()
		{
			PlayCheeseAnim();
		}

		private void PlayLvProgressAnim()
		{
			if (ImgProgress == null)
			{
				return;
			}
			if (_curLvProgress <= _lastLvProgress)
			{
				DOTween.Sequence().SetEase(Ease.Linear).Append(ImgProgress.DOFillAmount(1f, _playTime1))
					.Append(PlayLvUpAnim(_curLv))
					.Append(ImgProgress.DOFillAmount(0f, 0f))
					.Append(ImgProgress.DOFillAmount(_curLvProgress, _playTime2))
					.OnComplete(delegate
					{
						PlayCheeseAnim();
					});
			}
			else if (_curLvProgress == 1f && !_isCheese && _curLv == _cheeseLv)
			{
				DOTween.Sequence().SetEase(Ease.Linear).Append(ImgProgress.DOFillAmount(1f, _playTime1))
					.OnComplete(delegate
					{
						PlayCheeseAnim();
					});
			}
			else if (!_isCheese && _curLvProgress == 1f)
			{
				DOTween.Sequence().SetEase(Ease.Linear).Append(ImgProgress.DOFillAmount(1f, _playTime1))
					.Append(PlayLvUpAnim(_curLv))
					.Append(ImgProgress.DOFillAmount(0f, 0f))
					.OnComplete(delegate
					{
						PlayCheeseAnim();
					});
			}
			else
			{
				ImgProgress.DOFillAmount(_curLvProgress, _playTime2).SetEase(Ease.Linear).OnComplete(delegate
				{
					PlayCheeseAnim();
				});
			}
		}

		private Tween PlayLvUpAnim(int lv)
		{
			Sequence sequence = DOTween.Sequence();
			if (ImgLvBg == null)
			{
				return sequence;
			}
			sequence.Insert(0f, ImgLvBg.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.35f).SetEase(Ease.InOutExpo));
			sequence.InsertCallback(0.35f, delegate
			{
				ImgLvUpFx.SetActive(true);
				// PORT?: the lambda's arm64 body only shows the SetActive; ShowLvText(lv) is empty and may have been inlined away
				ShowLvText(lv);
			});
			sequence.Insert(0.35f, ImgLvBg.transform.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutQuad));
			return sequence;
		}

		private void PlayCheeseAnim()
		{
			_animator.SetTrigger((_expB + _expA > 0) ? "playReward" : "playReward2");
			if (_isCheese)
			{
				PlayCheeseAnimFinish();
			}
		}

		private void PlayCheeseAnimFinish()
		{
			if (_cheeseLvProgress <= _curLvProgress)
			{
				DOTween.Sequence().SetEase(Ease.Linear).Append(ImgProgress.DOFillAmount(1f, _playTime1))
					.Append(PlayLvUpAnim(_cheeseLv))
					.Append(ImgProgress.DOFillAmount(0f, 0f))
					.Append(ImgProgress.DOFillAmount(_cheeseLvProgress, _playTime2));
			}
			else if (_cheeseLvProgress != 1f)
			{
				ImgProgress.DOFillAmount(_cheeseLvProgress, _playTime2).SetEase(Ease.Linear);
			}
			else if (_curLv == _cheeseLv)
			{
				DOTween.Sequence().SetEase(Ease.Linear).Append(ImgProgress.DOFillAmount(1f, _playTime1));
			}
			else
			{
				DOTween.Sequence().SetEase(Ease.Linear).Append(ImgProgress.DOFillAmount(1f, _playTime1))
					.Append(PlayLvUpAnim(_cheeseLv))
					.Append(ImgProgress.DOFillAmount(0f, 0f));
			}
		}

		private void ShowLvText(int lv)
		{
		}

		public void OnClickClose()
		{
			if (m_BattleType == BattleType.PVPTutorial && m_IsWin)
			{
				TutorialController.Log(9, Singleton<TutorialModel>.Ref().CurTutorialLevel() - 1);
			}
			LayerManager.CloseLayerByName(new Intent(LayerType.Ux_Battle_ResultLayer_Prefab));
		}

		private void ResetTimeScale()
		{
			if (Singleton<PvpSceneModel>.Ref().IsTv)
			{
				Time.timeScale = 1f;
			}
		}

		public override void OnExit()
		{
			base.OnExit();
			if (Singleton<PvpSceneModel>.Ref().IsWatch)
			{
				Singleton<PvpSceneController>.Ref().ShowBattleResultInfoLayer(m_BattleType);
				return;
			}
			switch (m_BattleType)
			{
			case BattleType.Training:
			case BattleType.PVPFriend:
			case BattleType.Peak:
			case BattleType.PracticeTraninig:
			case BattleType.UnlimitVs:
			case BattleType.ArenaVs:
			case BattleType.Psw_FairVs:
			case BattleType.Psw_UnlimitVs:
			case BattleType.Psw_ArenaVs:
			case BattleType.Activity_Battle:
			case BattleType.Arena2Vs:
			case BattleType.Psw_Arena2Vs:
				Singleton<PvpSceneController>.Ref().ShowBattleResultInfoLayer(m_BattleType);
				break;
			case BattleType.Standard:
			case BattleType.Ranking:
				if (Singleton<PvpSceneModel>.Ref().IsTv)
				{
					Singleton<PvpSceneController>.Ref().ShowBattleResultInfoLayer(m_BattleType);
				}
				else
				{
					Singleton<PvpSceneController>.Ref().ShowBattleResultRankLayer(m_BattleType);
				}
				break;
			case BattleType.PVPTutorial:
				Singleton<TutorialController>.Ref().TriggerTutorial(m_IsWin ? TutorialController.TutorialType.Victory : TutorialController.TutorialType.Defeat, new object[1] { m_ResultExternData });
				Singleton<PvpSceneController>.Ref().ExitFight();
				break;
			}
		}
	}
}
