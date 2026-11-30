// Ported: all (incl. <>c__DisplayClass60_0 -> lambdas, .cctor). Nothing left PORT?.
using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Manager;
using Game.Model;
using Game.UI.Logic;
using Game.UI.UIMgr;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;

namespace Tools
{
	public static class UITools
	{
		private static Material grayMaterial;

		private static Material defaultMaterial;

		private static Color GrayColor = new Color(0.552941f, 0.552941f, 0.552941f, 1f);

		public static Transform SeekName(Transform parent, string childName)
		{
			Transform transform = parent.Find(childName);
			if (transform == null)
			{
				foreach (Transform item in parent)
				{
					transform = SeekName(item, childName);
					if (transform != null)
					{
						return transform;
					}
				}
			}
			return transform;
		}

		public static T SeekComponet<T>(Transform parent, string childName) where T : Component
		{
			Transform transform = SeekName(parent, childName);
			if (transform != null)
			{
				return transform.GetComponent<T>();
			}
			return null;
		}

		public static T AddChildCompnent<T>(GameObject goParent, string childName) where T : Component
		{
			Transform transform = SeekComponet<Transform>(goParent.transform, childName);
			if (transform != null)
			{
				T[] components = transform.GetComponents<T>();
				for (int i = 0; i < components.Length; i++)
				{
					if (components[i] != null)
					{
						UnityEngine.Object.Destroy(components[i]);
					}
				}
				return transform.gameObject.AddComponent<T>();
			}
			return null;
		}

		public static void AddChildToParent(Transform parents, Transform child)
		{
			child.SetParent(parents, false);
			child.localPosition = Vector3.zero;
			child.localScale = Vector3.one;
			child.localEulerAngles = Vector3.zero;
		}

		public static void DispatchMessage(string msgType, params object[] param)
		{
			MessageCenter.DispatchMessage(msgType, param);
		}

		public static void ClearALLMsgListener()
		{
			MessageCenter.ClearALLMsgListener();
		}

		public static MessageCenter.MessageDelegate ReceiveMessage(string msgType, MessageCenter.MessageDelegate handler)
		{
			return MessageCenter.AddMsgListener(msgType, handler);
		}

		public static void RemoveMessage(string msgType, MessageCenter.MessageDelegate handler)
		{
			MessageCenter.RemoveMsgListener(msgType, handler);
		}

		public static void RemoveMessage(string msgType)
		{
			MessageCenter.RemoveMsgListener(msgType);
		}

		public static void UnRegisterClickListener(GameObject btn, PointerClickListener.VoidDelegate handler)
		{
			if (btn != null)
			{
				PointerClickListener pointerClickListener = PointerClickListener.Get(btn);
				if (pointerClickListener.onClick != null)
				{
					pointerClickListener.onClick -= handler;
				}
			}
		}

		public static void UnRegisterClickListener(GameObject btn, PointerClickListener.VoidDelegate2 handler)
		{
			if (btn != null)
			{
				PointerClickListener pointerClickListener = PointerClickListener.Get(btn);
				if (pointerClickListener.onClick2 != null)
				{
					pointerClickListener.onClick2 -= handler;
				}
			}
		}

		public static PointerClickListener RegisterClickListener(GameObject btn, PointerClickListener.VoidDelegate handler)
		{
			PointerClickListener pointerClickListener = null;
			if (btn != null)
			{
				pointerClickListener = PointerClickListener.Get(btn);
				pointerClickListener.onClick = handler;
			}
			return pointerClickListener;
		}

		public static PointerClickListener RegisterClickListener(GameObject btn, PointerClickListener.VoidDelegate2 handler, params object[] param)
		{
			PointerClickListener pointerClickListener = null;
			if (btn != null)
			{
				pointerClickListener = PointerClickListener.Get(btn);
				pointerClickListener.SetParam(param);
				pointerClickListener.onClick2 = handler;
			}
			return pointerClickListener;
		}

		public static PointerClickListener RegisterClickListener<T>(T t, PointerClickListener.VoidDelegate handler) where T : Component
		{
			PointerClickListener pointerClickListener = null;
			if (t != null)
			{
				pointerClickListener = PointerClickListener.Get(t.gameObject);
				pointerClickListener.onClick = handler;
			}
			return pointerClickListener;
		}

		public static PointerClickListener RegisterClickListener<T>(T t, PointerClickListener.VoidDelegate2 handler, params object[] param) where T : Component
		{
			PointerClickListener pointerClickListener = null;
			if (t != null)
			{
				pointerClickListener = PointerClickListener.Get(t.gameObject);
				pointerClickListener.SetParam(param);
				pointerClickListener.onClick2 = handler;
			}
			return pointerClickListener;
		}

		public static PointerClickListener RegisterBeginLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongBegin handler)
		{
			PointerClickListener pointerClickListener = null;
			if (btn != null)
			{
				pointerClickListener = PointerClickListener.Get(btn);
				pointerClickListener.EnableLongClick(true);
				pointerClickListener.onLongClickBegin = handler;
			}
			return pointerClickListener;
		}

		public static void UnRegisterBeginLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongBegin handler)
		{
			if (btn != null)
			{
				PointerClickListener pointerClickListener = PointerClickListener.Get(btn);
				if (pointerClickListener.onLongClickBegin != null)
				{
					pointerClickListener.onLongClickBegin -= handler;
				}
			}
		}

		public static PointerClickListener RegisterBeginLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongBegin2 handler, params object[] param)
		{
			PointerClickListener pointerClickListener = null;
			if (btn != null)
			{
				pointerClickListener = PointerClickListener.Get(btn);
				pointerClickListener.EnableLongClick(true);
				pointerClickListener.SetParamBeginLongClick(param);
				pointerClickListener.onLongClickBegin2 = handler;
			}
			return pointerClickListener;
		}

		public static void UnRegisterBeginLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongBegin2 handler)
		{
			// The original checks onLongClickBegin (not onLongClickBegin2) before removing.
			if (btn != null)
			{
				PointerClickListener pointerClickListener = PointerClickListener.Get(btn);
				if (pointerClickListener.onLongClickBegin != null)
				{
					pointerClickListener.onLongClickBegin2 -= handler;
				}
			}
		}

		public static PointerClickListener RegisterEndLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongEnd handler)
		{
			PointerClickListener pointerClickListener = null;
			if (btn != null)
			{
				pointerClickListener = PointerClickListener.Get(btn);
				pointerClickListener.EnableLongClick(true);
				pointerClickListener.onLongClickEnd = handler;
			}
			return pointerClickListener;
		}

		public static void UnRegisterEndLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongEnd handler)
		{
			if (btn != null)
			{
				PointerClickListener pointerClickListener = PointerClickListener.Get(btn);
				if (pointerClickListener.onLongClickEnd != null)
				{
					pointerClickListener.onLongClickEnd -= handler;
				}
			}
		}

		public static PointerClickListener RegisterEndLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongEnd2 handler, params object[] param)
		{
			PointerClickListener pointerClickListener = null;
			if (btn != null)
			{
				pointerClickListener = PointerClickListener.Get(btn);
				pointerClickListener.EnableLongClick(true);
				pointerClickListener.SetParamEndLongClick(param);
				pointerClickListener.onLongClickEnd2 = handler;
			}
			return pointerClickListener;
		}

		public static void UnRegisterEndLongClickListener(GameObject btn, PointerClickListener.VoidDelegateLongEnd2 handler)
		{
			if (btn != null)
			{
				PointerClickListener pointerClickListener = PointerClickListener.Get(btn);
				if (pointerClickListener.onLongClickEnd2 != null)
				{
					pointerClickListener.onLongClickEnd2 -= handler;
				}
			}
		}

		public static T LoadObject<T>(string fullName) where T : UnityEngine.Object
		{
			return AssetBundleManager.Instance.LoadAsset<T>(fullName, AssetBundleModel.LoadType.None);
		}

		public static GameObject LoadPrefab(string fullName, Transform parent = null, bool worldPositionStays = true)
		{
			GameObject gameObject = AssetBundleManager.Instance.LoadPrefabNotPool<GameObject>(fullName);
			if (parent != null)
			{
				gameObject.transform.SetParent(parent, worldPositionStays);
			}
			return gameObject;
		}

		public static void ShowDialog(string msg)
		{
			Intent intent = new Intent(LayerType.AlertDialogLayer);
			intent.SetAction(20);
			Bundle bundle = new Bundle();
			bundle.PutString("msg", msg);
			intent.PutExtras(bundle);
			LayerManager.SetEnableLayerAnim(false);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowScrollDialog(string title, string body, Action callbackOK = null, string buttonText = "", TextAnchor textAnchor = TextAnchor.UpperLeft)
		{
			Intent intent = new Intent(LayerType.UI_Common_Scroll_Dialog_Prefab);
			intent.SetAction(20);
			Bundle bundle = new Bundle();
			bundle.PutString("CommonScrollDialogTitle", title);
			bundle.PutString("CommonScrollDialogBody", body);
			if (buttonText.Equals(""))
			{
				buttonText = LanguageMgr.LanguageUI("system_11");
			}
			bundle.PutString("buttonText", buttonText);
			bundle.PutObject("callbackOK", callbackOK);
			bundle.PutObject("textAnchor", textAnchor);
			intent.PutExtras(bundle);
			LayerManager.SetEnableLayerAnim(false);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowActiviyScrollDialog(string title, string body, Action callbackOK = null, string buttonText = "", bool showRule = false)
		{
			Intent intent = new Intent(LayerType.UI_CommonActivity_Scroll_Dialog_Prefab);
			intent.SetAction(20);
			Bundle bundle = new Bundle();
			bundle.PutString("CommonActivityScrollDialogTitle", title);
			bundle.PutString("CommonActivityScrollDialogBody", body);
			bundle.PutBool("CommonActivityShowRule", showRule);
			if (buttonText.Equals(""))
			{
				buttonText = LanguageMgr.LanguageUI("system_11");
			}
			bundle.PutString("buttonText", buttonText);
			bundle.PutObject("callbackOK", callbackOK);
			intent.PutExtras(bundle);
			LayerManager.SetEnableLayerAnim(false);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowToast(string msg, Vector3 pos, Vector2 fixPos, string fontSize = null, string fontColor = null)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_CommonToast_Prefab);
			intent.SetAction(76);
			Bundle bundle = new Bundle();
			bundle.PutString("fontSize", fontSize);
			bundle.PutString("fontColor", fontColor);
			bundle.PutString("desc", msg);
			bundle.PutObject("pos", pos);
			bundle.PutObject("fixPos", fixPos);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowAwardTips(string str, Vector3 pos, Vector2 fixPos)
		{
			Intent intent = new Intent(LayerType.UI_Lobby_AwardTips_Prefab);
			intent.SetAction(76);
			Bundle bundle = new Bundle();
			bundle.PutString("desc", str);
			bundle.PutObject("pos", pos);
			bundle.PutObject("fixPos", fixPos);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowItemTips(string itemName, string itemDesc, int changeAlignment = 1)
		{
			Intent intent = new Intent(LayerType.UI_Common_Item_Tips_Prefab);
			intent.SetAction(76);
			Bundle bundle = new Bundle();
			bundle.PutString("name", itemName);
			bundle.PutString("desc", itemDesc);
			bundle.PutInt("changeAlignment", changeAlignment);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowNpcTips(CardModel.HeroCard hero)
		{
			Intent intent = new Intent(LayerType.NpcTips);
			intent.SetAction(76);
			Bundle bundle = new Bundle();
			bundle.PutObject("hero", hero);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowEquipTips(CardModel.EquipCard equip)
		{
			Intent intent = new Intent(LayerType.EquipTips);
			intent.SetAction(76);
			Bundle bundle = new Bundle();
			bundle.PutObject("equip", equip);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowAlert(string msg, Action callback = null, string iconPath = "")
		{
			Intent intent = new Intent(LayerType.AlertDialogLayer);
			intent.SetAction(148);
			Bundle bundle = new Bundle();
			bundle.PutString("msg", msg);
			bundle.PutObject("callback", callback);
			bundle.PutString("iconPath", iconPath);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowAlertBlock(string msg, Action callback = null)
		{
			Intent intent = new Intent(LayerType.AlertDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutString("msg", msg);
			bundle.PutObject("callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowMaintainDialog(string title, string msg, string imgUrl, string url, Action callback = null)
		{
			Intent intent = new Intent(LayerType.MaintainDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutString("title", title);
			bundle.PutString("msg", msg);
			bundle.PutString("img", imgUrl);
			bundle.PutString("url", url);
			bundle.PutObject("callback", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowQuitGameDialog(string msg, Action callback = null)
		{
			Intent intent = new Intent(LayerType.AlertDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutString("msg", msg);
			bundle.PutObject("callback", callback);
			intent.PutExtras(bundle);
			intent.SetBaseOrderIndex(10001);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowConfirm(string msg, Action callbackOK = null, Action callbackCancel = null, Action callbackClose = null, string iconPath = "")
		{
			ShowConfirm(LanguageMgr.LanguageUI("system_1"), msg, LanguageMgr.LanguageUI("system_11"), callbackOK, callbackCancel, callbackClose, iconPath);
		}

		public static void ShowConfirm(string title, string msg, string buttonText = "", Action callbackOK = null, Action callbackCancel = null, Action callbackClose = null, string iconPath = "")
		{
			Intent intent = new Intent(LayerType.ConfirmDialogLayer);
			intent.SetAction(20);
			Bundle bundle = new Bundle();
			bundle.PutString("title", title);
			bundle.PutString("msg", msg);
			bundle.PutString("buttonText", buttonText);
			bundle.PutObject("callbackOK", callbackOK);
			bundle.PutObject("callbackCancel", callbackCancel);
			bundle.PutObject("callbackClose", callbackClose);
			bundle.PutString("iconPath", iconPath);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowConfirmBlock(string msg, Action callbackOK = null, Action callbackCancel = null)
		{
			Intent intent = new Intent(LayerType.ConfirmDialogLayer);
			intent.SetAction(18);
			Bundle bundle = new Bundle();
			bundle.PutString("msg", msg);
			bundle.PutString("buttonText", LanguageMgr.LanguageUI("system_11"));
			bundle.PutObject("callbackOK", callbackOK);
			bundle.PutObject("callbackCancel", callbackCancel);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowPrivacyPolicyDialog(Action callbackOK = null, Action callbackCancel = null)
		{
			Intent intent = new Intent(LayerType.PrivacyPolicyDialogLayer);
			intent.SetAction(146);
			Bundle bundle = new Bundle();
			bundle.PutObject("callbackOK", callbackOK);
			bundle.PutObject("callbackCancel", callbackCancel);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowUIBaseMainLayer()
		{
			Intent intent = new Intent(LayerType.BaseMainLayer);
			intent.SetAction(2114);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowRewardOverviewDialog(List<CardModel.ItemCard> itemCardList, int constraintColumnCount = 5)
		{
			Intent intent = new Intent(LayerType.UI_Common_Reward_Overview_Prefab);
			intent.SetAction(98);
			Bundle bundle = new Bundle();
			bundle.PutObject("ItemCardListKey", itemCardList);
			bundle.PutInt("ConstraintColumnCountKey", constraintColumnCount);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowBuyCurrencyDialog(CurrencyType currencyType, Action callback = null)
		{
			Intent intent = new Intent(LayerType.ShopLayer);
			intent.SetAction(1034);
			Bundle bundle = new Bundle();
			bundle.PutInt("ScrollToCurrencyItemIDKey", (currencyType != CurrencyType.Coin) ? 120601 : 120600);
			bundle.PutObject("CallBack", callback);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowReConnectDialog(int reconnectNum)
		{
			Intent curLayerIntent = LayerManager.GetCurLayerIntent();
			if (curLayerIntent != null && LayerType.EmptyDialogLayer == curLayerIntent.LayerType)
			{
				LayerManager.GetLayer<EmptyDialogLayer>(curLayerIntent.LayerType).Refresh(reconnectNum);
				return;
			}
			Intent intent = new Intent(LayerType.EmptyDialogLayer);
			intent.SetAction(34);
			Bundle bundle = new Bundle();
			bundle.PutInt("reconnectNum", reconnectNum);
			intent.PutExtras(bundle);
			intent.SetBaseOrderIndex(10000);
			LayerManager.ShowLayer(intent);
		}

		public static void ShowReConnectBattleDialog(string title, string msg, Action callbackOK = null, Action callbackCancel = null)
		{
			// The original puts neither callbackOK nor callbackCancel into the bundle.
			Intent intent = new Intent(LayerType.ReconnectBattleDialogLayer);
			intent.SetAction(18);
			Bundle bundle = new Bundle();
			bundle.PutString("title", title);
			bundle.PutString("msg", msg);
			intent.PutExtras(bundle);
			LayerManager.ShowLayer(intent);
		}

		public static bool IsCommonLoadingIcon()
		{
			return LayerManager.GetCurLayerIntent().LayerType.Name == LayerType.CommonLoadingIcon.Name;
		}

		public static void ShowCommonLoadingIcon(int autoCloseSce = 0, PBNetMgr.EnumLoadingStyle loadingStyle = PBNetMgr.EnumLoadingStyle.CommonLoading, Action closeCallback = null)
		{
			Intent intent = new Intent(LayerType.CommonLoadingIcon);
			switch (loadingStyle)
			{
			case PBNetMgr.EnumLoadingStyle.CommonLoading:
				intent.SetAction(10);
				break;
			case PBNetMgr.EnumLoadingStyle.WeakNetWorkLoading:
				intent.SetAction(9);
				break;
			}
			intent.PutExtras(new Bundle().PutInt("autoCloseSce", autoCloseSce).PutInt("loadingStyle", (int)loadingStyle).PutObject("CloseCallback", closeCallback));
			LayerManager.ShowLayer(intent);
		}

		public static void ShowCommonWeakNetError()
		{
			Intent intent = new Intent(LayerType.CommonWeakNetError);
			intent.SetAction(12361);
			intent.SetBaseOrderIndex(10000);
			LayerManager.ShowLayer(intent);
		}

		public static void HideCommonLoadingIcon()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.CommonLoadingIcon));
		}

		public static void HideCommonWeakNetError()
		{
			LayerManager.CloseLayerJustName(new Intent(LayerType.CommonWeakNetError));
		}

		public static void PlayTextChangeScaleAnim(Text textGo, int newNum)
		{
			PlayTextChangeScaleAnim(textGo, newNum, new Vector3(2.5f, 2.5f, 2.5f), Vector3.one);
		}

		public static void PlayTextChangeScaleAnim(Text textGo, string newText, bool isCheckTextSame)
		{
			PlayTextChangeScaleAnim(textGo, newText, new Vector3(2.5f, 2.5f, 2.5f), Vector3.one, isCheckTextSame);
		}

		public static void PlayTextChangeScaleAnim(Text textGo, int newNum, Vector3 from, Vector3 to)
		{
			PlayTextChangeScaleAnim(textGo, newNum, from, to, 0.3f, 0.25f);
		}

		public static void PlayTextChangeScaleAnim(Text textGo, string newText, Vector3 from, Vector3 to, bool isCheckTextSame = true)
		{
			PlayTextChangeScaleAnim(textGo, newText, from, to, 0.3f, 0.25f, isCheckTextSame);
		}

		public static void PlayTextChangeScaleAnim(Text textGo, int newNum, Vector3 from, Vector3 to, float fromTime, float toTime)
		{
			if (textGo != null && !textGo.text.Equals(newNum.ToString()))
			{
				textGo.text = string.Format("{0}", newNum);
				Sequence sequence = DOTween.Sequence().SetId(textGo.name);
				sequence = sequence.Append(textGo.transform.DOScale(from, fromTime)).SetEase(Ease.OutQuad);
				sequence.Append(textGo.transform.DOScale(to, toTime)).SetEase(Ease.InOutQuad);
			}
		}

		public static void PlayTextChangeScaleAnim(Text textGo, string newText, Vector3 from, Vector3 to, float fromTime, float toTime, bool isCheckTextSame)
		{
			if (textGo != null && (!isCheckTextSame || !textGo.text.Equals(newText)))
			{
				textGo.text = newText;
				Sequence sequence = DOTween.Sequence().SetId(textGo.name);
				sequence = sequence.Append(textGo.transform.DOScale(from, fromTime)).SetEase(Ease.OutQuad);
				sequence.Append(textGo.transform.DOScale(to, toTime)).SetEase(Ease.InOutQuad);
			}
		}

		public static void PlayToggleEffect(this ToggleButton toggleButton)
		{
			if (!(toggleButton.targetGraphic == null))
			{
				toggleButton.targetGraphic.CrossFadeAlpha(toggleButton.isOn ? 0f : 1f, 0f, true);
			}
		}

		public static void SetAlpha(Graphic graphic, float alpha)
		{
			Color color = graphic.color;
			color.a = alpha;
			graphic.color = color;
		}

		public static Tweener DOTweenToAlpha(Graphic graphic, float to, float duration)
		{
			return DOTweenToAlpha(graphic, graphic.color.a, to, duration);
		}

		public static Tweener DOTweenToAlpha(Graphic graphic, float from, float to, float duration)
		{
			Color color = graphic.color;
			color.a = from;
			graphic.color = color;
			return DOTween.ToAlpha(() => graphic.color, delegate(Color x)
			{
				graphic.color = x;
			}, to, duration);
		}

		public static Tweener DOLocalMoveY(Transform trans, float offset, float duration)
		{
			Vector3 localPosition = trans.localPosition;
			trans.localPosition = new Vector3(localPosition.x, localPosition.y - offset, localPosition.z);
			return trans.DOLocalMoveY(localPosition.y, duration);
		}

		public static void InitListView(LoopListView listView, int count, Func<LoopListView, int, LoopListViewItem> onGetItemByIndex, LoopListViewInitParam initParam = null)
		{
			if (!(listView == null))
			{
				listView.ClearSnapData();
				listView.InitListView(count, onGetItemByIndex, initParam);
			}
		}

		public static void RefreshListView(LoopListView listView, int count, bool resetPos = false)
		{
			if (!(listView == null))
			{
				listView.SetListItemCount(count, resetPos);
				if (resetPos)
				{
					listView.MovePanelToItemIndex(0, 0f);
				}
				listView.RefreshAllShownItem();
			}
		}

		public static void ForceRebuildLayoutImmediate(RectTransform rectTrans)
		{
			if (rectTrans != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTrans);
			}
		}

		public static void Gray(bool gray, Image image)
		{
			if (gray)
			{
				if (grayMaterial == null)
				{
					grayMaterial = new Material(Shader.Find("Custom/Gray"));
				}
				image.material = grayMaterial;
				image.color = GrayColor;
			}
			else
			{
				if (defaultMaterial == null)
				{
					defaultMaterial = new Material(Shader.Find("Sprites/Default"));
				}
				image.material = defaultMaterial;
				image.color = Color.white;
			}
		}

		public static void ScaleParticleSystem(GameObject gameObj, float scale)
		{
			ParticleSystem[] componentsInChildren = gameObj.GetComponentsInChildren<ParticleSystem>(true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				ParticleSystem particleSystem = componentsInChildren[i];
				if (!(particleSystem == null))
				{
					particleSystem.transform.localScale = Vector3.one;
					particleSystem.transform.localScale = particleSystem.transform.localScale * scale;
					flag = true;
				}
			}
			if (flag)
			{
				gameObj.transform.localScale = new Vector3(scale, scale, 1f);
			}
		}

		public static bool IsCoin(int itemId)
		{
			return itemId == 120600;
		}

		public static bool IsDiamond(int itemId)
		{
			return itemId == 120601;
		}

		public static void Quit()
		{
			Application.Quit();
		}
	}
}
