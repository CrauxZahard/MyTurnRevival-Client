// Ported from the 2.1 arm64 build (AndroidBoard). All methods ported, incl. the ctor field initializer.
// Faithful Java clipboard bridge (jp.ne.donuts.uniclipboard.Clipboard); only works on Android. UniClipboard no longer
// routes through it (it uses GUIUtility.systemCopyBuffer), so off Android this class is unused.
using UnityEngine;

internal class AndroidBoard : IBoard
{
	private AndroidJavaClass cb = new AndroidJavaClass("jp.ne.donuts.uniclipboard.Clipboard");

	public void SetText(string str)
	{
		Debug.Log("Set Text At AndroidBoard: " + str);
		cb.CallStatic("setText", str);
	}

	public string GetText()
	{
		return cb.CallStatic<string>("getText");
	}
}
