// Ported from the 2.1 arm64 build (Game.UI.Logic.UIUserID). All methods ported. Revival: none.
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIUserID : MonoBehaviour
	{
		public Text textUserID;

		private void Start()
		{
			if (Singleton<PlayerModel>.Ref().AccountInfo == null)
			{
				return;
			}
			string text = Singleton<PlayerModel>.Ref().AccountInfo.userId.ToString();
			if (!string.IsNullOrEmpty(text) && textUserID != null)
			{
				textUserID.text = "ID " + text;
			}
		}
	}
}
