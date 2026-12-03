// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleResultRankLayer). All methods ported, incl. the iterators
// <PlayStarAnimCo>d__48 (state jump table read from the .so), <PlayStarDartToLightCo>d__49 and
// <PlayStarLightToDartCo>d__50, and the .ctor initializers (MaxStar 7, R 100, Angles float[6,7] read from the
// <PrivateImplementationDetails> init data in global-metadata, animator hashes). GetStarPosByAngle: 3.14 / 180 read
// from the .so, cosf/sinf resolved from the PLT.
using System.Collections;
using System.Collections.Generic;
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
	public class UIBattleResultRankLayer : BaseDialogLayer
	{
		public Vector2 Center;

		public float MaxStar = 7f;

		public float R = 100f;

		public float[,] Angles = new float[6, 7]
		{
			{ 250f, 290f, 0f, 0f, 0f, 0f, 0f },
			{ 240f, 270f, 300f, 0f, 0f, 0f, 0f },
			{ 220f, 250f, 290f, 320f, 0f, 0f, 0f },
			{ 230f, 250f, 270f, 290f, 310f, 0f, 0f },
			{ 220f, 240f, 260f, 280f, 300f, 320f, 0f },
			{ 180f, 210f, 240f, 270f, 300f, 330f, 360f }
		};

		public Image ImgRank;

		public Image ImgRankNum;

		public Text TextRankName;

		public RectTransform TranScore;

		public Animator _animator;

		public GameObject RankStarPrefab;

		public Text TextStarNum;

		public GameObject HightStar;

		public Transform lableParent;

		private List<Animator> _rankStarAnims;

		private BattleType _battleType;

		private NewArenaModel _newArenaModel;

		private MatchLevelModel.RankData _lastRankData;

		private MatchLevelModel.RankData _curRankData;

		private bool _isMaxRank;

		private bool _isChangeRank;

		private int _changeStarNum;

		private int _animTotalStar;

		private int _animLightStar;

		private readonly int _animShowID = Animator.StringToHash("show");

		private readonly int _animChangeID = Animator.StringToHash("change");

		private readonly int _animLightToDarkID = Animator.StringToHash("lightToDark");

		private readonly int _animDarkToLightID = Animator.StringToHash("darkToLight");

		private readonly int _animLightID = Animator.StringToHash("light");

		private readonly int _animDarkID = Animator.StringToHash("dark");

		private readonly int _animScaleID = Animator.StringToHash("scale");

		private int lastScore;

		private int score;

		private void Awake()
		{
			_newArenaModel = Singleton<NewArenaModel>.Ref();
			// PORT?: the original instantiates RankStarPrefab here and drops the result (a stray parentless copy);
			// kept as in the arm64.
			RankStarPrefab.Instantiate();
			_rankStarAnims = new List<Animator>();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_rankStarAnims.Clear();
			_rankStarAnims = null;
		}

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			_battleType = (BattleType)intent.GetExtras().GetObject("battleType");
			InitScoreValue();
			InitStar();
			InitRankData();
			SetLastRankImage();
			SetChangeRankInfo(_curRankData.cfgData.rank != _lastRankData.cfgData.rank, _curRankData.currPoint - _lastRankData.currPoint);
			SetLables();
			SetAnimStar(_lastRankData.needPoint, _lastRankData.currPoint);
			PlayRankShow();
		}

		private void InitScoreValue()
		{
			switch (_battleType)
			{
			case BattleType.Ranking:
				lastScore = Singleton<NewArenaModel>.Ref().lastScore;
				score = Singleton<NewArenaModel>.Ref().ranking.Score;
				break;
			case BattleType.Peak:
				lastScore = Singleton<PeakModel>.Ref().lastScore;
				score = Singleton<PeakModel>.Ref().NewPeak.Ranking.Score;
				break;
			case BattleType.Standard:
				lastScore = Singleton<NewArenaModel>.Ref().lastStandarScore;
				score = Singleton<NewArenaModel>.Ref().standard.Score;
				break;
			}
		}

		private void InitRankData()
		{
			_lastRankData = Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(lastScore, (int)_battleType);
			_curRankData = Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(score, (int)_battleType);
			_isMaxRank = _curRankData.needPoint == 0;
		}

		private void InitStar()
		{
			for (int i = 0; (float)i < MaxStar; i++)
			{
				GameObject gameObject = Object.Instantiate(RankStarPrefab);
				gameObject.SetActive(false);
				gameObject.transform.SetParent(TranScore, false);
				Animator component = gameObject.GetComponent<Animator>();
				_rankStarAnims.Add(component);
			}
		}

		private void ResetAllStar()
		{
			foreach (Animator rankStarAnim in _rankStarAnims)
			{
				rankStarAnim.gameObject.SetActive(false);
			}
		}

		private void CreateRankStar(int totalStar, int lightStar)
		{
			ResetAllStar();
			for (int i = 0; i < totalStar; i++)
			{
				Vector2 starPosByAngle = GetStarPosByAngle(Angles[totalStar - 2, i]);
				(_rankStarAnims[i].transform as RectTransform).anchoredPosition = starPosByAngle;
				_rankStarAnims[i].gameObject.SetActive(true);
				_rankStarAnims[i].SetTrigger((i > lightStar - 1) ? _animDarkID : _animLightID);
			}
		}

		private Vector2 GetStarPosByAngle(float angle)
		{
			float f = angle * 3.14f / 180f;
			float x = Center.x + R * Mathf.Cos(f);
			float y = Center.y + R * Mathf.Sin(f);
			return new Vector2(x, y);
		}

		private void SetLastRankImage()
		{
			LoadSprite(ImgRank, _lastRankData.cfgData.rankIconBig);
			LoadSprite(ImgRankNum, _lastRankData.cfgData.rankIconNum);
			TextRankName.text = _lastRankData.cfgData.rankName;
		}

		private void SetCurRankImage()
		{
			LoadSprite(ImgRank, _curRankData.cfgData.rankIconBig);
			LoadSprite(ImgRankNum, _curRankData.cfgData.rankIconNum);
			TextRankName.text = _curRankData.cfgData.rankName;
		}

		private void LoadSprite(Image img, string path)
		{
			if (img == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(path))
			{
				path = LoadConfigMgr.GetResourceCode("UI_Px_Alpha");
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			if (sprite != null)
			{
				img.sprite = sprite;
				img.SetNativeSize();
			}
		}

		private void SetAnimStar(int totalStar, int lightStar)
		{
			_animTotalStar = totalStar;
			_animLightStar = lightStar;
		}

		private void SetChangeRankInfo(bool isChangeRank, int changeStarNum)
		{
			_isChangeRank = isChangeRank;
			_changeStarNum = changeStarNum;
		}

		public void PlayStarAnimCallback()
		{
			if (_isMaxRank)
			{
				HightStar.SetActive(true);
				TextStarNum.text = Mathf.Clamp(score + 1 - _curRankData.cfgData.totalPoint, 0, int.MaxValue).ToString();
				TextRankName.text = _curRankData.cfgData.rankName;
				SetCurRankImage();
			}
			else
			{
				TranScore.gameObject.SetActive(true);
				CreateRankStar(_animTotalStar, _animLightStar);
				StartCoroutine(PlayStarAnimCo());
			}
		}

		public void PlayChangeRankAnimCallback()
		{
			TranScore.gameObject.SetActive(false);
			SetCurRankImage();
			if (_curRankData.cfgData.rank > _lastRankData.cfgData.rank)
			{
				SetChangeRankInfo(false, _curRankData.currPoint);
				SetAnimStar(_curRankData.needPoint, 0);
			}
			else if (_curRankData.cfgData.rank < _lastRankData.cfgData.rank)
			{
				SetChangeRankInfo(false, _curRankData.currPoint - _curRankData.needPoint);
				SetAnimStar(_curRankData.needPoint, _curRankData.needPoint);
			}
			PlayRankShow();
		}

		private IEnumerator PlayStarAnimCo()
		{
			if (_isChangeRank)
			{
				if (_curRankData.cfgData.rank > _lastRankData.cfgData.rank)
				{
					if (_lastRankData.currPoint == _lastRankData.needPoint)
					{
						yield return Constant.WaitSec0_5;
					}
					else
					{
						yield return PlayStarDartToLightCo(_lastRankData.currPoint, _lastRankData.needPoint);
					}
					PlayRankChange();
				}
				else if (_curRankData.cfgData.rank < _lastRankData.cfgData.rank)
				{
					if (_lastRankData.currPoint == _lastRankData.needPoint)
					{
						yield return Constant.WaitSec0_5;
					}
					else
					{
						yield return PlayStarLightToDartCo(_lastRankData.currPoint, _curRankData.currPoint);
					}
					PlayRankChange();
				}
			}
			else if (_changeStarNum > 0)
			{
				yield return PlayStarDartToLightCo(_animLightStar, _changeStarNum);
			}
			else if (_changeStarNum < 0)
			{
				yield return PlayStarLightToDartCo(_animLightStar, Mathf.Abs(_changeStarNum));
			}
		}

		private IEnumerator PlayStarDartToLightCo(int index, int num)
		{
			int count = 0;
			for (int i = 0; i < _rankStarAnims.Count; i++)
			{
				if (_rankStarAnims[i].gameObject.activeSelf && i >= index && count < num)
				{
					count++;
					_rankStarAnims[i].SetTrigger(_animDarkToLightID);
					yield return Constant.WaitSec0_5;
				}
			}
		}

		private IEnumerator PlayStarLightToDartCo(int index, int num)
		{
			int count = 0;
			for (int i = _rankStarAnims.Count - 1; i >= 0; i--)
			{
				if (_rankStarAnims[i].gameObject.activeSelf && i <= index - 1 && count < num)
				{
					count++;
					_rankStarAnims[i].SetTrigger(_animLightToDarkID);
					yield return Constant.WaitSec0_5;
				}
			}
		}

		private void PlayHideStar()
		{
			for (int i = 0; i < _rankStarAnims.Count; i++)
			{
				if (_rankStarAnims[i].gameObject.activeSelf)
				{
					_rankStarAnims[i].SetTrigger(_animScaleID);
				}
			}
		}

		private void PlayRankShow()
		{
			_animator.SetTrigger(_animShowID);
		}

		private void PlayRankChange()
		{
			_animator.SetTrigger(_animChangeID);
			PlayHideStar();
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}

		public override void OnExit()
		{
			base.OnExit();
			Singleton<PvpSceneController>.Ref().ShowBattleResultInfoLayer(_battleType);
		}

		private void SetLables()
		{
			if (Singleton<NewArenaModel>.Ref().lables == null)
			{
				return;
			}
			foreach (int lable in Singleton<NewArenaModel>.Ref().lables)
			{
				Debug.LogWarning(string.Format("SetLables:{0}", lable));
				UITools.LoadPrefab("Assets/HotRes/UI/UI_Battle/UI_Battle_Rank/LableItem.prefab", lableParent, false).GetComponent<BattleResultExtInfo>().Init(lable);
			}
		}
	}
}
