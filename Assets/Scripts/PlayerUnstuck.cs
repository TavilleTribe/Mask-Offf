using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerUnstuck : MonoBehaviour
{
    public float pushDistance = 0.2f; // 推开的最小距离
    public LayerMask obstacleLayer;   // 哪些层算障碍

    private Rigidbody2D rb;
    private Collider2D col;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        // 检测玩家是否被卡住
        Collider2D overlap = Physics2D.OverlapBox(col.bounds.center, col.bounds.size, 0f, obstacleLayer);
        if (overlap != null)
        {
            PushOut(overlap);
        }
    }

    void PushOut(Collider2D obstacle)
    {
        // 计算从障碍中心到玩家的向量
        Vector2 dir = ((Vector2)transform.position - (Vector2)obstacle.bounds.center).normalized;

        if (dir == Vector2.zero) dir = Vector2.up; // 避免零向量

        // 强制位移
        rb.position += dir * pushDistance;

        // 可选：让速度清零防止卡住再次被吸进去
        rb.velocity = Vector2.zero;
    }
}