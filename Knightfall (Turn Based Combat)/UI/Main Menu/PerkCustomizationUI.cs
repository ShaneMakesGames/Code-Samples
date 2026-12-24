using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerkCustomizationUI : BaseCustomizationUI
{
    [Header("Perks Customization")]
    public List<GameObject> objectsToEnable = new List<GameObject>();
    public bool allPerksListSelected; // Hovering over the All Skills List or not
    public static bool equipModeIsActive; // Hovering the Equip List & Ready to Replace the selected button with one from All Perks List
    public bool swapModeIsActive; // Hovering the Equip List & Ready to Swap the selected button with another one from Equipped List

    public Dictionary<string, EquipPassiveUIButton> dictAllPerkButtons;
    public List<EquipPassiveUIButton> allPassiveButtonsList = new List<EquipPassiveUIButton>();
    private Vector2Int allPerksButtonIndex;
    private EquipPassiveUIButton[,] allPassivesButton2DArray;
    public EquipPassiveUIButton selectedAllPerksButton;

    public List<EquipPassiveUIButton> equippedPerksList = new List<EquipPassiveUIButton>();
    public int equippedPerksButtonIndex;
    public EquipPassiveUIButton selectedEquippingPerksButton;
    public EquipPassiveUIButton selectedButtonForSwap;

    public EquipPassiveUIButton hoveredPerkButton;

    public Transform allPerksParent;
    public Transform equippedPerksParent;


    [Header("Tooltip")]
    public GameObject tooltip;
    private Coroutine openTooltipAnimationCoroutine;
    public TextMeshProUGUI tooltipHeaderText;
    public TextMeshProUGUI tooltipDescriptionText;

    public TextMeshProUGUI equippedText;
    public TextMeshProUGUI availableText;

    public override void Initialize()
    {
        InitializePassiveButtonArrays();
        SetupAllPerkButtonsFromData();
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

        selectedAllPerksButton = allPassiveButtonsList[0];
        selectedEquippingPerksButton = equippedPerksList[0];
    }

    private void SetupAllPerkButtonsFromData()
    {
        dictAllPerkButtons = new Dictionary<string, EquipPassiveUIButton>();

        for (int i = 0; i < allPassiveButtonsList.Count; i++)
        {
            if (i > StatusEffectTemplates.allPerksList.Count - 1)
            {
                allPassiveButtonsList[i].DisableVisuals();
                continue;
            }

            allPassiveButtonsList[i].UpdateFromPassiveData(StatusEffectTemplates.allPerksList[i], false);
            dictAllPerkButtons.Add(StatusEffectTemplates.allPerksList[i].refName, allPassiveButtonsList[i]);
        }
    }

    private void SetupEquippedPerksForFighter(Fighter fighter)
    {
        MainMenuManager.UpdateActiveFighterDisplay(fighter);

        for (int i = 0; i < fighter.passiveEffectRefs.Count; i++)
        {
            string perkRef = fighter.passiveEffectRefs[i];
            if (!string.IsNullOrEmpty(perkRef))
            {
                equippedPerksList[i].UpdateFromPassiveData(StatusEffectTemplates.GetStatusEffectFromTemplate(perkRef), true);
            }
            else
            {
                equippedPerksList[i].SetEmpty();
            }
        }
    }

    public override void OpenMenu()
    {
        base.OpenMenu();

        equippedText.text = "Equipped Perks";
        availableText.text = "Available Perks";

        SetupEquippedPerksForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);

        for (int i = 0; i < objectsToEnable.Count; i++)
        {
            objectsToEnable[i].SetActive(true);
        }

        allPerksListSelected = true;
        selectedEquippingPerksButton.InstantlyDisableOutlineAlpha();
        if (selectedAllPerksButton != allPassiveButtonsList[0]) selectedAllPerksButton.InstantlyDisableOutlineAlpha();
        SetSelectedPerkButton(equippedPerksList[0], overrideNoPreviouslySelectedButton: true);

        MainMenuManager.singleton.UpdateFighterIcons();

        MainMenuManager.singleton.infoContainer.SetVisibility(false);
    }

    public override void CloseMenu()
    {
        for (int i = 0; i < objectsToEnable.Count; i++)
        {
            objectsToEnable[i].SetActive(false);
        }

        base.CloseMenu();
    }

    public void SetSelectedPerkButton(EquipPassiveUIButton button, bool overrideNoPreviouslySelectedButton = false)
    {
        if (!button.inAllPerksList)
        {
            if (allPerksListSelected)
            {
                allPerksListSelected = false;
                selectedAllPerksButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedEquippingPerksButton.FadeOutlineAlphaOut();
            selectedEquippingPerksButton = button;
            selectedEquippingPerksButton.SetOutlineColorToHoverState();
            equippedPerksButtonIndex = button.PositionInGrid.x;

            if (!swapModeIsActive && !equipModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Swap Perk");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }
        else
        {
            if (!allPerksListSelected)
            {
                allPerksListSelected = true;
                selectedEquippingPerksButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedAllPerksButton.FadeOutlineAlphaOut();
            selectedAllPerksButton = button;
            selectedAllPerksButton.SetOutlineColorToHoverState();
            allPerksButtonIndex = button.PositionInGrid;

            if (!equipModeIsActive && !swapModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Equip Perk");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }

        UpdateTooltipFromButton(button);
    }

    public void SetAllPerksButtonEquippedFromPerk(StatusEffect perk, Fighter fighter)
    {
        if (!dictAllPerkButtons.TryGetValue(perk.refName, out EquipPassiveUIButton perkButton)) return;
        
        perkButton.EquipPassive();
        perkButton.SetFighterIcon(fighter.portraitSprite);
    }

    public void SetAllPerksButtonUnequippedFromPerk(StatusEffect perk)
    {
        if (!dictAllPerkButtons.TryGetValue(perk.refName, out EquipPassiveUIButton perkButton)) return;

        perkButton.UnequipPassive();
        perkButton.SetFighterElementsVisibility(false);
    }

    private void UpdateTooltipFromButton(EquipPassiveUIButton button)
    {
        if (button.isEmpty)
        {
            DisableTooltip();
            return;
        }

        StatusEffect perk = button.myPassive;

        if (openTooltipAnimationCoroutine != null) StopCoroutine(openTooltipAnimationCoroutine);
        openTooltipAnimationCoroutine = StartCoroutine(OpenTooltipAnimationCoroutine());

        tooltipHeaderText.text = StringManager.GetString(perk.refName + StringManager.NAME);
        tooltipDescriptionText.text = StringManager.GetString(perk.refName + StringManager.DESCRIPTION);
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

    public void OnCursorHoveredOverPerkButton(EquipPassiveUIButton perkUIButton)
    {
        hoveredPerkButton = perkUIButton;
    }

    public void OnCursorStoppedHoveringPerkButton()
    {
        if (allPerksListSelected) allPerksButtonIndex = selectedAllPerksButton.PositionInGrid;
        else equippedPerksButtonIndex = selectedEquippingPerksButton.buttonIndex;

        hoveredPerkButton = null;
    }

    public override void MoveCursorY(int moveDirection)
    {
        if (allPerksListSelected)
        {
            if (allPerksButtonIndex.y == 0 && moveDirection < 0)
            {
                MoveOverToEquippedPerksSection();
                return;
            }
            if (allPerksButtonIndex.y == MainMenuManager.AVAILABLE_VERTICAL_BUTTONS - 1 && moveDirection > 0) return;

            int newYIndex = allPerksButtonIndex.y + moveDirection;
            EquipPassiveUIButton newButton = allPassivesButton2DArray[allPerksButtonIndex.x, newYIndex];
            if (newButton.IsDisabled())
            {
                // Checks the other horizontal button in this direction
                int newXIndex = allPerksButtonIndex.x == 0 ? 1 : 0;
                newButton = allPassivesButton2DArray[newXIndex, newYIndex];
                if (newButton.IsDisabled()) return;
                else
                {
                    allPerksButtonIndex.x = newXIndex;
                }
            }

            selectedAllPerksButton.InstantlyDisableOutlineAlpha();
            SetSelectedPerkButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
        else
        {
            if (moveDirection < 0) return;
            if (equipModeIsActive) return;

            MoveOverToAllPerksSection();
        }
    }

    public override void MoveCursorX(int moveDirection)
    {
        if (allPerksListSelected)
        {
            if (allPerksButtonIndex.x == 0 && moveDirection < 0) return;
            if (allPerksButtonIndex.x == MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS - 1 && moveDirection > 0) return;

            int newXIndex = allPerksButtonIndex.x + moveDirection;
            EquipPassiveUIButton newButton = allPassivesButton2DArray[newXIndex, allPerksButtonIndex.y];
            if (newButton.IsDisabled()) return;

            selectedAllPerksButton.InstantlyDisableOutlineAlpha();
            SetSelectedPerkButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
        else
        {
            if (equippedPerksButtonIndex == 0 && moveDirection < 0) return;
            if (equippedPerksButtonIndex == equippedPerksList.Count - 1 && moveDirection > 0) return;

            selectedEquippingPerksButton.InstantlyDisableOutlineAlpha();
            equippedPerksButtonIndex += moveDirection;
            SetSelectedPerkButton(equippedPerksList[equippedPerksButtonIndex], overrideNoPreviouslySelectedButton: true);
        }
    }

    private void MoveOverToEquippedPerksSection()
    {
        allPerksListSelected = false;
        selectedAllPerksButton.InstantlyDisableOutlineAlpha();
        SetSelectedPerkButton(equippedPerksList[0], overrideNoPreviouslySelectedButton: true);
    }

    private void MoveOverToAllPerksSection()
    {
        allPerksListSelected = true;
        selectedEquippingPerksButton.InstantlyDisableOutlineAlpha();
        SetSelectedPerkButton(allPassivesButton2DArray[0, 0], overrideNoPreviouslySelectedButton: true);
    }

    public override bool CanScroll()
    {
        if (equipModeIsActive || swapModeIsActive) return false;

        return true;
    }

    public override void OnScrollSecondary()
    {
        SetupEquippedPerksForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);

        if (selectedEquippingPerksButton != equippedPerksList[0]) selectedEquippingPerksButton.InstantlyDisableOutlineAlpha();
        SetSelectedPerkButton(equippedPerksList[0], overrideNoPreviouslySelectedButton: true);

        if (allPerksListSelected) UpdateTooltipFromButton(selectedAllPerksButton);
        else UpdateTooltipFromButton(selectedEquippingPerksButton);

    }

    public override void OnConfirm()
    {
        if (equipModeIsActive || swapModeIsActive && allPerksListSelected) OnEquipModeConfirm();
        else if (swapModeIsActive) OnSwapModeConfirm();
        else
        {
            if (allPerksListSelected)
            {
                equipModeIsActive = true;
                allPerksListSelected = false;
                selectedAllPerksButton.SetOutlineColorToSelectedState();

                // Selects the first unequipped perk slot
                SetSelectedPerkButton(GetFirstUnequippedPerkSlot(), overrideNoPreviouslySelectedButton: true);
            }
            else
            {
                swapModeIsActive = true;
                selectedButtonForSwap = selectedEquippingPerksButton;
                selectedButtonForSwap.SetOutlineColorToSelectedState();
                selectedButtonForSwap.SetSelectedForSwapState(true);
            }

            MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
            MainMenuManager.singleton.cancelContainer.SetActionText("Cancel");
        }
    }

    private EquipPassiveUIButton GetFirstUnequippedPerkSlot()
    {
        for (int i = 0; i < equippedPerksList.Count; i++)
        {
            if (equippedPerksList[i].isEquipped) continue;

            return equippedPerksList[i];
        }

        // If they are all equipped, default to the first button in the list
        return equippedPerksList[0];
    }

    private void OnEquipModeConfirm()
    {
        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];
        if (swapModeIsActive) selectedEquippingPerksButton = selectedButtonForSwap;
        StatusEffect oldPerk = selectedEquippingPerksButton.myPassive;
        StatusEffect newPerk = selectedAllPerksButton.myPassive;

        // New Perk is already equipped on THIS FIGHTER
        if (fighter.passiveEffectRefs.Contains(newPerk.refName))
        {
            int replaceIndex = fighter.passiveEffectRefs.IndexOf(newPerk.refName);
            if (!selectedEquippingPerksButton.isEmpty)
            {
                equippedPerksList[replaceIndex].UpdateFromPassiveData(oldPerk, true);
                fighter.passiveEffectRefs[replaceIndex] = oldPerk.refName;
            }
            else
            {
                equippedPerksList[replaceIndex].SetEmpty();
                fighter.passiveEffectRefs[replaceIndex] = null;
            }
        }
        else
        {
            // New Perk is already equipped on a DIFFERENT FIGHTER
            if (selectedAllPerksButton.isEquipped)
            {
                // Find which fighter it is on
                for (int i = 0; i < MainMenuManager.singleton.partyUI.allPlayerFightersList.Count; i++)
                {
                    Fighter checkFighter = MainMenuManager.singleton.partyUI.allPlayerFightersList[i];
                    if (!checkFighter.passiveEffectRefs.Contains(newPerk.refName)) continue;

                    // Swap if old perk exists, otherwise set slot as empty
                    int replaceIndex = checkFighter.passiveEffectRefs.IndexOf(newPerk.refName);
                    if (!selectedEquippingPerksButton.isEmpty)
                    {
                        checkFighter.passiveEffectRefs[replaceIndex] = oldPerk.refName;
                        SetAllPerksButtonEquippedFromPerk(oldPerk, checkFighter);
                    }
                    else checkFighter.passiveEffectRefs[replaceIndex] = null;
                }

            }
            else if (!selectedEquippingPerksButton.isEmpty)
            {
                SetAllPerksButtonUnequippedFromPerk(oldPerk); // Visually sets old Perk on All Perks list as Unequipped, and new Perk as Equipped
            }
        }

        selectedEquippingPerksButton.UpdateFromPassiveData(newPerk, true);
        fighter.passiveEffectRefs[selectedEquippingPerksButton.buttonIndex] = newPerk.refName;

        equipModeIsActive = false;
        swapModeIsActive = false;
        allPerksListSelected = true;

        selectedAllPerksButton.EquipPassive();
        selectedAllPerksButton.SetFighterIcon(fighter.portraitSprite);
        SetSelectedPerkButton(selectedAllPerksButton, overrideNoPreviouslySelectedButton: true);
        selectedEquippingPerksButton.SetSelectedForSwapState(false);
        selectedEquippingPerksButton.FadeOutlineAlphaOut();

        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    private void OnSwapModeConfirm()
    {
        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];

        bool oldButtonIsEmpty = selectedButtonForSwap.isEmpty;
        bool newButtonIsEmpty = selectedEquippingPerksButton.isEmpty;
        StatusEffect oldPerk = selectedButtonForSwap.myPassive;
        StatusEffect newPerk = selectedEquippingPerksButton.myPassive;

        if (oldPerk == newPerk)
        {
            swapModeIsActive = false;
            selectedButtonForSwap.SetSelectedForSwapState(false);
            selectedButtonForSwap.InstantlyDisableOutlineAlpha();
            selectedEquippingPerksButton.SetOutlineColorToHoverState();

            MainMenuManager.singleton.confirmContainer.SetActionText("Swap Perk");
            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
            return;
        }

        int oldIndex = equippedPerksList.IndexOf(selectedButtonForSwap);
        int newIndex = equippedPerksList.IndexOf(selectedEquippingPerksButton);

        if (!newButtonIsEmpty)
        {
            equippedPerksList[oldIndex].UpdateFromPassiveData(newPerk, true);
            fighter.passiveEffectRefs[oldIndex] = newPerk.refName;
        }
        else
        {
            equippedPerksList[oldIndex].SetEmpty();
            fighter.passiveEffectRefs[oldIndex] = null;
        }

        if (!oldButtonIsEmpty)
        {
            equippedPerksList[newIndex].UpdateFromPassiveData(oldPerk, true);
            fighter.passiveEffectRefs[newIndex] = oldPerk.refName;
        }
        else
        {
            equippedPerksList[newIndex].SetEmpty();
            fighter.passiveEffectRefs[newIndex] = null;
        }
        swapModeIsActive = false;

        selectedButtonForSwap.SetSelectedForSwapState(false);
        if (selectedEquippingPerksButton != selectedButtonForSwap) selectedButtonForSwap.FadeOutlineAlphaOut();

        MainMenuManager.singleton.confirmContainer.SetActionText("Swap Perk");
        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    public override void OnCancel()
    {
        if (equipModeIsActive)
        {
            equipModeIsActive = false;
            allPerksListSelected = true;

            if (hoveredPerkButton == null || hoveredPerkButton != null && hoveredPerkButton != selectedEquippingPerksButton) selectedEquippingPerksButton.FadeOutlineAlphaOut();
            if (hoveredPerkButton != null && hoveredPerkButton != selectedAllPerksButton)
            {
                selectedAllPerksButton.FadeOutlineAlphaOut();
                SetSelectedPerkButton(hoveredPerkButton, overrideNoPreviouslySelectedButton: true);
            }
            else SetSelectedPerkButton(selectedAllPerksButton, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else if (swapModeIsActive)
        {
            swapModeIsActive = false;
            selectedButtonForSwap.SetSelectedForSwapState(false);

            if (hoveredPerkButton != null && hoveredPerkButton != selectedEquippingPerksButton) selectedEquippingPerksButton.FadeOutlineAlphaOut();
            if (hoveredPerkButton == null && selectedEquippingPerksButton != selectedButtonForSwap) selectedEquippingPerksButton.FadeOutlineAlphaOut();
            
            if (hoveredPerkButton != null && hoveredPerkButton != selectedButtonForSwap)
            {
                selectedButtonForSwap.FadeOutlineAlphaOut();
                SetSelectedPerkButton(hoveredPerkButton, overrideNoPreviouslySelectedButton: true);
            }
            else SetSelectedPerkButton(selectedButtonForSwap, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else
        {
            MainMenuManager.ChangeScreen(MainMenuUIScreens.PARTY, startPos: -1920);
        }
    }

    public override void OnReset()
    {
        if (equipModeIsActive || swapModeIsActive) return;

        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];

        // Marks the fighter's perks as unequipped in the All Perks section
        for (int i = 0; i < allPassiveButtonsList.Count; i++)
        {
            EquipPassiveUIButton perkButton = allPassiveButtonsList[i];
            if (perkButton.isEmpty) continue;
            string perkRef = perkButton.myPassive.refName;

            if (fighter.passiveEffectRefs.Contains(perkRef))
            {
                perkButton.UnequipPassive();
                perkButton.SetFighterElementsVisibility(false);
            }
        }

        // Removes them from the Fighter's data
        for (int i = 0; i < fighter.passiveEffectRefs.Count; i++)
        {
            fighter.passiveEffectRefs[i] = "";
        }

        // Visually removes them from the Equipped section
        SetupEquippedPerksForFighter(fighter);

        SetSelectedPerkButton(equippedPerksList[0], overrideNoPreviouslySelectedButton: true);
    }

    public override void OnPlay()
    {
        MainMenuManager.CloseCurrentMenuAndStartTheGame();
    }
}