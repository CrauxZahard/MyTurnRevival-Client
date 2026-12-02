// Ported from the 2.1 arm64 build (ComponentExtensions). All methods ported.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class ComponentExtensions
{
	public static T componentGet<T>(this Transform current) where T : Component
	{
		return current.GetComponent<T>();
	}

	public static T componentGet<T>(this Transform current, string childName) where T : Component
	{
		Transform child = current.findChild(childName);
		if (child != null)
		{
			return child.GetComponent<T>();
		}
		return null;
	}

	public static T subComponentGet<T>(this Transform current, string childName) where T : Component
	{
		Transform child = current.findRecursively(childName);
		if (child != null)
		{
			return child.GetComponent<T>();
		}
		return null;
	}

	public static void addClickCallback(this Button btn, UnityAction action, bool resetListeners = true)
	{
		if (btn == null)
		{
			Debug.LogWarning("按钮为空");
			return;
		}
		if (resetListeners)
		{
			btn.onClick.RemoveAllListeners();
		}
		btn.onClick.AddListener(action);
	}
}
