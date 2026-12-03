// Ported from the 2.1 arm64 build (AnimatorControllerMaterial). All methods ported, incl. the .cctor (shader property ids
// "_MainTex", "_AnimatiorPercent") and the ctor initializer (Curve = keys (0,0,0,1), (1,1,1,0)): while the state plays,
// the animator's renderers use _material (keeping their main texture) with _AnimatiorPercent = Curve(normalizedTime).
using UnityEngine;

public class AnimatorControllerMaterial : StateMachineBehaviour
{
	internal static readonly int _MainTex = Shader.PropertyToID("_MainTex");

	internal static readonly int _Percent = Shader.PropertyToID("_AnimatiorPercent");

	private bool HasLookforRenderer;

	private Renderer[] rendereres;

	private Material[] orignMateriales;

	[SerializeField]
	private Material _material;

	public bool IsLookforRendererEveryTime;

	public AnimationCurve Curve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!HasLookforRenderer || IsLookforRendererEveryTime)
		{
			rendereres = animator.GetComponentsInChildren<Renderer>();
			HasLookforRenderer = true;
			orignMateriales = new Material[rendereres.Length];
			for (int i = 0; i < rendereres.Length; i++)
			{
				orignMateriales[i] = rendereres[i].material;
			}
		}
		if (_material == null)
		{
			return;
		}
		Renderer[] array = rendereres;
		for (int j = 0; j < array.Length; j++)
		{
			Renderer renderer = array[j];
			Texture texture = renderer.material.GetTexture(_MainTex);
			renderer.material = _material;
			renderer.material.SetTexture(_MainTex, texture);
		}
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		float value = Curve.Evaluate(stateInfo.normalizedTime);
		if (rendereres != null && rendereres.Length != 0)
		{
			for (int i = 0; i < rendereres.Length; i++)
			{
				rendereres[i].material.SetFloat(_Percent, value);
			}
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		for (int i = 0; i < rendereres.Length; i++)
		{
			rendereres[i].material = orignMateriales[i];
		}
	}
}
