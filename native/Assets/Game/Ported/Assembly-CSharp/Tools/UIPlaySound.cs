// Ported from the 2.1 arm64 IL2CPP code (Tools.UIPlaySound). All ported.
using Game.Manager;
using UnityEngine.UI;
using UnityEngine;

namespace Tools
{
	public class UIPlaySound : MonoBehaviour
	{
		public enum CommonSoundType
		{
			Btn001 = 0,
			Btn002 = 1,
			Btn003 = 2,
			Btn004 = 3,
			UiCardError = 4,
			UiCard = 5,
			UiCardDrag = 6,
			StarUp = 7,
			RankUp = 8,
			LevelUp = 9,
			CardUnlock = 10,
			SpecialItem = 11,
			FinalAttack = 12,
			FightVictory = 13,
			FightFail = 14,
			BattleTurn = 15,
			JobDone = 16,
			GameStart = 17,
			MatchStart = 18,
			MatchSucceed = 19,
			CountDown = 20,
			CountDown2 = 21,
			CountDown3 = 22,
			Bubble = 23,
			UiFinalAttack = 24,
			ItemGet = 25,
			ShowCard = 26,
			CardCancel = 27,
			FinalAttackSing = 28,
			FinalAttackCancel = 29,
			CardCreate = 30,
			CardReturn = 31,
			CardCheck = 32,
			CardSelectInterface = 33,
			CardDisappear = 34,
			PeakCardAppear = 35,
			PeakReady = 36,
			NewerPackReady = 37,
			NewerLevelUnlock = 38,
			UnpackingUnfold = 39
		}

		public string SoundKey = "";

		public bool OnReplaceScene;

		private void Awake()
		{
			Button component = GetComponent<Button>();
			if (component != null)
			{
				component.onClick.AddListener(OnPlayClickSound);
				return;
			}
			Toggle component2 = GetComponent<Toggle>();
			if (component2 != null)
			{
				component2.onValueChanged.AddListener(OnPlayClickSound);
			}
		}

		private void OnPlayClickSound(bool arg0)
		{
			OnPlayClickSound();
		}

		public void OnPlayClickSound()
		{
			if (!string.IsNullOrEmpty(SoundKey))
			{
				FmodComponent.Instance.PlayAudioByKey(SoundKey);
			}
		}
	}
}
