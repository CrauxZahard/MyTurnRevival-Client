// Ported from the 2.1 arm64 build (Game.UI.Logic.LoginScene). All methods ported.
// Revival: the SDK start (SDKInterface.DoStart) only runs when SysPlatform.IsUsingSDK().
using Game.Controller;
using Game.Manager;
using Game.Model;
using Game.SDK;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class LoginScene : BaseScene
	{
		private void Start()
		{
			Init();
			Intent intent = new Intent(LayerType.LoginLayer);
			intent.SetAction(Intent.ACTION_MASK_ALL | Intent.ACTION_ROOT_LAYER);
			LayerManager.ShowLayer(intent);
			// REVIVAL: the original always called SDKManager.GetInstance().DoStart() (Feiyu SDK start); the SDK is off.
			if (SysPlatform.IsUsingSDK())
			{
				SDKManager.GetInstance().DoStart();
			}
			FmodComponent.Instance.PlayBGMByKey(AudioType.Main.Login.ToString());
		}

		private void Init()
		{
			Singleton<NoticeController>.Create();
			Singleton<LoginModel>.Ref().IsAccountError = false;
		}
	}
}
