using System.Collections.Generic;
using UnityEngine;

public class PartyCompositionUI : BaseCustomizationUI
{
    public List<Fighter> allPlayerFightersList = new List<Fighter>();

    public List<PartyMemberUIButton> allFightersList = new List<PartyMemberUIButton>();
    public List<PartyMemberUIButton> equippedFightersList = new List<PartyMemberUIButton>();

    public bool allFightersListSelected; // Hovering over the All Skills List or not
    public static bool equipModeIsActive; // Hovering the Equip List & Ready to Replace the selected button with one from All Skills List
    public static bool swapModeIsActive; // Hovering the Equip List & Ready to Swap the selected button with another one from Equipped List

    private static Vector2Int allFightersButtonIndex;
    private static PartyMemberUIButton[,] allFightersButton2DArray;
    public static PartyMemberUIButton selectedAllFightersButton;

    public PartyMemberUIButton hoveredFighterButton;

    private static int equippedFighterButtonIndex;
    public PartyMemberUIButton selectedEquippingFighterButton;
    public PartyMemberUIButton selectedButtonForSwap;

    public override void Initialize()
    {
        InitializeFighterButtonArrays();
        SetupButtonsFromData();
    }

    private void InitializeFighterButtonArrays()
    {
        allFightersButton2DArray = new PartyMemberUIButton[MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS, MainMenuManager.AVAILABLE_VERTICAL_BUTTONS];

        for (int i = 0; i < allFightersList.Count; i++)
        {
            if (i % 2 == 0)
            {
                int x = Mathf.FloorToInt((i + 1) / 2f);
                int y = 0;

                allFightersButton2DArray[x, y] = allFightersList[i];
            }
            else
            {
                int x = Mathf.FloorToInt((i) / 2f);
                int y = 1;

                allFightersButton2DArray[x, y] = allFightersList[i];
            }
        }
    }

    private void SetupButtonsFromData()
    {
        for (int i = 0; i < allFightersList.Count; i++)
        {
            if (i > allPlayerFightersList.Count - 1)
            {
                //allFightersList[i].DisableVisuals();
                continue;
            }

            allFightersList[i].UpdateFromFighterData(allPlayerFightersList[i]);
        }
        selectedAllFightersButton = allFightersList[0];

        for (int i = 0; i < equippedFightersList.Count; i++)
        {
            equippedFightersList[i].UpdateFromFighterData(BattleManager.singleton.PlayerFightersList[i]);
        }
        selectedEquippingFighterButton = equippedFightersList[0];
    }

    public override void OpenMenu()
    {
        base.OpenMenu();

        MainMenuManager.SetFighterIconsVisibility(false);
        MainMenuManager.SetActiveFighterInfoVisibility(true);

        // Footer

        MainMenuManager.singleton.playContainer.SetVisibility(true);
        MainMenuManager.singleton.resetContainer.SetVisibility(true);
        MainMenuManager.singleton.confirmContainer.SetVisibility(true);
        MainMenuManager.singleton.cancelContainer.SetVisibility(true);
        MainMenuManager.singleton.infoContainer.SetVisibility(false);

        MainMenuManager.singleton.playContainer.SetActionText("Next (Hold)");
        MainMenuManager.singleton.cancelContainer.SetActionText("Back");

        if (selectedEquippingFighterButton != equippedFightersList[0]) selectedEquippingFighterButton.InstantlyDisableOutlineAlpha();
        if (selectedAllFightersButton != null) selectedAllFightersButton.InstantlyDisableOutlineAlpha();
        SetSelectedFighterButton(equippedFightersList[0], overrideNoPreviouslySelectedButton: true);
    }

    public override void CloseMenu()
    {
        base.CloseMenu();

        equipModeIsActive = false;
        swapModeIsActive = false;
        selectedEquippingFighterButton.SetSelectedForSwapState(false);
    }

    public void SetSelectedFighterButton(PartyMemberUIButton button, bool overrideNoPreviouslySelectedButton = false)
    {
        if (!button.inAllFightersList)
        {
            if (allFightersListSelected)
            {
                allFightersListSelected = false;
                selectedAllFightersButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedEquippingFighterButton.FadeOutlineAlphaOut();
            selectedEquippingFighterButton = button;
            selectedEquippingFighterButton.SetOutlineColorToHoverState();
            equippedFighterButtonIndex = button.buttonIndex;

            if (!swapModeIsActive && !equipModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Edit Party");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }
        else
        {
            if (!allFightersListSelected)
            {
                allFightersListSelected = true;
                selectedEquippingFighterButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedAllFightersButton.FadeOutlineAlphaOut();
            selectedAllFightersButton = button;
            selectedAllFightersButton.SetOutlineColorToHoverState();
            allFightersButtonIndex = button.PositionInGrid;


            if (!swapModeIsActive && !equipModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Add to Party");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }

        // Tooltip
        if (hasFocus) MainMenuManager.UpdateActiveFighterDisplay(button.myFighter);
    }


    public void OnCursorHoveredOverFighterButton(PartyMemberUIButton partyMemberButton)
    {
        hoveredFighterButton = partyMemberButton;
    }

    public void OnCursorStoppedHoveringFighterButton()
    {
        if (allFightersListSelected) allFightersButtonIndex = selectedAllFightersButton.PositionInGrid;
        else equippedFighterButtonIndex = selectedEquippingFighterButton.buttonIndex;

        hoveredFighterButton = null;
    }

    public override void MoveCursorY(int moveDirection)
    {
        if (!allFightersListSelected)
        {
            if (moveDirection < 0) return;
            if (equipModeIsActive) return;

            MoveOverToAllFightersSection();
            return;
        }
        else
        {
            if (allFightersButtonIndex.y == 0 && moveDirection < 0)
            {
                MoveOverToEquippedFightersSection();
                return;
            }
            if (allFightersButtonIndex.y == MainMenuManager.AVAILABLE_VERTICAL_BUTTONS - 1 && moveDirection > 0) return;

            int newYIndex = allFightersButtonIndex.y + moveDirection;
            PartyMemberUIButton newButton = allFightersButton2DArray[allFightersButtonIndex.x, newYIndex];
            if (newButton.isEmpty)
            {
                // Checks the other horizontal button in this direction
                int newXIndex = allFightersButtonIndex.x == 0 ? 1 : 0;
                newButton = allFightersButton2DArray[newXIndex, newYIndex];
                if (newButton.isEmpty) return;
                else
                {
                    allFightersButtonIndex.x = newXIndex;
                }
            }

            selectedAllFightersButton.InstantlyDisableOutlineAlpha();
            SetSelectedFighterButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
    }

    public override void MoveCursorX(int moveDirection)
    {
        if (allFightersListSelected)
        {
            if (allFightersButtonIndex.x == 0 && moveDirection < 0) return;
            if (allFightersButtonIndex.x == MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS - 1 && moveDirection > 0) return;

            int newXIndex = allFightersButtonIndex.x + moveDirection;
            PartyMemberUIButton newButton = allFightersButton2DArray[newXIndex, allFightersButtonIndex.y];
            if (newButton.isEmpty) return;

            selectedAllFightersButton.InstantlyDisableOutlineAlpha();
            SetSelectedFighterButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
        else
        {
            if (equippedFighterButtonIndex == 0 && moveDirection < 0) return;
            if (equippedFighterButtonIndex == equippedFightersList.Count - 1 && moveDirection > 0) return;

            selectedEquippingFighterButton.InstantlyDisableOutlineAlpha();
            equippedFighterButtonIndex += moveDirection;
            SetSelectedFighterButton(equippedFightersList[equippedFighterButtonIndex], overrideNoPreviouslySelectedButton: true);
        }
    }

    private void MoveOverToEquippedFightersSection()
    {
        allFightersListSelected = false;

        selectedAllFightersButton.InstantlyDisableOutlineAlpha();
        SetSelectedFighterButton(equippedFightersList[0], overrideNoPreviouslySelectedButton: true);
    }

    private void MoveOverToAllFightersSection()
    {
        allFightersListSelected = true;

        selectedEquippingFighterButton.InstantlyDisableOutlineAlpha();
        SetSelectedFighterButton(allFightersButton2DArray[0, 0], overrideNoPreviouslySelectedButton: true);
    }

    public override bool CanScroll()
    {
        return false;
    }

    public override void OnReset()
    {
        for (int i = 0; i < 3; i++)
        {
            Fighter fighter = allPlayerFightersList[i];
            BattleManager.SetPlayerFighter(fighter, i);
        }

        if (allFightersListSelected) selectedAllFightersButton.InstantlyDisableOutlineAlpha();
        else selectedEquippingFighterButton.InstantlyDisableOutlineAlpha();

        SetupButtonsFromData();
        SetSelectedFighterButton(equippedFightersList[0], overrideNoPreviouslySelectedButton: true);
    }

    public override void OnPlay()
    {
        MainMenuManager.ChangeScreenFromGearScreenContainer(noAnimation: false);
    }

    public override void OnConfirm()
    {
        if (equipModeIsActive || swapModeIsActive && allFightersListSelected) OnEquipModeConfirm();
        else if (swapModeIsActive) OnSwapModeConfirm();
        else
        {
            if (allFightersListSelected)
            {
                equipModeIsActive = true;
                allFightersListSelected = false;
                selectedAllFightersButton.SetOutlineColorToSelectedState();

                SetSelectedFighterButton(equippedFightersList[0], overrideNoPreviouslySelectedButton: true);
            }
            else
            {
                swapModeIsActive = true;
                selectedButtonForSwap = selectedEquippingFighterButton;
                selectedButtonForSwap.SetOutlineColorToSelectedState();
                selectedButtonForSwap.SetSelectedForSwapState(true);
            }

            MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
            MainMenuManager.singleton.cancelContainer.SetActionText("Cancel");
        }
    }

    private void OnEquipModeConfirm()
    {        
        if (swapModeIsActive) selectedEquippingFighterButton = selectedButtonForSwap;
        Fighter oldFighter = selectedEquippingFighterButton.myFighter;
        Fighter newFighter = selectedAllFightersButton.myFighter;

        // New Fighter is already part of the party
        if (BattleManager.singleton.PlayerFightersList.Contains(newFighter))
        {
            int replaceIndex = BattleManager.singleton.PlayerFightersList.IndexOf(newFighter);
            equippedFightersList[replaceIndex].UpdateFromFighterData(oldFighter);
            BattleManager.SetPlayerFighter(oldFighter, replaceIndex);
        }

        selectedEquippingFighterButton.UpdateFromFighterData(newFighter);
        BattleManager.SetPlayerFighter(newFighter, selectedEquippingFighterButton.buttonIndex);

        equipModeIsActive = false;
        swapModeIsActive = false;
        allFightersListSelected = true;

        SetSelectedFighterButton(selectedAllFightersButton, overrideNoPreviouslySelectedButton: true);
        selectedEquippingFighterButton.SetSelectedForSwapState(false);
        selectedEquippingFighterButton.FadeOutlineAlphaOut();

        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    private void OnSwapModeConfirm()
    {
        Fighter oldFighter = selectedButtonForSwap.myFighter;
        Fighter newFighter = selectedEquippingFighterButton.myFighter;

        if (oldFighter == newFighter)
        {
            swapModeIsActive = false;
            selectedButtonForSwap.SetSelectedForSwapState(false);
            selectedButtonForSwap.InstantlyDisableOutlineAlpha();
            selectedEquippingFighterButton.SetOutlineColorToHoverState();

            MainMenuManager.singleton.confirmContainer.SetActionText("Edit Party");
            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
            return;
        }

        int oldIndex = equippedFightersList.IndexOf(selectedButtonForSwap);
        int newIndex = equippedFightersList.IndexOf(selectedEquippingFighterButton);
        //Debug.Log("Swapped Fighter " + oldFighter.displayName + " at index " + oldIndex + " with Fighter " + newFighter.displayName + " at index " + newIndex);

        equippedFightersList[oldIndex].UpdateFromFighterData(newFighter);
        BattleManager.SetPlayerFighter(newFighter, oldIndex);

        equippedFightersList[newIndex].UpdateFromFighterData(oldFighter);
        BattleManager.SetPlayerFighter(oldFighter, newIndex);

        swapModeIsActive = false;

        selectedButtonForSwap.SetSelectedForSwapState(false);
        if (selectedEquippingFighterButton != selectedButtonForSwap) selectedButtonForSwap.FadeOutlineAlphaOut();

        MainMenuManager.UpdateActiveFighterDisplay(oldFighter);

        MainMenuManager.singleton.confirmContainer.SetActionText("Edit Party");
        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    public override void OnCancel()
    {
        if (equipModeIsActive)
        {
            equipModeIsActive = false;
            allFightersListSelected = true;

            if (hoveredFighterButton == null || hoveredFighterButton != null && hoveredFighterButton != selectedEquippingFighterButton) selectedEquippingFighterButton.FadeOutlineAlphaOut();
            if (hoveredFighterButton != null && hoveredFighterButton != selectedAllFightersButton)
            {
                selectedAllFightersButton.FadeOutlineAlphaOut();
                SetSelectedFighterButton(hoveredFighterButton, overrideNoPreviouslySelectedButton: true);
            }
            else SetSelectedFighterButton(selectedAllFightersButton, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else if (swapModeIsActive)
        {
            swapModeIsActive = false;
            selectedButtonForSwap.SetSelectedForSwapState(false);

            if (hoveredFighterButton != null && hoveredFighterButton != selectedEquippingFighterButton) selectedEquippingFighterButton.FadeOutlineAlphaOut();
            if (hoveredFighterButton == null && selectedEquippingFighterButton != selectedButtonForSwap) selectedEquippingFighterButton.FadeOutlineAlphaOut();

            if (hoveredFighterButton != null && hoveredFighterButton != selectedButtonForSwap)
            {
                selectedButtonForSwap.FadeOutlineAlphaOut();
                SetSelectedFighterButton(hoveredFighterButton, overrideNoPreviouslySelectedButton: true);
            }
            else SetSelectedFighterButton(selectedButtonForSwap, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else
        {
            MainMenuManager.ChangeScreen(MainMenuUIScreens.TITLE, startPos: -1920);
        }
    }
}