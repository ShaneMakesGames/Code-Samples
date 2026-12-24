using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ItemUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Item myItem;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI quantityText;

    public Image outlineImage;
    public Color hoverStateColor;
    public Color targetingStateColor;

    public int itemIndex;
    public void UpdateFromItemData(Item newItem)
    {
        myItem = newItem;

        nameText.text = StringManager.GetString(StringManager.ITEM + myItem.myItemType.ToString().ToLowerInvariant() + StringManager.NAME);
        descriptionText.text = StringManager.GetString(StringManager.ITEM + myItem.myItemType.ToString().ToLowerInvariant() + StringManager.DESCRIPTION);
        UpdateQuantityText();
    }

    public void SetDescriptionText(string descString)
    {
        descriptionText.text = StringManager.GetString(descString);
    }

    public void UpdateQuantityText()
    {
        quantityText.text = "x" + myItem.chargesRemaining.ToString();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (BattleManager.AnyQueuedCoroutinesRunning()) return;

        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        BattleManager.TryEnterTargetingModeForItem(myItem);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //if (BattleManager.AnyQueuedCoroutinesRunning()) return;

        BattleUI.OnCursorHoveredOverItemButton(this);

        if (BattleUI.targetingModeActive) return;

        BattleUI.selectedItemButton = this;

        SetOutlineColorToHoverState();
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        BattleUI.OnCursorStoppedHoveringItemButton();
    }

    public void SetOutlineColorToHoverState()
    {
        outlineImage.color = hoverStateColor;
    }

    public void SetOutlineColorAndFadeAlphaIn()
    {
        outlineImage.color = hoverStateColor;
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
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