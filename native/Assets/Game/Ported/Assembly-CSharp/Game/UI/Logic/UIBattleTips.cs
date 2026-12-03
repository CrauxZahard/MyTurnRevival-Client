// Ported from the 2.1 arm64 build (Game.UI.Logic.UIBattleTips). All methods ported.
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIBattleTips : MonoBehaviour
	{
		public string textTitle;

		public string textBody;

		public Text textBodyValue;

		private Button btn;

		private void Awake()
		{
			btn = GetComponent<Button>();
			btn.onClick.AddListener(OnClickTips);
		}

		private void OnDestroy()
		{
			btn.onClick.RemoveListener(OnClickTips);
		}

		private void OnClickTips()
		{
			string itemName = LanguageMgr.LanguageUI(textTitle);
			string itemDesc = ((!(textBodyValue == null)) ? string.Format(LanguageMgr.LanguageUI(textBody), textBodyValue.text) : LanguageMgr.LanguageUI(textBody));
			UITools.ShowItemTips(itemName, itemDesc, 1);
		}
	}
}
