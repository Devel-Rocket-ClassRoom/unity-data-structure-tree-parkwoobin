using UnityEngine;
using System.Collections.Generic;
using Unity.Mathematics;

public class PriorityQueueTester : MonoBehaviour
{
    [SerializeField] private GameObject _nodePrefab;
    private PriorityQueue<string, int> pq;
    private readonly List<GameObject> spawnedNodes = new List<GameObject>();
    private int Count;

    private void Start()
    {
        pq = new PriorityQueue<string, int>();
        pq.Enqueue("0", 1);
        pq.Enqueue("1", 3);
        pq.Enqueue("2", 5);
        pq.Enqueue("3", 7);
        pq.Enqueue("4", 4);
        pq.Enqueue("5", 8);
        pq.Enqueue("6", 2);
        Debug.Log($"초기 큐 크기: {pq.Count}\n큐 배열: {string.Join(", ", pq.GetQueue())}");
        // RefreshVisual();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            //  큐 추가
            pq.Enqueue($"{pq.Count}", UnityEngine.Random.Range(1, 10));
            Debug.Log($"Enqueue: {Count}, Remaining: {pq.Count}\n큐 배열: {string.Join(", ", pq.GetQueue())}");
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            // 큐 제거
            var dequeued = pq.Dequeue();
            Debug.Log($"Dequeue: {dequeued}, Remaining: {pq.Count}\n큐 배열: {string.Join(", ", pq.GetQueue())}");
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            // 큐 클리어
            pq.Clear();
            Debug.Log("Queue cleared!\n큐 배열: Empty");
        }
    }




}
