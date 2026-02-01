using UnityEngine;
using System.Collections;

public class FlyingSword : MonoBehaviour
{
    [Header("移动")]
    public float flySpeed = 10f;
    public float stabSpeed = 25f;
    public float hoverHeight = 0.8f;

    [Header("旋转")]
    public float spinSpeed = 720f;

    [Header("锁定")]
    public float lockTime = 0.25f; // 悬停锁定时间（关键帅点）
    
    [Header("蓄力贯穿")]
    public float windUpHeight = 0.8f;   // 向上退多少
    public float windUpTime = 0.15f;    // 蓄力时间
    public float overStabDepth = 0.75f;  // 贯穿多深
    
    [Header("残影")]
    public float afterImageInterval = 0.03f;
    private AfterImagePool afterImagePool;

    [Header("音效")] 
    public AudioClip swordHit;

    private SpriteRenderer sr;
    private bool isStabbing;
    
    private bool canSpin = true;
    private Transform target;

    public void Init(Transform player, Transform target)
    {
        this.target = target;
        StartCoroutine(SwordRoutine());
    }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        afterImagePool = FindObjectOfType<AfterImagePool>();
    }
    
    void Update()
    {
        if (canSpin)
        {
            // 持续自旋（直到锁定结束）
            transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
        }
    }

    IEnumerator SwordRoutine()
    {
        if (target == null)
        {
            Destroy(gameObject);
            yield break;
        }

        // 飞到怪物头顶
        Vector3 hoverPos = target.position + Vector3.up * hoverHeight;

        while (Vector2.Distance(transform.position, hoverPos) > 0.05f)
        {
            if (target == null) yield break;

            transform.position = Vector3.MoveTowards(
                transform.position,
                hoverPos,
                flySpeed * Time.deltaTime
            );
            yield return null;
        }

        // 锁定滞留
        float lockTimer = 0f;
        while (lockTimer < lockTime)
        {
            if (target == null) yield break;

            transform.position = target.position + Vector3.up * hoverHeight;
            lockTimer += Time.deltaTime;
            yield return null;
        }
        
        // 锁定结束
        canSpin = false;

        // 3️⃣ 向上退一点（蓄力）
        Vector3 windUpPos = target.position + Vector3.up * (hoverHeight + windUpHeight);
        float t = 0f;
        

        while (t < windUpTime)
        {
            if (target == null) yield break;

            transform.position = Vector3.Lerp(
                target.position + Vector3.up * hoverHeight,
                windUpPos,
                t / windUpTime
            );

            t += Time.deltaTime;
            yield return null;
        }
        
        // 确保竖直朝下（你贴图是朝下的）
        transform.rotation = Quaternion.identity;
        
        isStabbing = true;
        StartCoroutine(SpawnAfterImages());

        // 向下贯穿刺击
        Vector3 stabEndPos = target.position + Vector3.down * overStabDepth;

        while (Vector2.Distance(transform.position, stabEndPos) > 0.02f)
        {
            if (target == null) yield break;

            transform.position = Vector3.MoveTowards(
                transform.position,
                stabEndPos,
                stabSpeed * Time.deltaTime
            );
            yield return null;
        }

        // 命中 & 结束
        isStabbing = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<AudioSource>().PlayOneShot(swordHit);
        target.GetComponent<Monster>()?.Die();

        Destroy(gameObject);
    }
    
    IEnumerator SpawnAfterImages()
    {
        while (isStabbing)
        {
            var ai = afterImagePool.Get();

            ai.Init(
                sr.sprite,
                transform.position,
                transform.rotation,
                new Color(1f, 1f, 1f, 0.75f) // 初始透明度
            );

            yield return new WaitForSeconds(afterImageInterval);
        }
    }


}
