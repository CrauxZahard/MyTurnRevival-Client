// Ported from the 2.1 arm64 build (UniClipboard). All methods ported.
// Revival: the original always used AndroidBoard (Java clipboard via AndroidJavaClass); SetText/GetText use Unity's
// GUIUtility.systemCopyBuffer instead, which works on every platform.
using UnityEngine;

public class UniClipboard
{
	private static IBoard _board;

	private static IBoard board
	{
		get
		{
			if (_board == null)
			{
				_board = new AndroidBoard();
			}
			return _board;
		}
	}

	public static void SetText(string str)
	{
		Debug.Log("SetText");
		// REVIVAL: original called board.SetText(str) (AndroidBoard -> Java clipboard); Unity's own clipboard instead.
		GUIUtility.systemCopyBuffer = str;
	}

	public static string GetText()
	{
		// REVIVAL: original returned board.GetText() (AndroidBoard -> Java clipboard); Unity's own clipboard instead.
		return GUIUtility.systemCopyBuffer;
	}
}
