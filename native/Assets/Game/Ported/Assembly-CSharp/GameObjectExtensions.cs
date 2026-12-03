// Ported from the 2.1 arm64 build (GameObjectExtensions). All methods ported (addClickCallback is empty in the
// original).
using System;
using UnityEngine;

public static class GameObjectExtensions
{
	public static Interface getInterface<Interface>(this GameObject current) where Interface : class
	{
		return current.GetComponent(typeof(Interface)) as Interface;
	}

	public static T must<T>(this GameObject current) where T : MonoBehaviour
	{
		T component = current.GetComponent<T>();
		if (component == null)
		{
			return current.AddComponent<T>();
		}
		return component;
	}

	public static void addClickCallback(this GameObject current, Action action)
	{
	}
}
