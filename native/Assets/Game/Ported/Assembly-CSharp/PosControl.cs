// Ported from the 2.1 arm64 build (PosControl): all methods (Start and Update are empty in the original as well).
using UnityEngine;

public class PosControl : MonoBehaviour
{
	public GameObject parentNode;

	private bool _mIsUpdate;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetParentNode(GameObject o)
	{
		parentNode = o;
	}

	public void IsUpdate(bool s)
	{
		_mIsUpdate = s;
	}
}
