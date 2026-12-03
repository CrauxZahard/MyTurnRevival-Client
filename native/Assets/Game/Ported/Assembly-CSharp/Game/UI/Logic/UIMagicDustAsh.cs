// Ported from the 2.1 arm64 build (Game.UI.Logic.UIMagicDustAsh incl. <>c__DisplayClass6_0/7_0 as lambdas).
// All methods ported. Revival: none needed.
using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.UI.Logic
{
	public class UIMagicDustAsh : MonoBehaviour
	{
		private const string SHADER_COLOR_FIELD = "_TintColor";

		public Renderer[] Renderers;

		public Renderer ParticleTrailRenderer;

		public TrailRenderer TrailRenderer;

		private SortingGroup _sortingGroup;

		private void Awake()
		{
			_sortingGroup = GetComponent<SortingGroup>();
		}

		public void Init(Color color, int sortingOrder)
		{
			Array.ForEach(Renderers, delegate(Renderer renderer)
			{
				Array.ForEach(renderer.materials, delegate(Material m)
				{
					if (m != null)
					{
						m.SetColor("_TintColor", color);
					}
				});
			});
			if (TrailRenderer != null)
			{
				TrailRenderer.startColor = color;
			}
			if (_sortingGroup != null)
			{
				_sortingGroup.sortingOrder = sortingOrder;
			}
		}

		public void SetColor(Color color)
		{
			Array.ForEach(Renderers, delegate(Renderer renderer)
			{
				Array.ForEach(renderer.sharedMaterials, delegate(Material m)
				{
					if (m != null)
					{
						m.SetColor("_TintColor", color);
					}
				});
			});
			if (ParticleTrailRenderer != null)
			{
				ParticleTrailRenderer.sharedMaterials[ParticleTrailRenderer.sharedMaterials.Length - 1].SetColor("_TintColor", color);
			}
		}
	}
}
