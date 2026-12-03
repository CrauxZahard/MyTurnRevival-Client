// Ported from the 2.1 arm64 build (Tools.HurtValueNormal). All methods ported (incl. .cctor and ctor field initializers).
// Note: as in the original, GetStateFontIndex falls back to 5 (the shield font) when the state has none of A/B/C/D.
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class HurtValueNormal : Toast
	{
		public static string[] DamageFontPath = new string[6] { "", "UI_Battle_Font_Hurt", "UI_Battle_Font_Heal", "UI_Battle_Font_Hurt", "UI_Battle_Font_Hurt", "UI_Battle_Font_Shield" };

		public bool IsCrit;

		public string curState = "";

		public Vector3 ShowOffset = Vector3.zero;

		public Text HurtText;

		public Image CritImage;

		public GameObject Root;

		public void Init(string toastText, string state, bool isCrit)
		{
			HurtText.text = toastText;
			curState = state;
			IsCrit = isCrit;
			Refresh();
		}

		public void Refresh()
		{
			CritImage.gameObject.SetActive(IsCrit);
			Root.transform.localScale = (IsCrit ? Vector3.one : (Vector3.one * 0.8f));
			Root.transform.localPosition = ShowOffset;
			if (HurtText != null)
			{
				AssetBundleManager instance = AssetBundleManager.Instance;
				string[] damageFontPath = DamageFontPath;
				HurtText.font = instance.LoadAsset<Font>(LoadConfigMgr.GetResourceCode(damageFontPath[GetStateFontIndex(curState)]));
			}
		}

		public int GetStateFontIndex(string state)
		{
			if (state.Contains("A"))
			{
				return 1;
			}
			if (state.Contains("B"))
			{
				return 2;
			}
			if (state.Contains("C"))
			{
				return 3;
			}
			if (state.Contains("D"))
			{
				return 4;
			}
			return 5;
		}

		private void Update()
		{
			if (HurtText == null)
			{
				return;
			}
			Color color = Color.white;
			if (CritImage.gameObject.activeSelf)
			{
				color = CritImage.color;
				color.a = HurtText.color.a;
				CritImage.color = color;
			}
		}
	}
}
