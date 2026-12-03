// Ported from the 2.1 arm64 build (Game.UI.Logic.UIEmojiIcon). All methods ported.
using System;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIEmojiIcon : MonoBehaviour
	{
		public Image Icon;

		public Action<CollectingModel.EmojiIcon> OnSelectedEvent;

		private CollectingModel.EmojiIcon _emoji;

		public CollectingModel.EmojiIcon emoji
		{
			get
			{
				return _emoji;
			}
			set
			{
				_emoji = value;
				InitUI();
			}
		}

		protected virtual void InitUI()
		{
			Icon.gameObject.SetActive(_emoji != null);
			if (_emoji != null && !string.IsNullOrEmpty(_emoji.IconPath))
			{
				Icon.sprite = UITools.LoadObject<Sprite>(_emoji.IconPath);
			}
		}

		public virtual void OnItemClicked()
		{
			if (_emoji != null && OnSelectedEvent != null)
			{
				OnSelectedEvent(_emoji);
			}
		}
	}
}
