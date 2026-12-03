// Ported from the 2.1 arm64 build (Game.UI.Logic.SystemOpen). All methods ported, incl. the lambdas
// <PlayOpenAnim>b__16_0/1 and <PlayOpenAnimFinish>b__17_0. Tween float literals read from the .so.
using DG.Tweening;
using Game.Controller;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Logic
{
	public class SystemOpen : MonoBehaviour
	{
		public enum EnumUnLockAnim
		{
			Shake = 0,
			Fade = 1
		}

		public SystemOpenModel.EnumSystemID SystemID;

		public SystemOpenModel.EnumTriggerLayer TriggerLayer;

		public Image TranLock;

		public RectTransform TranRedPoint;

		public EnumUnLockAnim UnLockAnim;

		private SystemOpenController _systemOpenController;

		private SystemOpenModel _systemOpenModel;

		private SystemOpenModel.SystemOpen _systemOpen;

		private void Awake()
		{
			_systemOpenController = Singleton<SystemOpenController>.Ref();
			_systemOpenModel = Singleton<SystemOpenModel>.Ref();
			UITools.ReceiveMessage(SystemOpenController.SystemOpenEvent + SystemID, OnSystemOpen);
		}

		private void Start()
		{
			_systemOpen = _systemOpenModel.Get(SystemID);
			if (_systemOpen != null && _systemOpen.isOpen)
			{
				UnLock();
			}
			else
			{
				Lock();
			}
		}

		private void OnDestroy()
		{
			UITools.RemoveMessage(SystemOpenController.SystemOpenEvent + SystemID, OnSystemOpen);
		}

		private void OnSystemOpen(object[] param)
		{
			if (param == null)
			{
				return;
			}
			SystemOpenModel.SystemOpen systemOpen = param[0] as SystemOpenModel.SystemOpen;
			if (systemOpen != null && !systemOpen.isOpen && systemOpen.id == SystemID)
			{
				_systemOpenController.PlaySystemOpenAnim(systemOpen, PlayOpenAnim);
			}
		}

		private void ShowRedPoint(bool isShow)
		{
			if (TranRedPoint != null)
			{
				TranRedPoint.gameObject.SetActive(isShow);
			}
		}

		private void Lock()
		{
			TranLock.gameObject.SetActive(true);
			ShowRedPoint(false);
		}

		private void UnLock()
		{
			TranLock.gameObject.SetActive(false);
			ShowRedPoint(true);
		}

		private void PlayOpenAnim()
		{
			if (UnLockAnim != EnumUnLockAnim.Shake)
			{
				DOTween.Sequence().SetDelay(0.2f).Append(TranLock.DOFade(0.6f, 0.4f)).Append(TranLock.DOFade(0f, 0.25f))
					.OnComplete(delegate
					{
						PlayOpenAnimFinish();
					});
				return;
			}
			Sequence sequence = DOTween.Sequence();
			Sequence fade = DOTween.Sequence().Append(TranLock.DOFade(0.6f, 0.35f)).Append(TranLock.DOFade(0f, 0.2f));
			Sequence scale = DOTween.Sequence().Append(TranLock.transform.DOScale(1.5f, 0.35f)).Append(TranLock.transform.DOScale(2f, 0.2f));
			sequence.SetDelay(0.2f).Append(TranLock.transform.DOShakePosition(0.5f, 10f, 10, 90f, false, true)).Insert(0.55f, fade)
				.Insert(0.55f, scale)
				.OnComplete(delegate
				{
					PlayOpenAnimFinish();
				});
		}

		private void PlayOpenAnimFinish()
		{
			UnLock();
			_systemOpenController.OnReq2301((int)SystemID, delegate
			{
				_systemOpenController.PlaySystemOpenAnimFinish();
			});
		}
	}
}
