// Ported from the 2.1 arm64 build (Game.UI.Logic.UIStoryDialogItem). All methods ported. Revival: none needed.
using System;
using DG.Tweening;
using Game.Manager;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIStoryDialogItem : MonoBehaviour
	{
		public GameObject DialogBox;

		public Text VocalWords;

		public Text HeroName;

		public GameObject NextEffect;

		public Action<StoryModel.StoryDialogNode> OnClickedEvent;

		private const string DOTXET_ANIM_ID = "UIStoryDialogItem.DOText.AnimID";

		private const float DEFAULT_VOICE_SPEECH_TIME = 5f;

		private const float VOICE_SPEECH_RATE = 2.5f;

		private StoryModel.StoryDialogNode _node;

		public StoryModel.StoryDialogNode node
		{
			get
			{
				return _node;
			}
			set
			{
				_node = value;
				Reset();
				InitUI();
			}
		}

		private bool IsNextEnabled
		{
			get
			{
				return NextEffect.activeSelf;
			}
		}

		private void InitUI()
		{
			if (_node != null)
			{
				HeroName.text = _node.name;
				SetNextEnabled(false);
				float time = string.IsNullOrEmpty(_node.vocalPath) ? 5f : AudioMgr.PlayVocal(_node.vocalPath);
				SetVocalWords(_node.content, time, OnVocalPlayEnd);
			}
		}

		private void Reset()
		{
			DOTween.Kill("UIStoryDialogItem.DOText.AnimID");
			AudioMgr.FadeVocal(true);
			HeroName.text = string.Empty;
			VocalWords.text = string.Empty;
			SetNextEnabled(true);
		}

		private void SetVocalWords(string content = "", float time = 0f, TweenCallback onComplete = null)
		{
			if (DialogBox != null && !DialogBox.activeSelf)
			{
				DialogBox.SetActive(true);
			}
			if (VocalWords != null)
			{
				DOTween.Kill("UIStoryDialogItem.DOText.AnimID");
				VocalWords.text = string.Empty;
				if (string.IsNullOrEmpty(content))
				{
					onComplete();
					return;
				}
				VocalWords.DOText(content, time / 2.5f).OnComplete(onComplete).SetId("UIStoryDialogItem.DOText.AnimID");
			}
		}

		private void OnVocalPlayEnd()
		{
			SetNextEnabled(true);
		}

		private void SetNextEnabled(bool enabled = true)
		{
			NextEffect.SetActive(enabled);
		}

		public void OnClicked()
		{
			if (IsNextEnabled)
			{
				if (OnClickedEvent != null)
				{
					OnClickedEvent(_node);
				}
				return;
			}
			DOTween.Kill("UIStoryDialogItem.DOText.AnimID");
			VocalWords.text = _node?.content;
			SetNextEnabled(true);
		}
	}
}
