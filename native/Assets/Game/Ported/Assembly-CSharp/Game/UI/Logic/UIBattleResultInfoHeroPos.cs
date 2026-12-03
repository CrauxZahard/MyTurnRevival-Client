// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleResultInfoHeroPos). All methods ported, incl. the lambdas
// <ShowAIStar>b__50_2, <>c.<ShowAIStar>b__50_0/1 and <>c__DisplayClass53_0 (PlayProgressAnim b__0/b__1), and the .ctor
// initializers (BarWidth 52.5, MaxHeight 162, MinShowTextVal 28, _colorAry, _upLevelColor; floats read from the .so).
using System.Collections.Generic;
using DG.Tweening;
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using Google.Protobuf.Collections;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleResultInfoHeroPos : MonoBehaviour
	{
		public float BarWidth = 52.5f;

		public float MaxHeight = 162f;

		public float MinShowTextVal = 28f;

		public RectTransform TranBoxA;

		public GameObject ImgStarA;

		public Text TextInfoA;

		public Text TextStarAOp;

		public Text TextStarA;

		public Text TextStarAOpUp;

		public Text TextStarAUp;

		public UINumberAnim AnimTextStarA;

		public UINumberAnim AnimTextStarAUp;

		public RectTransform TranBoxB;

		public GameObject ImgStarB;

		public Text TextInfoB;

		public Text TextStarBOp;

		public Text TextStarB;

		public Text TextStarBOpUp;

		public Text TextStarBUp;

		public UINumberAnim AnimTextStarB;

		public UINumberAnim AnimTextStarBUp;

		public Image ImgProgressA;

		public Text TextProgressA;

		public Image ImgProgressB;

		public Text TextProgressB;

		public Image ImgProgressC;

		public Text TextProgressC;

		private BattleShowLog _battleShowLog;

		private bool _isShowStar;

		private bool _isMyTeam;

		private float _delayTime;

		private bool _isAI;

		private PvpSceneModel _pvpSceneModel;

		private const string STAR_UPPER_LIMIT_CONFIG_FIELD = "starUpperLimit";

		private string[] _colorAry = new string[2] { "#6DBE58", "#D65F5C" };

		private Color _upLevelColor = new Color(0.5647059f, 0.99607837f, 0.43137261f, 1f);

		private void Awake()
		{
			_pvpSceneModel = Singleton<PvpSceneModel>.Ref();
		}

		public void Init(BattleShowLog battleShowLog, bool isShowStar, float delayTime, bool isAI)
		{
			_battleShowLog = battleShowLog;
			_delayTime = delayTime;
			_isAI = isAI;
			_isShowStar = isShowStar;
			_isMyTeam = PlayerModel.IsMyTeam(battleShowLog.teamid);
			Role role = _pvpSceneModel.GetRole(_battleShowLog.cellid);
			int skinID;
			int talentID;
			if (role != null)
			{
				skinID = role.Skin;
				talentID = role.TalentID;
			}
			else
			{
				skinID = -1;
				talentID = -1;
			}
			LoadHero(_battleShowLog.teamid, _battleShowLog.roleid, _battleShowLog.lv, skinID, talentID);
			LoadEquip(_battleShowLog.teamid, _battleShowLog.equipid, _battleShowLog.equipLv);
			InitProgress();
		}

		public void InitItem(BattleShowLog battleShowLog, string teamID, bool isMyTeam, bool isShowStar, float delayTime, bool isAI)
		{
			_isAI = isAI;
			_isMyTeam = isMyTeam;
			_battleShowLog = battleShowLog;
			_delayTime = delayTime;
			_isShowStar = isShowStar;
			Team team = isMyTeam ? _pvpSceneModel.GetMyTeam() : _pvpSceneModel.GetOtherTeam();
			if (team == null || team.Items == null)
			{
				return;
			}
			int index = 0;
			foreach (int id in team.Items)
			{
				if (id != 0)
				{
					CreateCommonCardSimple(CardModel.CardItemType.ItemCard, (index == 0) ? TranBoxA : TranBoxB, teamID, id, 0, -1, -1);
				}
				if (_isMyTeam)
				{
					if (index == 0)
					{
						if (CheckHaveCard(id))
						{
							ShowStar(ImgStarA, TextStarAOp, TextStarA, AnimTextStarA, teamID, id, false);
							ShowStar(ImgStarA, TextStarAOpUp, TextStarAUp, AnimTextStarAUp, teamID, id, true);
						}
						else
						{
							ShowTempCardInfo(TextInfoA);
						}
					}
					else if (CheckHaveCard(id))
					{
						ShowStar(ImgStarB, TextStarBOp, TextStarB, AnimTextStarB, teamID, id, false);
						ShowStar(ImgStarB, TextStarBOpUp, TextStarBUp, AnimTextStarBUp, teamID, id, true);
					}
					else
					{
						ShowTempCardInfo(TextInfoB);
					}
				}
				index++;
			}
			InitProgress();
		}

		private bool CheckHaveCard(int itemID)
		{
			return Singleton<CardModel>.Ref().Get(itemID) != null;
		}

		private void ShowTempCardInfo(Text info)
		{
			if (!(info == null))
			{
				info.gameObject.SetActive(true);
			}
		}

		private int GetCardStars(string teamID, int id)
		{
			int originalStars = 0;
			int stars = 0;
			if (_pvpSceneModel.battleResult.GameResult == null)
			{
				return 0;
			}
			RepeatedField<global::Protocol.GrStar> starList = _pvpSceneModel.battleResult.GameResult.Star;
			for (int i = 0; i < starList.Count; i++)
			{
				if (starList[i].Teamid == int.Parse(teamID))
				{
					global::Protocol.GrStar grStar = starList[i];
					if (grStar == null)
					{
						return 0;
					}
					grStar.CardOriginalStars.TryGetValue(id, out originalStars);
					grStar.CardStars.TryGetValue(id, out stars);
					if (CheckHaveCard(id))
					{
						return Mathf.Max(0, stars + originalStars);
					}
					return Mathf.Max(0, originalStars);
				}
			}
			return 0;
		}

		private int GetCardChangedStars(string teamID, int id)
		{
			int stars = 0;
			if (_pvpSceneModel.battleResult.GameResult == null)
			{
				return 0;
			}
			RepeatedField<global::Protocol.GrStar> starList = _pvpSceneModel.battleResult.GameResult.Star;
			for (int i = 0; i < starList.Count; i++)
			{
				if (starList[i].Teamid == int.Parse(teamID))
				{
					starList[i].CardStars.TryGetValue(id, out stars);
					return stars;
				}
			}
			return 0;
		}

		private void SetDiffictUpStarData(Text TextstarOp, Text Textstar, int id, bool isUp, ref int starValue)
		{
			int upStars = 0;
			if (_pvpSceneModel.battleResult.difficultUpStars != null && _pvpSceneModel.battleResult.difficultUpStars.TryGetValue(id, out upStars))
			{
				if (isUp)
				{
					starValue = upStars;
				}
				else
				{
					starValue -= upStars;
				}
				if (!TextstarOp.transform.gameObject.activeSelf)
				{
					TextstarOp.gameObject.SetActive(true);
					Textstar.gameObject.SetActive(true);
				}
			}
		}

		private void ShowStar(GameObject ImgStar, Text TextstarOp, Text Textstar, UINumberAnim AnimTextStar, string teamID, int id, bool isUp = false)
		{
			int starValue = 0;
			if (!_isShowStar || !_isMyTeam)
			{
				return;
			}
			starValue = GetCardChangedStars(teamID, id);
			SetDiffictUpStarData(TextstarOp, Textstar, id, isUp, ref starValue);
			if (starValue != 0)
			{
				ImgStar.SetActive(true);
				string htmlString;
				if (starValue >= 1)
				{
					TextstarOp.text = "+";
					htmlString = _colorAry[0];
				}
				else
				{
					TextstarOp.text = "-";
					htmlString = _colorAry[1];
				}
				Color color;
				ColorUtility.TryParseHtmlString(htmlString, out color);
				TextstarOp.color = color;
				Textstar.color = color;
				AnimTextStar.Do(Textstar, 1f, Mathf.Abs(starValue), false, 0f);
			}
		}

		private void LoadHero(string teamID, int id, int lv, int skinID, int talentID)
		{
			CommonCardSimple commonCardSimple = CreateCommonCardSimple(CardModel.CardItemType.HeroCard, TranBoxA, teamID, id, lv, skinID, talentID);
			Team team = Singleton<PvpSceneModel>.Ref().GetTeam(teamID);
			if (team != null && _isMyTeam && team.difficultUpIds.Contains(id))
			{
				commonCardSimple.ChangeLvColor(_upLevelColor);
			}
			if (_isMyTeam && !CheckHaveCard(id) && _isMyTeam)
			{
				ShowTempCardInfo(TextInfoA);
				return;
			}
			ShowStar(ImgStarA, TextStarAOp, TextStarA, AnimTextStarA, teamID, id, false);
			ShowStar(ImgStarA, TextStarAOpUp, TextStarAUp, AnimTextStarAUp, teamID, id, true);
		}

		private void LoadEquip(string teamID, int id, int lv)
		{
			if (id == 0)
			{
				return;
			}
			CommonCardSimple commonCardSimple = CreateCommonCardSimple(CardModel.CardItemType.EquipCard, TranBoxB, teamID, id, lv, -1, -1);
			Team team = Singleton<PvpSceneModel>.Ref().GetTeam(teamID);
			if (team != null && _isMyTeam && team.difficultUpIds.Contains(id))
			{
				commonCardSimple.ChangeLvColor(_upLevelColor);
			}
			if (_isMyTeam && !CheckHaveCard(id) && _isMyTeam)
			{
				ShowTempCardInfo(TextInfoB);
				return;
			}
			ShowStar(ImgStarB, TextStarBOp, TextStarB, AnimTextStarB, teamID, id, false);
			ShowStar(ImgStarB, TextStarBOpUp, TextStarBUp, AnimTextStarBUp, teamID, id, true);
		}

		private void LoadItem(RectTransform TranBox, string teamId, int id)
		{
			if (id != 0)
			{
				CreateCommonCardSimple(CardModel.CardItemType.ItemCard, TranBox, teamId, id, 0, -1, -1);
			}
		}

		private CommonCardSimple CreateCommonCardSimple(CardModel.CardItemType ty, Transform parent, string teamId, int id, int lv = 0, int skinID = -1, int talentID = -1)
		{
			CommonCardSimple commonCardSimple = UxShareManager.CreateShareUI<CommonCardSimple>("CommonCardSimple", parent);
			commonCardSimple.Init(id, lv, skinID, 0, talentID);
			commonCardSimple.HideRarity(true);
			commonCardSimple.HideLv(true);
			if (commonCardSimple.GetBaseCard().ty != CardModel.CardItemType.HeroCard)
			{
				commonCardSimple.SetTalentActive(false);
			}
			else
			{
				if (Singleton<PvpSceneModel>.Ref().battleType == BattleType.Ranking && !PeakController.IsRandomCardPool())
				{
					commonCardSimple.SetTalentActive(false);
				}
				if (Singleton<PvpSceneModel>.Ref().battleType == BattleType.Psw_ArenaVs || Singleton<PvpSceneModel>.Ref().battleType == BattleType.ArenaVs)
				{
					commonCardSimple.SetTalentActive(true);
				}
			}
			if (_isShowStar)
			{
				commonCardSimple.ShowStar();
				commonCardSimple.SetStar(_isAI ? ShowAIStar(ty) : GetCardStars(teamId, id));
			}
			else
			{
				commonCardSimple.HideStar();
			}
			ShowTaskImg(ty, commonCardSimple);
			return commonCardSimple;
		}

		private void ShowTaskImg(CardModel.CardItemType ty, CommonCardSimple card)
		{
			if (_isMyTeam && card != null)
			{
				card.ShowTaskImg();
			}
		}

		private int ShowAIStar(CardModel.CardItemType ty)
		{
			int starUpperLimit = 0;
			int id;
			if (ty == CardModel.CardItemType.ItemCard)
			{
				id = _pvpSceneModel.GetMyTeam().Items[0];
			}
			else
			{
				List<BattleShowLog> myLogs = _pvpSceneModel.BattleShowLogs.FindAll((BattleShowLog x) => PlayerModel.IsMyTeam(x.teamid));
				List<BattleShowLog> otherLogs = _pvpSceneModel.BattleShowLogs.FindAll((BattleShowLog x) => !PlayerModel.IsMyTeam(x.teamid));
				int index = otherLogs.FindIndex((BattleShowLog x) => x.cellid == _battleShowLog.cellid);
				if (index == -1)
				{
					return 0;
				}
				BattleShowLog battleShowLog = myLogs[index];
				switch (ty)
				{
				case CardModel.CardItemType.EquipCard:
					id = battleShowLog.equipid;
					break;
				case CardModel.CardItemType.HeroCard:
					id = battleShowLog.roleid;
					break;
				default:
					id = 0;
					break;
				}
			}
			int.TryParse(LoadConfigMgr.GetGlobalConfig("starUpperLimit").value, out starUpperLimit);
			int star = Singleton<CardModel>.Ref().GetBaseCard(id).star;
			Debug.LogWarning(string.Format("ShowAIStar {0}, {1}, {2}", ty, id, star));
			return Mathf.Clamp(Random.Range(-32, 32) + star, 0, starUpperLimit);
		}

		private void InitProgress()
		{
			float delayTime = _delayTime;
			float startVal = 0f;
			if (_battleShowLog.dam >= 1)
			{
				float endVal = GetProgress(_battleShowLog.dam);
				PlayProgressAnim(ImgProgressA, TextProgressA, _battleShowLog.dam, startVal, endVal, 0.25f, delayTime);
				startVal += endVal;
				delayTime += 0.25f;
			}
			if (_battleShowLog.heal >= 1)
			{
				float endVal = GetProgress(_battleShowLog.heal);
				PlayProgressAnim(ImgProgressB, TextProgressB, _battleShowLog.heal, startVal, endVal, 0.25f, delayTime);
				startVal += endVal;
				delayTime += 0.25f;
			}
			if (_battleShowLog.obs >= 1)
			{
				float endVal = GetProgress(_battleShowLog.obs);
				PlayProgressAnim(ImgProgressC, TextProgressC, _battleShowLog.obs, startVal, endVal, 0.25f, delayTime);
			}
		}

		private float GetProgress(int val)
		{
			return MaxHeight * ((float)val / (float)_battleShowLog.max);
		}

		private void PlayProgressAnim(Image progressBar, Text progressText, int val, float startVal, float endVal, float playTime, float delayTime)
		{
			progressText.text = val.ToString();
			DOTween.Sequence().SetDelay(delayTime).OnComplete(delegate
			{
				if (endVal > MinShowTextVal)
				{
					DOTween.Sequence().SetDelay(playTime * 0.3f).OnComplete(delegate
					{
						if (progressText != null)
						{
							progressText.gameObject.SetActive(true);
						}
					});
				}
				progressBar.gameObject.SetActive(true);
				progressBar.rectTransform.anchoredPosition = new Vector2(0f, startVal);
				progressBar.rectTransform.DOSizeDelta(new Vector2(BarWidth, endVal), playTime).SetEase(Ease.OutQuad);
			});
		}
	}
}
