// Ported from the 2.1 arm64 build (Game.UI.Logic.UIStoryPortraitItem). All methods ported. Revival: none needed.
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIStoryPortraitItem : MonoBehaviour
	{
		public Canvas UICanvas;

		public Image Portrait;

		public Image Emoji;

		public Color ShadingColor = Color.gray;

		private Vector3 _rotateAngles = new Vector3(0f, 180f, 0f);

		private int _sortingOrder;

		private StoryModel.StoryPortraitNode _node;

		public StoryModel.StoryPortraitNode node
		{
			get
			{
				return _node;
			}
			set
			{
				bool reloadPortrait = true;
				bool reloadEmoji = true;
				if (_node != null)
				{
					reloadPortrait = !_node.portraitPath.Equals(value.portraitPath);
					reloadEmoji = !_node.emojiPath.Equals(value.emojiPath);
				}
				SetPortrait(value.portraitPath, reloadPortrait);
				SetEmoji(value.emojiPath, value.emojiPos, reloadEmoji);
				DoSettings(value.flipH, value.portraitState);
				_node = value;
			}
		}

		public void Init(int sortingOrder)
		{
			_sortingOrder = sortingOrder;
		}

		private void SetPortrait(string path, bool reload = true)
		{
			Portrait.gameObject.SetActive(!string.IsNullOrEmpty(path));
			if (reload)
			{
				Portrait.sprite = UITools.LoadObject<Sprite>(path);
			}
		}

		private void SetEmoji(string path, Vector2 pos, bool reload = true)
		{
			Emoji.gameObject.SetActive(!string.IsNullOrEmpty(path));
			if (reload)
			{
				Emoji.sprite = UITools.LoadObject<Sprite>(path);
			}
			Emoji.rectTransform.anchoredPosition = pos;
		}

		private void DoSettings(bool flipH, StoryPortraitState state)
		{
			Portrait.transform.localEulerAngles = flipH ? _rotateAngles : Vector3.zero;
			Portrait.color = (state == StoryPortraitState.Shading) ? ShadingColor : Color.white;
			Emoji.color = (state == StoryPortraitState.Shading) ? ShadingColor : Color.white;
			UICanvas.sortingOrder = (state == StoryPortraitState.Shading) ? _sortingOrder : (_sortingOrder + 1);
		}
	}
}
