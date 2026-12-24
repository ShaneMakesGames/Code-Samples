using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.EventSystems;

public class GearScreenUIContainer : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Image outline;
    public Image darkenImage;
    public int gearScreenIndex;

    public Color hoveredColor;
    public Color selectedColor;
    public bool isSelected;

    public void OnPointerClick(PointerEventData eventData)
    {
        MainMenuManager.OnClickedGearScreenContainer(gearScreenIndex);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isSelected) return;

        outline.color = hoveredColor;
        MainMenuManager.singleton.StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outline, 1, 0.15f));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isSelected) return;

        MainMenuManager.singleton.StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outline, 0, 0.15f));
    }

    public void OnSelected()
    {
        isSelected = true;
        outline.color = selectedColor;
        MainMenuManager.singleton.StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outline, 1, 0.15f));
        MainMenuManager.singleton.StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(darkenImage, 0, 0.15f));
    }

    public void OnDeselected()
    {
        isSelected = false;
        MainMenuManager.singleton.StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outline, 0, 0.15f));
        MainMenuManager.singleton.StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(darkenImage, 0.75f, 0.15f));
    }
}