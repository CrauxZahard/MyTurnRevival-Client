// Ported from the 2.1 arm64 IL2CPP code (TransformExtensions: all methods). addClickCallback is empty in the original.
// PORT?: attach's tail (after set_localRotation) is a tail call not shown in the condensed disasm; taken as restoring
// localScale, which it saved together with position and rotation.
using System;
using UnityEngine;

public static class TransformExtensions
{
	public static Transform findChild(this Transform current, string childName)
	{
		return current.Find(childName);
	}

	public static Transform findRecursively(this Transform current, string childName)
	{
		Transform found = current.Find(childName);
		if (found != null)
		{
			return found;
		}
		if (current.name == childName)
		{
			return current;
		}
		for (int i = 0; i < current.childCount; i++)
		{
			found = current.GetChild(i).findRecursively(childName);
			if (found != null)
			{
				return found;
			}
		}
		return null;
	}

	public static void attach(this Transform me, Transform parent)
	{
		Vector3 localPosition = me.localPosition;
		Quaternion localRotation = me.localRotation;
		Vector3 localScale = me.localScale;
		me.parent = parent;
		me.localPosition = localPosition;
		me.localRotation = localRotation;
		me.localScale = localScale;
	}

	public static void addClickCallback(this Transform current, Action action)
	{
	}
}
