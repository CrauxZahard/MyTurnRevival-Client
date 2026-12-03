// Ported from the 2.1 arm64 build (Game.UI.Logic.MaintainDialogLayer, incl. <DownSprite>d__8). All methods ported.
// Unity 6: UnityWebRequest.isNetworkError / isHttpError became result checks.
using System;
using System.Collections;
using Game.UI.UIMgr;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class MaintainDialogLayer : BaseDialogLayer
	{
		public Text TextTitle;

		public Text TextMsg;

		public Image Img;

		private string _url;

		private Action _callback;

		public override void OnEnter(Intent intent)
		{
			base.OnEnter(intent);
			Bundle extras = intent.GetExtras();
			TextTitle.text = extras.GetString("title");
			TextMsg.text = extras.GetString("msg");
			_url = extras.GetString("url");
			_callback = extras.GetObject("callback") as Action;
			StartCoroutine(DownSprite(extras.GetString("img")));
		}

		public void OnClickClose()
		{
			if (_callback != null)
			{
				_callback();
			}
			LayerManager.CloseLayerJustName(new Intent(LayerType.MaintainDialogLayer), true);
		}

		public void OnClickGotoWeb()
		{
			if (!string.IsNullOrEmpty(_url))
			{
				Debug.Log("OpenURL :" + _url);
				Application.OpenURL(_url);
			}
		}

		private IEnumerator DownSprite(string url)
		{
			using (UnityWebRequest webRequest = new UnityWebRequest(url))
			{
				DownloadHandlerTexture downloadHandler = new DownloadHandlerTexture(true);
				webRequest.downloadHandler = downloadHandler;
				yield return webRequest.SendWebRequest();
				// Unity 6: isNetworkError (ConnectionError or DataProcessingError) / isHttpError (ProtocolError) became result checks.
				if (webRequest.result != UnityWebRequest.Result.ConnectionError && webRequest.result != UnityWebRequest.Result.DataProcessingError && webRequest.result != UnityWebRequest.Result.ProtocolError)
				{
					Texture2D texture = new Texture2D(512, 512);
					texture = downloadHandler.texture;
					Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
					Img.sprite = sprite;
				}
			}
		}
	}
}
