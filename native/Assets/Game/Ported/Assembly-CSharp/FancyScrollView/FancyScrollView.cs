// Ported from the 2.1 arm64 build (FancyScrollView.FancyScrollView<TData, TContext> via the shared <object, object>
// instantiation, FancyScrollView<TData>). All methods ported. The game's fork of the open-source FancyScrollView adds
// sibling-index ordering in UpdatePosition (cells nearer the centre are drawn on top).
using System.Collections.Generic;
using UnityEngine;

namespace FancyScrollView
{
	public abstract class FancyScrollView<TData, TContext> : MonoBehaviour where TContext : class
	{
		[SerializeField]
		[Range(float.Epsilon, 1f)]
		public float cellInterval;

		[SerializeField]
		[Range(0f, 1f)]
		public float cellOffset;

		[SerializeField]
		public bool loop;

		[SerializeField]
		public GameObject cellBase;

		[SerializeField]
		public Transform cellContainer;

		private readonly List<FancyScrollViewCell<TData, TContext>> cells = new List<FancyScrollViewCell<TData, TContext>>();

		private float currentPosition;

		protected List<TData> cellData = new List<TData>();

		protected TContext Context { get; private set; }

		protected void SetContext(TContext context)
		{
			Context = context;
			for (int i = 0; i < cells.Count; i++)
			{
				cells[i].SetContext(context);
			}
		}

		protected void UpdateContents()
		{
			UpdatePosition(currentPosition, true);
		}

		protected void UpdatePosition(float position, bool forceUpdateContents = false)
		{
			currentPosition = position;
			float visibleMinPosition = position - cellOffset / cellInterval;
			float firstPosition = (Mathf.Ceil(visibleMinPosition) - visibleMinPosition) * cellInterval;
			int firstIndex = Mathf.CeilToInt(visibleMinPosition);
			int count = 0;
			if (firstPosition <= 1f)
			{
				for (float p = firstPosition; p <= 1f; p += cellInterval)
				{
					if (count >= cells.Count)
					{
						cells.Add(CreateCell());
					}
					count++;
				}
			}
			count = 0;
			if (firstPosition <= 1f)
			{
				int siblingIndex = 0;
				for (float p = firstPosition; p <= 1f; p += cellInterval)
				{
					int dataIndex = firstIndex + count;
					int cellIndex = GetCircularIndex(dataIndex, cells.Count);
					FancyScrollViewCell<TData, TContext> cell = cells[cellIndex];
					UpdateCell(cell, dataIndex, forceUpdateContents);
					// The fork's addition: cells up to the centre go on top in order, cells after it below.
					siblingIndex += (dataIndex <= Mathf.RoundToInt(position)) ? 1 : -1;
					cell.transform.SetSiblingIndex(siblingIndex);
					if (cell.gameObject.activeSelf)
					{
						cell.UpdatePosition(p);
					}
					count++;
				}
			}
			for (; count < cells.Count; count++)
			{
				int cellIndex = GetCircularIndex(firstIndex + count, cells.Count);
				cells[cellIndex].SetVisible(false);
			}
		}

		private void UpdateCell(FancyScrollViewCell<TData, TContext> cell, int dataIndex, bool forceUpdateContents = false)
		{
			if (loop)
			{
				dataIndex = GetCircularIndex(dataIndex, cellData.Count);
			}
			else if (dataIndex < 0 || dataIndex > cellData.Count - 1)
			{
				cell.SetVisible(false);
				return;
			}
			if (!forceUpdateContents && cell.DataIndex == dataIndex && cell.IsVisible)
			{
				return;
			}
			cell.DataIndex = dataIndex;
			cell.SetVisible(true);
			cell.UpdateContent(cellData[dataIndex]);
		}

		private FancyScrollViewCell<TData, TContext> CreateCell()
		{
			GameObject cellObject = Object.Instantiate(cellBase, cellContainer);
			FancyScrollViewCell<TData, TContext> cell = cellObject.GetComponent<FancyScrollViewCell<TData, TContext>>();
			cell.SetContext(Context);
			cell.SetVisible(false);
			cell.DataIndex = -1;
			return cell;
		}

		private int GetCircularIndex(int index, int maxSize)
		{
			if (index < 0)
			{
				return maxSize - 1 + (index + 1) % maxSize;
			}
			return index % maxSize;
		}
	}

	public abstract class FancyScrollView<TData> : FancyScrollView<TData, FancyScrollViewNullContext>
	{
	}
}
