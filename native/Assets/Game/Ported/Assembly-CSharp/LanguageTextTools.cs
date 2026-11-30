// Ported from the 2.1 arm64 IL2CPP code (LanguageTextTools). All ported.
using Game.Manager;
using UnityEngine;
using UnityEngine.UI;

public class LanguageTextTools : MonoBehaviour
{
	public LanguageMgr.LanguageType languageType = LanguageMgr.LanguageType.UI;

	public string key;

	private Text _textUI;

	private void Awake()
	{
		_textUI = GetComponent<Text>();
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
