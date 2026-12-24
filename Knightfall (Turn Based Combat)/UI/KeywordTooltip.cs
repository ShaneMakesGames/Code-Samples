using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class KeywordTooltip : MonoBehaviour
{
    public bool isDisplayingTooltip;
    public bool isDisplayingStatusFromActiveHeroElements;

    public GameObject tooltipElements;

    public TextMeshProUGUI headerText;
    public TextMeshProUGUI descriptionText;

    private Coroutine openAnimationCoroutine;

    public void SetupTooltip(string displayName, string description, Vector3 tooltipPos)
    {
        headerText.text = displayName;
        descriptionText.text = description;

        transform.position = tooltipPos;

        if (openAnimationCoroutine != null) StopCoroutine(openAnimationCoroutine);
        openAnimationCoroutine = StartCoroutine(OpenTooltipAnimationCoroutine());

        isDisplayingTooltip = true;
    }

    private IEnumerator OpenTooltipAnimationCoroutine()
    {
        LeanTween.scale(tooltipElements, Vector3.one * 1.2f, 0.1f);
        yield return new WaitForSeconds(0.1f);
        LeanTween.scale(tooltipElements, Vector3.one, 0.075f);
        
        openAnimationCoroutine = null;
    }

    public void DisableTooltip()
    {
        isDisplayingStatusFromActiveHeroElements = false;
        if (openAnimationCoroutine != null) StopCoroutine(openAnimationCoroutine);
        LeanTween.cancel(tooltipElements);
        LeanTween.scale(tooltipElements, Vector3.zero, 0.075f);

        isDisplayingTooltip = false;
    }
}