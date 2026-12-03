// Ported from the 2.1 arm64 build (UICardStroyItem). All methods ported.
using Game.Config;
using UnityEngine;
using UnityEngine.UI;

public class UICardStroyItem : MonoBehaviour
{
	public Text txtContent;

	public void RefreshUI(Cfg_HeroStory_JsonData cfg)
	{
		txtContent.text = cfg.desc;
	}

	public void OnClick()
	{
	}
}
