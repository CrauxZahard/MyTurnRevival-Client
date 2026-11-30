// Ported: all (from the 2.1 arm64 build). Nothing left PORT?.
// Unity 6: isNetworkError/isHttpError are written as UnityWebRequest.result checks (same meaning).
using System;
using System.Collections;
using System.Collections.Generic;
using Game.UI.UIMgr;
using Tools;
using UnityEngine;
using UnityEngine.Networking;

namespace Game.Manager.Net
{
	public class HttpMgr
	{
		private string FormatErrorCode(string error, long code)
		{
			if (code != 0)
			{
				return string.Format(error + ",ErrorCode:" + code, Array.Empty<object>());
			}
			return LanguageMgr.LanguageUI("system_8");
		}

		public void HttpGet(MonoBehaviour obj, string url, Action<string> callback, Action errorCallback, bool isReconnect = true, bool autoReconnect = false, bool repeatRequest = true)
		{
			int count = 0;
			HttpGet(obj, url, callback, errorCallback, ref count, isReconnect, autoReconnect, repeatRequest);
		}

		public void HttpGet(MonoBehaviour obj, string url, Action<string> callback, bool isReconnect = true, bool autoReconnect = false, bool repeatRequest = true)
		{
			int count = 0;
			HttpGet(obj, url, callback, null, ref count, isReconnect, autoReconnect, repeatRequest);
		}

		private void HttpGet(MonoBehaviour obj, string url, Action<string> callback, Action errorCallback, ref int count, bool isReconnect = true, bool autoReconnect = false, bool repeatRequest = true)
		{
			if (!(obj == null))
			{
				obj.StartCoroutine(GetText(obj, url, callback, errorCallback, isReconnect, autoReconnect, repeatRequest, count));
			}
		}

		private static bool IsError(UnityWebRequest request)
		{
			// isNetworkError || isHttpError
			return request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.DataProcessingError || request.result == UnityWebRequest.Result.ProtocolError;
		}

		private IEnumerator GetText(MonoBehaviour obj, string url, Action<string> callback, Action errorCallback, bool isReconnect, bool autoReconnect, bool repeatRequest, int count)
		{
			// <>c__DisplayClass4_0 captures url, repeatRequest, this, obj, callback, isReconnect
			using (UnityWebRequest request = UnityWebRequest.Get(url))
			{
				request.timeout = 10;
				yield return request.SendWebRequest();
				if (IsError(request))
				{
					string text = FormatErrorCode(request.error, request.responseCode);
					Debug.LogWarning(text);
					if (isReconnect)
					{
						if (autoReconnect && count < Constant.MAX_RECONNECT_COUNT)
						{
							count++;
							Debug.LogWarningFormat("auto HttpGet:[{0}] {1}", count, url);
							// The original calls the public overload: the retry starts again at count 0.
							HttpGet(obj, url, callback, isReconnect, autoReconnect);
						}
						else
						{
							// <>c__DisplayClass4_0.<GetText>b__0
							UITools.ShowAlertBlock(text, delegate
							{
								Debug.LogWarningFormat("HttpGet:{0}", url);
								if (repeatRequest)
								{
									HttpGet(obj, url, callback, isReconnect);
								}
							});
						}
					}
					else
					{
						errorCallback?.Invoke();
					}
				}
				else
				{
					LayerManager.CloseLayerByName(new Intent(LayerType.AlertDialogLayer));
					string text2 = request.downloadHandler.text;
					callback?.Invoke(text2);
				}
			}
		}

		public void HttpPostSimple(string url, string data)
		{
			if (!(GameSceneManager.GMonoBehaviourObj == null))
			{
				Debug.LogWarning(url + ", " + data);
				GameSceneManager.GMonoBehaviourObj.StartCoroutine(HttpPostSimpleCo(url, data));
			}
		}

		private IEnumerator HttpPostSimpleCo(string url, string data)
		{
			Dictionary<string, string> formFields = new Dictionary<string, string>();
			formFields.Add("data", data);
			using (UnityWebRequest request = UnityWebRequest.Post(url, formFields))
			{
				request.timeout = 10;
				yield return request.SendWebRequest();
			}
		}

		public void HttpPost(MonoBehaviour obj, string url, string data, Action<string> callback, Action errorCallback, bool needReconnect = true, bool autoReconnect = false, bool repeatRequest = true)
		{
			int count = 0;
			HttpPost(obj, url, data, callback, errorCallback, ref count, needReconnect, autoReconnect, repeatRequest);
		}

		public void HttpPost(MonoBehaviour obj, string url, string data, Action<string> callback, bool needReconnect = true, bool autoReconnect = false, bool repeatRequest = true)
		{
			int count = 0;
			HttpPost(obj, url, data, callback, null, ref count, needReconnect, autoReconnect, repeatRequest);
		}

		private void HttpPost(MonoBehaviour obj, string url, string data, Action<string> callback, Action errorCallback, ref int count, bool needReconnect = true, bool autoReconnect = false, bool repeatRequest = true)
		{
			if (!(obj == null))
			{
				obj.StartCoroutine(PostText(obj, url, data, callback, errorCallback, needReconnect, autoReconnect, repeatRequest, count));
			}
		}

		private IEnumerator PostText(MonoBehaviour obj, string url, string data, Action<string> callback, Action errorCallback, bool needReconnect, bool autoReconnect, bool repeatRequest, int count)
		{
			// <>c__DisplayClass10_0 captures url, repeatRequest, this, obj, data, callback, needReconnect
			Dictionary<string, string> formFields = new Dictionary<string, string>();
			formFields.Add("data", data);
			using (UnityWebRequest request = UnityWebRequest.Post(url, formFields))
			{
				request.timeout = 10;
				yield return request.SendWebRequest();
				if (IsError(request))
				{
					string text = FormatErrorCode(request.error, request.responseCode);
					Debug.LogWarning(text);
					if (needReconnect)
					{
						if (autoReconnect && count < Constant.MAX_RECONNECT_COUNT)
						{
							count++;
							Debug.LogWarningFormat("auto ReHttpPost:[{0}]{1}", count, url);
							HttpPost(obj, url, data, callback, errorCallback, ref count, needReconnect, autoReconnect, true);
						}
						else
						{
							AssetBundleManager.Instance.LoadAssetBundle("assets/hotres/ui/ui_common.bundle");
							// <>c__DisplayClass10_0.<PostText>b__0
							UITools.ShowAlertBlock(text, delegate
							{
								Debug.LogWarningFormat("ReHttpPost:{0}", url);
								if (repeatRequest)
								{
									HttpPost(obj, url, data, callback, needReconnect);
								}
							});
							errorCallback?.Invoke();
						}
					}
					else
					{
						errorCallback?.Invoke();
					}
				}
				else
				{
					LayerManager.CloseLayerByName(new Intent(LayerType.AlertDialogLayer));
					string text2 = request.downloadHandler.text;
					callback?.Invoke(text2);
				}
			}
		}
	}
}
