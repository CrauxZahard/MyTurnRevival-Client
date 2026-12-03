// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMainNoticeItem). All methods ported, incl. the iterator <DownSprite>d__15.
// DownSprite: isNetworkError/isHttpError -> UnityWebRequest.result (Unity 6), same behaviour.
using System.Collections;
using Game.Controller;
using Game.Model;
using SuperScrollView;
using Tools;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class UIMainNoticeItem : MonoBehaviour
	{
		public GameObject BtnOn;

		public Button BtnOff;

		public Image Img;

		public Text TextTitleOn;

		public Text TextTitleOff;

		public Text TextContent;

		public LoopListView ScrollView;

		private NoticeModel.Notice _notice;

		private void Start()
		{
		}

		public void Init(NoticeModel.Notice notice)
		{
			if (notice != null)
			{
				_notice = notice;
				RefreshButtonStatus();
				ShowContentUI();
			}
		}

		public void OnClickNotice()
		{
			Singleton<NoticeController>.Ref().RefreshNoticesStatus(_notice.id);
			ScrollView.RefreshAllShownItem();
			ShowContentUI();
		}

		public void ShowContentUI()
		{
			if (_notice.status != NoticeModel.NoticeStatus.Off)
			{
				GetImageByUrl();
				ShowTextUI();
				RefreshButtonStatus();
			}
		}

		private void RefreshButtonStatus()
		{
			NoticeModel.NoticeStatus status = _notice.status;
			BtnOn.SetActive(status == NoticeModel.NoticeStatus.On);
			BtnOff.gameObject.SetActive(status != NoticeModel.NoticeStatus.On);
			TextTitleOn.text = _notice.title;
			TextTitleOff.text = _notice.title;
		}

		private void ShowTextUI()
		{
			TextContent.text = _notice.content;
		}

		private void GetImageByUrl()
		{
			bool flag = string.IsNullOrEmpty(_notice.image);
			GameObject imgObject = Img.gameObject;
			if (flag)
			{
				imgObject.SetActive(false);
				return;
			}
			imgObject.SetActive(true);
			StartCoroutine(DownSprite(_notice.image));
		}

		private IEnumerator DownSprite(string url)
		{
			using (UnityWebRequest webRequest = new UnityWebRequest(url))
			{
				DownloadHandlerTexture texDl = new DownloadHandlerTexture(true);
				webRequest.downloadHandler = texDl;
				yield return webRequest.SendWebRequest();
				if (webRequest.result != UnityWebRequest.Result.ConnectionError && webRequest.result != UnityWebRequest.Result.ProtocolError)
				{
					Texture2D texture2D = new Texture2D(1024, 256);
					texture2D = texDl.texture;
					Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f));
					Img.sprite = sprite;
				}
			}
		}
	}
}
