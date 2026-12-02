// Ported from the 2.1 arm64 build (Game.UI.Logic.UIProfileRecentBattleRecord incl. <>c__DisplayClass31_0/38_0 lambdas).
// All methods ported (incl. ctor field initializers).
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Profile_RecentRecordPanel_Prefab")]
	public class UIProfileRecentBattleRecord : UIView<UIProfileRecentBattleRecord>
	{
		private enum LineType
		{
			DemageLine = 0,
			ShieldLine = 1,
			TreatLine = 2,
			Count = 3
		}

		public Text TxtWinRate;

		public Text[] TxtWinState;

		public GameObject LineObj;

		public GameObject PointObj;

		public RectTransform[] PointTransparent;

		public RectTransform[] LineTransparent;

		public Text[] TxtDemage;

		public Text[] TxtShield;

		public Text[] TxtTreat;

		private const string WIN_ASSET_PATH = "UI_Lobby_Profile_4Win";

		private const string DEFEAT_ASSET_PATH = "UI_Lobby_Profile_4defeat";

		private string[] _pointColors = new string[3] { "#cd4021", "#aaabaf", "#4e8a30" };

		private string[] _lineColors = new string[3] { "#cc4d31", "#afb0b2", "#539432" };

		private int _maxInstanObjCount = 20;

		private GameObject[,] _instantiateLineObj;

		private GameObject[,] _instantiatePointObj;

		private PlayerModel.Profile _profile;

		private PlayerModel _playerModel;

		private PlayerController _playerController;

		private int _totalDemage;

		private int _totalShiel;

		private int _totalTreat;

		protected override void Awake()
		{
			base.Awake();
			_playerController = Singleton<PlayerController>.Ref();
			_playerModel = Singleton<PlayerModel>.Ref();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_profile = Singleton<PlayerModel>.Ref().ProfileData;
			InitUI();
		}

		public override void OnLeave()
		{
			base.OnLeave();
			_totalDemage = 0;
			_totalShiel = 0;
			_totalTreat = 0;
		}

		public override void OnResume()
		{
			base.OnResume();
		}

		private void InitUI()
		{
			SetWinRate();
			SetDrawPoint();
			SetBattleData();
		}

		private void SetWinRate()
		{
			float winRate = (_profile != null) ? _profile.GetWinRate() : 0f;
			TxtWinRate.text = string.Format(LanguageMgr.LanguageUI("UI_MainProfile_Tips45"), Mathf.Floor(winRate));
		}

		private void SetBattleData()
		{
			bool empty = _profile == null || _profile.careerData == null || _profile.careerData.BattleData.Count == 0;
			TxtDemage[0].text = empty ? "0" : (_totalDemage / _profile.careerData.BattleData.Count).ToString();
			TxtDemage[1].text = empty ? "0" : _totalDemage.ToString();
			TxtShield[0].text = empty ? "0" : (_totalShiel / _profile.careerData.BattleData.Count).ToString();
			TxtShield[1].text = empty ? "0" : _totalShiel.ToString();
			TxtTreat[0].text = empty ? "0" : (_totalTreat / _profile.careerData.BattleData.Count).ToString();
			TxtTreat[1].text = empty ? "0" : _totalTreat.ToString();
		}

		private void SetDrawPoint()
		{
			_instantiateLineObj = new GameObject[3, _maxInstanObjCount - 1];
			_instantiatePointObj = new GameObject[3, _maxInstanObjCount];
			for (int i = 0; i < _maxInstanObjCount; i++)
			{
				bool hasData = _profile != null && _profile.careerData != null && _profile.careerData.BattleData.Count > i;
				TxtWinState[i].transform.parent.gameObject.SetActive(hasData);
				if (hasData)
				{
					SetWinState(i);
					SetDrawDemage(i);
					SetDrawShidld(i);
					SetDrawTreat(i);
				}
			}
		}

		private void SetWinState(int index)
		{
			TxtWinState[index].text = LanguageMgr.LanguageUI(_profile.careerData.BattleData[index].IsWin ? "UI_MainProfile_Tips33" : "UI_MainProfile_Tips34");
			Image bg = TxtWinState[index].GetComponentInParent<Image>();
			if (bg != null)
			{
				AssetBundleManager.Instance.LoadAssetAsync(LoadConfigMgr.GetResourceCode(_profile.careerData.BattleData[index].IsWin ? "UI_Lobby_Profile_4Win" : "UI_Lobby_Profile_4defeat"), delegate(Sprite sprite)
				{
					if (sprite != null)
					{
						bg.sprite = sprite;
					}
				});
			}
		}

		private void SetDrawDemage(int index)
		{
			_totalDemage += _profile.careerData.BattleData[index].Damage;
			DrawPointAndLine(LineType.DemageLine, index, GetPointY(_profile.careerData.BattleData[index].Damage));
		}

		private void SetDrawShidld(int index)
		{
			_totalShiel += _profile.careerData.BattleData[index].Shield;
			DrawPointAndLine(LineType.ShieldLine, index, GetPointY(_profile.careerData.BattleData[index].Shield));
		}

		private void SetDrawTreat(int index)
		{
			_totalTreat += _profile.careerData.BattleData[index].Heal;
			DrawPointAndLine(LineType.TreatLine, index, GetPointY(_profile.careerData.BattleData[index].Heal));
		}

		private void DrawPointAndLine(LineType type, int pointIndex, float pointPosY)
		{
			Vector2 vector = new Vector2(GetPointX(pointIndex), pointPosY);
			DrawPoint(vector, type, pointIndex);
			int prevIndex = pointIndex - 1;
			if (prevIndex >= 0)
			{
				Vector2 anchoredPosition = _instantiatePointObj[(int)type, prevIndex].GetComponent<RectTransform>().anchoredPosition;
				DrawStraightLine(anchoredPosition, vector, type, prevIndex);
			}
		}

		private float GetPointY(int value)
		{
			return (float)value / 500f * 48f + -82.5f;
		}

		private float GetPointX(int index)
		{
			return (float)index * 37.414f + -321.64f;
		}

		private void DrawPoint(Vector2 a, LineType lineType, int index)
		{
			Button btnPoint = null;
			if (_instantiatePointObj[(int)lineType, index] == null)
			{
				_instantiatePointObj[(int)lineType, index] = Object.Instantiate(PointObj, PointTransparent[(int)lineType]);
				Color color;
				ColorUtility.TryParseHtmlString(_pointColors[(int)lineType], out color);
				_instantiatePointObj[(int)lineType, index].GetComponent<Image>().color = color;
			}
			_instantiatePointObj[(int)lineType, index].gameObject.SetActive(true);
			_instantiatePointObj[(int)lineType, index].GetComponent<RectTransform>().anchoredPosition = a;
			btnPoint = _instantiatePointObj[(int)lineType, index].GetComponent<Button>();
			if (btnPoint != null)
			{
				btnPoint.onClick.RemoveAllListeners();
				btnPoint.onClick.AddListener(delegate
				{
					OnClickPoint(btnPoint, lineType, index);
				});
			}
		}

		private void OnClickPoint(Button btn, LineType lineType, int index)
		{
			int value;
			switch (lineType)
			{
			case LineType.DemageLine:
				value = _profile.careerData.BattleData[index].Damage;
				break;
			case LineType.ShieldLine:
				value = _profile.careerData.BattleData[index].Shield;
				break;
			default:
				value = _profile.careerData.BattleData[index].Heal;
				break;
			}
			string str = value.ToString();
			RectTransform component = btn.transform.GetComponent<RectTransform>();
			UITools.ShowAwardTips(str, component.position, FixedTipsPos(component));
		}

		private void DrawStraightLine(Vector2 a, Vector2 b, LineType lineType, int index)
		{
			if (a != b)
			{
				float x = Vector2.Distance(a, b);
				float angle = Vector2.SignedAngle(a - b, Vector2.left);
				if (_instantiateLineObj[(int)lineType, index] == null)
				{
					_instantiateLineObj[(int)lineType, index] = Object.Instantiate(LineObj, LineTransparent[(int)lineType]);
					Color color;
					ColorUtility.TryParseHtmlString(_lineColors[(int)lineType], out color);
					_instantiateLineObj[(int)lineType, index].GetComponent<Image>().color = color;
				}
				_instantiateLineObj[(int)lineType, index].gameObject.SetActive(true);
				_instantiateLineObj[(int)lineType, index].GetComponent<RectTransform>().anchoredPosition = (a + b) / 2f;
				_instantiateLineObj[(int)lineType, index].GetComponent<RectTransform>().sizeDelta = new Vector2(x, 5f);
				_instantiateLineObj[(int)lineType, index].transform.localRotation = Quaternion.AngleAxis(0f - angle, Vector3.forward);
			}
		}

		private Vector2 FixedTipsPos(RectTransform rectTrans)
		{
			if (rectTrans == null)
			{
				return Vector2.zero;
			}
			float y = 0f;
			if (rectTrans.pivot.y >= 1f)
			{
				y = 0.5f * rectTrans.sizeDelta.y;
			}
			else if (!(rectTrans.pivot.y > 0f))
			{
				y = -0.5f * rectTrans.sizeDelta.y;
			}
			return new Vector2(rectTrans.sizeDelta.x * 0.5f, y);
		}
	}
}
