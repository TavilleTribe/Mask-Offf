using UnityEngine;
using System.Collections;

public class PlayerDeath : MonoBehaviour
{
    [Header("死亡效果")]
    public float fadeDuration = 0.5f; // 渐红时间
    public float rotateDuration = 0.5f; // 旋转倒地时间
    public float rotateAngle = 90f; // 倒地角度
    public bool triggerGameOver = true;

    private SpriteRenderer sr;
    public bool isDead = false;
    
    private PlayerController playerController;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        playerController = GetComponent<PlayerController>();
        if (sr == null)
        {
            Debug.LogError("PlayerDeath 需要挂在有 SpriteRenderer 的物体上！");
        }
    }
    
    public void Die()
    {
        if (isDead) return;

        isDead = true;
        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        Color originalColor = sr.color;
        float elapsed = 0f;

        // 记录初始旋转
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = Quaternion.Euler(0, 0, rotateAngle);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            // 渐红
            Color newColor = Color.Lerp(originalColor, Color.red, t);
            sr.color = newColor;

            // 旋转倒地
            transform.rotation = Quaternion.Slerp(startRotation, endRotation, t);

            yield return null;
        }

        // 确保最终状态
        sr.color = Color.red;
        transform.rotation = endRotation;

        // 停止玩家操作
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true; // 防止掉落
        }

        var playerDash = GetComponent<PlayerDash>();
        if (playerDash != null) playerDash.enabled = false;
        
        playerController.StartDialog("You SUCK! Whether having the MASK,YOU SUCK!!!");
    }
    
    public void Revive()
    {
        if (!isDead) return;

        isDead = false;

        // 先重置颜色和旋转
        sr.color = Color.white;
        transform.rotation = Quaternion.identity;
        
        playerController.currentHealth = playerController.maxHealth;
        playerController.currentSanity = playerController.maxSanity;

        // 停顿一帧，确保协程结束
        StartCoroutine(EnableControlsNextFrame());
    }

    private IEnumerator EnableControlsNextFrame()
    {
        yield return null;

        // 恢复玩家控制
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.velocity = Vector2.zero;
        }

        var playerDash = GetComponent<PlayerDash>();
        if (playerDash != null) playerDash.enabled = true;
        
        transform.position = playerController.GetSpawnPoint();
    }


}
