// Ported from the 2.1 arm64 IL2CPP code (Game.UI.Logic.UIWarOrderExtraItem). All ported.
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIWarOrderExtraItem : LoopListViewItem
	{
		public Text LevelTxt;

		public UIWarOrderExtraAwardItem ExtraAwardObj;

		private string[] _titleLevelColor = new string[2] { "#9c674c", "#ffe9ba" };

		private ActiveTaskModel _activeTaskModel;

		public void Awake()
		{
			_activeTaskModel = Singleton<ActiveTaskModel>.Ref();
		}

		public void InitExtraAward()
		{
			if (_activeTaskModel.curActive != null)
			{
				SetLevelTxt();
				ExtraAwardObj.OnInit();
			}
		}

		private void SetLevelTxt()
		{
			Color color = default(Color);
			if ((bool)LevelTxt)
			{
				ColorUtility.TryParseHtmlString(_titleLevelColor[(_activeTaskModel.curActive.extraAwardNum > 0) ? 1 : 0], out color);
				LevelTxt.color = color;
				LevelTxt.text = "\u221e";
			}
		}
	}
}
