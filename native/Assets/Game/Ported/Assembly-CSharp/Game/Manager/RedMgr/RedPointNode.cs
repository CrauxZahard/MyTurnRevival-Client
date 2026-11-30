// Ported from the 2.1 arm64 IL2CPP code (Game.Manager.RedMgr.RedPointNode: all methods + the dicChilds initializer).
// Nothing left PORT?.
using System.Collections.Generic;
using UnityEngine;

namespace Game.Manager.RedMgr
{
	public class RedPointNode
	{
		public string nodeName;

		public int pointNum;

		public RedPointNode parent;

		public RedPointManager.OnPointNumChange numChangeFunc;

		public RedPointType redPointType;

		public Dictionary<string, RedPointNode> dicChilds = new Dictionary<string, RedPointNode>();

		public void SetRedPointNum(int num, RedPointType type)
		{
			if (dicChilds.Count > 0)
			{
				Debug.LogError("Only Can Set Leaf Node!");
				return;
			}
			ChangeCurPointNum(num, type);
		}

		public void ShowNodePointNum()
		{
			if (numChangeFunc != null)
			{
				numChangeFunc(this);
			}
		}

		private void ChangeCurPointNum(int num, RedPointType type)
		{
			if (pointNum != num)
			{
				redPointType = type;
				pointNum = num;
				if (numChangeFunc != null)
				{
					numChangeFunc(this);
				}
			}
			else if (redPointType != type)
			{
				redPointType = type;
				if (numChangeFunc != null)
				{
					numChangeFunc(this);
				}
			}
			if (parent != null)
			{
				parent.ChangePrePointNum();
			}
		}

		private void ChangePrePointNum()
		{
			int num = 0;
			RedPointType type = (RedPointType)0;
			foreach (RedPointNode child in dicChilds.Values)
			{
				num += child.pointNum;
				if (child.pointNum >= 1 && type != child.redPointType)
				{
					// types above 2 always win; types 1..2 only replace "none"; otherwise the mix resets to 0
					int c = (int)child.redPointType;
					type = (c > 2 || type == 0) ? child.redPointType : (RedPointType)0;
				}
			}
			ChangeCurPointNum(num, type);
		}

		private void NotifyPointNumChange()
		{
			if (numChangeFunc != null)
			{
				numChangeFunc(this);
			}
		}
	}
}
