using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class MonsterSpawner : MonoBehaviour
{
    [Header("刷怪笼参数")]
    public float spawnInterval = 3f;
    public int spawnCount = 10;
    public float radius = 5f;
    
    private Transform player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        InvokeRepeating(nameof(Spawn), 1f, spawnInterval);
    }

    void Spawn()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 pos = (Vector2) player.position + Random.insideUnitCircle * radius;
            MonsterPool.Instance.Get(pos);
        }
    }
}