// Ported from the 2.1 arm64 build (Game.UI.Logic.Ux_Battle_HeroBarBuff). All methods ported.
using Game.Config;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class Ux_Battle_HeroBarBuff : MonoBehaviour
	{
		public Image ImgBuff;

		public Image ImgBuffFrame;

		public Text TextNum;

		private Cfg_SkillState_JsonReader _fileReader;

		private Cfg_SkillState_JsonData _fileData;

		private void Awake()
		{
			_fileReader = Singleton<CfgMgr>.Ref().GetFile("Cfg_SkillState_Json.json") as Cfg_SkillState_JsonReader;
		}

		public void Init()
		{
		}

		public void RefreshBuff(int num, int duration, string value)
		{
			SetIsRemoveState();
			if (string.IsNullOrEmpty(value))
			{
				int shown = num;
				if (_fileData != null && _fileData.stack_effet == 1)
				{
					shown = duration;
				}
				TextNum.gameObject.SetActive(shown > 1);
				TextNum.text = shown.ToString();
			}
			else
			{
				TextNum.gameObject.SetActive(true);
				TextNum.text = value;
			}
		}

		public void CreateBuff(int id, int num, int duration, string value)
		{
			string iconPath = GetIconPath(id);
			Sprite sprite = UITools.LoadObject<Sprite>(iconPath);
			if (sprite == null)
			{
				Debug.LogWarningFormat("img loading failed! path:{0}", iconPath);
			}
			ImgBuff.sprite = sprite;
			RefreshBuff(num, duration, value);
		}

		private void SetIsRemoveState()
		{
			ImgBuffFrame.gameObject.SetActive(_fileData.remove == 0);
		}

		private string GetIconPath(int id)
		{
			GetCfg(id);
			return _fileData.icon;
		}

		private void GetCfg(int id)
		{
			if (_fileData == null && !_fileReader.DataInFile.TryGetValue(id, out _fileData))
			{
				Debug.LogWarning(string.Format("skill_state id:{0} is not exist in table!", id));
			}
		}
	}
}
