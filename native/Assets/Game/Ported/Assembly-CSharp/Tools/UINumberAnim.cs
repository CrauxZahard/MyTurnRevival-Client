// Ported from the 2.1 arm64 IL2CPP code (Tools.UINumberAnim incl. <Run>d__2 / <Run>d__4). All ported.
using System.Collections;
using Game;
using Game.Controller;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public class UINumberAnim : MonoBehaviour
	{
		private Coroutine _co;

		public void Do(Text UIText, float duration, int toNum, bool needSign = false, float delay = 0f)
		{
			if (!gameObject.activeSelf || !gameObject.activeInHierarchy)
			{
				return;
			}
			if (UIText.gameObject.activeSelf)
			{
				int num = int.Parse(UIText.text);
				if (duration == 0f)
				{
					duration = 0.05f;
				}
				int fps = Singleton<SettingsController>.Ref().GetFps();
				if (_co != null)
				{
					StopCoroutine(_co);
				}
				if (gameObject.activeSelf)
				{
					_co = StartCoroutine(Run(UIText, num, toNum, (float)(toNum - num) / (duration * (float)fps), needSign, delay));
				}
			}
			else
			{
				UIText.text = FormatNum(toNum, needSign);
			}
		}

		private IEnumerator Run(Text UIText, int fromNum, int toNum, double step, bool needSign = false, float delay = 0f)
		{
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}
			double count = fromNum;
			while (true)
			{
				count += step;
				yield return Constant.WaitForEndOfFrame;
				count = Clamp(count, toNum, step);
				UIText.text = FormatNum((int)count, needSign, count > 0.0);
				if (count == (double)toNum)
				{
					break;
				}
			}
			yield return null;
		}

		public void Do(TextMeshProUGUI UIText, float duration, int toNum, bool needSign = false, float delay = 0f)
		{
			if (!gameObject.activeSelf || !gameObject.activeInHierarchy)
			{
				return;
			}
			if (UIText.gameObject.activeSelf)
			{
				int num = int.Parse(UIText.text);
				if (duration == 0f)
				{
					duration = 0.05f;
				}
				int fps = Singleton<SettingsController>.Ref().GetFps();
				if (_co != null)
				{
					StopCoroutine(_co);
				}
				if (gameObject.activeSelf)
				{
					_co = StartCoroutine(Run(UIText, num, toNum, (float)(toNum - num) / (duration * (float)fps), needSign, delay));
				}
			}
			else
			{
				UIText.text = FormatNum(toNum, needSign);
			}
		}

		private IEnumerator Run(TextMeshProUGUI UIText, int fromNum, int toNum, double step, bool needSign = false, float delay = 0f)
		{
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}
			double count = fromNum;
			while (true)
			{
				count += step;
				yield return Constant.WaitForEndOfFrame;
				count = Clamp(count, toNum, step);
				UIText.text = FormatNum((int)count, needSign, count > 0.0);
				if (count == (double)toNum)
				{
					break;
				}
			}
			yield return null;
		}

		// Helpers for code the original inlines in each Do / MoveNext.
		private static double Clamp(double count, int toNum, double step)
		{
			if (step > 0.0 && count >= (double)toNum)
			{
				count = toNum;
			}
			if (step < 0.0 && count <= (double)toNum)
			{
				count = toNum;
			}
			return count;
		}

		private static string FormatNum(int num, bool needSign)
		{
			return FormatNum(num, needSign, num > 0);
		}

		private static string FormatNum(int num, bool needSign, bool positive)
		{
			if (!needSign)
			{
				return num.ToString();
			}
			if (positive)
			{
				return string.Format("+{0}", num);
			}
			return string.Format("{0}", num);
		}
	}
}
