using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TMPTypewriter : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    [Tooltip("每个字符显示间隔（秒）")]
    public float charInterval = 0.05f;

    public string text;
    
    [Header("对话音效")]
    public AudioClip audioClip;

    private Coroutine typingCoroutine;
    private string fullText;
    private bool isTyping;
    private bool finished;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GameObject.Find("Jiba").GetComponent<AudioSource>(); 
        if (textUI == null)
            textUI = GetComponent<TextMeshProUGUI>();
    }

    public void StartTyping(string text)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        fullText = text;
        typingCoroutine = StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        finished = false;
        isTyping = true;
        textUI.text = "";

        foreach (char c in fullText)
        {
            textUI.text += c;
            audioSource.PlayOneShot(audioClip);
            yield return new WaitForSeconds(charInterval);
        }

        finished = true;
    }

    public void Skip()
    {
        if (!isTyping) return;

        StopCoroutine(typingCoroutine);
        textUI.text = fullText;
        isTyping = false;
    }

    public bool IsFinished()
    {
        return finished;
    }
    
    public bool IsTyping()
    {
        return isTyping;
    }
    
    public void End()
    {
        isTyping = false;
    }
}
