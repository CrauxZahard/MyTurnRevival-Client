// Ported from the 2.1 arm64 IL2CPP code (UiParticles.UiParticles). All ported. SetPropertyUtility (same namespace,
// separate file) is not part of this port.
using UnityEngine;
using UnityEngine.UI;

namespace UiParticles
{
	public class UiParticles : MaskableGraphic
	{
		[SerializeField]
		private ParticleSystem m_ParticleSystem;

		[SerializeField]
		private UiParticleRenderMode m_RenderMode;

		[SerializeField]
		private float m_StretchedSpeedScale = 1f;

		[SerializeField]
		private float m_StretchedLenghScale = 1f;

		[SerializeField]
		private bool m_IgnoreTimescale;

		[SerializeField]
		private Mesh m_RenderedMesh;

		private ParticleSystemRenderer m_ParticleSystemRenderer;

		private ParticleSystem.Particle[] m_Particles;

		private Mesh _cachedMesh;

		private Vector3[] m_MeshVerts;

		private int[] m_MeshTriangles;

		private Vector2[] m_MeshUvs;

		private ParticleSystem.MinMaxCurve m_tMinMaxCurve;

		public ParticleSystem ParticleSystem
		{
			get
			{
				return m_ParticleSystem;
			}
			set
			{
				if (SetPropertyUtility.SetClass(ref m_ParticleSystem, value))
				{
					SetAllDirty();
				}
			}
		}

		public override Texture mainTexture
		{
			get
			{
				if (material != null && material.mainTexture != null)
				{
					return material.mainTexture;
				}
				return s_WhiteTexture;
			}
		}

		public UiParticleRenderMode RenderMode
		{
			get
			{
				return m_RenderMode;
			}
			set
			{
				if (SetPropertyUtility.SetStruct(ref m_RenderMode, value))
				{
					SetAllDirty();
				}
			}
		}

		public Mesh RenderedMesh
		{
			get
			{
				return m_RenderedMesh;
			}
			set
			{
				if (SetPropertyUtility.SetClass(ref m_RenderedMesh, value))
				{
					InitMeshData();
					SetAllDirty();
				}
			}
		}

		protected override void Awake()
		{
			ParticleSystem component = GetComponent<ParticleSystem>();
			ParticleSystemRenderer component2 = GetComponent<ParticleSystemRenderer>();
			if (m_Material == null)
			{
				m_Material = component2.sharedMaterial;
			}
			if (component2.renderMode == ParticleSystemRenderMode.Stretch)
			{
				RenderMode = UiParticleRenderMode.StreachedBillboard;
			}
			base.Awake();
			ParticleSystem = component;
			m_ParticleSystemRenderer = component2;
			m_tMinMaxCurve = m_ParticleSystem.textureSheetAnimation.frameOverTime;
			InitMeshData();
		}

		private void InitMeshData()
		{
			if (m_RenderedMesh != null && m_RenderedMesh != _cachedMesh)
			{
				m_MeshVerts = m_RenderedMesh.vertices;
				m_MeshTriangles = m_RenderedMesh.triangles;
				m_MeshUvs = m_RenderedMesh.uv;
				_cachedMesh = m_RenderedMesh;
			}
		}

		public override void SetMaterialDirty()
		{
			base.SetMaterialDirty();
			if (m_ParticleSystemRenderer != null)
			{
				m_ParticleSystemRenderer.sharedMaterial = m_Material;
			}
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			if (m_ParticleSystem == null)
			{
				base.OnPopulateMesh(toFill);
			}
			else
			{
				GenerateParticlesBillboards(toFill);
			}
		}

		protected virtual void Update()
		{
			if (!m_IgnoreTimescale)
			{
				if (m_ParticleSystem != null && m_ParticleSystem.isPlaying)
				{
					SetVerticesDirty();
				}
			}
			else if (m_ParticleSystem != null)
			{
				m_ParticleSystem.Simulate(Time.unscaledDeltaTime, true, false);
				SetVerticesDirty();
			}
			if (m_ParticleSystemRenderer != null && m_ParticleSystemRenderer.enabled)
			{
				m_ParticleSystemRenderer.enabled = false;
			}
		}

		private void InitParticlesBuffer(ParticleSystem.MainModule mainModule)
		{
			if (m_Particles == null || m_Particles.Length < mainModule.maxParticles)
			{
				m_Particles = new ParticleSystem.Particle[mainModule.maxParticles];
			}
		}

		private void GenerateParticlesBillboards(VertexHelper vh)
		{
			ParticleSystem.MainModule main = m_ParticleSystem.main;
			ParticleSystem.TextureSheetAnimationModule textureSheetAnimation = m_ParticleSystem.textureSheetAnimation;
			InitParticlesBuffer(main);
			int particles = m_ParticleSystem.GetParticles(m_Particles);
			vh.Clear();
			ParticleSystem.MinMaxCurve frameOverTime = m_tMinMaxCurve;
			ParticleSystem.MinMaxCurve x = m_ParticleSystem.velocityOverLifetime.x;
			ParticleSystem.MinMaxCurve y = m_ParticleSystem.velocityOverLifetime.y;
			ParticleSystem.MinMaxCurve z = m_ParticleSystem.velocityOverLifetime.z;
			bool isWorldSimulationSpace = main.simulationSpace == ParticleSystemSimulationSpace.World;
			if (m_RenderMode == UiParticleRenderMode.Mesh)
			{
				if (m_RenderedMesh != null)
				{
					InitMeshData();
					for (int i = 0; i < particles; i++)
					{
						DrawParticleMesh(m_Particles[i], vh, frameOverTime, isWorldSimulationSpace, textureSheetAnimation, m_MeshVerts, m_MeshTriangles, m_MeshUvs);
					}
				}
			}
			else
			{
				for (int j = 0; j < particles; j++)
				{
					DrawParticleBillboard(m_Particles[j], vh, frameOverTime, x, y, z, isWorldSimulationSpace, textureSheetAnimation);
				}
			}
		}

		private void DrawParticleMesh(ParticleSystem.Particle particle, VertexHelper vh, ParticleSystem.MinMaxCurve frameOverTime, bool isWorldSimulationSpace, ParticleSystem.TextureSheetAnimationModule textureSheetAnimationModule, Vector3[] verts, int[] triangles, Vector2[] uvs)
		{
			Vector3 vector = particle.position;
			Quaternion quaternion = Quaternion.Euler(particle.rotation3D);
			if (isWorldSimulationSpace)
			{
				vector = rectTransform.InverseTransformPoint(vector);
			}
			float timeAlive = particle.startLifetime - particle.remainingLifetime;
			float timeAlive01 = timeAlive / particle.startLifetime;
			Vector3 currentSize3D = particle.GetCurrentSize3D(m_ParticleSystem);
			Color32 currentColor = particle.GetCurrentColor(m_ParticleSystem);
			Vector2 uv;
			Vector2 uv2;
			Vector2 uv3;
			Vector2 uv4;
			CalculateUvs(particle, frameOverTime, textureSheetAnimationModule, timeAlive, out uv, out uv2, out uv3, out uv4);
			int currentVertCount = vh.currentVertCount;
			for (int i = 0; i < verts.Length; i++)
			{
				Vector3 vector2 = verts[i];
				Vector3 position = quaternion * new Vector3(currentSize3D.x * vector2.x, currentSize3D.y * vector2.y, currentSize3D.z * vector2.z) + vector;
				Vector2 vector3 = uvs[i];
				vh.AddVert(position, currentColor, new Vector2(Mathf.Lerp(uv.x, uv3.x, vector3.x), Mathf.Lerp(uv.y, uv3.y, vector3.y)));
			}
			for (int j = 0; j < triangles.Length; j += 3)
			{
				vh.AddTriangle(currentVertCount + triangles[j], currentVertCount + triangles[j + 1], currentVertCount + triangles[j + 2]);
			}
		}

		private void DrawParticleBillboard(ParticleSystem.Particle particle, VertexHelper vh, ParticleSystem.MinMaxCurve frameOverTime, ParticleSystem.MinMaxCurve velocityOverTimeX, ParticleSystem.MinMaxCurve velocityOverTimeY, ParticleSystem.MinMaxCurve velocityOverTimeZ, bool isWorldSimulationSpace, ParticleSystem.TextureSheetAnimationModule textureSheetAnimationModule)
		{
			Vector3 vector = particle.position;
			Quaternion rotation = Quaternion.Euler(particle.rotation3D);
			if (isWorldSimulationSpace)
			{
				vector = rectTransform.InverseTransformPoint(vector);
			}
			float timeAlive = particle.startLifetime - particle.remainingLifetime;
			float timeAlive01 = timeAlive / particle.startLifetime;
			Vector3 size3D = particle.GetCurrentSize3D(m_ParticleSystem);
			if (m_RenderMode == UiParticleRenderMode.StreachedBillboard)
			{
				GetStrechedBillboardsSizeAndRotation(particle, timeAlive01, ref size3D, out rotation, velocityOverTimeX, velocityOverTimeY, velocityOverTimeZ);
			}
			Vector3 leftTop = new Vector3((0f - size3D.x) * 0.5f, size3D.y * 0.5f);
			Vector3 rightTop = new Vector3(size3D.x * 0.5f, size3D.y * 0.5f);
			Vector3 rightBottom = new Vector3(size3D.x * 0.5f, (0f - size3D.y) * 0.5f);
			Vector3 leftBottom = new Vector3((0f - size3D.x) * 0.5f, (0f - size3D.y) * 0.5f);
			leftTop = rotation * leftTop + vector;
			rightTop = rotation * rightTop + vector;
			rightBottom = rotation * rightBottom + vector;
			leftBottom = rotation * leftBottom + vector;
			Color32 currentColor = particle.GetCurrentColor(m_ParticleSystem);
			int currentVertCount = vh.currentVertCount;
			Vector2 uv;
			Vector2 uv2;
			Vector2 uv3;
			Vector2 uv4;
			CalculateUvs(particle, frameOverTime, textureSheetAnimationModule, timeAlive, out uv, out uv2, out uv3, out uv4);
			vh.AddVert(leftBottom, currentColor, uv);
			vh.AddVert(leftTop, currentColor, uv2);
			vh.AddVert(rightTop, currentColor, uv3);
			vh.AddVert(rightBottom, currentColor, uv4);
			vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			vh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
		}

		private static void CalculateUvs(ParticleSystem.Particle particle, ParticleSystem.MinMaxCurve frameOverTime, ParticleSystem.TextureSheetAnimationModule textureSheetAnimationModule, float timeAlive, out Vector2 uv0, out Vector2 uv1, out Vector2 uv2, out Vector2 uv3)
		{
			if (!textureSheetAnimationModule.enabled)
			{
				uv0 = new Vector2(0f, 0f);
				uv1 = new Vector2(0f, 1f);
				uv2 = new Vector2(1f, 1f);
				uv3 = new Vector2(1f, 0f);
				return;
			}
			float num = particle.startLifetime / (float)textureSheetAnimationModule.cycleCount;
			float time = timeAlive % num / num;
			int numTilesY = textureSheetAnimationModule.numTilesY;
			int numTilesX = textureSheetAnimationModule.numTilesX;
			int num2 = numTilesX * numTilesY;
			float num3 = frameOverTime.Evaluate(time);
			float num4 = 0f;
			switch (textureSheetAnimationModule.animation)
			{
			case ParticleSystemAnimationType.WholeSheet:
				num4 = Mathf.Clamp(Mathf.Floor(num3 * (float)num2), 0f, num2 - 1);
				break;
			case ParticleSystemAnimationType.SingleRow:
			{
				num4 = Mathf.Clamp(Mathf.Floor(num3 * (float)textureSheetAnimationModule.numTilesX), 0f, textureSheetAnimationModule.numTilesX - 1);
				int num5 = textureSheetAnimationModule.rowIndex;
				// 2.1 reads useRandomRow; Unity 6 marks it obsolete in favour of rowMode (same setting).
				if (textureSheetAnimationModule.rowMode == ParticleSystemAnimationRowMode.Random)
				{
					Random.InitState((int)particle.randomSeed);
					num5 = Random.Range(0, textureSheetAnimationModule.numTilesY);
				}
				num4 += (float)(num5 * textureSheetAnimationModule.numTilesX);
				break;
			}
			}
			int num6 = (int)num4 % textureSheetAnimationModule.numTilesX;
			int num7 = (int)num4 / textureSheetAnimationModule.numTilesX;
			float num8 = 1f / (float)textureSheetAnimationModule.numTilesX;
			float num9 = 1f / (float)textureSheetAnimationModule.numTilesY;
			num7 = textureSheetAnimationModule.numTilesY - 1 - num7;
			float num10 = (float)num6 * num8;
			float num11 = (float)num7 * num9;
			float x = num10 + num8;
			float y = num11 + num9;
			uv0 = new Vector2(num10, num11);
			uv1 = new Vector2(num10, y);
			uv2 = new Vector2(x, y);
			uv3 = new Vector2(x, num11);
		}

		private void GetStrechedBillboardsSizeAndRotation(ParticleSystem.Particle particle, float timeAlive01, ref Vector3 size3D, out Quaternion rotation, ParticleSystem.MinMaxCurve x, ParticleSystem.MinMaxCurve y, ParticleSystem.MinMaxCurve z)
		{
			Vector3 zero = Vector3.zero;
			if (m_ParticleSystem.velocityOverLifetime.enabled)
			{
				zero.x = x.Evaluate(timeAlive01);
				zero.y = y.Evaluate(timeAlive01);
				zero.z = z.Evaluate(timeAlive01);
			}
			Vector3 vector = particle.velocity + zero;
			float num = Vector3.Angle(vector, Vector3.up);
			int num2 = ((vector.x < 0f) ? 1 : (-1));
			rotation = Quaternion.Euler(new Vector3(0f, 0f, num * (float)num2));
			size3D.y *= m_StretchedLenghScale;
			size3D += new Vector3(0f, m_StretchedSpeedScale * vector.magnitude);
		}
	}
}
