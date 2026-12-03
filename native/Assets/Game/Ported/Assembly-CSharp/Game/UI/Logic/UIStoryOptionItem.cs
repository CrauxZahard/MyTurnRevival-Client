// Ported from the 2.1 arm64 build (Game.UI.Logic.UIStoryOptionItem). All methods ported. Revival: none needed.
using System;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIStoryOptionItem : MonoBehaviour
	{
		public Text Content;

		public Action<StoryModel.StoryOptionNode> OnClickedEvent;

		private StoryModel.StoryOptionNode _node;

		public StoryModel.StoryOptionNode node
		{
			get
			{
				return _node;
			}
			set
			{
				_node = value;
				InitUI();
			}
		}

		private void InitUI()
		{
			base.gameObject.SetActive(_node != null);
			if (_node != null)
			{
				Content.text = _node.content;
			}
		}

		public void OnClicked()
		{
			if (OnClickedEvent != null)
			{
				OnClickedEvent(_node);
			}
		}
	}
}
