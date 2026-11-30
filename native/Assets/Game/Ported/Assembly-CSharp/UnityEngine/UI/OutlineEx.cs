// Ported from the 2.1 arm64 IL2CPP code (UnityEngine.UI.OutlineEx). All ported.
using System;
using System.Collections.Generic;
using System.Reflection;

namespace UnityEngine.UI
{
	public class OutlineEx : Outline
	{
		public enum outLineType
		{
			Shadow8 = 0,
			MulShadow = 1
		}

		public outLineType OutLineType;

		private Type listPoolType;

		private MethodInfo listPoolGetMethod;

		private MethodInfo listPoolReleaseMethod;

		protected OutlineEx()
		{
		}

		public override void ModifyMesh(VertexHelper vh)
		{
			switch (OutLineType)
			{
			case outLineType.Shadow8:
				ModifyMesh8(vh);
				break;
			case outLineType.MulShadow:
				ModifyMeshMul(vh);
				break;
			}
		}

		public void ModifyMeshMul(VertexHelper vh)
		{
			if (!IsActive() || !InitListPool())
			{
				return;
			}
			List<UIVertex> list = GetVertList();
			vh.GetUIVertexStream(list);
			int num = list.Count * 5;
			if (list.Capacity < num)
			{
				list.Capacity = num;
			}
			int start = 0;
			int end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x, effectDistance.y);
			for (int i = 0; (float)i < effectDistance.x * 2f; i++)
			{
				start = end;
				end = list.Count;
				ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x - (float)i, effectDistance.y);
			}
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x, 0f - effectDistance.y);
			for (int j = 0; (float)j < effectDistance.y * 2f; j++)
			{
				start = end;
				end = list.Count;
				ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x, effectDistance.y - (float)j);
			}
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f - effectDistance.x, effectDistance.y);
			for (int k = 0; (float)k < effectDistance.x * 2f; k++)
			{
				start = end;
				end = list.Count;
				ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x - (float)k, 0f - effectDistance.y);
			}
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f - effectDistance.x, 0f - effectDistance.y);
			for (int l = 0; (float)l < effectDistance.y * 2f; l++)
			{
				start = end;
				end = list.Count;
				ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f - effectDistance.x, effectDistance.y - (float)l);
			}
			vh.Clear();
			vh.AddUIVertexTriangleStream(list);
			ReleaseVertList(list);
		}

		public void ModifyMesh8(VertexHelper vh)
		{
			if (!IsActive() || !InitListPool())
			{
				return;
			}
			List<UIVertex> list = GetVertList();
			vh.GetUIVertexStream(list);
			int num = list.Count * 5;
			if (list.Capacity < num)
			{
				list.Capacity = num;
			}
			int start = 0;
			int end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x, effectDistance.y);
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x, 0f - effectDistance.y);
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f - effectDistance.x, effectDistance.y);
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f - effectDistance.x, 0f - effectDistance.y);
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, effectDistance.x, 0f);
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f - effectDistance.x, 0f);
			start = end;
			end = list.Count;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f, effectDistance.y);
			start = end;
			ApplyShadowZeroAlloc(list, effectColor, start, list.Count, 0f, 0f - effectDistance.y);
			vh.Clear();
			vh.AddUIVertexTriangleStream(list);
			ReleaseVertList(list);
		}

		// The original inlines this at the top of ModifyMesh8 / ModifyMeshMul: look up UGUI's internal
		// UnityEngine.UI.ListPool<UIVertex> and its Get / Release by reflection; return (no outline) if that fails.
		private bool InitListPool()
		{
			if (listPoolType == null)
			{
				Type type = typeof(Outline).Assembly.GetType("UnityEngine.UI.ListPool`1");
				if (type == null)
				{
					// REVIVAL: newer UGUI may not ship UnityEngine.UI.ListPool`1 (it uses UnityEngine.Pool.ListPool);
					// GetVertList / ReleaseVertList then use UnityEngine.Pool.ListPool<UIVertex> directly.
					listPoolType = typeof(UnityEngine.Pool.ListPool<UIVertex>);
					return true;
				}
				listPoolType = type.MakeGenericType(typeof(UIVertex));
				if (listPoolType == null)
				{
					return false;
				}
				try
				{
					listPoolGetMethod = listPoolType.GetMethod("Get");
					listPoolReleaseMethod = listPoolType.GetMethod("Release");
				}
				catch (AmbiguousMatchException)
				{
					// REVIVAL: overloaded Get/Release in newer UGUI; fall back to UnityEngine.Pool.ListPool.
					listPoolGetMethod = null;
					listPoolReleaseMethod = null;
				}
			}
			return true;
		}

		private List<UIVertex> GetVertList()
		{
			if (listPoolGetMethod != null && listPoolReleaseMethod != null)
			{
				return (List<UIVertex>)listPoolGetMethod.Invoke(null, null);
			}
			return UnityEngine.Pool.ListPool<UIVertex>.Get();
		}

		private void ReleaseVertList(List<UIVertex> list)
		{
			if (listPoolGetMethod != null && listPoolReleaseMethod != null)
			{
				listPoolReleaseMethod.Invoke(null, new object[1] { list });
				return;
			}
			UnityEngine.Pool.ListPool<UIVertex>.Release(list);
		}
	}
}
