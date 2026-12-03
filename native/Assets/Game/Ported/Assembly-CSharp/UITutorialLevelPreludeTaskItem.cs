// Ported from the 2.1 arm64 build (UITutorialLevelPreludeTaskItem). All methods ported, incl. the .ctor (TaskID = 1,
// ROTATE_TO_EULER_ANGLES from <PrivateImplementationDetails>.4D132692... in global-metadata: 34, 53, 90, 127, 146), the
// lambdas <ActivateCurTask>b__16_0..5 and the [Header] string read from the .so. Revival: none needed.
using System;
using DG.Tweening;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class UITutorialLevelPreludeTaskItem : MonoBehaviour
{
	public Transform InitImg;

	public Image TaskImg;

	public Material GrayMaterial;

	public GameObject CompleteMark;

	public GameObject HighlightEffectObj;

	[Header("Color Fade")]
	public Button StartButton;

	public Text StartButtonTxt;

	private Action _onButtonClicked;

	public int TaskID = 1;

	private readonly float[] ROTATE_TO_EULER_ANGLES = new float[5] { 34f, 53f, 90f, 127f, 146f };

	private const float INIT_EULER_ANGLES_TASK_IMG = -127f;

	private const float ROTATE_ANIM_TIME = 0.25f;

	private const float ALPHA_FADE_TIME = 0.4f;

	private void Awake()
	{
		InitImg.gameObject.SetActive(false);
		HighlightEffectObj.SetActive(false);
		StartButton.gameObject.SetActive(false);
	}

	public void Init(string imagePath, Action onButtonClicked)
	{
		_onButtonClicked = onButtonClicked;
		if (!string.IsNullOrEmpty(imagePath))
		{
			TaskImg.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(imagePath);
		}
	}

	public void InactivateTask(bool complete, bool mark = true)
	{
		if (TaskImg != null)
		{
			TaskImg.gameObject.SetActive(complete);
			TaskImg.material = complete ? GrayMaterial : null;
			TaskImg.color = complete ? Color.blue : Color.white;
		}
		if (CompleteMark != null && mark)
		{
			CompleteMark.SetActive(complete);
		}
	}

	public void ActivateCurTask()
	{
		AudioMgr.PlayEffect(UIPlaySound.CommonSoundType.NewerLevelUnlock.ToString(), null, false, true);
		InitImg.DOLocalRotate(new Vector3(0f, ROTATE_TO_EULER_ANGLES[TaskID - 1], 0f), 0.25f).OnComplete(delegate
		{
			InitImg.gameObject.SetActive(false);
			TaskImg.transform.localEulerAngles = new Vector3(0f, 0f - ROTATE_TO_EULER_ANGLES[ROTATE_TO_EULER_ANGLES.Length - TaskID], 0f);
			TaskImg.gameObject.SetActive(true);
			TaskImg.transform.DOLocalRotate(Vector3.zero, 0.25f).OnComplete(delegate
			{
				HighlightEffectObj.SetActive(true);
				Color color = StartButton.image.color;
				StartButton.image.color = new Color(color.r, color.g, color.b, 0f);
				StartButton.gameObject.SetActive(true);
				DOTween.ToAlpha(() => StartButton.image.color, delegate(Color c)
				{
					StartButton.image.color = c;
				}, 1f, 0.4f);
				Color color2 = StartButtonTxt.color;
				StartButtonTxt.color = new Color(color2.r, color2.g, color2.b, 0f);
				DOTween.ToAlpha(() => StartButtonTxt.color, delegate(Color c)
				{
					StartButtonTxt.color = c;
				}, 1f, 0.4f);
			});
		});
	}

	public void OnStartButtonClicked()
	{
		if (_onButtonClicked != null)
		{
			_onButtonClicked();
		}
	}
}
