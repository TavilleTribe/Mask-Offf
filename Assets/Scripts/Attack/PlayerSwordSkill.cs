using UnityEngine;

public class PlayerSwordSkill : MonoBehaviour
{
    public GameObject swordPrefab;
    public float detectRadius = 3f;
    public LayerMask monsterLayer;
    public AudioClip swordOut;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryCastSword();
        }
    }

    void TryCastSword()
    {
        Collider2D[] monsters = Physics2D.OverlapCircleAll(
            transform.position,
            detectRadius,
            monsterLayer
        );

        if (monsters.Length == 0) return;

        // 找最近的怪物
        Collider2D closest = null;
        float minDist = float.MaxValue;

        foreach (var m in monsters)
        {
            float d = Vector2.Distance(transform.position, m.transform.position);
            if (d < minDist)
            {
                minDist = d;
                closest = m;
            }
        }

        if (closest == null) return;

        gameObject.GetComponent<AudioSource>().PlayOneShot(swordOut);
        
        // 生成飞剑
        GameObject sword = Instantiate(
            swordPrefab,
            transform.position,
            Quaternion.identity
        );

        sword.GetComponent<FlyingSword>()
            .Init(transform, closest.transform);
    }

    // 调试范围
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
    }
}