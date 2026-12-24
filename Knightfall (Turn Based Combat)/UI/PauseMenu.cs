using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public static bool isPaused;

    public GameObject parentObj;
    
    public int buttonIndex;
    public List<PauseUIButton> pauseButtons = new List<PauseUIButton>();
    public PauseUIButton selectedButton;

    #region Singleton

    public static PauseMenu singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
        else Destroy(this.gameObject);
    }

    #endregion

    public void OpenMenu()
    {
        isPaused = true;
        parentObj.SetActive(true);
    }

    public void MoveCursor(int moveDirection)
    {
        if (buttonIndex == 0 && moveDirection < 0) return;
        if (buttonIndex == pauseButtons.Count - 1 && moveDirection > 0) return;

        buttonIndex += moveDirection;
        SetSelectedButton(pauseButtons[buttonIndex]);
    }

    public void SetSelectedButton(PauseUIButton button)
    {
        selectedButton.OnDeselected();

        selectedButton = button;
        selectedButton.OnSelected();

        buttonIndex = selectedButton.buttonIndex;
    }

    public void OnConfirm()
    {
        switch (selectedButton.buttonIndex)
        {
            case 0:
                CloseMenu();
                break;
            case 1:
                BattleManager.GameOver(GameOverType.RESET);
                CloseMenu();
                break;
        }
    }

    public void CloseMenu()
    {
        isPaused = false;
        parentObj.SetActive(false);
    }
}