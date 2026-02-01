using UnityEngine;

public class SwordAfterImage : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color color;

    [Header("属性")]
    public float fadeSpeed = 10f;

    private float alpha;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // ⭐ 由外部调用初始化
    public void Init(Sprite sprite, Vector3 pos, Quaternion rot, Color baseColor)
    {
        transform.position = pos;
        transform.rotation = rot;

        sr.sprite = sprite;

        alpha = baseColor.a;
        color = baseColor;
        sr.color = color;

        gameObject.SetActive(true);
    }

    private void Update()
    {
        alpha -= fadeSpeed * Time.deltaTime;
        color.a = alpha;
        sr.color = color;

        if (alpha <= 0f)
        {
            gameObject.SetActive(false); // 回池
        }
    }
}