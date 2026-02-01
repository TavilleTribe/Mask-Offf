using UnityEngine;
using System.Collections;

public enum Face
{
    Up,
    Down,
    Left,
    Right
}

public class PlayerDash : MonoBehaviour
{
    [Header("是否开启")]
    public bool enabled = true;
    
    [Header("属性")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.1f;
    public float dashCooldown = 0.1f;
    public GameObject afterImagePrefab;
    public float afterImageInterval = 0.05f;

    [Header("声音属性")]
    public AudioClip spawnSound;
    public float volume = 1f;

    private Rigidbody2D rb;
    private PlayerController player;
    [Header("状态Debug")]
    public bool isDashing = false;
    private Face face = Face.Right;
    private bool canDash = true;

    private int mouseButton = 1;
    

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (enabled)
        {
            float moveY = Input.GetAxisRaw("Vertical");
            float moveX = Input.GetAxisRaw("Horizontal");
            if (moveY > 0) face = Face.Up;
            else if (moveY < 0) face = Face.Down;
            if (moveX > 0) face = Face.Right;
            else if (moveX < 0) face = Face.Left;

            if (Input.GetMouseButtonDown(mouseButton) && canDash && !player.IsTyping())
            {
                Debug.Log("冲刺!!!");
                gameObject.GetComponent<AudioSource>().PlayOneShot(spawnSound, volume);
                StartCoroutine(DoDash());
            }
        }
    }

    private IEnumerator DoDash()
    {
        if (isDashing) yield break;

        isDashing = true;
        canDash = false;

        if (face == Face.Up || face == Face.Down)
        {
            float dir = face == Face.Up ? 1f : -1f;
            float originalGravity = rb.gravityScale;
            rb.gravityScale = 0;

            // 只在开始时设置一次 dash 速度
            rb.velocity = new Vector2(rb.velocity.x, dir * dashSpeed);

            // 残影另起协程，不修改速度
            StartCoroutine(SpawnAfterImages(dashDuration));

            // dash持续 dashDuration 时间
            yield return new WaitForSeconds(dashDuration);

            // dash结束
            rb.gravityScale = originalGravity;
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f); // 慢慢停
            isDashing = false;

            yield return new WaitForSeconds(dashCooldown);
            canDash = true;
        }
        else if (face == Face.Left || face == Face.Right)
        {
            float dir = face == Face.Right ? 1f : -1f;
            float originalGravity = rb.gravityScale;
            rb.gravityScale = 0;

            // 只在开始时设置一次 dash 速度
            rb.velocity = new Vector2(dir * dashSpeed, rb.velocity.y);

            // 残影另起协程，不修改速度
            StartCoroutine(SpawnAfterImages(dashDuration));

            // dash持续 dashDuration 时间
            yield return new WaitForSeconds(dashDuration);

            // dash结束
            rb.gravityScale = originalGravity;
            rb.velocity = new Vector2(rb.velocity.x * 0.5f, rb.velocity.y); // 慢慢停
            isDashing = false;

            yield return new WaitForSeconds(dashCooldown);
            canDash = true;
        }
    }


    private IEnumerator SpawnAfterImages(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            SpawnAfterImage();
            yield return new WaitForSeconds(afterImageInterval);
            elapsed += afterImageInterval;
        }
    }

    void SpawnAfterImage()
    {
        Vector3 offset = new Vector3(0, 0.01f, 0); // 防止Z-fighting或贴图重叠
        GameObject image = Instantiate(afterImagePrefab, transform.position + offset, transform.rotation);
        SpriteRenderer imageSr = image.GetComponent<SpriteRenderer>();
        SpriteRenderer playerSr = GetComponent<SpriteRenderer>();

        if (imageSr && playerSr)
        {
            imageSr.sprite = playerSr.sprite;

            // flipX 翻转
            imageSr.flipX = playerSr.flipX;

            // 同步缩放
            image.transform.localScale = transform.localScale;
        }
    }

    public bool IsDashing => isDashing;
}
