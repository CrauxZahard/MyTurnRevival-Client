// Ported from the 2.1 arm64 build (Game.Controller.ResourceAnimController incl. <>c and <>c__DisplayClass30/32/33/34/35/36).
// All methods ported. Sounds go through FmodComponent as in 2.1 (a no-op in the revival, see FmodComponent).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using DG.Tweening;
using Game.Config;
using Game.Manager;
using Game.UI.UIMgr;
using Protocol;
using TMPro;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Controller
{
	public class ResourceAnimController
	{
		[StructLayout(LayoutKind.Sequential, Size = 20)]
		public struct ResourceEvent
		{
			public int eventID;

			public float x;

			public float y;

			public float z;

			public bool isUsePos;
		}

		private static float[] mSinValue;

		private static float[] mCosValue;

		private Vector3 _startPos;

		private Vector3 _endPos;

		private float _bornDelayTotalTime = 0.32f;

		private float _bornTime = 0.8f;

		private float _flyTime = 0.72f;

		private float _fadeOutTime = 0.55f;

		private float _fadeOutValue = 0.3f;

		private float _minScaleValue;

		private Ease _minScaleEase = Ease.InOutCubic;

		private float _maxDiffusionRadius = 1.25f;

		private int _randomSeed = 2048;

		private float _textMoveY = 1f;

		private Queue<ResourceEvent> _events = new Queue<ResourceEvent>();

		private const string resIconParentPrefab = "UI_Lobby_Basic_ResIconParent_Prefab";

		private const string resIconPrefab = "UI_Lobby_Basic_ResIcon_Prefab";

		private const string resTextPrefab = "UI_Lobby_Basic_ResText_Prefab";

		public const string ResourceAppearanceEvent = "ResourceAnimController.ResourceAppearanceEvent";

		private List<RecycleAsset> RecycleAssetParents = new List<RecycleAsset>();

		public ResourceAnimController()
		{
			mSinValue = new float[360];
			mCosValue = new float[360];
			for (int i = 0; i < 360; i++)
			{
				float f = (float)i * Mathf.Deg2Rad;
				mSinValue[(int)(float)i] = Mathf.Sin(f);
				mCosValue[(int)(float)i] = Mathf.Cos(f);
			}
		}

		public ResourceEvent CreateResourceEvent(int eventID, float x, float y, float z)
		{
			ResourceEvent result = default(ResourceEvent);
			result.eventID = eventID;
			result.x = x;
			result.y = y;
			result.z = z;
			result.isUsePos = true;
			return result;
		}

		public ResourceEvent CreateResourceEvent(int eventID, Vector3 pos)
		{
			ResourceEvent result = default(ResourceEvent);
			result.eventID = eventID;
			result.x = pos.x;
			result.y = pos.y;
			result.z = pos.z;
			result.isUsePos = true;
			return result;
		}

		public ResourceEvent CreateResourceEvent(int eventID, string tag)
		{
			Vector3 vector = Vector3.zero;
			if (!string.IsNullOrEmpty(tag))
			{
				GameObject gameObject = GameObject.FindWithTag(tag);
				if (gameObject != null)
				{
					vector = gameObject.transform.position;
				}
			}
			ResourceEvent result = default(ResourceEvent);
			result.eventID = eventID;
			result.x = vector.x;
			result.y = vector.y;
			result.z = vector.z;
			result.isUsePos = true;
			return result;
		}

		public void AddEvent(ResourceEvent resourceEvent, bool clear = true)
		{
			if (clear)
			{
				Clear();
			}
			_events.Enqueue(resourceEvent);
			Debug.LogWarning(string.Format("AddEventID:{0}, pos:{1},{2} , clear:{3}", resourceEvent.eventID, resourceEvent.x, resourceEvent.y, clear));
			CheckIsEvent(resourceEvent.eventID);
		}

		public void AddEventID(int eventID, bool clear = true)
		{
			if (clear)
			{
				Clear();
			}
			_events.Enqueue(new ResourceEvent
			{
				eventID = eventID
			});
			Debug.LogWarning(string.Format("AddEventID:{0}, clear:{1}", eventID, clear));
			CheckIsEvent(eventID);
		}

		private void CheckIsEvent(int eventID)
		{
			if (new int[3] { 21, 22, 23 }.ToList().Contains(eventID))
			{
				UITools.DispatchMessage("PlayerController.ShowPlayerAppearance", Array.Empty<object>());
			}
		}

		public void Clear()
		{
			_events.Clear();
			DOTween.Kill("resourceAnim");
			RecycleAssetParents.ForEach(delegate(RecycleAsset e)
			{
				e.DoRecycle();
			});
			RecycleAssetParents.Clear();
			UITools.DispatchMessage("PlayerController.RefreshPlayerInfo", Array.Empty<object>());
			UITools.DispatchMessage("MainUIController.RefreshWarOrderEvent", Array.Empty<object>());
			UITools.DispatchMessage("MainUIController.RefreshNormalLobbyDataEvent", Array.Empty<object>());
		}

		public void Play(CAwardMsg award, Action callback = null)
		{
			if (award != null)
			{
				int itemid = award.RealAward.Bagitem.Itemid;
				int itemnum = award.RealAward.Bagitem.Itemnum;
				int addedNum = (award.OriginAward != null && award.OriginAward.Bagitem != null) ? award.OriginAward.Bagitem.Itemnum : 0;
				Play(itemnum, addedNum, callback);
			}
		}

		public void Play(int num, int addedNum, Action callback = null)
		{
			BaseLayer parentLayer = null;
			RecycleAsset parent = null;
			Cfg_ResourceAnimation_JsonData cfg = null;
			ResourceEvent resourceEvent = default(ResourceEvent);
			if (_events.Count == 0)
			{
				Debug.LogWarning("no eventID to play");
				return;
			}
			resourceEvent = _events.Dequeue();
			int eventID = resourceEvent.eventID;
			cfg = Cfg_ResourceAnimation_JsonReader.GetResourceAnimConfig(eventID);
			if (cfg == null)
			{
				Debug.LogWarning(string.Format("eventID:{0} not found", eventID));
				return;
			}
			Debug.LogWarning(string.Format("resource play eventID:{0} ,num:{1}, addedNum:{2}", eventID, num, addedNum));
			addedNum = Mathf.Abs(addedNum);
			parentLayer = LayerManager.GetLayer<BaseLayer>(LayerManager.GetCurLayerIntent().LayerType);
			Transform parent2 = parentLayer.transform.parent;
			parent = CreateResPrefab(parent2, LoadConfigMgr.GetResourceCode(resIconParentPrefab));
			Canvas component = parent.GetComponent<Canvas>();
			component.sortingOrder = parentLayer.GetUIRootCanvas().sortingOrder + 9;
			if (cfg.delay == 0f)
			{
				PlayRun(parentLayer, parent, num, addedNum, cfg, resourceEvent, callback);
				return;
			}
			RecycleAssetParents.Add(parent);
			DOTween.Sequence().SetId("resourceAnim").SetDelay(cfg.delay).OnComplete(delegate
			{
				PlayRun(parentLayer, parent, num, addedNum, cfg, resourceEvent, callback);
			});
		}

		private void RecycleGameObject(RecycleAsset go)
		{
			if (go != null)
			{
				go.DoRecycle();
			}
		}

		private void PlayRun(BaseLayer parentLayer, RecycleAsset parent, int num, int addedNum, Cfg_ResourceAnimation_JsonData cfg, ResourceEvent resourceEvent, Action callback = null)
		{
			float totalImgScaleTime = 0f;
			float animTime = 0f;
			int resIconNum;
			Action<int, Image, RecycleAsset> playCallBack = null;
			CanvasGroup component = parent.GetComponent<CanvasGroup>();
			component.alpha = 1f;
			InitPos(cfg.startPosTag, cfg.endPosTag, resourceEvent);
			int num2 = Mathf.CeilToInt(cfg.scale * (float)addedNum);
			resIconNum = Mathf.Clamp(cfg.extra + num2, 0, cfg.upperLimit);
			float bornDelayTime = _bornDelayTotalTime / (float)resIconNum;
			float delay = 0f;
			for (int i = 0; i < resIconNum; i++)
			{
				if (playCallBack == null)
				{
					playCallBack = delegate(int index, Image img, RecycleAsset go)
					{
						if (Time.time - totalImgScaleTime > cfg.scaleInterval)
						{
							Debug.Log(string.Format("index:{0}, {1}", index, Time.time - totalImgScaleTime));
							DOTween.Sequence().SetEase(_minScaleEase).Insert(0f, img.transform.DOScale(_minScaleValue, _fadeOutTime)).Insert(0f, img.DOFade(_fadeOutValue, _fadeOutTime))
								.OnComplete(delegate
								{
									RecycleGameObject(go);
									if (index == resIconNum - 1)
									{
										if (parent != null)
										{
											RecycleAssetParents.Remove(parent);
										}
										RecycleGameObject(parent);
									}
								});
							totalImgScaleTime = Time.time;
						}
						else
						{
							RecycleGameObject(go);
							if (index == resIconNum - 1)
							{
								if (parent != null)
								{
									RecycleAssetParents.Remove(parent);
								}
								RecycleGameObject(parent);
							}
						}
					};
				}
				// totalNum is not read by CreateResIconAnim in 2.1.
				CreateResIconAnim(parentLayer, parent, component, cfg, bornDelayTime, resIconNum, i, out animTime, playCallBack);
				if (i == 0)
				{
					delay = _bornTime + _flyTime;
				}
			}
			float playTime = Mathf.Clamp(cfg.soundMinTime + cfg.soundAccumulationTime * (float)addedNum, cfg.soundMinTime, cfg.soundMaxTime);
			CreateResTextAnim(parent.transform, 0f, addedNum, cfg.color, cfg.backLightColor);
			DispatchMessage(delay, playTime, num, cfg, callback);
		}

		private void DispatchMessage(float delay, float playTime, int num, Cfg_ResourceAnimation_JsonData cfg, Action callback = null)
		{
			DOTween.Sequence().SetDelay(delay).OnComplete(delegate
			{
				PlayAudio(playTime, cfg);
				UITools.DispatchMessage(cfg.refreshEvent, playTime, num);
				if (callback != null)
				{
					callback();
				}
			});
			DOTween.Kill("RefreshPlayerInfoAnim");
			DOTween.Sequence().SetId("RefreshPlayerInfoAnim").SetDelay(playTime + delay + 0.5f).OnComplete(delegate
			{
				UITools.DispatchMessage("PlayerController.RefreshPlayerInfo", Array.Empty<object>());
			});
		}

		private void PlayAudio(float totalTime, Cfg_ResourceAnimation_JsonData cfg)
		{
			FmodComponent.Instance.PlayLoopAudio(cfg.soundEffect, totalTime - cfg.soundSingleTime, delegate
			{
				FmodComponent.Instance.PlayAudio(cfg.endSoundEffect);
			});
		}

		private void CreateResIconAnim(BaseLayer parentLayer, RecycleAsset parent, CanvasGroup canvasGroup, Cfg_ResourceAnimation_JsonData cfg, float bornDelayTime, int totalNum, int index, out float animTime, Action<int, Image, RecycleAsset> playCallBack)
		{
			string icon = cfg.icon;
			animTime = 0f;
			RecycleAsset go = CreateResPrefab(parent.transform, LoadConfigMgr.GetResourceCode(resIconPrefab));
			go.gameObject.SetActive(false);
			go.transform.SetAsFirstSibling();
			UnityEngine.Random.State state = UnityEngine.Random.state;
			UnityEngine.Random.InitState(index + _randomSeed);
			float num = ((index < 31) ? 0.02f : 0.008f) * (float)index;
			int angle = UnityEngine.Random.Range(0, 360);
			float maxDiffusionRadius = _maxDiffusionRadius;
			UnityEngine.Random.state = state;
			Image img = go.GetComponent<Image>();
			img.transform.localScale = Vector3.zero;
			img.sprite = AssetBundleManager.Instance.LoadAsset<Sprite>(icon);
			float num2 = num + maxDiffusionRadius;
			img.DOFade(0f, 0f);
			float num3 = (float)index * bornDelayTime;
			float speed = UnityEngine.Random.Range(num2 * 0.5f, num2);
			Vector3 speedWithAngle = GetSpeedWithAngle(angle, speed);
			Sequence sequence = DOTween.Sequence();
			sequence.OnUpdate(delegate
			{
				if (parentLayer == null && canvasGroup.alpha == 1f)
				{
					canvasGroup.alpha = 0f;
				}
			});
			sequence.InsertCallback(num3, delegate
			{
				if (index == 0)
				{
					FmodComponent.Instance.PlayAudio(cfg.startSoundEffect);
				}
				go.gameObject.SetActive(true);
			});
			sequence.Insert(num3, img.transform.DOScale(1f, _bornTime * 0.5f));
			sequence.Insert(num3, img.DOFade(1f, _bornTime * 0.5f));
			sequence.Insert(num3, go.transform.DOMove(_startPos + speedWithAngle, _bornTime));
			sequence.Insert(num3 + _bornTime, go.transform.DOMove(_endPos, _flyTime).SetEase(Ease.InOutQuad));
			sequence.InsertCallback(num3 + _bornTime + _flyTime, delegate
			{
				if (playCallBack != null)
				{
					playCallBack(index, img, go);
				}
			});
			animTime = (float)index * bornDelayTime;
		}

		private void CreateResTextAnim(Transform parent, float delayTime, int num, string color, string colorBg)
		{
			Color color2 = default(Color);
			Color color3 = default(Color);
			RecycleAsset go = CreateResPrefab(parent, LoadConfigMgr.GetResourceCode(resTextPrefab));
			go.gameObject.SetActive(false);
			go.transform.SetAsLastSibling();
			ColorUtility.TryParseHtmlString("#" + color, out color2);
			ColorUtility.TryParseHtmlString("#" + colorBg, out color3);
			Image componentInChildren = go.GetComponentInChildren<Image>();
			if (componentInChildren != null)
			{
				componentInChildren.color = color3;
			}
			TextMeshProUGUI componentInChildren2 = go.GetComponentInChildren<TextMeshProUGUI>();
			componentInChildren2.text = string.Format("+{0}", num);
			componentInChildren2.color = color2;
			componentInChildren2.DOFade(0f, 0f);
			DOTween.Sequence().SetEase(Ease.InExpo).SetDelay(delayTime)
				.AppendCallback(delegate
				{
					go.gameObject.SetActive(true);
				})
				.Append(componentInChildren2.DOFade(1f, 0f))
				.Append(go.transform.DOMoveY(_startPos.y + _textMoveY, 0.75f))
				.Append(go.transform.DOMoveY(_startPos.y + _textMoveY + 0.05f, 0.5f))
				.Append(componentInChildren2.DOFade(0f, 0.5f))
				.OnComplete(delegate
				{
					go.DoRecycle();
				});
		}

		private RecycleAsset CreateResPrefab(Transform parent, string prefabPath)
		{
			RecycleAsset recycleAsset = AssetBundleManager.Instance.LoadPrefab<RecycleAsset>(prefabPath);
			recycleAsset.transform.SetParent(parent, false);
			recycleAsset.transform.position = _startPos;
			recycleAsset.transform.localScale = Vector3.one;
			return recycleAsset;
		}

		private void InitPos(string startPosTag, string endPosTag, ResourceEvent resourceEvent)
		{
			if (resourceEvent.isUsePos)
			{
				_startPos = new Vector3(resourceEvent.x, resourceEvent.y, resourceEvent.z);
			}
			else if (!string.IsNullOrEmpty(startPosTag))
			{
				GameObject gameObject = GameObject.FindWithTag(startPosTag);
				if (gameObject != null)
				{
					_startPos = gameObject.transform.position;
				}
			}
			if (!string.IsNullOrEmpty(endPosTag))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(endPosTag);
				if (array != null && array.Length != 0)
				{
					_endPos = array[array.Length - 1].transform.position;
				}
			}
		}

		private float FastSin(int angle)
		{
			int num = angle % 360;
			if (num >= 0)
			{
				return mSinValue[num];
			}
			return -mSinValue[-num];
		}

		private float FastCos(int angle)
		{
			int num = angle % 360;
			return mCosValue[(num < 0) ? (-num) : num];
		}

		private Vector3 GetSpeedWithAngle(int angle, float speed)
		{
			return new Vector3(FastCos(angle) * speed, FastSin(angle) * speed, 0f);
		}
	}
}
