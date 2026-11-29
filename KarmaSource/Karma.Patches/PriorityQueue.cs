using System.Collections.Generic;

namespace Karma.Patches;

internal class PriorityQueue<T>
{
	private readonly List<T> myBackingStorage;

	private readonly IComparer<T> myComparer;

	public int Count => myBackingStorage.Count;

	public PriorityQueue(IComparer<T> comparer)
	{
		myComparer = comparer;
		myBackingStorage = new List<T>();
	}

	public void Enqueue(T value)
	{
		myBackingStorage.Add(value);
		SiftUp(myBackingStorage.Count - 1);
	}

	public T Dequeue()
	{
		if (myBackingStorage.Count != 0)
		{
			Swap(0, myBackingStorage.Count - 1);
			T result = myBackingStorage[myBackingStorage.Count - 1];
			myBackingStorage.RemoveAt(myBackingStorage.Count - 1);
			SiftDown(0);
			return result;
		}
		return default;
	}

	public T Peek()
	{
		if (myBackingStorage.Count == 0)
		{
			return default;
		}
		return myBackingStorage[0];
	}

	private void Swap(int i1, int i2)
	{
		T value = myBackingStorage[i1];
		T value2 = myBackingStorage[i2];
		myBackingStorage[i1] = value2;
		myBackingStorage[i2] = value;
	}

	private void SiftDown(int i)
	{
		int num = i * 2 + 1;
		int num2 = i * 2 + 2;
		if (num >= myBackingStorage.Count)
		{
			return;
		}
		T val = myBackingStorage[num];
		if (num2 < myBackingStorage.Count)
		{
			T y = myBackingStorage[num2];
			int num3 = myComparer.Compare(myBackingStorage[i], val);
			int num4 = myComparer.Compare(myBackingStorage[i], y);
			if (num3 > 0 || num4 > 0)
			{
				if (myComparer.Compare(val, y) <= 0)
				{
					Swap(i, num);
					SiftDown(num);
				}
				else
				{
					Swap(i, num2);
					SiftDown(num2);
				}
			}
		}
		else if (myComparer.Compare(myBackingStorage[i], val) > 0)
		{
			Swap(i, num);
		}
	}

	private void SiftUp(int i)
	{
		if (i != 0)
		{
			int num = (i - 1) / 2;
			if (myComparer.Compare(myBackingStorage[i], myBackingStorage[num]) < 0)
			{
				Swap(i, num);
				SiftUp(num);
			}
		}
	}
}
