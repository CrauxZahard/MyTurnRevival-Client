// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainUIWarOrder incl. <>c__DisplayClass48_0, <ResetSortingOrderCo>d__54).
// All methods ported. Revival: a raised bar (UpSortingOrder) always goes back down (PlayProgressAnim's early exit,
// RaiseLimitCo).
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_MainUI_BattlePass_Prefab")]
	public class UIMainUIWarOrder : UIView<UIMainUIWarOrder>
	{
		public Canvas canvas;

		public TextMeshProUGUI TxtTitle;

		public GameObject LevelUpVfx;

		public Text TxtLevel;

		public Image ImgSlice;

		public Text TxtSliceExp;

		public UINumberAnim TxtSliceExpAnim;

		public Text TxtSlice;

		public Text TxtCheeseNum;

		public RectTransform BattlePassRedPointTran;

		public Text TxtMaxLv;

		public GameObject AwardEffect;

		public Image ImgBuyGoldBattlePass;

		public GameObject ExtraCheeseAwardObj;

		private string _path = string.Empty;

		private string _freeBattlePassImg = "UI_Lobby_Basic_BattlePassIcon1";

		private string _goldBattlePassImg = "UI_Lobby_Basic_BattlePassIcon2";

		private float _curProgress;

		private int _curLevel;

		private int _curLvExp;

		private int _maxLv;

		private float _lastProgress;

		private int _lastLevel;

		private int _lastLvExp;

		private int _globalExtraCheeseAwardNum;

		private Queue<Action> playProgressAnimList = new Queue<Action>();

		private bool isPlaying;

		private bool isSetProgressInfo;

		private Coroutine sortingOrderCo;

		private int sortingOrderNum;

		private Bundle _bundle;

		private float _playTime1 = 0.35f;

		protected override void Awake()
		{
			base.Awake();
			int.TryParse(LoadConfigMgr.GetGlobalConfig("cheeseNumForExtraReward").value, out _globalExtraCheeseAwardNum);
		}

		private void Start()
		{
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_bundle = bundle;
			if (!isSetProgressInfo)
			{
				GetData(bundle);
				SetLevel(Singleton<ActiveTaskModel>.Ref().curActive.level, Singleton<ActiveTaskModel>.Ref().curActive.lvExp);
				SetCheeseNum();
				RefreshBattlePassRedPoint();
				SaveData(bundle);
				SetGoldBattlePassImg();
			}
		}

		private void ResetBundle()
		{
			SetLevel(Singleton<ActiveTaskModel>.Ref().curActive.level, Singleton<ActiveTaskModel>.Ref().curActive.lvExp);
			SetCheeseNum();
			RefreshBattlePassRedPoint();
			SaveData(_bundle);
			SetGoldBattlePassImg();
			ResetSortingOrder();
		}

		private void SetGoldBattlePassImg()
		{
			string resourceCode = LoadConfigMgr.GetResourceCode(Singleton<ActiveTaskModel>.Ref().curActive.pState ? _goldBattlePassImg : _freeBattlePassImg);
			if (string.IsNullOrEmpty(resourceCode) || resourceCode.Equals(_path))
			{
				return;
			}
			if (ImgBuyGoldBattlePass != null)
			{
				_path = resourceCode;
				ImgBuyGoldBattlePass.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(resourceCode);
				ImgBuyGoldBattlePass.SetNativeSize();
			}
			if (TxtTitle != null)
			{
				TxtTitle.text = Singleton<ActiveTaskModel>.Ref().curActive.pState ? LanguageMgr.LanguageUI("UI_Lobby_BattlePass_Prefab_10") : LanguageMgr.LanguageUI("UI_BattlePass_Free");
			}
		}

		private void SaveData(Bundle bundle)
		{
			if (bundle != null)
			{
				bundle.PutFloat("warOrderCurProgress", _curProgress);
				bundle.PutInt("warOrderCurLevel", _curLevel);
				bundle.PutInt("warOrderCurLvExp", _curLvExp);
			}
		}

		private void GetData(Bundle bundle)
		{
			if (bundle != null)
			{
				_lastProgress = bundle.GetFloat("warOrderCurProgress");
				_lastLevel = bundle.GetInt("warOrderCurLevel");
				_lastLvExp = bundle.GetInt("warOrderCurLvExp");
			}
		}

		private void SetLevel(int level, int exp)
		{
			int num = 0;
			_maxLv = -1;
			TxtLevel.text = level.ToString();
			int num2 = Singleton<ActiveTaskModel>.Ref().GetLevelUpExp(level + 1);
			if (num2 == 0)
			{
				num2 = _globalExtraCheeseAwardNum;
				int allExp = Singleton<ActiveTaskModel>.Ref().curActive.allExp;
				_maxLv = level;
				exp = allExp % _globalExtraCheeseAwardNum;
				num = level - 1;
				TxtLevel.text = num.ToString();
			}
			float num3 = (float)exp / (float)num2;
			ImgSlice.fillAmount = num3;
			if (_maxLv < level)
			{
				TxtSliceExp.text = string.Format("{0}", exp);
			}
			else
			{
				num = Singleton<ActiveTaskModel>.Ref().curActive.allExp % _globalExtraCheeseAwardNum;
				TxtSliceExp.text = num.ToString();
			}
			TxtSlice.text = string.Format("/{0}", (_maxLv < level) ? num2 : _globalExtraCheeseAwardNum);
			TxtMaxLv.text = "";
			_curProgress = num3;
			_curLevel = level;
			_curLvExp = exp;
			ExtraCheeseAwardObj.SetActive(_maxLv >= level);
			TxtLevel.transform.parent.gameObject.SetActive(_maxLv < level);
		}

		private void SetBackground(bool showAward)
		{
			if (AwardEffect.gameObject.activeSelf != showAward)
			{
				AwardEffect.gameObject.SetActive(showAward);
			}
		}

		private void SetCheeseNum()
		{
			TxtCheeseNum.text = Singleton<PlayerController>.Ref().GetCheeseString();
		}

		private void SetRedPointShow(int num)
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(BattlePassRedPointTran, RedPointType.Img, num);
			SetBackground(num > 0);
		}

		public void OnClickEnterWarOrderLayer()
		{
			Intent intent = new Intent(LayerType.WarOrderLayer);
			intent.SetAction(1034);
			LayerManager.ShowLayer(intent);
		}

		public void OnShowCheeseTips()
		{
			string itemDesc = Singleton<PlayerController>.Ref().GetCheeseTipsInfo();
			string itemName = string.Empty;
			Cfg_Item_JsonData config = Cfg_Item_JsonReader.GetConfig(120604);
			if (config != null)
			{
				itemName = config.itemName;
				if (string.IsNullOrEmpty(itemDesc))
				{
					itemDesc = config.itemDesc;
				}
			}
			UITools.ShowItemTips(itemName, itemDesc, 1);
		}

		[EventMethod("ActiveTaskController.OnRedPointRefresh", "Rsp2072")]
		private void RefreshBattlePassRedPoint(params object[] param)
		{
			SetRedPointShow(Singleton<ActiveTaskModel>.Ref().GetRedPointNum(-1));
		}

		[EventMethod("PlayerController.RefreshPlayerInfo")]
		private void RefreshPlayerInfo(params object[] param)
		{
			SetCheeseNum();
		}

		[EventMethod("PlayerController.RefreshPlayerCheese")]
		private void RefreshProgress(params object[] param)
		{
			playProgressAnimList.Enqueue(PlayProgressAnim);
			PlayNextAnim();
		}

		private void PlayNextAnim()
		{
			if (!isPlaying && playProgressAnimList.Count >= 1)
			{
				Action action = playProgressAnimList.Dequeue();
				isPlaying = true;
				if (action != null)
				{
					action();
				}
			}
		}

		private void PlayProgressAnim()
		{
			int index = 0;
			int num;
			if (_maxLv == _lastLevel)
			{
				Active curActive = Singleton<ActiveTaskModel>.Ref().curActive;
				int lastAllExp = curActive.lastAllExp;
				int globalExtraCheeseAwardNum = _globalExtraCheeseAwardNum;
				num = (Singleton<ActiveTaskModel>.Ref().curActive.allExp - Singleton<ActiveTaskModel>.Ref().curActive.lastAllExp + lastAllExp % globalExtraCheeseAwardNum) / _globalExtraCheeseAwardNum;
			}
			else
			{
				num = _curLevel - _lastLevel;
			}
			if (num < 0)
			{
				// REVIVAL: the original returns here and leaves isPlaying set: no later cheese animation plays again and the
				// raised sorting order (UpSortingOrder) is never reset, so the bar stays above every screen. Finish as the
				// animation's OnComplete does.
				isPlaying = false;
				isSetProgressInfo = false;
				ResetBundle();
				PlayNextAnim();
				return;
			}
			for (int i = 0; i <= num; i++)
			{
				Sequence sequence = DOTween.Sequence().SetDelay((_playTime1 + 0.65f) * (float)i).SetEase(Ease.Linear);
				if (num == i)
				{
					sequence.AppendCallback(delegate
					{
						PlayExpAnim(_curLvExp);
					});
					if (num != 0)
					{
						sequence.Append(ImgSlice.DOFillAmount(0f, 0f));
					}
					sequence.Append(ImgSlice.DOFillAmount(_curProgress, _playTime1));
					sequence.OnComplete(delegate
					{
						PlayLvUpAnim(_lastLevel + index);
						isPlaying = false;
						isSetProgressInfo = false;
						ResetBundle();
						PlayNextAnim();
					});
					continue;
				}
				Sequence s = sequence.AppendCallback(delegate
				{
					PlayExpAnimByLv(_lastLevel + index);
				}).Append(ImgSlice.DOFillAmount(1f, _playTime1));
				Sequence t = DOTween.Sequence().Insert(0f, TxtLevel.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.3f).SetEase(Ease.InOutExpo)).InsertCallback(0.2f, delegate
				{
					LevelUpVfx.SetActive(false);
					LevelUpVfx.SetActive(true);
				})
					.Insert(0.3f, TxtLevel.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.InOutExpo));
				s.Append(t).Append(ImgSlice.DOFillAmount(0f, 0f)).AppendCallback(delegate
				{
					index++;
				});
				sequence.OnComplete(delegate
				{
					PlayLvUpAnim(_lastLevel + index);
				});
			}
		}

		private void PlayLvUpAnim(int lv)
		{
			int num = 0;
			if (_maxLv == lv)
			{
				num = lv - 1;
				TxtLevel.text = num.ToString();
			}
			else
			{
				TxtLevel.text = lv.ToString();
			}
			int levelUpExp = Singleton<ActiveTaskModel>.Ref().GetLevelUpExp(lv + 1);
			TxtSlice.text = string.Format("/{0}", (levelUpExp > 0) ? levelUpExp : _globalExtraCheeseAwardNum);
			SetRedPointShow(Singleton<ActiveTaskModel>.Ref().GetRedPointNum(lv));
		}

		private void PlayExpAnim(int toValue)
		{
			TxtSliceExpAnim.Do(TxtSliceExp, _playTime1, toValue);
		}

		private void PlayExpAnimByLv(int lv)
		{
			int num = Singleton<ActiveTaskModel>.Ref().GetLevelUpExp(lv + 1);
			if (num == 0)
			{
				num = _globalExtraCheeseAwardNum;
			}
			TxtSliceExpAnim.Do(TxtSliceExp, _playTime1, num);
		}

		private void StopResetSortingOrder()
		{
			if (sortingOrderCo != null)
			{
				StopCoroutine(sortingOrderCo);
				sortingOrderCo = null;
			}
		}

		public void ResetSortingOrder()
		{
			if (sortingOrderNum == 0)
			{
				return;
			}
			sortingOrderNum--;
			if (sortingOrderCo != null)
			{
				StopCoroutine(sortingOrderCo);
				sortingOrderCo = null;
			}
			if (sortingOrderNum == 0)
			{
				sortingOrderCo = StartCoroutine(ResetSortingOrderCo());
			}
		}

		private IEnumerator ResetSortingOrderCo()
		{
			yield return Constant.WaitSec1;
			if (canvas != null)
			{
				canvas.overrideSorting = false;
			}
		}

		public void UpSortingOrder(int sortingOrder)
		{
			if (canvas != null)
			{
				sortingOrderNum++;
				canvas.enabled = true;
				canvas.overrideSorting = true;
				canvas.sortingOrder = sortingOrder;
				// REVIVAL: the raise is for the cheese reward's fly-in (the bar shows above the shop / task dialog while it
				// fills); only the progress animation's end resets it (ResetBundle). When that end never comes (no animation
				// event queued for the award, or the early exit above) the bar stayed above every later screen (guild, rank
				// chest, leaderboard). The fly-in and a level-up fill take ~3 s: after 6 s the bar goes back to the lobby's
				// order whatever happened; a late ResetSortingOrder then finds nothing to do.
				if (_raiseLimitCo != null)
				{
					StopCoroutine(_raiseLimitCo);
				}
				if (isActiveAndEnabled)
				{
					_raiseLimitCo = StartCoroutine(RaiseLimitCo());
				}
			}
		}

		private Coroutine _raiseLimitCo;

		private IEnumerator RaiseLimitCo()
		{
			yield return new WaitForSecondsRealtime(6f);
			_raiseLimitCo = null;
			if (sortingOrderNum > 0)
			{
				sortingOrderNum = 0;
				StopResetSortingOrder();
				if (canvas != null)
				{
					canvas.overrideSorting = false;
				}
			}
		}

		public void SetProgressInfo()
		{
			int num = 0;
			if (isSetProgressInfo)
			{
				return;
			}
			isSetProgressInfo = true;
			if (_lastLevel == 0)
			{
				_lastLevel = Singleton<ActiveTaskModel>.Ref().curActive.lastLevel;
			}
			int num2 = Singleton<ActiveTaskModel>.Ref().GetLevelUpExp(_lastLevel + 1);
			if (num2 == 0)
			{
				num2 = _globalExtraCheeseAwardNum;
			}
			TxtSliceExp.text = string.Format("{0}", _lastLvExp);
			TxtSlice.text = string.Format("/{0}", (_maxLv < _lastLevel) ? num2 : _globalExtraCheeseAwardNum);
			if (_maxLv == _lastLevel)
			{
				num = _maxLv - 1;
				TxtLevel.text = num.ToString();
			}
			else
			{
				TxtLevel.text = _lastLevel.ToString();
			}
			ImgSlice.fillAmount = (float)_lastLvExp / (float)num2;
			SetRedPointShow(Singleton<ActiveTaskModel>.Ref().GetRedPointNum(_lastLevel - 1));
		}
	}
}
