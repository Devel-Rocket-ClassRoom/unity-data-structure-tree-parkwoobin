using UnityEngine;
using System.Collections.Generic;

public class PriorityQueue<TElement, TPriority>
{
    private List<(TElement Element, TPriority Priority)> queue = new List<(TElement, TPriority)>();
    public int Count => queue.Count;

    public void Enqueue(TElement element, TPriority priority)
    {
        queue.Add((element, priority));
        // Min-Heap: TPriority의 Default Comparer로 오름차순 정렬
        if (queue.Count > 1)
        {
            queue.Sort((a, b) => Comparer<TPriority>.Default.Compare(a.Priority, b.Priority));
        }
    }

    public TElement Dequeue()
    {
        if (queue.Count == 0)
        {
            throw new System.InvalidOperationException("큐가 비어 있습니다.");
        }
        var element = queue[0].Element; // 최소 우선순위(가장 작은 priority 값) 요소 반환

        // 맨 아래 요소를 맨 위 [0]으로 옮기기
        queue[0] = queue[queue.Count - 1];
        queue.RemoveAt(queue.Count - 1);

        // 다시 정렬
        if (queue.Count > 0)
        {
            queue.Sort((a, b) => Comparer<TPriority>.Default.Compare(a.Priority, b.Priority));
        }

        return element;
    }

    public TElement Peek()
    {
        if (queue.Count == 0)
        {
            throw new System.InvalidOperationException("큐가 비어 있습니다.");
        }
        return queue[0].Element;
    }

    public void Clear()
    {
        queue.Clear();
    }

    public List<(TElement Element, TPriority Priority)> GetQueue()
    {
        return queue;
    }
}
