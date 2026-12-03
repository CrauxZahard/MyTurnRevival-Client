// Ported from the 2.1 arm64 build (ObjectPool<T>, from the shared ObjectPool<object> instantiation). All methods
// ported, incl. the ctor field initializers (lookForTable, pool, free-index stack).
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T>
{
	private Dictionary<string, int> mLookForTable = new Dictionary<string, int>();

	private List<T> mPool = new List<T>();

	private Stack<int> mEmptyIndexStack = new Stack<int>();

	public int Count
	{
		get
		{
			return mPool.Count - mEmptyIndexStack.Count;
		}
	}

	public List<T> pool
	{
		get
		{
			return mPool;
		}
	}

	public Dictionary<string, int> lookForTable
	{
		get
		{
			return mLookForTable;
		}
	}

	public bool AddObject(string key, T obj)
	{
		int index = -1;
		if (mLookForTable.TryGetValue(key, out index))
		{
			Debug.LogWarningFormat("Insert To Pool Error, data is exist. key == {0}", key);
			return false;
		}
		if (mEmptyIndexStack.Count != 0)
		{
			index = mEmptyIndexStack.Pop();
			mPool[index] = obj;
		}
		else
		{
			mPool.Add(obj);
			index = mPool.Count - 1;
		}
		mLookForTable.Add(key, index);
		return true;
	}

	public bool RemoveObject(string key)
	{
		int index = -1;
		if (!mLookForTable.TryGetValue(key, out index))
		{
			return false;
		}
		mLookForTable.Remove(key);
		mPool[index] = default(T);
		mEmptyIndexStack.Push(index);
		return true;
	}

	public T GetObject(string key)
	{
		int index = -1;
		if (mLookForTable.TryGetValue(key, out index))
		{
			return mPool[index];
		}
		return default(T);
	}

	public int GetIndex(string key)
	{
		int index = -1;
		if (mLookForTable.TryGetValue(key, out index))
		{
			return index;
		}
		return -1;
	}

	public T GetObject(int Index)
	{
		if (Index >= 0 && Index < mPool.Count)
		{
			return mPool[Index];
		}
		return default(T);
	}

	public void Clear()
	{
		mLookForTable.Clear();
		mPool.Clear();
		mEmptyIndexStack.Clear();
	}
}
