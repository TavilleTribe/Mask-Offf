using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpriteColorParticle : MonoBehaviour
{
    public ParticleSystem ps;
    public SpriteRenderer sourceSprite;

    Texture2D tex;
    Color[] pixels;

    void Awake()
    {
        tex = sourceSprite.sprite.texture;
        pixels = tex.GetPixels();
    }

    private void Update()
    {
        if (Input.GetKeyDown (KeyCode.W))  
        {  
            Debug.Log("您按下了W键");
            Play();
        }  
    }

    public void Play()
    {
        var emitParams = new ParticleSystem.EmitParams();

        for (int i = 0; i < 100; i++)
        {
            Color c = pixels[Random.Range(0, pixels.Length)];
            emitParams.startColor = c;
            ps.Emit(emitParams, 1);
        }
    }
}
