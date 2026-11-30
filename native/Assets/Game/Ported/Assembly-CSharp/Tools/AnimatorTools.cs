// Ported: all. Nothing left PORT?.
using System;
using System.Collections.Generic;
using Game.Manager;
using UnityEngine;

namespace Tools
{
	public class AnimatorTools : RecycleAsset
	{
		private GameObject _mAnimatorGo;

		private Animator _mAnimator;

		private Action _mCallBack;

		private List<Action> _mCallBackAry = new List<Action>(3);

		private readonly int MaxCallBackFunc = 3;

		public static AnimatorTools CreateAnimator(string anim, Action callBack = null)
		{
			AnimatorTools animatorTools;
			Create(anim, out animatorTools);
			animatorTools._mCallBack = callBack;
			return animatorTools;
		}

		public static AnimatorTools CreateAnimatorEvent(string anim, params Action[] callBacks)
		{
			AnimatorTools animatorTools;
			Create(anim, out animatorTools);
			animatorTools.AddCallBackEvent(callBacks);
			return animatorTools;
		}

		public static AnimatorTools CreateAnimator(string anim, Action callBackFinish, params Action[] callBacks)
		{
			AnimatorTools animatorTools;
			Create(anim, out animatorTools);
			animatorTools._mCallBack = callBackFinish;
			animatorTools.AddCallBackEvent(callBacks);
			return animatorTools;
		}

		public static GameObject Create(string animPrefabPath, out AnimatorTools animatorTools)
		{
			animatorTools = AssetBundleManager.Instance.LoadPrefab<AnimatorTools>(animPrefabPath);
			animatorTools.SetRootGameObject(animatorTools.gameObject);
			animatorTools.SetAnimatorComponent(animatorTools.GetComponent<Animator>());
			return animatorTools.gameObject;
		}

		private void SetAnimatorComponent(Animator ani)
		{
			_mAnimator = ani;
		}

		private void SetRootGameObject(GameObject go)
		{
			_mAnimatorGo = go;
		}

		public void SetCallBack(Action callBack = null)
		{
			_mCallBack = callBack;
		}

		public void AddCallBackEvent(params Action[] callBacks)
		{
			if (callBacks == null || callBacks.Length == 0)
			{
				return;
			}
			_mCallBackAry.Clear();
			for (int i = 0; i < callBacks.Length && i < MaxCallBackFunc; i++)
			{
				_mCallBackAry.Add(callBacks[i]);
			}
		}

		private void DestoryAnimator()
		{
			if (!(_mAnimatorGo == null))
			{
				_mCallBackAry.Clear();
				_mCallBack = null;
				DoRecycle();
			}
		}

		private void OnFinishCallBack()
		{
			if (_mCallBack != null)
			{
				_mCallBack();
			}
		}

		public void CallBack1()
		{
			if (_mCallBackAry.Count >= 1 && _mCallBackAry[0] != null)
			{
				_mCallBackAry[0]();
			}
		}

		public void CallBack2()
		{
			if (_mCallBackAry.Count >= 2 && _mCallBackAry[1] != null)
			{
				_mCallBackAry[1]();
			}
		}

		public void CallBack3()
		{
			if (_mCallBackAry.Count >= 3 && _mCallBackAry[2] != null)
			{
				_mCallBackAry[2]();
			}
		}

		private void Start()
		{

		}

		private void Update()
		{
			if (_mAnimatorGo != null && _mAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
			{
				if (_mCallBack != null)
				{
					_mCallBack();
				}
				DestoryAnimator();
			}
		}
	}
}
