using System.Collections.Generic;
using UnityEngine;

public class AfterImagePool : MonoBehaviour
{
    public SwordAfterImage prefab;
    public int poolSize = 20;

    private Queue<SwordAfterImage> pool = new Queue<SwordAfterImage>();

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var ai = Instantiate(prefab, transform);
            ai.gameObject.SetActive(false);
            pool.Enqueue(ai);
        }
    }

    public SwordAfterImage Get()
    {
        var ai = pool.Dequeue();
        pool.Enqueue(ai);
        return ai;
    }
}