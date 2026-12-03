// Ported from the 2.1 arm64 build (Game.UI.Logic.UITutorialLevelStateItem). All methods ported. Revival: none needed.
using Tools;
using Game.Model;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UITutorialLevelStateItem : MonoBehaviour
	{
		public TutorialModel.TutorialLevel Level;

		public GameObject OnGoing;

		public GameObject Normal;

		public GameObject Highlight;

		public GameObject Comleted;

		public Image ProgressImg;

		private const float PROGRESS_ALPHA_FADE_TIME = 1f;

		private const float PROGRESS_COMPLETED_STATE_ALPHA = 0.3f;

		private void Awake()
		{
			TutorialModel.TutorialLevel curTutorialLevel = Singleton<TutorialModel>.Ref().CurTutorialLevel();
			OnGoing.SetActive(Level >= curTutorialLevel);
			Normal.SetActive(Level > curTutorialLevel);
			Highlight.SetActive(Level == curTutorialLevel);
			Comleted.SetActive(Level < curTutorialLevel);
			SetProgressState(Level < curTutorialLevel);
		}

		private void SetProgressState(bool completed)
		{
			if (ProgressImg != null)
			{
				ProgressImg.CrossFadeAlpha(completed ? 0.3f : 1f, 1f, false);
			}
		}
	}
}
