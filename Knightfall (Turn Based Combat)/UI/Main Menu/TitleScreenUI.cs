using System.Collections.Generic;
using UnityEngine;

public class TitleScreenUI : BaseCustomizationUI
{
    public GameObject footerParent;

    public int buttonIndex;
    public List<OverviewUIButton> titleButtons = new List<OverviewUIButton>();
    public OverviewUIButton selectedButton;

    public override void OpenMenu()
    {
        MainMenuManager.DisableAllFooterContainers();
        footerParent.SetActive(false);

        base.OpenMenu();

        MainMenuManager.SetFighterIconsVisibility(false);
        MainMenuManager.SetActiveFighterInfoVisibility(false);
    }

    public override void CloseMenu()
    {
        footerParent.SetActive(true);
        
        base.CloseMenu();
    }

    public override void MoveCursorY(int moveDirection)
    {
        if (buttonIndex == 0 && moveDirection < 0) return;
        if (buttonIndex == titleButtons.Count - 1 && moveDirection > 0) return;

        buttonIndex += moveDirection;
        SetSelectedButton(titleButtons[buttonIndex]);
    }

    public void SetSelectedButton(OverviewUIButton button)
    {
        selectedButton.OnDeselected();

        selectedButton = button;
        selectedButton.OnSelected();

        buttonIndex = selectedButton.buttonIndex;
    }

    public override void OnConfirm()
    {
        switch (selectedButton.buttonIndex)
        {
            case 0:
                MainMenuManager.ChangeScreen(MainMenuUIScreens.PARTY);
                break;
            case 1:
                Application.Quit();
                break;
        }
    }
}