// Ported from the 2.1 arm64 IL2CPP code (MeshRenderSortingOrder). All ported.
using UnityEngine;

public class MeshRenderSortingOrder : MonoBehaviour
{
	private MeshRenderer _meshRenderer;

	public int SortingOrder;

	private void Awake()
	{
		_meshRenderer = GetComponent<MeshRenderer>();
	}

	private void Start()
	{
		if (_meshRenderer != null)
		{
			_meshRenderer.sortingOrder = SortingOrder;
		}
	}
}
