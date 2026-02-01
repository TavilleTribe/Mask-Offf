using UnityEngine;
using System.Collections;

public class MaskWorldController : MonoBehaviour
{
    public bool isWearingMask = false;
    public Material postEffectMat;
    
    [Range(0,1)]
    public float maskBlend = 0f;

    public float transitionTime = 0.6f;

    Coroutine currentRoutine;

    public void WearMask()
    {
        SwitchWorld(1);
        isWearingMask = true;
    }

    public void RemoveMask()
    {
        SwitchWorld(0);
        isWearingMask = false;
    }

    void SwitchWorld(int mode)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(BlendRoutine(mode));
    }

    IEnumerator BlendRoutine(int targetMode)
    {
        postEffectMat.SetInt("_WorldMode", targetMode);

        float start = maskBlend;
        float end = targetMode == 1 ? 1f : 0f;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / transitionTime;
            maskBlend = Mathf.Lerp(start, end, t);

            postEffectMat.SetFloat("_MaskBlend", maskBlend);
            yield return null;
        }

        maskBlend = end;
        postEffectMat.SetFloat("_MaskBlend", maskBlend);
    }
}