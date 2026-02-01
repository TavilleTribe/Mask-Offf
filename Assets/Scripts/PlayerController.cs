using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using Random = System.Random;

public class PlayerController : MonoBehaviour
{
    [Header("当前状态")]
    public int currentHealth;
    public int currentSanity;
    
    [Header("基础属性")]
    public int maxHealth = 100;
    public int maxSanity = 100;
    public float speed = 5.0f;
    public int sanityLoss = 5;
    public int sanityRevive = 3;
    
    [Header("对话框")] 
    public GameObject dialogImage;

    [Header("世界")] 
    public GameObject spawnPoint;
    public GameObject normalGrid;
    public GameObject weirdGrid;

    [Header("受伤音效集")]
    public List<AudioClip> damageSoundList;
    
    [Header("面具音效")]
    public AudioClip wearMask;
    public AudioClip maskOff;

    [Header("状态栏")] 
    public GameObject goodBar;
    public GameObject badBar;
    public GameObject healthBar;
    public GameObject sanityBar;

    [Header("刷怪笼")] 
    public GameObject spawner;
    
    private Random rnd;
    private Vector2 lookDirection;
    
    private RectTransform healthBarRect;
    private RectTransform sanityBarRect;
    private Animator animator;
    private AudioSource audioSource;
    private MaskWorldController maskWorldController;
    private CinemachineImpulseSource impulseSource;
    private Rigidbody2D rb;
    private PlayerDash dash;
    private TMPTypewriter typewriter;
    private PlayerDeath playerDeath;
    private MonsterSpawner monsterSpawner;
    
    void Start()
    {
        rnd = new Random();
        lookDirection = new Vector2(0, -1);
        
        healthBarRect = healthBar.GetComponent<RectTransform>();
        sanityBarRect = sanityBar.GetComponent<RectTransform>();
        
        animator = GetComponent<Animator>(); 
        audioSource = GetComponent<AudioSource>();
        maskWorldController = GetComponent<MaskWorldController>();
        impulseSource =  GetComponent<CinemachineImpulseSource>();
        rb = GetComponent<Rigidbody2D>();
        dash = GetComponent<PlayerDash>();
        typewriter =  dialogImage.GetComponentInChildren<TMPTypewriter>();
        playerDeath = GetComponent<PlayerDeath>();
        monsterSpawner = spawner.GetComponent<MonsterSpawner>();
        
        currentHealth = maxHealth;
        currentSanity = maxSanity;
        
        normalGrid.SetActive(true);
        weirdGrid.SetActive(false);

        StartCoroutine(SanTick());
    }

    private void Update()
    {
        MaskChange();
        
        healthBarRect.sizeDelta = new Vector2(currentHealth, healthBarRect.sizeDelta.y);
        sanityBarRect.sizeDelta = new Vector2(currentSanity, sanityBarRect.sizeDelta.y);
        
        if (currentHealth <= 0)
        {
            if (playerDeath != null)
            {
                playerDeath.Die();
                goodBar.SetActive(true);
                badBar.SetActive(false);
                animator.SetTrigger("MaskOffTrigger");
                audioSource.PlayOneShot(maskOff);
                maskWorldController.RemoveMask();
                normalGrid.SetActive(true);
                weirdGrid.SetActive(false);
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            StartDialog(typewriter.text);
        }
        
        if (Input.GetKeyDown(KeyCode.R) && playerDeath.isDead)
        {
            playerDeath.Revive();
            EndDialog();
        }
        
        if (Input.GetKeyDown(KeyCode.Space) && typewriter.IsFinished())
        {
            if (playerDeath.isDead)
            {
                return;
            }
            EndDialog();
        }
    }
    
    private void FixedUpdate()
    {
        if (typewriter != null && typewriter.IsTyping())
        {
            return;
        }
        if (dash != null && dash.isDashing)
        {
            return;
        }
        if (playerDeath != null && playerDeath.isDead)
        {
            return;
        }
        
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        Vector2 move = new Vector2(horizontal, vertical);

        if (!Mathf.Approximately(move.x, 0) || Mathf.Approximately(move.y, 0))
        {
            lookDirection.Set(move.x, move.y);
            lookDirection.Normalize();
        }
        
        animator.SetFloat("Horizontal", move.x);
        animator.SetFloat("Vertical", move.y);
        
        animator.SetFloat("MoveValue", move.magnitude);
        
        rb.velocity = new Vector2(horizontal * speed, vertical * speed);
    }

    private void MaskChange()
    {
        float scroll = Input.mouseScrollDelta.y;

        if (scroll > 0)
        {
            if (!maskWorldController.isWearingMask)
            {
                goodBar.SetActive(false);
                badBar.SetActive(true);
                animator.SetTrigger("MaskOnTrigger");
                audioSource.PlayOneShot(wearMask);
                maskWorldController.WearMask();
                normalGrid.SetActive(false);
                weirdGrid.SetActive(true);
            }
        }
        else if (scroll < 0)
        {
            if (maskWorldController.isWearingMask)
            {
                goodBar.SetActive(true);
                badBar.SetActive(false);
                animator.SetTrigger("MaskOffTrigger");
                audioSource.PlayOneShot(maskOff);
                maskWorldController.RemoveMask();
                normalGrid.SetActive(true);
                weirdGrid.SetActive(false);
            }
        }
    }
    
    public void StartDialog(string text)
    {
        dialogImage.SetActive(true);
        typewriter.StartTyping(text);
        rb.velocity = Vector2.zero;
    }

    private void EndDialog()
    {
        typewriter.End();
        dialogImage.SetActive(false);
    }
    
    public void TakeDamage(int damage)
    {
        if (dash.isDashing)
        {
            return;
        }
        currentHealth -= damage;
        audioSource.PlayOneShot(damageSoundList[rnd.Next(0, damageSoundList.Count)]);
        impulseSource.GenerateImpulse();
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public void TakeSanity(int sanity)
    {
        currentSanity -= sanity;
    }

    public int GetCurrentSanity()
    {
        return currentSanity;
    }
    
    public bool IsTyping()
    {
        return typewriter.IsTyping();
    }
    
    public Vector2 GetSpawnPoint()
    {
        return spawnPoint.transform.position;
    }
    
    private IEnumerator SanTick()
    {
        while (true)
        {
            if (maskWorldController.isWearingMask)
            {
                currentSanity -= sanityLoss;
                currentSanity = Mathf.Max(currentSanity, 0); // 防止负数
                
                if (currentSanity >= 100)
                {
                    monsterSpawner.radius = 8;
                    monsterSpawner.spawnCount = 3;
                    monsterSpawner.spawnInterval = 10;
                }
                else if (currentSanity >= 75)
                {
                    monsterSpawner.radius = 6;
                    monsterSpawner.spawnCount = 4;
                    monsterSpawner.spawnInterval = 7;
                }
                else if (currentSanity >= 50)
                {
                    monsterSpawner.radius = 4;
                    monsterSpawner.spawnCount = 6;
                    monsterSpawner.spawnInterval = 4;
                }
                else if (currentSanity >= 10)
                {
                    monsterSpawner.radius = 3;
                    monsterSpawner.spawnCount = 6;
                    monsterSpawner.spawnInterval = 1;
                }
            }
            else
            {
                currentSanity += sanityRevive;
                currentSanity = Mathf.Min(currentSanity, 100);
            }
            yield return new WaitForSeconds(1f); // 每秒扣一次
        }
    }
}
