// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelEquipProfileLayer). All methods ported.
using Game.Controller;
using Game.Model;
using Game.UI.UIMgr;
using Tools;

namespace Game.UI.Logic
{
	public class UITutorialLevelEquipProfileLayer : UITutorialLevelItemProfileLayer
	{
		protected override LayerType LayerType()
		{
			return Game.UI.UIMgr.LayerType.UI_TutorialLevel_Equip_Profile;
		}

		public override void OnClose()
		{
			OnCloseLayer();
			TutorialController.Log(10, Singleton<TutorialModel>.Ref().CurTutorialLevel() - 1);
		}
	}
}
