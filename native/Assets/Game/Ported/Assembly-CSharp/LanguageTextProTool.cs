// Ported from the 2.1 arm64 IL2CPP code (LanguageTextProTool). All ported.
using Game.Manager;
using TMPro;
using UnityEngine;

public class LanguageTextProTool : MonoBehaviour
{
	public LanguageMgr.LanguageType languageType = LanguageMgr.LanguageType.UI;

	public string key;

	private TextMeshProUGUI _textUI;

	private void Awake()
	{
		_textUI = GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		string text = LanguageMgr.Language(key, languageType);
		if (text != null)
		{
			_textUI.text = text;
		}
	}
}
