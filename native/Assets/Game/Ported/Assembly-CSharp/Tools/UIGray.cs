// Ported from the 2.1 arm64 build (Tools.UIGray). All methods ported.
// GetGrayMat builds a material from Shader.Find("Custom/Shader_UI_Gray") (present: hotres/shaders/shaders_ui/shader_ui_gray.shader);
// SetUIGray does not use it: it loads the "UI_Common_GrayHightLight" material (hotres/ui/ui_common) through the asset bundles.
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public static class UIGray
	{
		private static Material grayMat;

		private static Material GetGrayMat()
		{
			if (grayMat == null)
			{
				Shader shader = Shader.Find("Custom/Shader_UI_Gray");
				if (shader == null)
				{
					Debug.Log("null");
					return null;
				}
				grayMat = new Material(shader);
			}
			return grayMat;
		}

		public static void SetUIGray(Image img)
		{
			Material mat = AssetBundleManager.Instance.LoadAsset<Material>(LoadConfigMgr.GetResourceCode("UI_Common_GrayHightLight"));
			img.material = mat;
			img.color = new Color(0.301f, 1f, 0.497f);
			img.SetMaterialDirty();
		}

		public static void Recovery(Image img)
		{
			img.color = new Color(1f, 1f, 1f);
			img.material = null;
		}
	}
}
