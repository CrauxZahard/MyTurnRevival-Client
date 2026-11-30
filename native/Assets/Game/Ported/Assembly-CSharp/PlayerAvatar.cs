// Ported from the 2.1 arm64 build (PlayerAvatar). All methods ported.
// Graphic vslot 25 (0x2b8) = set_raycastTarget (24 is get_raycastTarget, see BaseLayer).
using System;
using Game.Manager;
using Game.Model;
using Tools;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAvatar : RecycleAsset
{
	public Image AvatarIcon;

	public Image AvatarFrameIcon;

	private int avatarID;

	private int avatarFrameID;

	private Action<PlayerAvatar> _clickAction;

	public override void OnReset()
	{
		if (AvatarIcon != null)
		{
			AvatarIcon.raycastTarget = true;
		}
		_clickAction = null;
	}

	private void OnDestroy()
	{
		_clickAction = null;
	}

	public void Init(int avatarID, int avatarFrameID)
	{
		this.avatarID = avatarID;
		this.avatarFrameID = avatarFrameID;
		Init(CollectingModel.AvatarPath(avatarID), CollectingModel.AvatarFramePath(avatarFrameID));
	}

	public void Init(string avatarPath, string avatarFramePath)
	{
		if (!string.IsNullOrEmpty(avatarPath) && AvatarIcon != null)
		{
			AvatarIcon.sprite = UITools.LoadObject<Sprite>(avatarPath);
		}
		if (!string.IsNullOrEmpty(avatarFramePath) && AvatarFrameIcon != null)
		{
			AvatarFrameIcon.sprite = UITools.LoadObject<Sprite>(avatarFramePath);
		}
	}

	public void RemoveClick()
	{
		if (AvatarIcon != null)
		{
			AvatarIcon.raycastTarget = false;
		}
	}

	public void SetClickAction(Action<PlayerAvatar> action)
	{
		_clickAction = action;
	}

	public void OnClick(PlayerAvatar playerAvatar)
	{
		if (_clickAction != null)
		{
			_clickAction(playerAvatar);
		}
	}
}
