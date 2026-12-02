// Ported from the 2.1 arm64 build (FancyScrollView.FancyScrollViewCell<TData, TContext> via the shared <object, object>
// instantiation, FancyScrollViewCell<TData>). All methods ported.
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyScrollViewCell<TData, TContext> : MonoBehaviour where TContext : class
	{
		public int DataIndex { get; set; }

		public virtual bool IsVisible
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		protected TContext Context { get; private set; }

		public virtual void SetContext(TContext context)
		{
			Context = context;
		}

		public virtual void SetVisible(bool visible)
		{
			base.gameObject.SetActive(visible);
		}

		public virtual void UpdateContent(TData itemData)
		{
		}

		public virtual void UpdatePosition(float position)
		{
		}
	}

	public abstract class FancyScrollViewCell<TData> : FancyScrollViewCell<TData, FancyScrollViewNullContext>
	{
	}
}
