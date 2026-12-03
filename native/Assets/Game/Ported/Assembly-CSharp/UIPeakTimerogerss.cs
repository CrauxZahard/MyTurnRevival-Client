// Ported from the 2.1 arm64 build (UIPeakTimerogerss). All methods ported, incl. the coroutine <RunTimer>d__21 and
// the lambdas <RefreshUI>b__22_0/1 (fontSize getter/setter) and <>c.<RefreshUI>b__22_2 (empty OnComplete).
// The tween time 0.3f (SCALE_TIME) is read from the .so. Revival: FmodComponent is a no-op (calls kept).
using System.Collections;
using DG.Tweening;
using Game;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIPeakTimerogerss : MonoBehaviour
{
	private const int COUNT_DOWN_SECONDS = 5;

	private const int DEFAULT_FONT_SIZE = 24;

	private const int MAX_FONT_SIZE = 56;

	private const int FONT_SIZE_TO = 30;

	private const float SCALE_TIME = 0.3f;

	public Image ImgProgress;

	public Color DefaultColor;

	public Color CustomColor;

	public Text TextTime;

	public GameObject CountDownEffect;

	private TimeTools _TimeTools;

	private int _endTime;

	private int _totalTime;

	private Coroutine _timerCo;

	private Tweener _countDownTweener;

	private Tweener _fillProgressTweener;

	private string _curPlayAudio = "";

	private int _curPlayAudioID;

	private void Awake()
	{
		_TimeTools = Singleton<TimeTools>.Ref();
		CountDownEffect.SetActive(false);
	}

	private void OnDestroy()
	{
		Stop();
	}

	public void Init(int totalTime, int endTime, bool isMy)
	{
		_totalTime = totalTime;
		_endTime = endTime;
		ImgProgress.fillAmount = 1f;
		ImgProgress.color = (isMy ? DefaultColor : CustomColor);
		Run();
	}

	private void Run()
	{
		Stop();
		RefreshUI(_totalTime);
		DoFillProgress(_endTime - (int)_TimeTools.GetServerTime());
		_timerCo = StartCoroutine(RunTimer(_endTime));
	}

	public void Stop()
	{
		CountDownEffect.SetActive(false);
		if (_countDownTweener != null)
		{
			_countDownTweener.Kill();
			_countDownTweener = null;
		}
		if (_fillProgressTweener != null)
		{
			_fillProgressTweener.Kill();
			_fillProgressTweener = null;
		}
		if (_timerCo != null)
		{
			StopCoroutine(_timerCo);
			_timerCo = null;
		}
		StopTimerAudio();
	}

	private IEnumerator RunTimer(int endTime)
	{
		while (true)
		{
			int num = endTime - (int)_TimeTools.GetServerTime();
			if (num < 0)
			{
				break;
			}
			RefreshUI(num);
			yield return Constant.WaitSec1;
		}
		yield return null;
	}

	private void RefreshUI(int time)
	{
		if (_totalTime < time)
		{
			time = _totalTime;
		}
		if (time > 5)
		{
			TextTime.fontSize = 24;
			TextTime.text = time + LanguageMgr.LanguageUI("ui_lobby_peak_count_down_unit");
		}
		else
		{
			CountDownEffect.SetActive(false);
			TextTime.fontSize = 56;
			_countDownTweener = DOTween.To(() => TextTime.fontSize, delegate(int x)
			{
				TextTime.fontSize = x;
			}, 30, 0.3f).OnComplete(delegate
			{
			});
			if (time >= 1 && time <= 5)
			{
				CountDownEffect.SetActive(true);
			}
			TextTime.text = time.ToString();
		}
		PlayTimerAudio(time);
	}

	private void DoFillProgress(float leftTime)
	{
		if (leftTime > 0f)
		{
			ImgProgress.fillAmount = leftTime / (float)_totalTime;
			_fillProgressTweener = ImgProgress.DOFillAmount(0f, Mathf.Min(leftTime, _totalTime)).SetEase(Ease.Linear).SetDelay(Mathf.Max(0f, leftTime - (float)_totalTime));
		}
	}

	private void PlayTimerAudio(int sec)
	{
		if (sec <= 0)
		{
			FmodComponent.Instance.PlayAudioByKey(UIPlaySound.CommonSoundType.CountDown3.ToString());
		}
		else if (sec > 5)
		{
			StopTimerAudio();
		}
		else if (!_curPlayAudio.Equals(UIPlaySound.CommonSoundType.CountDown2.ToString()))
		{
			_curPlayAudio = UIPlaySound.CommonSoundType.CountDown2.ToString();
			_curPlayAudioID = FmodComponent.Instance.PlayAudioByKey(_curPlayAudio);
		}
	}

	private void StopTimerAudio()
	{
		_curPlayAudio = "";
		FmodComponent.Instance.StopAudio(_curPlayAudioID);
	}
}
