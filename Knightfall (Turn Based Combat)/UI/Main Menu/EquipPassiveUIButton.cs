using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class EquipPassiveUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public StatusEffect myPassive;
    public bool isEmpty;

    public GameObject allVisualElements;

    public TextMeshProUGUI nameText;
    public Image outlineImage;
    public Color unequippedColor;
    public Color equippedColor;

    public Color unequippedBackgroundColor;
    public Color equippedBackgroundColor;

    public GameObject fighterElements;
    public Image fighterIcon;
    public Image bg;

    public List<GameObject> darkeningElements = new List<GameObject>();

    public int buttonIndex; // For CustomizeWeaponUI
    public Vector2Int PositionInGrid; // For CustomizePerksUI

    public bool isEquipped;
    public bool isSelectedForSwap;
    public bool isWeaponPassive; // For CustomizeWeaponUI
    public bool inAllPerksList; // For CustomizePerksUI

    public void UpdateFromPassiveData(StatusEffect newPassive, bool shouldBeEquipped)
    {
        allVisualElements.SetActive(true);

        SetDarkeningElementsVisibility(false);

        if (shouldBeEquipped) EquipPassive();
        else UnequipPassive();

        myPassive = newPassive;
        isEmpty = false;

        nameText.text = StringManager.GetString(myPassive.refName + StringManager.NAME);
    }

    public void SetEmpty()
    {
        myPassive = null;
        isEmpty = true;
        UnequipPassive();
        nameText.text = "Nothing Equipped";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (isWeaponPassive)
        {
            MainMenuManager.singleton.weaponUI.OnConfirm();
        }
        else
        {
            MainMenuManager.singleton.perkUI.OnConfirm();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isWeaponPassive)
        {
            if (inAllPerksList && WeaponCustomizationUI.replaceModeIsActive) return;
            if (!inAllPerksList && WeaponCustomizationUI.equipModeIsActive) return;
            if (inAllPerksList && isEmpty) return;

            MainMenuManager.singleton.weaponUI.SetSelectedPassiveButton(this);
        }
        else
        {
            if (inAllPerksList && PerkCustomizationUI.equipModeIsActive) return;

            MainMenuManager.singleton.perkUI.OnCursorHoveredOverPerkButton(this);
            MainMenuManager.singleton.perkUI.SetSelectedPerkButton(this);
        }

        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isEmpty) return;

        MainMenuManager.singleton.perkUI.OnCursorStoppedHoveringPerkButton();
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

    public void EquipPassive()
    {
        isEquipped = true;
        nameText.color = equippedColor;
        bg.color = equippedBackgroundColor;
    }

    public void UnequipPassive()
    {
        isEquipped = false;
        nameText.color = unequippedColor;
        bg.color = unequippedBackgroundColor;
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

    public void SetFighterElementsVisibility(bool value)
    {
        fighterElements.SetActive(value);
    }

    public void SetFighterIcon(Sprite fighterSprite)
    {
        SetFighterElementsVisibility(true);
        fighterIcon.sprite = fighterSprite;
    }

    public void SetDarkeningElementsVisibility(bool value)
    {
        for (int i = 0; i < darkeningElements.Count; i++)
        {
            darkeningElements[i].SetActive(value);
        }
    }
}