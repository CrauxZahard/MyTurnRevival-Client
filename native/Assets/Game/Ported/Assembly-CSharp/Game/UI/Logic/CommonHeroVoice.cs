// Ported from the 2.1 arm64 build (Game.UI.Logic.CommonHeroVoice). All methods ported.
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class CommonHeroVoice : MonoBehaviour
	{
		public Image ImgHeroIcon;

		public Image Portrait;

		public GameObject PortraitArea;

		public Image DialogBox;

		public Text VoiceWords;

		private const string DOSCALE_ZOOM_OUT_ANIM_ID = "UILobbyMainUILayer.DOScale.ZoomOut.AnimID";

		private const string DOSCALE_ZOOM_IN_ANIM_ID = "UILobbyMainUILayer.DOScale.ZoomIn.AnimID";

		private const string DIALOGBOX_PATH = "UI_Lobby_Main_SpeechBG";

		private const string DOTXET_ANIM_ID = "CommonHeroVoice.DOText.AnimID";

		private const float VOICE_SPEECH_RATE = 2.5f;

		private CardDetailModel.HeroVoices _heroVoices;

		private string _heroIconPath;

		private int _layerType;

		private bool _openTouch;

		public CardDetailModel.HeroVoices HeroVoices
		{
			set
			{
				_heroVoices = value;
			}
		}

		public string HeroIcon
		{
			set
			{
				_heroIconPath = value;
				InitUI();
			}
		}

		public int LayerType
		{
			set
			{
				_layerType = value;
			}
		}

		public bool OpenTouch
		{
			set
			{
				_openTouch = value;
			}
		}

		public void OnDestroy()
		{
			StopVoice();
		}

		public void InitUI()
		{
			LoadSprite(ImgHeroIcon, _heroIconPath);
			LoadSprite(DialogBox, LoadConfigMgr.GetResourceCode("UI_Lobby_Main_SpeechBG"));
			SetGameObjectActive(ImgHeroIcon.transform, true);
			ImgHeroIcon.SetNativeSize();
		}

		public void StopVoice()
		{
			AudioMgr.FadeVocal(true);
			OnVoicePlayEnd();
		}

		public void PlayHeroVoice(VoiceModel.ConditionType condition)
		{
			if (_layerType == 0)
			{
				Debug.LogWarning("PlayerHeroVoice layerType is Zero!!!");
				return;
			}
			Cfg_TriggerVoice_JsonData randomVoice = Singleton<VoiceModel>.Ref().GetRandomVoice(_layerType, (int)condition);
			if (randomVoice != null)
			{
				OnVoicePlayStart(randomVoice.voice, randomVoice.content);
			}
		}

		public void PlayHeroVoice(int layerType, VoiceModel.ConditionType condition)
		{
			Cfg_TriggerVoice_JsonData randomVoice = Singleton<VoiceModel>.Ref().GetRandomVoice(layerType, (int)condition);
			if (randomVoice != null)
			{
				OnVoicePlayStart(randomVoice.voice, randomVoice.content);
			}
		}

		private void LoadSprite(Image imgIcon, string path)
		{
			if (imgIcon != null)
			{
				imgIcon.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(path);
			}
		}

		private void OnVoicePlayStart(string voicePath, string wordsPath)
		{
			if (!string.IsNullOrEmpty(voicePath))
			{
				float time = AudioMgr.PlayVocal(voicePath, OnVoicePlayEnd);
				SetDialogState(true, wordsPath, time);
			}
		}

		private void OnVoicePlayStart(CardDetailModel.VoiceItem voice, string voicePath)
		{
			if (voice != null)
			{
				float time = AudioMgr.PlayVocal(voice.VoicePath, OnVoicePlayEnd);
				SetDialogState(true, voice.VoiceWords, time);
			}
		}

		private void OnVoicePlayStart(CardDetailModel.VoiceItem voice)
		{
			if (voice != null)
			{
				float time = AudioMgr.PlayVocal(voice.VoicePath, OnVoicePlayEnd);
				SetDialogState(true, voice.VoiceWords, time);
			}
		}

		private void OnVoicePlayEnd()
		{
			SetDialogState(false, "", 0f);
		}

		private void SetDialogState(bool playing, string content = "", float time = 0f)
		{
			if (DialogBox != null && DialogBox.gameObject.activeSelf != playing)
			{
				DialogBox.gameObject.SetActive(ImgHeroIcon.gameObject.activeSelf && playing);
			}
			if (VoiceWords != null)
			{
				ResetDialogSize(DialogBox.gameObject, VoiceWords, content);
				DOTween.Kill("CommonHeroVoice.DOText.AnimID");
				VoiceWords.text = string.Empty;
				if (!string.IsNullOrEmpty(content))
				{
					VoiceWords.DOText(content, time / 2.5f, true, ScrambleMode.None, null).SetId("CommonHeroVoice.DOText.AnimID");
				}
			}
		}

		private void ResetDialogSize(GameObject dialogBox, Text voiceWords, string content)
		{
			if (dialogBox.activeSelf)
			{
				RectTransform rectTransform = dialogBox.transform as RectTransform;
				RectTransform rectTransform2 = voiceWords.transform as RectTransform;
				voiceWords.text = content;
				float num = voiceWords.preferredHeight + 16f;
				// PORT?: the original clamps with max == value (Mathf.Clamp(v, 78f, v)).
				num = Mathf.Clamp(num, 78f, num);
				(dialogBox.transform as RectTransform).sizeDelta = new Vector2(rectTransform.sizeDelta.x, num);
				(VoiceWords.transform as RectTransform).sizeDelta = new Vector2(rectTransform2.sizeDelta.x, voiceWords.preferredHeight);
			}
		}

		private void SetGameObjectActive(Transform tran, bool show)
		{
			if (tran != null && tran.gameObject.activeSelf != show)
			{
				tran.gameObject.SetActive(show);
			}
		}

		private void Update()
		{
			if (_openTouch)
			{
				if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				{
					FingerTouches();
				}
				else
				{
					MouseTouch();
				}
			}
		}

		private void MouseTouch()
		{
			if (Input.GetMouseButtonDown(0) && EventSystem.current.currentSelectedGameObject == PortraitArea)
			{
				OnTouchBegan();
			}
			if (Input.GetMouseButtonUp(0) && EventSystem.current.currentSelectedGameObject == PortraitArea)
			{
				OnTouchEnded();
			}
		}

		private void FingerTouches()
		{
			if (Input.touchCount < 1)
			{
				return;
			}
			Touch touch = Input.GetTouch(0);
			TouchPhase phase = touch.phase;
			if (phase == TouchPhase.Began)
			{
				if (EventSystem.current.currentSelectedGameObject == PortraitArea)
				{
					OnTouchBegan();
				}
			}
			else if (phase == TouchPhase.Ended && EventSystem.current.currentSelectedGameObject == PortraitArea)
			{
				OnTouchEnded();
			}
		}

		private void OnTouchBegan()
		{
			DOTween.Kill("UILobbyMainUILayer.DOScale.ZoomOut.AnimID");
			if (Portrait != null)
			{
				Portrait.transform.DOScale(0.97f * Vector3.one, 0.75f).SetEase(Ease.OutExpo).SetId("UILobbyMainUILayer.DOScale.ZoomOut.AnimID");
			}
		}

		private void OnTouchEnded()
		{
			DOTween.Kill("UILobbyMainUILayer.DOScale.ZoomIn.AnimID");
			if (Portrait != null)
			{
				Portrait.transform.DOScale(Vector3.one, 0.75f).SetEase(Ease.OutExpo).SetId("UILobbyMainUILayer.DOScale.ZoomIn.AnimID");
			}
		}

		public void OnClickHeroVoice()
		{
			if (_heroVoices == null)
			{
				PlayHeroVoice(_layerType, VoiceModel.ConditionType.Condtn_7001);
			}
			else if (_heroVoices.VoiceList != null && _heroVoices.VoiceList.Count > _heroVoices.index)
			{
				OnVoicePlayStart(_heroVoices.VoiceList[_heroVoices.index]);
				_heroVoices.index++;
				if (_heroVoices.index >= _heroVoices.VoiceList.Count)
				{
					_heroVoices.index = 0;
				}
			}
		}
	}
}
