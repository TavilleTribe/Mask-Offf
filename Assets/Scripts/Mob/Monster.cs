using UnityEngine;

public class Monster : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int damage = 10;

    private Transform target;

    void OnEnable()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (!target) return;
        
        Vector2 dir = (target.position - transform.position).normalized;
        transform.position += (Vector3) (dir * moveSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>()?.TakeDamage(damage);
            
            //撞到玩家就回池
            MonsterPool.Instance.Return(gameObject);
        }
    }

    public void Die()
    {
        MonsterPool.Instance.Return(gameObject);
    }
}