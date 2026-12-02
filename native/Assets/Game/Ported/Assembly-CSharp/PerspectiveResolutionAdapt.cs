// Ported from the 2.1 arm64 build (PerspectiveResolutionAdapt). All methods ported.
using UnityEngine;

public class PerspectiveResolutionAdapt : MonoBehaviour
{
	private const float resolution720P = 1.7777778f;

	private Matrix4x4 orginProjection;

	private Camera m_Camera;

	private float near;

	private float far;

	private void Awake()
	{
		m_Camera = GetComponent<Camera>();
		near = m_Camera.nearClipPlane;
		far = m_Camera.farClipPlane;
		orginProjection = m_Camera.projectionMatrix;
	}

	private void OnPreCull()
	{
		int width = Screen.width;
		int height = Screen.height;
		m_Camera.ResetProjectionMatrix();
		Matrix4x4 projection = m_Camera.projectionMatrix;
		float cot = 1f / Mathf.Tan(m_Camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
		float tan = Mathf.Tan(m_Camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
		projection = orginProjection;
		float screenAspect = (float)width / (float)height;
		float m00;
		float m11;
		if (m_Camera.aspect < resolution720P)
		{
			m00 = cot / resolution720P;
			m11 = screenAspect * m00;
		}
		else
		{
			m00 = 1f / (screenAspect * tan);
			m11 = cot;
		}
		projection.m00 = m00;
		projection.m11 = m11;
		m_Camera.projectionMatrix = projection;
	}

	private void Update()
	{
	}
}
