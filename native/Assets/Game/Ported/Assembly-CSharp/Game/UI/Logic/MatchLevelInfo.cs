// Ported from the 2.1 arm64 build (Game.UI.Logic.MatchLevelInfo). All methods ported. Revival: none.
// Angles initializer read from global-metadata (<PrivateImplementationDetails>.25E19F99..., float[6,7]).
using Game.Config;
using Game.Controller;
using Game.Manager;
using Game.Manager.RedMgr;
using Game.UI.UIMgr;
using Protocol;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("MatchLevelInfo")]
	public class MatchLevelInfo : UIView<MatchLevelInfo>
	{
		public Image[] StarImg;

		public Image[] LightImg;

		public Image MultipleImg;

		public Text MutTipleTxt;

		public Image BgImg;

		public Image LevelImg;

		public Text LevelTxt;

		public GameObject HightLevelObj;

		public Text HightLevelTxt;

		public RectTransform RedPointTran;

		public Text TextCardPool;

		public Color[] TextColorCardPools;

		public Button BtnCardPool;

		public Vector2 Center;

		public float MaxStar = 7f;

		public float R = 150f;

		public float[,] Angles = new float[6, 7]
		{
			{ 250f, 290f, 0f, 0f, 0f, 0f, 0f },
			{ 240f, 270f, 300f, 0f, 0f, 0f, 0f },
			{ 220f, 250f, 290f, 320f, 0f, 0f, 0f },
			{ 230f, 250f, 270f, 290f, 310f, 0f, 0f },
			{ 220f, 240f, 260f, 280f, 300f, 320f, 0f },
			{ 180f, 210f, 240f, 270f, 300f, 330f, 360f }
		};

		public WeekAwardInfo WeekAwardObj;

		private int _CurrStarImgNum = -1;

		private int battleType = 7;

		private Ranking rankData;

		protected override void Awake()
		{
			base.Awake();
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			if (bundle != null)
			{
				battleType = bundle.GetInt("BattleType");
				rankData = bundle.GetObject<Ranking>("RankData");
			}
			if (rankData != null)
			{
				FullUI();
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
			if (!base.transform.gameObject.activeSelf)
			{
				base.transform.gameObject.SetActive(true);
			}
		}

		private void ShowRedPoint()
		{
			int num = battleType;
			RedPointController redPointController = Singleton<RedPointController>.Ref();
			string nodeName = (num == 7) ? "Lobby.RankingReward" : "Lobby.StandardReward";
			redPointController.CreateRedPoint(RedPointTran, nodeName);
			Singleton<RedPointController>.Ref().SetRedPointNodeData(nodeName);
		}

		private void ShowCardPoolUI()
		{
			if (BtnCardPool != null)
			{
				Image component = BtnCardPool.GetComponent<Image>();
				bool flag = PeakController.IsRandomCardPool();
				component.color = flag ? BtnCardPool.colors.disabledColor : BtnCardPool.colors.normalColor;
			}
			if (TextCardPool != null)
			{
				TextCardPool.color = TextColorCardPools[(!PeakController.IsRandomCardPool()) ? 1 : 0];
			}
		}

		private void SetWeekAwardState()
		{
			if (WeekAwardObj != null)
			{
				WeekAwardObj.Enter(rankData, battleType);
			}
		}

		private void Refresh()
		{
			ShowCardPoolUI();
			ShowRedPoint();
			SetWeekAwardState();
			if (rankData == null)
			{
				return;
			}
			MatchLevelModel.RankData rankDataFromPoint = Singleton<MatchLevelModel>.Ref().GetRankDataFromPoint(rankData.Score, battleType);
			if (rankDataFromPoint != null)
			{
				if (rankDataFromPoint.needPoint != _CurrStarImgNum)
				{
					_CurrStarImgNum = rankDataFromPoint.needPoint;
					// PORT?: the original leaves the second argument (unused by CreateRankStar) uninitialised
					CreateRankStar(rankDataFromPoint.needPoint, rankDataFromPoint.currPoint);
				}
				SetStarLightNum(rankDataFromPoint.currPoint);
				OpenMaxHighLevelObj(rankDataFromPoint.needPoint == 0, rankDataFromPoint.currPoint);
				InitView(rankDataFromPoint.cfgData);
			}
			if (rankData.ExtraRate >= 1)
			{
				MutTipleTxt.text = string.Format(LanguageMgr.LanguageUI("UI_RankDes_Tips_05"), rankData.ExtraRate + 1);
				MultipleImg.gameObject.SetActive(true);
			}
			else
			{
				MultipleImg.gameObject.SetActive(false);
			}
		}

		private Vector2 GetStarPosByAngle(float angle)
		{
			float f = angle * 3.14f / 180f;
			return new Vector2(Center.x + R * Mathf.Cos(f), Center.y + R * Mathf.Sin(f));
		}

		private void ResetAllStar()
		{
			for (int i = 0; i < StarImg.Length; i++)
			{
				StarImg[i].gameObject.SetActive(false);
			}
		}

		private void CreateRankStar(int totalStar, int lightStar)
		{
			ResetAllStar();
			for (int i = 0; i < totalStar; i++)
			{
				Vector2 starPosByAngle = GetStarPosByAngle(Angles[totalStar - 2, i]);
				(StarImg[i].transform as RectTransform).anchoredPosition = starPosByAngle;
				StarImg[i].gameObject.SetActive(true);
			}
		}

		private void CreatMatchStarView(int num)
		{
			int num2 = num / 2;
			int num3 = num % 2;
			for (int num4 = num - 1; num4 >= 0; num4--)
			{
				if (num3.Equals(0))
				{
					bool flag = num4 < num2;
					float num5 = flag ? (-30f) : 30f;
					float num6 = num4 - num2 + (flag ? 1 : 0);
					float x = (flag ? 35f : (-35f)) + num6 * -50f;
					float y = num5 * num6 + -140f;
					StarImg[num4].rectTransform.anchoredPosition = new Vector2(x, y);
					if (!StarImg[num4].gameObject.activeSelf)
					{
						StarImg[num4].gameObject.SetActive(true);
					}
				}
				else if (num2.Equals(num4))
				{
					StarImg[num4].rectTransform.anchoredPosition = new Vector2(0f, -145f);
					if (!StarImg[num4].gameObject.activeSelf)
					{
						StarImg[num4].gameObject.SetActive(true);
					}
				}
				else
				{
					bool flag2 = num4 < num2;
					float num7 = flag2 ? 25f : (-25f);
					float num8 = num4 - num2;
					float num9 = flag2 ? (-30f) : 30f;
					StarImg[num4].rectTransform.anchoredPosition = new Vector2(num7 + num8 * -50f, num9 * num8 + -162f);
					// PORT?: compiled as "if active then SetActive(true)" here (inverse of the other branches); kept as compiled
					if (StarImg[num4].gameObject.activeSelf)
					{
						StarImg[num4].gameObject.SetActive(true);
					}
				}
			}
			for (int i = num; i < StarImg.Length; i++)
			{
				if (StarImg[i].gameObject.activeSelf)
				{
					StarImg[i].gameObject.SetActive(false);
				}
			}
		}

		private void SetStarLightNum(int lightNum)
		{
			for (int i = 0; i < _CurrStarImgNum; i++)
			{
				bool activeSelf = LightImg[i].gameObject.activeSelf;
				if (i < lightNum)
				{
					if (!activeSelf)
					{
						LightImg[i].gameObject.SetActive(true);
					}
				}
				else if (activeSelf)
				{
					LightImg[i].gameObject.SetActive(false);
				}
			}
		}

		private void InitView(Cfg_Rank_JsonData rankData)
		{
			LevelTxt.text = rankData.rankName;
			CreateRankBigImage(rankData.rankIconBig);
			CreateRankIconNumImage(rankData.rankIconNum);
		}

		private void CreateRankBigImage(string rankIconBig)
		{
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(rankIconBig);
			if (sprite != null)
			{
				BgImg.sprite = sprite;
				BgImg.SetNativeSize();
			}
		}

		private void CreateRankIconNumImage(string rankIconNum)
		{
			if (string.IsNullOrEmpty(rankIconNum))
			{
				rankIconNum = LoadConfigMgr.GetResourceCode("UI_Px_Alpha");
			}
			Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(rankIconNum);
			if (sprite != null)
			{
				LevelImg.sprite = sprite;
				LevelImg.SetNativeSize();
			}
		}

		private void OpenMaxHighLevelObj(bool isOpen, int point)
		{
			if (HightLevelObj.activeSelf != isOpen)
			{
				HightLevelObj.SetActive(isOpen);
			}
			HightLevelTxt.text = point.ToString();
		}

		public void OnClickRankDes()
		{
			Intent intent = new Intent(LayerType.UI_RankDes_Dialog_Prefab);
			intent.SetAction(20);
			Bundle bundle = new Bundle();
			bundle.PutInt("BattleType", battleType);
			bundle.PutObject("RankData", rankData);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public void OnClickCardPool()
		{
			if (PeakController.IsRandomCardPool())
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_BtnCardPool_Tips"));
			}
			else
			{
				Singleton<PeakController>.Ref().ShowPeakCardPoolLayer();
			}
		}

		public void OnClickRankStandar()
		{
			Singleton<RankController>.Ref().ShowRankLayer(0);
		}

		public void OnClickRankRanking()
		{
			Singleton<RankController>.Ref().ShowRankLayer(2);
		}

		[EventMethod("Rsp1441", "Rsp1444", "Rsp1446", "Rsp1447", "Rsp1449")]
		public void OnRsp1441(params object[] Params)
		{
			Refresh();
		}
	}
}
