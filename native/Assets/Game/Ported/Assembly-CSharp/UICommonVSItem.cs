// Ported from the 2.1 arm64 build (UICommonVSItem). All methods ported.
using Game;
using Game.Manager;
using Game.Model;
using Game.Model.PVP;
using UnityEngine;
using UnityEngine.UI;

public class UICommonVSItem : MonoBehaviour
{
	public Image imgTop;

	public Image imgJob;

	public Image imgRole;

	public Text txtJob;

	public Text txtName;

	private static readonly string UIMyTop = "UI_Common_VS_BlueBG";

	private static readonly string UIOtherTop = "UI_Common_VS_RedBG";

	private void Start()
	{
	}

	public void RefreshUI(Role role)
	{
		string key = PlayerModel.IsMyTeam(role.TeamId) ? UIMyTop : UIOtherTop;
		Sprite sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(key));
		if (sprite != null)
		{
			imgTop.sprite = sprite;
		}
		txtJob.text = role.HeroData.hero_name;
		txtName.text = role.HeroData.hero_name1;
		Sprite sprite2 = AssetBundleManager.Instance.LoadAsset<Sprite>(role.Cfg.GetVsProtraitVoice(role.SkinID), AssetBundleModel.LoadType.ManualRelease);
		if (sprite2 != null)
		{
			imgRole.sprite = sprite2;
		}
		if (role.HeroData.heroType - 1 < Constant.ImgVsTypePath.Length)
		{
			Sprite sprite3 = AssetBundleManager.Instance.LoadAsset<Sprite>(LoadConfigMgr.GetResourceCode(Constant.ImgVsTypePath[role.HeroData.heroType - 1]));
			if (sprite3 != null)
			{
				imgJob.sprite = sprite3;
			}
		}
	}
}
