using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WeaponCustomizationUI : BaseCustomizationUI
{
    [Header("Weapon Customization")]
    public List<GameObject> objectsToEnable = new List<GameObject>();
    public bool allWeaponsListSelected; // Hovering over the All Weapons List or not
    public static bool equipModeIsActive; // Hovering the Equip List & Ready to Replace the selected button with one from All Weapons List
    public static bool replaceModeIsActive; // Hovering the Equip List & Ready to Replace the selected button with another one from All Weapons List

    public EquipPassiveUIButton equippedPassiveButton;
    public List<EquipPassiveUIButton> allPassiveButtonsList = new List<EquipPassiveUIButton>();

    private static Vector2Int allPassivesButtonIndex;
    private static EquipPassiveUIButton[,] allPassivesButton2DArray;
    public EquipPassiveUIButton selectedAllWeaponsButton;

    public EquipPassiveUIButton hoveredPerkButton;

    [Header("Tooltip")]
    public GameObject tooltip;
    private Coroutine openTooltipAnimationCoroutine;
    public TextMeshProUGUI tooltipHeaderText;
    public TextMeshProUGUI tooltipDescriptionText;

    public TextMeshProUGUI equippedText;
    public TextMeshProUGUI availableText;

    public override void Initialize()
    {
        selectedAllWeaponsButton = allPassiveButtonsList[0];
        InitializePassiveButtonArrays();
    }

    private void InitializePassiveButtonArrays()
    {
        allPassivesButton2DArray = new EquipPassiveUIButton[MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS, MainMenuManager.AVAILABLE_VERTICAL_BUTTONS];

        for (int i = 0; i < allPassiveButtonsList.Count; i++)
        {
            if (i % 2 == 0)
            {
                int x = Mathf.FloorToInt((i + 1) / 2f);
                int y = 0;

                allPassivesButton2DArray[x, y] = allPassiveButtonsList[i];
            }
            else
            {
                int x = Mathf.FloorToInt((i) / 2f);
                int y = 1;

                allPassivesButton2DArray[x, y] = allPassiveButtonsList[i];
            }
        }
    }

    public override void OpenMenu()
    {
        base.OpenMenu();

        equippedText.text = "Equipped Weapon";
        availableText.text = "Available Weapons";

        for (int i = 0; i < objectsToEnable.Count; i++)
        {
            objectsToEnable[i].SetActive(true);
        }

        MainMenuManager.singleton.UpdateFighterIcons();
        SetupWeaponCustomizationMenuForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);

        MainMenuManager.singleton.infoContainer.SetVisibility(false);
        MainMenuManager.singleton.playContainer.SetActionText("Play (Hold)");
    }

    public override void CloseMenu()
    {
        for (int i = 0; i < objectsToEnable.Count; i++)
        {
            objectsToEnable[i].SetActive(false);
        }

        base.CloseMenu();
    }

    public void SetupWeaponCustomizationMenuForFighter(Fighter fighter)
    {
        MainMenuManager.UpdateActiveFighterDisplay(fighter);

        List<StatusEffect> weaponPassives = StatusEffectTemplates.GetWeaponPassivesForFighter(fighter.displayName);
        if (weaponPassives.Count == 0) return;

        if (!string.IsNullOrEmpty(fighter.weaponPassiveEffectRef))
        {
            StatusEffect weaponPassive = StatusEffectTemplates.GetStatusEffectFromTemplate(fighter.weaponPassiveEffectRef);
            if (weaponPassive != null) equippedPassiveButton.UpdateFromPassiveData(weaponPassive, true);
        }
        else
        {
            equippedPassiveButton.SetEmpty();
        }

        string equippedWeaponPassiveRef = fighter.weaponPassiveEffectRef;
        for (int i = 0; i < allPassiveButtonsList.Count; i++)
        {
            allPassiveButtonsList[i].SetFighterElementsVisibility(false);

            if (i > weaponPassives.Count - 1)
            {
                allPassiveButtonsList[i].SetEmpty();
                allPassiveButtonsList[i].SetDarkeningElementsVisibility(true);
                allPassiveButtonsList[i].nameText.text = "";
                continue;
            }

            allPassiveButtonsList[i].SetDarkeningElementsVisibility(false);
            
            // Handles weapons that are already equipped
            StatusEffect passive = weaponPassives[i];
            bool isAlreadyEquipped = passive.refName == equippedWeaponPassiveRef;
            allPassiveButtonsList[i].UpdateFromPassiveData(passive, isAlreadyEquipped);
            allPassiveButtonsList[i].InstantlyDisableOutlineAlpha();
        }

        // If we already have an equipped weapon, set the cursor position to that button. Otherwise default to the top left button
        if (!selectedAllWeaponsButton.isEquipped)
        {
            selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();
        }

        SetSelectedPassiveButton(equippedPassiveButton, overrideNoPreviouslySelectedButton: true);
    }

    public void SetSelectedPassiveButton(EquipPassiveUIButton button, bool overrideNoPreviouslySelectedButton = false)
    {
        if (button.inAllPerksList)
        {
            if (!allWeaponsListSelected)
            {
                allWeaponsListSelected = true;
                equippedPassiveButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedAllWeaponsButton.FadeOutlineAlphaOut();

            selectedAllWeaponsButton = button;
            allPassivesButtonIndex = button.PositionInGrid;

            if (!equipModeIsActive && !replaceModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Equip Weapon");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }
        else
        {
            if (allWeaponsListSelected)
            {
                allWeaponsListSelected = false;
                selectedAllWeaponsButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) equippedPassiveButton.FadeOutlineAlphaOut();

            if (!replaceModeIsActive && !equipModeIsActive)
            {
                if (button.isEmpty) MainMenuManager.singleton.confirmContainer.SetActionText("Equip Weapon");
                else MainMenuManager.singleton.confirmContainer.SetActionText("Replace Weapon");
            }
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }

        button.SetOutlineColorToHoverState();
        allWeaponsListSelected = button.inAllPerksList;

        UpdateTooltipFromButton(button);
    }

    private void UpdateTooltipFromButton(EquipPassiveUIButton button)
    {
        if (button.isEmpty || button.myPassive == null)
        {
            DisableTooltip();
            return;
        }

        StatusEffect passive = button.myPassive;

        if (openTooltipAnimationCoroutine != null) StopCoroutine(openTooltipAnimationCoroutine);
        openTooltipAnimationCoroutine = StartCoroutine(OpenTooltipAnimationCoroutine());

        tooltipHeaderText.text = StringManager.GetString(passive.refName + StringManager.NAME);
        tooltipDescriptionText.text = StringManager.GetString(passive.refName + StringManager.DESCRIPTION);
    }

    private IEnumerator OpenTooltipAnimationCoroutine()
    {
        if (!hasFocus)
        {
            openTooltipAnimationCoroutine = null;
            yield break;
        }

        LeanTween.scale(tooltip, Vector3.one, 0.1f);
        yield return new WaitForSeconds(0.1f);
        LeanTween.scale(tooltip, Vector3.one, 0.075f);

        openTooltipAnimationCoroutine = null;
    }

    public void DisableTooltip()
    {
        if (openTooltipAnimationCoroutine != null) StopCoroutine(openTooltipAnimationCoroutine);
        LeanTween.cancel(tooltip);
        LeanTween.scale(tooltip, Vector3.zero, 0.1f);
    }

    public override void MoveCursorY(int moveDirection)
    {
        if (!allWeaponsListSelected)
        {
            if (moveDirection < 0) return;

            if (!equipModeIsActive && !replaceModeIsActive) MoveOverToAllWeaponsSection();
            return;
        }
        else
        {
            if (allPassivesButtonIndex.y == 0 && moveDirection < 0)
            {
                if (!equipModeIsActive && !replaceModeIsActive) MoveOverToEquippedWeaponSection();
                return;
            }
            if (allPassivesButtonIndex.y == MainMenuManager.AVAILABLE_VERTICAL_BUTTONS - 1 && moveDirection > 0) return;

            int newYIndex = allPassivesButtonIndex.y + moveDirection;
            EquipPassiveUIButton newButton = allPassivesButton2DArray[allPassivesButtonIndex.x, newYIndex];
            if (newButton.isEmpty)
            {
                // Checks the other horizontal button in this direction
                int newXIndex = allPassivesButtonIndex.x == 0 ? 1 : 0;
                newButton = allPassivesButton2DArray[newXIndex, newYIndex];
                if (newButton.isEmpty) return;
                else
                {
                    allPassivesButtonIndex.x = newXIndex;
                }
            }

            selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();
            SetSelectedPassiveButton(newButton, overrideNoPreviouslySelectedButton: true);
        }        
    }

    public override void MoveCursorX(int moveDirection)
    {
        if (!allWeaponsListSelected) return;
        if (allPassivesButtonIndex.x == 0 && moveDirection < 0) return;
        if (allPassivesButtonIndex.x == MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS - 1 && moveDirection > 0) return;

        int newXIndex = allPassivesButtonIndex.x + moveDirection;
        EquipPassiveUIButton newButton = allPassivesButton2DArray[newXIndex, allPassivesButtonIndex.y];
        if (newButton.isEmpty) return;

        selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();
        SetSelectedPassiveButton(newButton, overrideNoPreviouslySelectedButton: true);
    }

    private void MoveOverToEquippedWeaponSection()
    {
        selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();
        SetSelectedPassiveButton(equippedPassiveButton, overrideNoPreviouslySelectedButton: true);
    }

    private void MoveOverToAllWeaponsSection()
    {
        equippedPassiveButton.InstantlyDisableOutlineAlpha();
        SetSelectedPassiveButton(allPassiveButtonsList[0], overrideNoPreviouslySelectedButton: true);
    }


    public override bool CanScroll()
    {
        if (equipModeIsActive || replaceModeIsActive) return false;

        return true;
    }

    public override void OnScrollSecondary()
    {
        SetupWeaponCustomizationMenuForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);
    }

    public override void OnConfirm()
    {
        if (!equipModeIsActive && !replaceModeIsActive)
        {
            if (!allWeaponsListSelected)
            {
                equippedPassiveButton.SetOutlineColorToSelectedState();
                equippedPassiveButton.SetSelectedForSwapState(true);

                SetSelectedPassiveButton(allPassiveButtonsList[0], overrideNoPreviouslySelectedButton: true);

                equipModeIsActive = true;

                MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
                MainMenuManager.singleton.cancelContainer.SetActionText("Cancel");
                return;
            }
            else
            {
                selectedAllWeaponsButton.SetOutlineColorToSelectedState();
                selectedAllWeaponsButton.SetSelectedForSwapState(true);

                SetSelectedPassiveButton(equippedPassiveButton, overrideNoPreviouslySelectedButton: true);

                replaceModeIsActive = true;

                MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
                MainMenuManager.singleton.cancelContainer.SetActionText("Cancel");
                return;
            }
        }

        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];
        string equippedStatusRef = fighter.weaponPassiveEffectRef;
        string selectedStatusRef = selectedAllWeaponsButton.myPassive.refName;

        if (!string.IsNullOrEmpty(equippedStatusRef))
        {
            if (equippedStatusRef == selectedStatusRef)
            {
                equipModeIsActive = false;
                replaceModeIsActive = false;

                selectedAllWeaponsButton.SetSelectedForSwapState(false);
                selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();
                equippedPassiveButton.SetOutlineColorToHoverState();
                return;
            }
            else
            {
                for (int i = 0; i < allPassiveButtonsList.Count; i++)
                {
                    EquipPassiveUIButton button = allPassiveButtonsList[i];

                    if (!button.isEquipped) continue;

                    button.UnequipPassive();
                    break;
                }

                selectedAllWeaponsButton.SetSelectedForSwapState(false);
                selectedAllWeaponsButton.SetOutlineColorToHoverState();
                selectedAllWeaponsButton.EquipPassive();
                fighter.weaponPassiveEffectRef = selectedStatusRef;
            }
        }
        else
        {
            selectedAllWeaponsButton.SetSelectedForSwapState(false);
            selectedAllWeaponsButton.SetOutlineColorToHoverState();
            selectedAllWeaponsButton.EquipPassive();
            fighter.weaponPassiveEffectRef = selectedStatusRef;
        }

        equippedPassiveButton.SetSelectedForSwapState(false);
        equippedPassiveButton.SetOutlineColorToHoverState();
        equippedPassiveButton.UpdateFromPassiveData(selectedAllWeaponsButton.myPassive, true);

        if (!replaceModeIsActive)
        {
            SetSelectedPassiveButton(equippedPassiveButton, overrideNoPreviouslySelectedButton: true);
        }
        else
        {
            SetSelectedPassiveButton(selectedAllWeaponsButton, overrideNoPreviouslySelectedButton: true);
        }

        equipModeIsActive = false;
        replaceModeIsActive = false;

        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    public override void OnCancel()
    {
        if (equipModeIsActive)
        {
            equipModeIsActive = false;

            equippedPassiveButton.SetSelectedForSwapState(false);
            equippedPassiveButton.InstantlyDisableOutlineAlpha();

            selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();
            SetSelectedPassiveButton(equippedPassiveButton, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else if (replaceModeIsActive)
        {
            replaceModeIsActive = false;

            selectedAllWeaponsButton.SetSelectedForSwapState(false);
            selectedAllWeaponsButton.InstantlyDisableOutlineAlpha();

            equippedPassiveButton.InstantlyDisableOutlineAlpha();
            SetSelectedPassiveButton(selectedAllWeaponsButton, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else
        {
            MainMenuManager.ChangeScreen(MainMenuUIScreens.PARTY, startPos: -1920);
        }
    }

    public override void OnReset()
    {
        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];
        fighter.weaponPassiveEffectRef = ""; // Removes the weapon passive from the Fighter's data
        SetupWeaponCustomizationMenuForFighter(fighter); // Visually marks it as Unequipped in the UI
    }

    public override void OnPlay()
    {
        MainMenuManager.CloseCurrentMenuAndStartTheGame();
    }
}