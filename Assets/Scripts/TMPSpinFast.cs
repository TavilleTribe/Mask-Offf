using UnityEngine;

public class TMPSpinFast : MonoBehaviour
{
    public float speed = 720f; // 每秒 720°，两圈，非常离谱

    void Update()
    {
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }
}