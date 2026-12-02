// Ported from the 2.1 arm64 build (UIDrawUpItem). All methods ported.
using System;
using Game.Manager;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class UIDrawUpItem : RecycleAsset
{
	public Image Icon;

	public Image TypeIcon;

	public Image FrameIcon;

	[HideInInspector]
	public int ID;

	private Action<UIDrawUpItem> _clickAction;

	private Action<UIDrawUpItem> _longClickAction;

	public override void OnReset()
	{
		_clickAction = null;
		_longClickAction = null;
	}

	private void OnDestroy()
	{
		_clickAction = null;
		_longClickAction = null;
	}

	public void Init(int id, string iconPath, string typeIconPath, string frameIconPath)
	{
		ID = id;
		Init(iconPath, typeIconPath, frameIconPath);
	}

	public void SetClickAction(Action<UIDrawUpItem> action)
	{
		_clickAction = action;
	}

	public void SetLongClickAction(Action<UIDrawUpItem> action)
	{
		_longClickAction = action;
	}

	private void Init(string iconPath, string typeIconPath, string frameIconPath)
	{
		if (!string.IsNullOrEmpty(iconPath) && Icon != null)
		{
			Icon.sprite = UITools.LoadObject<Sprite>(iconPath);
		}
		if (!string.IsNullOrEmpty(typeIconPath))
		{
			TypeIcon.sprite = UITools.LoadObject<Sprite>(typeIconPath);
		}
		if (!string.IsNullOrEmpty(frameIconPath) && FrameIcon != null)
		{
			FrameIcon.sprite = UITools.LoadObject<Sprite>(frameIconPath);
		}
	}

	public void OnClick()
	{
		if (_clickAction != null)
		{
			_clickAction(this);
		}
	}

	public void OnLongClick()
	{
		if (_longClickAction != null)
		{
			_longClickAction(this);
		}
	}
}
