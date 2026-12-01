// Ported from the 2.1 arm64 build (GameObjectData). Data-only MonoBehaviour; nothing to port.
using System;
using UnityEngine;

[Serializable]
public class GameObjectData : MonoBehaviour
{
	public int IntValue;

	public float FloatValue;

	public string StringValue;

	public GameObject GameObjectValue;
}
