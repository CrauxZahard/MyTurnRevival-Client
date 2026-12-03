// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainUIStarReward). All methods ported, incl. the lambdas of
// <>c__DisplayClass46_0 (PlayProgressAnim: <PlayProgressAnim>b__0 level-up callback, b__1 OnComplete).
// .ctor field initializers ported (colors, _fullLevel, _playTime1 = 0.35f). Float literals read from the .so:
// 0.3f (level-up scale duration). Eases: Linear (1), InOutExpo (19).
// [UIViewPath] as on the other UIView<T> classes; native/UIViewPaths.json has the matching entry.
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_MianUI_StarReward_Prefab")]
	public class UIMainUIStarReward : UIView<UIMainUIStarReward>
	{
		public GameObject LevelUpVfx;

		public Image ImgAward;

		public GameObject AwardNumObj;

		public Text TxtAwardNum;

		public Text TxtTitle;

		public Text TxtTotalStarNum;

		public UINumberAnim TxtTotalStarNumAnim;

		public Text TxtStarLevel;

		public Text TxtMaxLevel;

		public Image ImgStarSlice;

		public Image ImgStar;

		public RectTransform BattlePassRedPointTran;

		public GameObject AwardEffect;

		public const string StarRewardRedPointEvent = "UILobbyMainLayer.StarRewardRedPointEvent";

		private NewArenaModel _newArenaModel;

		private string _path = string.Empty;

		private string[] _starColors = new string[2] { "#EBAA64", "#FFF995" };

		private string[] _lvColors = new string[2] { "#ecaa63", "#FFF995" };

		private string[] _awardNumColors = new string[2] { "#cba691", "#ffffff" };

		private string _fullLevel = "UI_Lobby_Main_HighestLV_ICON";

		private float _curProgress;

		private int _curLevel;

		private int _curStar;

		private int _maxLevel;

		private float _lastProgress;

		private int _lastLevel;

		private int _lastStar;

		private string _needStarTips = string.Empty;

		private float _playTime1 = 0.35f;

		protected override void Awake()
		{
			base.Awake();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_newArenaModel = Singleton<NewArenaModel>.Ref();
			GetData(bundle);
			Full();
			SaveData(bundle);
		}

		public override void OnLeave()
		{
			base.OnLeave();
			if (base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(false);
			}
		}

		private void SaveData(Bundle bundle)
		{
			if (bundle != null)
			{
				bundle.PutFloat("starRewardCurProgress", _curProgress);
				bundle.PutInt("starRewardCurLevel", _curLevel);
				bundle.PutInt("starRewardCurStar", _curStar);
			}
		}

		private void GetData(Bundle bundle)
		{
			if (bundle != null)
			{
				_lastProgress = bundle.GetFloat("starRewardCurProgress");
				_lastLevel = bundle.GetInt("starRewardCurLevel");
				_lastStar = bundle.GetInt("starRewardCurStar");
			}
		}

		private void Full()
		{
			if (_newArenaModel.newArena != null)
			{
				SetRedPoint(_newArenaModel.newArena.GetAvailableStarReward() != null);
			}
			if (!base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(true);
			}
		}

		private void SetBackground(bool showAward)
		{
			if (AwardEffect.gameObject.activeSelf != showAward)
			{
				AwardEffect.gameObject.SetActive(showAward);
			}
		}

		private void SetTitleTxt(bool avalableAward)
		{
			TxtTitle.text = (avalableAward ? LanguageMgr.LanguageUI("UI_NewMainUI_Txt_AvailabStarAward") : _needStarTips);
		}

		private void SetRedPoint(bool availableAward)
		{
			RefreshStarInfo();
			SetTitleTxt(availableAward);
			ShowRedPoint(availableAward);
		}

		private void ShowRedPoint(bool availableAward)
		{
			Singleton<RedPointController>.Ref().CreateRedPoint(BattlePassRedPointTran, RedPointType.Img, availableAward ? 1 : 0);
			SetBackground(availableAward);
		}

		private void RefreshStarInfo()
		{
			if (_newArenaModel.newArena != null)
			{
				TxtTotalStarNum.text = _newArenaModel.newArena.star.ToString();
				TxtStarLevel.text = (_newArenaModel.newArena.starLv - 1).ToString();
				RefreshRewardImage(_newArenaModel.newArena.starLv);
				_curLevel = _newArenaModel.newArena.starLv;
				_curProgress = ImgStarSlice.fillAmount;
				_curStar = _newArenaModel.newArena.star;
			}
		}

		private void RefreshRewardImage(int starLv)
		{
			_maxLevel = -1;
			NewArenaModel.StarReward availableStarReward = _newArenaModel.newArena.GetAvailableStarReward();
			Cfg_ArenaStarTotal_JsonReader cfg_ArenaStarTotal_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ArenaStarTotal_Json.json") as Cfg_ArenaStarTotal_JsonReader;
			Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(starLv);
			Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv2 = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(starLv + 1);
			string awardIcon;
			string awardName;
			string text;
			if (arenaStarDataFromLv2 != null)
			{
				awardIcon = ((availableStarReward != null) ? availableStarReward.cfg : arenaStarDataFromLv2).awardIcon;
				ImgStarSlice.fillAmount = GetFillAmount(arenaStarDataFromLv, arenaStarDataFromLv2);
				awardName = ((availableStarReward != null) ? availableStarReward.cfg : arenaStarDataFromLv2).awardName;
				_needStarTips = string.Format(LanguageMgr.LanguageUI("UI_NewMainUI_Txt_NextStarAward"), arenaStarDataFromLv2.totalStar - _newArenaModel.newArena.star);
				text = string.Empty;
			}
			else
			{
				ImgStarSlice.fillAmount = GetFillAmount(cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(starLv - 1), arenaStarDataFromLv);
				_maxLevel = starLv;
				if (availableStarReward != null)
				{
					awardIcon = availableStarReward.cfg.awardIcon;
					awardName = availableStarReward.cfg.awardName;
				}
				else
				{
					awardIcon = LoadConfigMgr.GetResourceCode(_fullLevel);
					awardName = string.Empty;
				}
				TxtTotalStarNum.text = string.Empty;
				_needStarTips = string.Empty;
				text = LanguageMgr.LanguageUI("UI_StarReward_MaxLevelTips");
			}
			TxtMaxLevel.text = text;
			AwardNumObj.SetActive(arenaStarDataFromLv2 != null);
			TxtAwardNum.text = awardName;
			ImgStar.transform.gameObject.SetActive(arenaStarDataFromLv2 != null);
			CreateRewardImage(awardIcon);
		}

		private float GetFillAmount(Cfg_ArenaStarTotal_JsonData cfg, Cfg_ArenaStarTotal_JsonData cfg1)
		{
			if (cfg == null || cfg1 == null)
			{
				return 0f;
			}
			float num = ((_newArenaModel.newArena.star - cfg.totalStar >= 0) ? ((float)(_newArenaModel.newArena.star - cfg.totalStar)) : 0f);
			return num / (float)(cfg1.totalStar - cfg.totalStar);
		}

		private void CreateRewardImage(string awardIcon)
		{
			if (awardIcon.Equals(""))
			{
				ImgAward.gameObject.SetActive(false);
				return;
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(awardIcon);
			if (sprite != null)
			{
				ImgAward.sprite = sprite;
				if (!ImgAward.gameObject.activeSelf)
				{
					ImgAward.gameObject.SetActive(true);
				}
			}
		}

		public void OnClickEnterStarRewarLayer()
		{
			Singleton<AchieveTaskController>.Ref().OpenAchieveLayer();
		}

		[EventMethod("Rsp1446", "Rsp1447")]
		private void RefreshBattlePassRedPoint(params object[] param)
		{
			SetRedPoint(_newArenaModel.newArena.GetAvailableStarReward() != null);
		}

		[EventMethod("PlayerController.RefreshPlayerStar")]
		private void RefreshPlayerStar(params object[] param)
		{
			float num = (float)param[0];
			int num2 = (int)param[1];
			Debug.Log(string.Format("RefreshPlayerStar playTime:{0}, toNum:{1} ", num, num2));
			if (_maxLevel != _curLevel)
			{
				TxtTotalStarNumAnim.Do(TxtTotalStarNum, num, num2);
			}
			PlayProgressAnim(num);
		}

		[EventMethod("PlayerController.RefreshStarInfo")]
		private void RefreshStarEvent(params object[] param)
		{
			RefreshStarInfo();
		}

		private void PlayProgressAnim(float playTime)
		{
			int index = 0;
			if (_maxLevel == _lastLevel)
			{
				return;
			}
			int num = _curLevel - _lastLevel;
			if (num >= 1)
			{
				_playTime1 = playTime / (float)(num + 1);
			}
			else
			{
				_playTime1 = playTime;
				if (num < 0)
				{
					return;
				}
			}
			float num2 = 0f;
			for (int i = 0; i <= num; i++)
			{
				float num3 = _playTime1 * (float)i;
				Sequence sequence = DOTween.Sequence().SetEase(Ease.Linear);
				if (num == i)
				{
					if (num > 0)
					{
						sequence.Insert(num3 + num2, ImgStarSlice.DOFillAmount(0f, 0f));
					}
					sequence.Insert(num3 + num2, ImgStarSlice.DOFillAmount(_curProgress, _playTime1));
					sequence.OnComplete(delegate
					{
						PlayLvUpAnim(_lastLevel + index);
					});
				}
				else
				{
					sequence.Insert(num3 + num2, ImgStarSlice.DOFillAmount(1f, _playTime1));
					sequence.Insert(num3 + _playTime1, TxtStarLevel.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.3f).SetEase(Ease.InOutExpo));
					sequence.InsertCallback(num3 + _playTime1, delegate
					{
						LevelUpVfx.SetActive(false);
						LevelUpVfx.SetActive(true);
						index++;
						PlayLvUpAnim(_lastLevel + index);
					});
					sequence.Insert(num3 + _playTime1 + 0.3f, TxtStarLevel.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.InOutExpo));
				}
			}
		}

		private void PlayLvUpAnim(int lv)
		{
			TxtStarLevel.text = (lv - 1).ToString();
			NewArenaModel.StarReward availableStarReward = _newArenaModel.newArena.GetAvailableStarReward();
			ShowRedPoint(availableStarReward != null && availableStarReward.cfg.lv <= lv);
		}

		public void SetStar()
		{
			if (_lastLevel == 0)
			{
				_lastStar = _newArenaModel.newArena.lastStar;
				_lastLevel = _newArenaModel.newArena.lastStarLv;
				_newArenaModel.newArena.GetAvailableStarReward();
				Cfg_ArenaStarTotal_JsonReader cfg_ArenaStarTotal_JsonReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_ArenaStarTotal_Json.json") as Cfg_ArenaStarTotal_JsonReader;
				Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(_lastLevel);
				Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv2 = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(_lastLevel + 1);
				if (arenaStarDataFromLv2 != null)
				{
					float num = ((_lastStar - arenaStarDataFromLv.totalStar >= 0) ? ((float)(_lastStar - arenaStarDataFromLv.totalStar)) : 0f);
					_lastProgress = num / (float)(arenaStarDataFromLv2.totalStar - arenaStarDataFromLv.totalStar);
				}
				else
				{
					Cfg_ArenaStarTotal_JsonData arenaStarDataFromLv3 = cfg_ArenaStarTotal_JsonReader.GetArenaStarDataFromLv(_lastLevel - 1);
					// As in the original: the check uses the previous level's totalStar, the value this level's.
					float num2 = ((_newArenaModel.newArena.star - arenaStarDataFromLv3.totalStar >= 0) ? ((float)(_newArenaModel.newArena.star - arenaStarDataFromLv.totalStar)) : 0f);
					_lastProgress = num2 / (float)(arenaStarDataFromLv.totalStar - arenaStarDataFromLv3.totalStar);
				}
			}
			TxtStarLevel.text = (_lastLevel - 1).ToString();
			ImgStarSlice.fillAmount = _lastProgress;
			if (_maxLevel != _curLevel)
			{
				TxtTotalStarNum.text = _lastStar.ToString();
			}
			NewArenaModel.StarReward availableStarReward = _newArenaModel.newArena.GetAvailableStarReward();
			ShowRedPoint(availableStarReward != null && availableStarReward.cfg.lv <= _lastLevel);
		}

		private void SetTextColorByStatus(int index)
		{
			Color color;
			ColorUtility.TryParseHtmlString(_lvColors[index], out color);
			TxtStarLevel.color = color;
			Color color2;
			ColorUtility.TryParseHtmlString(_starColors[index], out color2);
			TxtTotalStarNum.color = color2;
			Color color3;
			ColorUtility.TryParseHtmlString(_awardNumColors[index], out color3);
			TxtAwardNum.color = color3;
		}
	}
}
