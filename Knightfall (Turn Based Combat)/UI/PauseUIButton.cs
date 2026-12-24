using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    public Image outlineImage;
    public int buttonIndex;

    public void OnDeselected()
    {
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 0, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnSelected()
    {
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void InstantlyDisableOutlineAlpha()
    {
        outlineImage.color = new Color(1, 1, 1, 0);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        PauseMenu.singleton.OnConfirm();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PauseMenu.singleton.SetSelectedButton(this);
    }
}