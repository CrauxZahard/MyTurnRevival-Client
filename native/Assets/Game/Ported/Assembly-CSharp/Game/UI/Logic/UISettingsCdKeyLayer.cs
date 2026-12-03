// Ported from the 2.1 arm64 build (Game.UI.Logic.UISettingsCdKeyLayer, incl. <>c__DisplayClass1_0). All methods ported.
using Game.Manager;
using Game.Manager.Net;
using Game.Model;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UISettingsCdKeyLayer : BaseDialogLayer
	{
		public InputField CdKeyInputField;

		public void OnClickCdKeyReceive()
		{
			string cdKey = CdKeyInputField.text;
			if (cdKey.Length == 0)
			{
				ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_CdKey_Input_Null"));
				return;
			}
			LoginModel loginModel = Singleton<LoginModel>.Ref();
			Singleton<HttpMgr>.Ref().HttpPost(this, Constant.DEFAULT_CDKEY_URL, loginModel.CreateCdKeyRequest(cdKey), delegate(string data)
			{
				int code = loginModel.ParseCdKeyResult(data);
				if (code == 0)
				{
					Debug.LogFormat("领取成功 cdKeyCode={0}.......", cdKey);
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Common_Setting_Prefab_27"));
					OnClickClose();
				}
				else if (code == -1)
				{
					Debug.LogWarningFormat("服务器出错了 cdKeyCode={0}.......?", cdKey);
					ToastManage.MakeUIText(LanguageMgr.LanguageUI("UI_Common_Setting_Prefab_28") + "  " + cdKey);
				}
				else
				{
					ToastManage.MakeUIText(LanguageMgr.LanguageErrorCode(code));
				}
			}, true, false, false);
		}

		public void OnClickClose()
		{
			LayerManager.CloseLayer();
		}
	}
}
