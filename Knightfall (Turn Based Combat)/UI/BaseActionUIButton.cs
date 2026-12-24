using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public enum BaseActionTypes
{
    ATTACK,
    GUARD,
    SKILLS,
    ITEMS
}

public class BaseActionUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public BaseActionTypes myAction;
    public bool isCurrentlyHoveredOver;
    public Image outlineImage;
    public Color hoverStateColor;
    public Color targetingStateColor;

    public Vector2Int positionInGrid;

    public void OnDeselected()
    {
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 0, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnSelected()
    {
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (BattleManager.AnyQueuedCoroutinesRunning()) return;

        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (BattleUI.targetingForUniversalAction) return;

        BattleManager.OnConfirm();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isCurrentlyHoveredOver = true;
        BattleUI.OnCursorHoveredOverActionButton(this);

        if (BattleManager.AnyQueuedCoroutinesRunning()) return;
        if (BattleUI.targetingForUniversalAction) return;

        BattleUI.selectedActionButton = this;
        
        SetOutlineColorToHoverState();
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isCurrentlyHoveredOver = false;
        BattleUI.OnCursorStoppedHoveringActionButton();
    }

    public void SetOutlineColorToHoverState()
    {
        outlineImage.color = hoverStateColor;
    }

    public void SetOutlineToTargetingMode()
    {
        outlineImage.color = targetingStateColor;
    }

    public void InstantlyDisableOutlineAlpha()
    {
        outlineImage.color = new Color(1, 1, 1, 0);
    }

    public void FadeOutlineAlphaOut()
    {
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 0, SkillUIButton.FADE_ALPHA_TIME));
    }
}