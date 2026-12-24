using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class PartyMemberUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Fighter myFighter;
    public bool isEmpty;

    public GameObject allVisualElements;

    public TextMeshProUGUI nameText;
    public Image outlineImage;
    public Color unequippedColor;
    public Color equippedColor;

    public Image fighterIcon;
    public Image fighterBG;

    public int buttonIndex;
    public Vector2Int PositionInGrid;

    public bool isEquipped;
    public bool isSelectedForSwap;
    public bool inAllFightersList;

    public Image darkenImage;

    public void UpdateFromFighterData(Fighter newFighter)
    {
        allVisualElements.SetActive(true);

        //if (shouldBeEquipped) EquipPassive();
        //else UnequipPassive();

        myFighter = newFighter;
        isEmpty = false;
        darkenImage.enabled = false;

        nameText.text = StringManager.GetString(myFighter.refName + StringManager.NAME);
        fighterIcon.sprite = myFighter.portraitSprite;
        fighterBG.color = myFighter.partyMemberColor;
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (isEmpty) return;
        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        MainMenuManager.singleton.partyUI.OnConfirm();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isEmpty) return;
        if (inAllFightersList && (PartyCompositionUI.equipModeIsActive)) return;

        MainMenuManager.singleton.partyUI.OnCursorHoveredOverFighterButton(this);
        MainMenuManager.singleton.partyUI.SetSelectedFighterButton(this);

        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        MainMenuManager.singleton.partyUI.OnCursorStoppedHoveringFighterButton();
    }

    public void SetOutlineColorToHoverState()
    {
        if (isSelectedForSwap) return;

        outlineImage.color = unequippedColor;
    }

    public void SetOutlineColorToSelectedState()
    {
        outlineImage.color = equippedColor;
    }

    public void UnequipPassive()
    {
        isEquipped = false;
        nameText.color = unequippedColor;
    }

    public void InstantlyDisableOutlineAlpha()
    {
        if (isSelectedForSwap) return;

        outlineImage.color = new Color(1, 1, 1, 0);
    }

    public void DisableVisuals()
    {
        allVisualElements.SetActive(false);
    }

    public bool IsDisabled()
    {
        return !allVisualElements.activeSelf;
    }

    public void SetSelectedForSwapState(bool value)
    {
        isSelectedForSwap = value;
    }

    public void SetOutlineColorAndFadeAlphaIn()
    {
        outlineImage.color = unequippedColor;
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void FadeOutlineAlphaOut()
    {
        if (isSelectedForSwap) return;

        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 0, SkillUIButton.FADE_ALPHA_TIME));
    }

}