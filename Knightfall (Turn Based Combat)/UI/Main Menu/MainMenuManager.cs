using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum MainMenuUIScreens
{
    TITLE,
    PARTY,
    WEAPONS,
    SKILLS,
    PERKS,
    COUNT
}

public class MainMenuManager : MonoBehaviour
{
    public GameObject parentObj;

    private static MainMenuUIScreens CurrentScreen;
    [Header("All Screens")]
    public static BaseCustomizationUI[] AllScreensArray;

    public SkillCustomizationUI skillUI;
    public WeaponCustomizationUI weaponUI;
    public PerkCustomizationUI perkUI;
    public PartyCompositionUI partyUI;
    public TitleScreenUI titleUI;

    [Header("Gear Screen Visuals")]
    public GameObject gearScreensParent;
    public List<GearScreenUIContainer> gearScreenContainers = new List<GearScreenUIContainer>();
    public static int gearScreenIndex;

    [Header("Fighter Visuals")]
    public GameObject fighterIconsParent;
    public List<PartyCustomizationFighterIcon> fighterIcons = new List<PartyCustomizationFighterIcon>();
    public static int fighterIndex;

    public GameObject activeFighterParent;

    public TextMeshProUGUI fighterNameText;
    public TextMeshProUGUI fighterDescText;
    public TextMeshProUGUI fighterRoleText;
    public TextMeshProUGUI fighterAttributeText;

    [Header("Footer Input Containers")]
    public FooterInputContainer playContainer;
    public FooterInputContainer resetContainer;
    public FooterInputContainer confirmContainer;
    public FooterInputContainer cancelContainer;
    public FooterInputContainer infoContainer;

    [Header("Input Icons")]
    public Image scrollPrimaryLeftImage;
    public Image scrollPrimaryRightImage;
    public Image scrollSecondaryLeftImage;
    public Image scrollSecondaryRightImage;

    public static bool isActive;

    public const int AVAILABLE_HORIZONTAL_BUTTONS = 7;
    public const int AVAILABLE_VERTICAL_BUTTONS = 2;

    #region Singleton

    public static MainMenuManager singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
        else Destroy(this.gameObject);


        Initialize();
    }

    #endregion

    private void Initialize()
    {
        AllScreensArray = new BaseCustomizationUI[(int)MainMenuUIScreens.COUNT];
        AllScreensArray[(int)MainMenuUIScreens.TITLE] = titleUI;
        AllScreensArray[(int)MainMenuUIScreens.PARTY] = partyUI;
        AllScreensArray[(int)MainMenuUIScreens.WEAPONS] = weaponUI;
        AllScreensArray[(int)MainMenuUIScreens.SKILLS] = skillUI;
        AllScreensArray[(int)MainMenuUIScreens.PERKS] = perkUI;

        for (int i = 0; i < AllScreensArray.Length; i++)
        {
            AllScreensArray[i].Initialize();
        }

        parentObj.SetActive(false);

        OpenTitleScreen();
    }

    public static void ChangeScreen(MainMenuUIScreens newScreen, float startPos = 1920)
    {
        if (isAnimating) return;

        singleton.StartCoroutine(singleton.ChangeScreensCoroutine(newScreen, startPos));
    }

    public static void ChangeScreenNoAnimation(MainMenuUIScreens newScreen)
    {
        AllScreensArray[(int)CurrentScreen].CloseMenu();
        CurrentScreen = newScreen;
        AllScreensArray[(int)CurrentScreen].OpenMenu();
    }

    private static bool isAnimating;
    private IEnumerator ChangeScreensCoroutine(MainMenuUIScreens newScreen, float startPos)
    {
        isAnimating = true;

        AllScreensArray[(int)newScreen].OpenMenu();

        float animTime = 0.2f;

        RectTransform oldScreenRT = AllScreensArray[(int)CurrentScreen].parentRT;
        RectTransform newScreenRT = AllScreensArray[(int)newScreen].parentRT;
        newScreenRT.transform.localPosition = new Vector3(startPos, 0);
        newScreenRT.gameObject.SetActive(true);

        StartCoroutine(UIAnimations.MoveLocalX(oldScreenRT, -startPos, animTime));
        StartCoroutine(UIAnimations.MoveLocalX(newScreenRT, 0, animTime));

        yield return new WaitForSeconds(animTime + 0.05f);

        AllScreensArray[(int)CurrentScreen].CloseMenu();
        CurrentScreen = newScreen;

        isAnimating = false;
    }

    public static void MoveCursorY(int moveDirection)
    {
        AllScreensArray[(int)CurrentScreen].MoveCursorY(moveDirection);
    }

    public static void MoveCursorX(int moveDirection)
    {
        AllScreensArray[(int)CurrentScreen].MoveCursorX(moveDirection);
    }

    public static void OnScrollPrimary(int scrollDirection)
    {
        if (!AllScreensArray[(int)CurrentScreen].CanScroll()) return;

        singleton.gearScreenContainers[gearScreenIndex].OnDeselected();

        gearScreenIndex += scrollDirection;

        if (gearScreenIndex < 0) gearScreenIndex = 2;
        if (gearScreenIndex > 2) gearScreenIndex = 0;

        singleton.gearScreenContainers[gearScreenIndex].OnSelected();
        ChangeScreenFromGearScreenContainer();
    }

    public static void OnClickedGearScreenContainer(int newGearScreenIndex)
    {
        if (!AllScreensArray[(int)CurrentScreen].CanScroll()) return;
        if (gearScreenIndex == newGearScreenIndex) return;

        singleton.gearScreenContainers[gearScreenIndex].OnDeselected();

        gearScreenIndex = newGearScreenIndex;

        if (gearScreenIndex < 0) gearScreenIndex = singleton.gearScreenContainers.Count - 1;
        if (gearScreenIndex > singleton.gearScreenContainers.Count - 1) gearScreenIndex = 0;

        singleton.gearScreenContainers[gearScreenIndex].OnSelected();
        ChangeScreenFromGearScreenContainer();

    }

    public static void ChangeScreenFromGearScreenContainer(bool noAnimation = true)
    {
        switch (gearScreenIndex)
        {
            case 0:
                if (noAnimation) ChangeScreenNoAnimation(MainMenuUIScreens.WEAPONS);
                else ChangeScreen(MainMenuUIScreens.WEAPONS);
                break;
            case 1:
                if (noAnimation) ChangeScreenNoAnimation(MainMenuUIScreens.SKILLS);
                else ChangeScreen(MainMenuUIScreens.SKILLS);
                break;
            case 2:
                if (noAnimation) ChangeScreenNoAnimation(MainMenuUIScreens.PERKS);
                else ChangeScreen(MainMenuUIScreens.PERKS);
                break;
        }
    }

    public static void OnScrollSecondary(int scrollDirection)
    {
        if (!AllScreensArray[(int)CurrentScreen].CanScroll()) return;

        singleton.fighterIcons[fighterIndex].OnDeselected();

        fighterIndex += scrollDirection;

        if (fighterIndex < 0) fighterIndex = BattleManager.singleton.PlayerFightersList.Count - 1;
        if (fighterIndex > BattleManager.singleton.PlayerFightersList.Count - 1) fighterIndex = 0;

        singleton.fighterIcons[fighterIndex].OnSelected();

        AllScreensArray[(int)CurrentScreen].OnScrollSecondary();
    }

    public static void OnClickedFighterIcon(int newFighterIndex)
    {
        if (!AllScreensArray[(int)CurrentScreen].CanScroll()) return;
        if (fighterIndex == newFighterIndex) return;

        singleton.fighterIcons[fighterIndex].OnDeselected();

        fighterIndex = newFighterIndex;

        if (fighterIndex < 0) fighterIndex = BattleManager.singleton.PlayerFightersList.Count - 1;
        if (fighterIndex > BattleManager.singleton.PlayerFightersList.Count - 1) fighterIndex = 0;

        singleton.fighterIcons[fighterIndex].OnSelected();
        AllScreensArray[(int)CurrentScreen].OnScrollSecondary();
    }

    public static void UpdateActiveFighterDisplay(Fighter fighter)
    {
        singleton.fighterNameText.text = StringManager.GetString(fighter.refName + StringManager.NAME);
        singleton.fighterDescText.text = StringManager.GetString(fighter.refName + StringManager.DESCRIPTION);

        string roleString = "-";
        for (int i = 0; i < fighter.roleStrings.Count; i++)
        {
            if (i > 0) roleString += "/";
            roleString += StringManager.GetString(fighter.roleStrings[i] + StringManager.NAME);
        }

        singleton.fighterRoleText.text = roleString;
        singleton.fighterAttributeText.text = "-" + StringManager.GetString(fighter.descriptorAttributeString + StringManager.NAME);

    }

    public static void OnConfirm()
    {
        AllScreensArray[(int)CurrentScreen].OnConfirm();
    }

    public static void OnCancel()
    {
        AllScreensArray[(int)CurrentScreen].OnCancel();
    }

    public static void OnPlay()
    {
        AllScreensArray[(int)CurrentScreen].OnPlay();
    }

    public static void OnReset()
    {
        AllScreensArray[(int)CurrentScreen].OnReset();
    }

    public static void OnInfo()
    {
        AllScreensArray[(int)CurrentScreen].OnInfo();
    }

    public static void OpenTitleScreen()
    {
        isActive = true;
        CurrentScreen = MainMenuUIScreens.TITLE;
        singleton.titleUI.OpenMenu();
        singleton.titleUI.parentObj.transform.localPosition = Vector3.zero;
        singleton.parentObj.SetActive(true);
    }

    public static void CloseCurrentMenuAndStartTheGame()
    {
        if (isAnimating) return;

        singleton.StartCoroutine(singleton.CloseCurrentMenuAndStartTheGameCoroutine());
    }


    private IEnumerator CloseCurrentMenuAndStartTheGameCoroutine()
    {
        isAnimating = true;

        // Black Fades In
        FadeManager.singleton.InitiateFade(true);
        yield return new WaitForSeconds(FadeManager.FADE_TIME + 0.05f);

        // Disables Main Menu Screen
        isActive = false;
        AllScreensArray[(int)CurrentScreen].CloseMenu();
        singleton.parentObj.SetActive(false);

        // Black Fades Out
        FadeManager.singleton.InitiateFade(false);
        yield return new WaitForSeconds((FadeManager.FADE_TIME / 2f) - 0.18f);

        // Starts Battle Stuff
        BattleManager.StartTheGame();

        isAnimating = false;
    }

    public static void SetFighterIconsVisibility(bool state)
    {
        singleton.fighterIconsParent.SetActive(state);
    }

    public static void SetActiveFighterInfoVisibility(bool state)
    {
        singleton.activeFighterParent.SetActive(state);
    }

    public void UpdateFighterIcons()
    {
        for (int i = 0; i < singleton.fighterIcons.Count; i++)
        {
            singleton.fighterIcons[i].iconImage.sprite = BattleManager.singleton.PlayerFightersList[i].portraitSprite;
        }
    }

    public static void UpdateInputSprites(InputType inputType)
    {
        singleton.playContainer.SetInputSprite(InputHandler.GetInputSpriteFromAction(inputType, InputAction.PLAY));
        singleton.resetContainer.SetInputSprite(InputHandler.GetInputSpriteFromAction(inputType, InputAction.RESET));
        singleton.confirmContainer.SetInputSprite(InputHandler.GetInputSpriteFromAction(inputType, InputAction.CONFIRM));
        singleton.cancelContainer.SetInputSprite(InputHandler.GetInputSpriteFromAction(inputType, InputAction.CANCEL));
        singleton.infoContainer.SetInputSprite(InputHandler.GetInputSpriteFromAction(inputType, InputAction.INFO));

        singleton.scrollPrimaryLeftImage.sprite = InputHandler.GetInputSpriteFromAction(inputType, InputAction.SCROLL_PRIMARY_LEFT);
        singleton.scrollPrimaryRightImage.sprite = InputHandler.GetInputSpriteFromAction(inputType, InputAction.SCROLL_PRIMARY_RIGHT);
        singleton.scrollSecondaryLeftImage.sprite = InputHandler.GetInputSpriteFromAction(inputType, InputAction.SCROLL_SECONDARY_LEFT);
        singleton.scrollSecondaryRightImage.sprite = InputHandler.GetInputSpriteFromAction(inputType, InputAction.SCROLL_SECONDARY_RIGHT);
    }

    public static void DisableAllFooterContainers()
    {
        singleton.playContainer.SetVisibility(false);
        singleton.resetContainer.SetVisibility(false);
        singleton.confirmContainer.SetVisibility(false);
        singleton.cancelContainer.SetVisibility(false);
        singleton.infoContainer.SetVisibility(false);
    }

    public static MainMenuUIScreens GetCurrentScreenType()
    {
        return CurrentScreen;
    }
}