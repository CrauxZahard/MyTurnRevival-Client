// Ported from the 2.1 arm64 build (Game.UI.Logic.UIHeroDetailStoryView incl. <DrawAbilityModel>d__19). All methods ported.
using System.Collections;
using Game.Config;
using Game.Manager;
using Game.Model;
using Game.UI.UIMgr;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	[UIViewPath("UI_Lobby_Hero_Story_View")]
	public class UIHeroDetailStoryView : UIView<UIHeroDetailStoryView>
	{
		public Text Description;

		public Text Camp;

		public Image CampIcon;

		public Text Birthday;

		public Text Aligment;

		public UIPolygon UIAbilityModel;

		public TextMeshProUGUI Str;

		public TextMeshProUGUI Int;

		public TextMeshProUGUI Dex;

		public TextMeshProUGUI Wis;

		public TextMeshProUGUI Con;

		public TextMeshProUGUI Ext;

		private const float MAX_MEASURE_VALUE = 6f;

		private CardModel.BaseCard _baseCard;

		private Cfg_HeroStory_JsonReader _reader;

		protected override void Awake()
		{
			base.Awake();
			_reader = Singleton<CfgMgr>.Ref().GetFile("Cfg_HeroStory_Json.json") as Cfg_HeroStory_JsonReader;
		}

		public override void OnEnter(Bundle bundle)
		{
			base.OnEnter(bundle);
			_baseCard = (bundle != null) ? bundle.GetObject<CardModel.HeroCard>("BaseCardKey") : null;
			InitUI();
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
		}

		private void InitUI()
		{
			if (_baseCard == null)
			{
				return;
			}
			Cfg_HeroStory_JsonData value = null;
			_reader.DataInFile.TryGetValue(_baseCard.id * 10, out value);
			Description.text = (value != null) ? value.desc : null;
			CardModel.HeroCard heroCard = _baseCard as CardModel.HeroCard;
			Camp.text = (heroCard.cfg != null) ? heroCard.cfg.campName : null;
			CampIcon.sprite = UITools.LoadObject<Sprite>((heroCard.cfg != null) ? heroCard.cfg.campIcon : null);
			Birthday.text = (heroCard.cfg != null) ? heroCard.cfg.heroBirth : null;
			Aligment.text = (heroCard.cfg != null) ? heroCard.cfg.heroAligment : null;
			Cfg_Hero_JsonData cfg = heroCard.cfg;
			DrawAbility(cfg.heroDimensional_str, cfg.heroDimensional_int, cfg.heroDimensional_dex, cfg.heroDimensional_wis, cfg.heroDimensional_con, cfg.heroDimensional_ext);
			StartCoroutine(DrawAbilityModel());
		}

		private IEnumerator DrawAbilityModel()
		{
			yield return new WaitForEndOfFrame();
			UIAbilityModel.SetVerticesDirty();
		}

		private void DrawAbility(int str, int intellectual, int dex, int wis, int con, int ext)
		{
			float strValue = (float)(str + 1) / MAX_MEASURE_VALUE;
			UIAbilityModel.VerticesDistances[0] = strValue;
			UIAbilityModel.VerticesDistances[1] = (float)(intellectual + 1) / MAX_MEASURE_VALUE;
			UIAbilityModel.VerticesDistances[2] = (float)(dex + 1) / MAX_MEASURE_VALUE;
			UIAbilityModel.VerticesDistances[3] = (float)(wis + 1) / MAX_MEASURE_VALUE;
			UIAbilityModel.VerticesDistances[4] = (float)(con + 1) / MAX_MEASURE_VALUE;
			UIAbilityModel.VerticesDistances[5] = (float)(ext + 1) / MAX_MEASURE_VALUE;
			UIAbilityModel.VerticesDistances[6] = strValue;
			UIAbilityModel.SetVerticesDirty();
			Str.text = AbilityLevel(str);
			Int.text = AbilityLevel(intellectual);
			Dex.text = AbilityLevel(dex);
			Wis.text = AbilityLevel(wis);
			Con.text = AbilityLevel(con);
			Ext.text = AbilityLevel(ext);
		}

		private string AbilityLevel(int value)
		{
			switch (value)
			{
			case 1:
				return "D";
			case 2:
				return "C";
			case 3:
				return "B";
			case 4:
				return "A";
			case 5:
				return "S";
			default:
				return "E";
			}
		}
	}
}
