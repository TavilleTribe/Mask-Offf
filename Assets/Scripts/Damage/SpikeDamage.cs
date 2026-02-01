using UnityEngine;

public class SpikeDamage : MonoBehaviour
{
    public int damage = 10;
    public float damageInterval = 0.5f; // 站在刺上每 0.5 秒掉一次血

    float lastDamageTime = -999f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
        {
            TryDamage();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
        {
            TryDamage();
        }
    }

    void TryDamage()
    {
        if (Time.time - lastDamageTime >= damageInterval)
        {
            lastDamageTime = Time.time;
            TakeDamage(damage);
        }
    }

    void TakeDamage(int dmg)
    {
        Debug.Log("玩家受到伤害: " + dmg);
        gameObject.GetComponent<PlayerController>().TakeDamage(dmg);
        Debug.Log("玩家受伤后血量"+gameObject.GetComponent<PlayerController>().GetCurrentHealth());
    }
}