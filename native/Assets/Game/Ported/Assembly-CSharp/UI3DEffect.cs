// Ported from the 2.1 arm64 build (UI3DEffect). All methods ported, incl. the ctor initializers (effectGOScale = 0.0035,
// effectOffSet = Vector3.zero) and the .cctor (LocalXIndex = 1000): renders effectPrefab with its own orthographic camera
// (layer "UI3D", placed 10 units further along x per instance) into a RenderTexture shown by this RawImage.
using UnityEngine;
using UnityEngine.UI;

public class UI3DEffect : MonoBehaviour
{
	public GameObject effectPrefab;

	public float effectGOScale = 0.0035f;

	public Vector3 effectOffSet = Vector3.zero;

	private GameObject effectGO;

	private RenderTexture renderTexture;

	private Camera rtCamera;

	private RawImage rawImage;

	private static int LocalXIndex = 1000;

	public RectTransform rectTransform
	{
		get
		{
			return transform as RectTransform;
		}
	}

	private void Awake()
	{
		rawImage = gameObject.GetComponent<RawImage>();
		if (rawImage == null)
		{
			rawImage = gameObject.AddComponent<RawImage>();
		}
	}

	private void OnEnable()
	{
		if (effectPrefab != null)
		{
			effectGO = Object.Instantiate(effectPrefab);
			GameObject cameraGO = new GameObject("UIEffectCamera");
			rtCamera = cameraGO.AddComponent<Camera>();
			RenderTexture texture = new RenderTexture((int)rectTransform.sizeDelta.x, (int)rectTransform.sizeDelta.y, 16);
			texture.antiAliasing = 2;
			renderTexture = texture;
			rtCamera.orthographic = true;
			rtCamera.orthographicSize = 1f;
			rtCamera.clearFlags = CameraClearFlags.SolidColor;
			rtCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
			rtCamera.cullingMask = 1 << LayerMask.NameToLayer("UI3D");
			rtCamera.targetTexture = renderTexture;
			LocalXIndex += 10;
			rtCamera.transform.localPosition = new Vector3(LocalXIndex, 0f, 0f);
			effectGO.transform.SetParent(cameraGO.transform, false);
			effectGO.transform.localPosition = new Vector3(0f, 0f, 5f) + effectOffSet;
			effectGO.transform.localScale = new Vector3(effectGOScale, effectGOScale, effectGOScale);
			rawImage.enabled = true;
			rawImage.texture = renderTexture;
		}
		else
		{
			rawImage.texture = null;
			Debug.LogWarning("EffectPrefab can't be null");
		}
	}

	private void OnDisable()
	{
		if (effectGO != null)
		{
			Object.Destroy(effectGO);
			effectGO = null;
		}
		if (rtCamera != null)
		{
			Object.Destroy(rtCamera.gameObject);
			rtCamera = null;
		}
		if (renderTexture != null)
		{
			Object.Destroy(renderTexture);
			renderTexture = null;
		}
		rawImage.enabled = false;
	}
}
