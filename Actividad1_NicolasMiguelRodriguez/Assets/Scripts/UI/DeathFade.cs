using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeathFade : MonoBehaviour
{
    [SerializeField] private Image fadeGroup;
    [SerializeField] private TMP_Text deathText;
    [SerializeField] private float duration = 1.5f;


    public void Play() 
    {

        Color color = fadeGroup.color;
        color.a = 0f;
        fadeGroup.color = color;

        fadeGroup.gameObject.SetActive(true);
        StartCoroutine(Fade());

    }

    private IEnumerator Fade() 
    {
        fadeGroup.raycastTarget = true;   
        Color color = fadeGroup.color;

        float time = 0f;

        while (time< duration) 
        {

            time += Time.unscaledDeltaTime;
            color.a = Mathf.Clamp01(time / duration);
            fadeGroup.color = color;
            deathText.alpha = color.a;
            yield return null;
        }
    
    }

}
