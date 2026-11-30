// Ported: all. Nothing left PORT?.
using UnityEngine;

public static class GameObjectExpand
{
	public static void Destroy(this Object obj, float delay = 0f)
	{
		Object.Destroy(obj, delay);
	}

	public static void DestroyImmediate(this Object obj)
	{
		Object.DestroyImmediate(obj);
	}

	public static Object Instantiate(this Object obj)
	{
		return Object.Instantiate(obj);
	}

	public static Object Clone(this Object obj)
	{
		return Object.Instantiate(obj);
	}

	public static void AddChild(this GameObject parent, GameObject child, bool takeOldTransform = false)
	{
		if (!(child != null) || !(parent != null))
		{
			return;
		}
		Transform transform = child.transform;
		Vector3 localPosition;
		Quaternion localRotation;
		Vector3 localScale;
		if (takeOldTransform)
		{
			localPosition = transform.localPosition;
			localRotation = transform.localRotation;
			localScale = transform.localScale;
		}
		else
		{
			localPosition = Vector3.zero;
			localRotation = Quaternion.identity;
			localScale = Vector3.one;
		}
		transform.SetParent(parent.transform);
		transform.localPosition = localPosition;
		transform.localRotation = localRotation;
		transform.localScale = localScale;
		child.layer = parent.layer;
	}

	public static void ReplaceLayerInChildren(this GameObject go, int layer)
	{
		if (go == null)
		{
			return;
		}
		Transform transform = go.transform;
		if (transform == null)
		{
			return;
		}
		go.layer = layer;
		int childCount = transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = transform.GetChild(i).gameObject;
			if (gameObject.layer != 1)
			{
				gameObject.layer = layer;
				gameObject.ReplaceLayerInChildren(layer);
			}
		}
	}
}
