using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillCustomizationUI : BaseCustomizationUI
{
    [Header("Skills Customization")]
    public List<GameObject> objectsToEnable = new List<GameObject>();
    public List<EquipSkillUIButton> allSkillsList = new List<EquipSkillUIButton>();
    public List<EquipSkillUIButton> equippedSkillsList = new List<EquipSkillUIButton>();
    public Dictionary<string, List<Skill>> dictAllSkillsByFighter;
    public Dictionary<string, EquipSkillUIButton> dictAllSkillButtons;

    public bool allSkillsListSelected; // Hovering over the All Skills List or not
    public static bool equipModeIsActive; // Hovering the Equip List & Ready to Replace the selected button with one from All Skills List
    public static bool swapModeIsActive; // Hovering the Equip List & Ready to Swap the selected button with another one from Equipped List

    private Vector2Int allSkillsButtonIndex;
    private EquipSkillUIButton[,] allSkillsButton2DArray;
    public EquipSkillUIButton selectedAllSkillsButton;

    public const int ALL_SKILLS_HORIZONTAL_BUTTONS = 2;
    public const int ALL_SKILLS_VERTICAL_BUTTONS = 5;

    private Vector2Int equippedSkillsButtonIndex;
    private EquipSkillUIButton[,] equippedSkillsButton2DArray;
    public EquipSkillUIButton selectedEquippedSkillsButton;
    public EquipSkillUIButton selectedButtonForSwap;

    public const int EQUIPPED_SKILLS_HORIZONTAL_BUTTONS = 3;
    public const int EQUIPPED_SKILLS_VERTICAL_BUTTONS = 2;

    public EquipSkillUIButton hoveredSkillButton;

    public Transform allSkillsParent;
    public Transform equippedSkillsParent;

    [Header("Skill Tooltip")]
    public GameObject tooltip;
    public TextMeshProUGUI tooltipHeaderText;
    public TextMeshProUGUI tooltipDescriptionText;
    public GameObject tooltipCostElements;
    public TextMeshProUGUI tooltipCostText;
    public Image tooltipAdditionalResourceImage;
    public TextMeshProUGUI tooltipAdditionalResourceCostText;
    public GameObject tooltipHealthCostElements;
    public Image tooltipHealthCostFill;
    private Coroutine openTooltipAnimationCoroutine;

    public TextMeshProUGUI equippedText;
    public TextMeshProUGUI availableText;

    [Header("Keyword Tooltip")]
    public KeywordTooltip keywordTooltip;
    public int currentKeywordIndex;
    public List<string> allKeywordsForSkill;

    public const string SKILLS = "Skills/";

    public const float COST_STARTING_X_POS = 170f;
    public const float COST_X_OFFSET = -50f;
    public const float COST_Y_POS = 260f;

    public override void Initialize()
    {
        allKeywordsForSkill = new List<string>();
        CreateSkillsDictionary();
        SetupSkillsCustomizationMenuForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);
        InitializeSkillButtonArrays();
    }

    private void InitializeSkillButtonArrays()
    {
        allSkillsListSelected = true;

        allSkillsButton2DArray = new EquipSkillUIButton[MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS, MainMenuManager.AVAILABLE_VERTICAL_BUTTONS];

        for (int i = 0; i < allSkillsList.Count; i++)
        {
            if (i % 2 == 0)
            {
                int x = Mathf.FloorToInt((i + 1) / 2f);
                int y = 0;

                allSkillsButton2DArray[x, y] = allSkillsList[i];
            }
            else
            {
                int x = Mathf.FloorToInt((i) / 2f);
                int y = 1;

                allSkillsButton2DArray[x, y] = allSkillsList[i];
            }
        }

        SetSelectedSkillButton(allSkillsList[0], overrideNoPreviouslySelectedButton: true);

        equippedSkillsButton2DArray = new EquipSkillUIButton[EQUIPPED_SKILLS_HORIZONTAL_BUTTONS, EQUIPPED_SKILLS_VERTICAL_BUTTONS];
        equippedSkillsButton2DArray[0, 0] = equippedSkillsList[0];
        equippedSkillsButton2DArray[1, 0] = equippedSkillsList[1];
        equippedSkillsButton2DArray[2, 0] = equippedSkillsList[2];
        equippedSkillsButton2DArray[0, 1] = equippedSkillsList[3];
        equippedSkillsButton2DArray[1, 1] = equippedSkillsList[4];
        equippedSkillsButton2DArray[2, 1] = equippedSkillsList[5];

        equippedSkillsButtonIndex = Vector2Int.zero;
        selectedEquippedSkillsButton = equippedSkillsList[0];
    }

    private void CreateSkillsDictionary()
    {
        dictAllSkillButtons = new Dictionary<string, EquipSkillUIButton>();
        dictAllSkillsByFighter = new Dictionary<string, List<Skill>>();

        for (int i = 0; i < MainMenuManager.singleton.partyUI.allPlayerFightersList.Count; i++)
        {
            Fighter fighter = MainMenuManager.singleton.partyUI.allPlayerFightersList[i];
            List<Skill> fighterSkillsList = new List<Skill>();

            Skill[] loadedSkills = Resources.LoadAll<Skill>(SKILLS + fighter.displayName + " Skills");

            for (int j = 0; j < loadedSkills.Length; j++)
            {
                Skill loadedSkill = loadedSkills[j];
                fighterSkillsList.Add(loadedSkill);
            }

            dictAllSkillsByFighter.Add(fighter.displayName, fighterSkillsList);
        }
    }

    public void SetupSkillsCustomizationMenuForFighter(Fighter fighter)
    {
        MainMenuManager.UpdateActiveFighterDisplay(fighter);

        dictAllSkillButtons.Clear();

        List<Skill> allAvailableSkills = fighter.allAvailableSkills;
        for (int i = 0; i < allSkillsList.Count; i++)
        {
            if (i > allAvailableSkills.Count - 1)
            {
                allSkillsList[i].SetEmpty();
                continue;
            }

            Skill skill = allAvailableSkills[i];

            allSkillsList[i].UpdateFromSkillData(skill);
            if (fighter.skillLoadout.Contains(skill)) allSkillsList[i].SetSkillEquipped();
            else allSkillsList[i].SetSkillUnequipped();

            dictAllSkillButtons.Add(skill.refName, allSkillsList[i]);
        }

        for (int i = 0; i < equippedSkillsList.Count; i++)
        {
            equippedSkillsList[i].UpdateFromSkillData(fighter.skillLoadout[i]);
            equippedSkillsList[i].SetSkillEquipped();
        }
    }

    public void SetSelectedSkillButton(EquipSkillUIButton button, bool overrideNoPreviouslySelectedButton = false)
    {
        if (!button.inAllSkillsList)
        {
            if (allSkillsListSelected)
            {
                allSkillsListSelected = false;
                selectedAllSkillsButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedEquippedSkillsButton.FadeOutlineAlphaOut();
            selectedEquippedSkillsButton = button;
            selectedEquippedSkillsButton.SetOutlineColorToHoverState();
            equippedSkillsButtonIndex = button.PositionInGrid;

            if (!swapModeIsActive && !equipModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Swap Skill");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }
        else
        {
            if (!allSkillsListSelected)
            {
                allSkillsListSelected = true;
                selectedEquippedSkillsButton.FadeOutlineAlphaOut();
            }

            if (!overrideNoPreviouslySelectedButton) selectedAllSkillsButton.FadeOutlineAlphaOut();
            selectedAllSkillsButton = button;
            selectedAllSkillsButton.SetOutlineColorToHoverState();
            allSkillsButtonIndex = button.PositionInGrid;

            if (!equipModeIsActive && !swapModeIsActive) MainMenuManager.singleton.confirmContainer.SetActionText("Equip Skill");
            else MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
        }

        UpdateTooltipFromButton(button);
    }

    private void UpdateTooltipFromButton(EquipSkillUIButton button)
    {
        Skill skill = button.mySkill;
        if (skill == null) return;

        if (skill.sacrificePercentOfTotalHealth > 0)
        {
            tooltipHealthCostElements.SetActive(true);
            float fill = 1f - skill.sacrificePercentOfTotalHealth;
            if (fill > 0.7f) fill = 0.7f; // Makes it more readable
            tooltipHealthCostFill.fillAmount = fill;
        }
        else tooltipHealthCostElements.SetActive(false);
        // Support for Additional Resources Costs other than just AP
        if (skill.apCost > 0)
        {
            tooltipCostElements.SetActive(true);
            tooltipCostText.text = skill.apCost.ToString();
        }
        else if (skill.isVariableAPCost)
        {
            tooltipCostElements.SetActive(true);
            tooltipCostText.text = "X";
        }
        else tooltipCostElements.SetActive(false);

        if (skill.additionalResourceCostSprite != null)
        {
            tooltipAdditionalResourceImage.gameObject.SetActive(true);
            tooltipAdditionalResourceImage.sprite = skill.additionalResourceCostSprite;
        }
        else tooltipAdditionalResourceImage.gameObject.SetActive(false);
        if (skill.additionalResourceCostAmount > 0)
        {
            tooltipAdditionalResourceCostText.gameObject.SetActive(true);
            tooltipAdditionalResourceCostText.text = skill.additionalResourceCostAmount.ToString();
        }
        else tooltipAdditionalResourceCostText.gameObject.SetActive(false);

        tooltipHeaderText.text = StringManager.GetString(skill.refName + StringManager.NAME);
        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];
        tooltipDescriptionText.text = StringManager.GetSkillDescriptionString(skill.refName + StringManager.DESCRIPTION, fighter, skill);

        if (keywordTooltip.isDisplayingTooltip) keywordTooltip.DisableTooltip();
        currentKeywordIndex = 0;

        if (StringManager.HasKeywords(skill.refName + StringManager.DESCRIPTION))
        {
            allKeywordsForSkill = StringManager.GetKeywordsInString(skill.refName + StringManager.DESCRIPTION);
            for (int i = 0; i < allKeywordsForSkill.Count; i++)
            {
                if (BattleManager.singleton.debugStringManager) Debug.Log("Keyword in " + skill.refName + StringManager.DESCRIPTION + " " + allKeywordsForSkill[i]);
            }

            MainMenuManager.singleton.infoContainer.SetVisibility(true);
        }
        else
        {
            allKeywordsForSkill.Clear();
            MainMenuManager.singleton.infoContainer.SetVisibility(false);
        }

        /*
        if (button.inAllSkillsList)
        {
            tooltip.transform.SetParent(allSkillsParent);
            // Prevents the tooltip from overlapping with the Equipped Perks section
            float tooltipYPos = button.PositionInGrid.y < 4 ? button.transform.localPosition.y : -150f;
            tooltip.transform.localPosition = new Vector3(502f, tooltipYPos);
        }
        else
        {
            tooltip.transform.SetParent(equippedSkillsParent);
            float tooltipXPos = button.PositionInGrid.x == 0 ? 0f : button.transform.localPosition.x;
            tooltip.transform.localPosition = new Vector3(tooltipXPos, 325f);
        }
        */

        int costElementsActive = 0;
        if (tooltipCostElements.activeSelf)
        {
            tooltipCostElements.transform.localPosition = new Vector3(COST_STARTING_X_POS + (costElementsActive * COST_X_OFFSET), COST_Y_POS, 0);
            costElementsActive++;
        }
        if (tooltipAdditionalResourceImage.gameObject.activeSelf)
        {
            tooltipAdditionalResourceImage.transform.localPosition = new Vector3(COST_STARTING_X_POS + (costElementsActive * COST_X_OFFSET), COST_Y_POS, 0);
            costElementsActive++;
        }
        if (tooltipHealthCostElements.activeSelf)
        {
            tooltipHealthCostElements.transform.localPosition = new Vector3(COST_STARTING_X_POS + (costElementsActive * COST_X_OFFSET), COST_Y_POS, 0);
        }

        if (openTooltipAnimationCoroutine != null) StopCoroutine(openTooltipAnimationCoroutine);
        openTooltipAnimationCoroutine = StartCoroutine(OpenTooltipAnimationCoroutine());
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

    public void DisableSkillTooltip()
    {
        if (openTooltipAnimationCoroutine != null) StopCoroutine(openTooltipAnimationCoroutine);
        LeanTween.cancel(tooltip);
        LeanTween.scale(tooltip, Vector3.zero, 0.1f);
    }

    public override void OpenMenu()
    {
        base.OpenMenu();

        equippedText.text = "Equipped Skills";
        availableText.text = "Available Skills";

        for (int i = 0; i < objectsToEnable.Count; i++)
        {
            objectsToEnable[i].SetActive(true);
        }

        SetupSkillsCustomizationMenuForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);

        allSkillsListSelected = true;
        selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
        if (selectedEquippedSkillsButton != equippedSkillsList[0]) selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
        SetSelectedSkillButton(equippedSkillsList[0], overrideNoPreviouslySelectedButton: true);

        MainMenuManager.singleton.UpdateFighterIcons();

        MainMenuManager.singleton.playContainer.SetActionText("Play (Hold)");
    }

    public override void CloseMenu()
    {
        for (int i = 0; i < objectsToEnable.Count; i++)
        {
            objectsToEnable[i].SetActive(false);
        }

        tooltipCostElements.SetActive(false);
        tooltipAdditionalResourceImage.gameObject.SetActive(false);
        tooltipHealthCostElements.SetActive(false);

        if (keywordTooltip.isDisplayingTooltip) keywordTooltip.DisableTooltip();
        if (selectedAllSkillsButton.keywordTooltip.isDisplayingTooltip) selectedEquippedSkillsButton.keywordTooltip.DisableTooltip();
        if (selectedEquippedSkillsButton.keywordTooltip.isDisplayingTooltip) selectedEquippedSkillsButton.keywordTooltip.DisableTooltip();

        base.CloseMenu();
    }

    public override void MoveCursorY(int moveDirection)
    {
        if (allSkillsListSelected)
        {
            if (allSkillsButtonIndex.y == 0 && moveDirection < 0)
            {
                MoveOverToEquippedSkillsSection();
                return;
            }
            if (allSkillsButtonIndex.y == MainMenuManager.AVAILABLE_VERTICAL_BUTTONS - 1 && moveDirection > 0) return;

            int newYIndex = allSkillsButtonIndex.y + moveDirection;
            EquipSkillUIButton newButton = allSkillsButton2DArray[allSkillsButtonIndex.x, newYIndex];
            if (newButton.IsDisabled())
            {
                Debug.Log("Setting X Index");
                // Checks the other horizontal button in this direction
                int newXIndex = allSkillsButtonIndex.x == 0 ? 1 : 0;
                newButton = allSkillsButton2DArray[newXIndex, newYIndex];
                if (newButton.isEmpty) return;
                else
                {
                    allSkillsButtonIndex.x = newXIndex;
                }
            }

            selectedAllSkillsButton.InstantlyDisableOutlineAlpha();
            SetSelectedSkillButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
        else
        {
            if (equippedSkillsButtonIndex.y == 0 && moveDirection < 0) return;
            if (equippedSkillsButtonIndex.y == EQUIPPED_SKILLS_VERTICAL_BUTTONS - 1 && moveDirection > 0)
            {
                if (equipModeIsActive) return;

                MoveOverToAllSkillsSection();
                return;
            }

            selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
            equippedSkillsButtonIndex.y += moveDirection;
            SetSelectedSkillButton(equippedSkillsButton2DArray[equippedSkillsButtonIndex.x, equippedSkillsButtonIndex.y], overrideNoPreviouslySelectedButton: true);
        }
    }

    public override void MoveCursorX(int moveDirection)
    {
        if (allSkillsListSelected)
        {
            if (allSkillsButtonIndex.x == 0 && moveDirection < 0) return;
            if (allSkillsButtonIndex.x == MainMenuManager.AVAILABLE_HORIZONTAL_BUTTONS - 1 && moveDirection > 0) return;

            int newXIndex = allSkillsButtonIndex.x + moveDirection;
            EquipSkillUIButton newButton = allSkillsButton2DArray[newXIndex, allSkillsButtonIndex.y];
            if (newButton.isEmpty) return;
            
            selectedAllSkillsButton.InstantlyDisableOutlineAlpha();
            SetSelectedSkillButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
        else
        {
            if (equippedSkillsButtonIndex.x == 0 && moveDirection < 0) return;
            if (equippedSkillsButtonIndex.x == EQUIPPED_SKILLS_HORIZONTAL_BUTTONS - 1 && moveDirection > 0) return;
            if (swapModeIsActive && equippedSkillsButtonIndex.x == 0 && moveDirection < 0) return;
            if (equipModeIsActive && equippedSkillsButtonIndex.x == 0 && moveDirection < 0) return;

            int newXIndex = equippedSkillsButtonIndex.x + moveDirection;
            EquipSkillUIButton newButton = equippedSkillsButton2DArray[newXIndex, equippedSkillsButtonIndex.y];
            if (newButton.isEmpty) return;

            selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
            SetSelectedSkillButton(newButton, overrideNoPreviouslySelectedButton: true);
        }
    }

    private void MoveOverToEquippedSkillsSection()
    {
        allSkillsListSelected = false;
        selectedAllSkillsButton.InstantlyDisableOutlineAlpha();
        SetSelectedSkillButton(equippedSkillsButton2DArray[0, 1], overrideNoPreviouslySelectedButton: true);
    }

    private void MoveOverToAllSkillsSection()
    {
        allSkillsListSelected = true;
        selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
        SetSelectedSkillButton(allSkillsButton2DArray[0, 0], overrideNoPreviouslySelectedButton: true);
    }

    public void OnCursorHoveredOverSkillButton(EquipSkillUIButton skillUIButton)
    {
        hoveredSkillButton = skillUIButton;
    }

    public void OnCursorStoppedHoveringSkillButton()
    {
        if (allSkillsListSelected) allSkillsButtonIndex = selectedAllSkillsButton.PositionInGrid;
        else equippedSkillsButtonIndex = selectedEquippedSkillsButton.PositionInGrid;

        hoveredSkillButton = null;
    }

    public override bool CanScroll()
    {
        if (equipModeIsActive || swapModeIsActive) return false;

        return true;
    }

    public override void OnScrollSecondary()
    {
        SetupSkillsCustomizationMenuForFighter(BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex]);
        
        if (selectedEquippedSkillsButton != equippedSkillsList[0]) selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
        SetSelectedSkillButton(equippedSkillsList[0], overrideNoPreviouslySelectedButton: true);
        
        if (allSkillsListSelected) UpdateTooltipFromButton(selectedAllSkillsButton);
        else UpdateTooltipFromButton(selectedEquippedSkillsButton);
    }

    public override void OnConfirm()
    {
        if (equipModeIsActive || swapModeIsActive && allSkillsListSelected) OnEquipModeConfirm();
        else if (swapModeIsActive) OnSwapModeConfirm();
        else
        {
            if (allSkillsListSelected)
            {
                equipModeIsActive = true;
                allSkillsListSelected = false;
                selectedAllSkillsButton.SetOutlineColorToSelectedState();

                SetSelectedSkillButton(equippedSkillsButton2DArray[0, 0], overrideNoPreviouslySelectedButton: true);
            }
            else
            {
                swapModeIsActive = true;
                selectedButtonForSwap = selectedEquippedSkillsButton;
                selectedButtonForSwap.SetOutlineColorToSelectedState();
                selectedButtonForSwap.SetSelectedForSwapState(true);

                //SetSelectedSkillButton(allSkillsButton2DArray[0, 0], overrideNoPreviouslySelectedButton: true);
            }

            MainMenuManager.singleton.confirmContainer.SetActionText("Confirm");
            MainMenuManager.singleton.cancelContainer.SetActionText("Cancel");
        }
    }

    private void OnEquipModeConfirm()
    {
        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];
        if (swapModeIsActive) selectedEquippedSkillsButton = selectedButtonForSwap;
        Skill oldSkill = selectedEquippedSkillsButton.mySkill;
        Skill newSkill = selectedAllSkillsButton.mySkill;

        if (fighter.skillLoadout.Contains(newSkill))
        {
            int replaceIndex = fighter.skillLoadout.IndexOf(newSkill);
            equippedSkillsList[replaceIndex].UpdateFromSkillData(oldSkill);
            fighter.skillLoadout[replaceIndex] = oldSkill;
        }
        else
        {
            // Visually sets old skill on All Skills list as Unequipped, and new skill as Equipped
            SetAllSkillsButtonUnequippedFromSkill(oldSkill);
        }

        selectedEquippedSkillsButton.UpdateFromSkillData(newSkill);

        int loadoutIndex = equippedSkillsList.IndexOf(selectedEquippedSkillsButton);
        fighter.skillLoadout[loadoutIndex] = selectedAllSkillsButton.mySkill;

        equipModeIsActive = false;
        swapModeIsActive = false;
        allSkillsListSelected = true;

        selectedAllSkillsButton.SetSkillEquipped();
        SetSelectedSkillButton(selectedAllSkillsButton, overrideNoPreviouslySelectedButton: true);
        selectedEquippedSkillsButton.SetSelectedForSwapState(false);
        selectedEquippedSkillsButton.FadeOutlineAlphaOut();

        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    private void OnSwapModeConfirm()
    {
        Fighter fighter = BattleManager.singleton.PlayerFightersList[MainMenuManager.fighterIndex];
        Skill oldSkill = selectedButtonForSwap.mySkill;
        Skill newSkill = selectedEquippedSkillsButton.mySkill;

        if (oldSkill == newSkill)
        {
            swapModeIsActive = false;
            selectedButtonForSwap.SetSelectedForSwapState(false);
            selectedButtonForSwap.InstantlyDisableOutlineAlpha();
            selectedEquippedSkillsButton.SetOutlineColorToHoverState();

            MainMenuManager.singleton.confirmContainer.SetActionText("Swap Skill");
            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
            return;
        }

        int oldIndex = equippedSkillsList.IndexOf(selectedButtonForSwap);
        int newIndex = equippedSkillsList.IndexOf(selectedEquippedSkillsButton);

        equippedSkillsList[oldIndex].UpdateFromSkillData(newSkill);
        fighter.skillLoadout[oldIndex] = newSkill;

        equippedSkillsList[newIndex].UpdateFromSkillData(oldSkill);
        fighter.skillLoadout[newIndex] = oldSkill;

        swapModeIsActive = false;

        selectedButtonForSwap.SetSelectedForSwapState(false);
        if (selectedEquippedSkillsButton != selectedButtonForSwap) selectedButtonForSwap.FadeOutlineAlphaOut();

        SetSelectedSkillButton(selectedEquippedSkillsButton, overrideNoPreviouslySelectedButton: true);

        MainMenuManager.singleton.cancelContainer.SetActionText("Back");
    }

    public override void OnCancel()
    {
        if (equipModeIsActive)
        {
            equipModeIsActive = false;
            allSkillsListSelected = true;

            if (hoveredSkillButton == null || hoveredSkillButton != null && hoveredSkillButton != selectedEquippedSkillsButton) selectedEquippedSkillsButton.FadeOutlineAlphaOut();
            if (hoveredSkillButton != null && hoveredSkillButton != selectedAllSkillsButton)
            {
                selectedAllSkillsButton.FadeOutlineAlphaOut();
                SetSelectedSkillButton(hoveredSkillButton, overrideNoPreviouslySelectedButton: true);
            }
            else SetSelectedSkillButton(selectedAllSkillsButton, overrideNoPreviouslySelectedButton: true);

            MainMenuManager.singleton.cancelContainer.SetActionText("Back");
        }
        else if (swapModeIsActive)
        {
            swapModeIsActive = false;
            selectedButtonForSwap.SetSelectedForSwapState(false);

            if (hoveredSkillButton != null && hoveredSkillButton != selectedEquippedSkillsButton) selectedEquippedSkillsButton.FadeOutlineAlphaOut();
            if (hoveredSkillButton == null && selectedEquippedSkillsButton != selectedButtonForSwap) selectedEquippedSkillsButton.FadeOutlineAlphaOut();

            if (hoveredSkillButton != null && hoveredSkillButton != selectedButtonForSwap) 
            {
                selectedButtonForSwap.FadeOutlineAlphaOut();
                SetSelectedSkillButton(hoveredSkillButton, overrideNoPreviouslySelectedButton: true);
            }
            else SetSelectedSkillButton(selectedButtonForSwap, overrideNoPreviouslySelectedButton: true);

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

        fighter.skillLoadout = new List<Skill>(fighter.defaultSkillLoadout);
        SetupSkillsCustomizationMenuForFighter(fighter);

        if (selectedEquippedSkillsButton != equippedSkillsList[0]) selectedEquippedSkillsButton.InstantlyDisableOutlineAlpha();
        SetSelectedSkillButton(equippedSkillsList[0], overrideNoPreviouslySelectedButton: true);
    }

    public override void OnPlay()
    {
        MainMenuManager.CloseCurrentMenuAndStartTheGame();
    }

    public override void OnInfo()
    {
        if (allKeywordsForSkill.Count == 0) return;

        if (!keywordTooltip.isDisplayingTooltip)
        {
            UpdateKeywordTooltip();

            if (currentKeywordIndex == allKeywordsForSkill.Count - 1) MainMenuManager.singleton.infoContainer.SetActionText("Close Tooltip");
            else MainMenuManager.singleton.infoContainer.SetActionText("Cycle Tooltip");
        }
        else
        {
            // Increment the keyword index
            currentKeywordIndex++;
            if (currentKeywordIndex <= allKeywordsForSkill.Count - 1)
            {
                UpdateKeywordTooltip();

                if (currentKeywordIndex == allKeywordsForSkill.Count - 1) MainMenuManager.singleton.infoContainer.SetActionText("Close Tooltip");
                else MainMenuManager.singleton.infoContainer.SetActionText("Cycle Tooltip");
            }
            else
            {
                currentKeywordIndex = 0;
                keywordTooltip.DisableTooltip();

                MainMenuManager.singleton.infoContainer.SetActionText("Open Tooltip");
            }
        }
    }

    private void UpdateKeywordTooltip()
    {
        string keyword = allKeywordsForSkill[currentKeywordIndex];
        string keywordRefName = StringManager.KEYWORD + keyword.ToLowerInvariant() + StringManager.NAME;
        string descriptionRefName = StringManager.KEYWORD + keyword.ToLowerInvariant() + StringManager.DESCRIPTION;
        keywordTooltip.SetupTooltip(StringManager.GetString(keywordRefName), StringManager.GetString(descriptionRefName), keywordTooltip.transform.position);
    }

    private bool isDisplayingTooltip;
    private string keywordForCurrentlyDisplayedTooltip;
    private float timeHoveringOverKeyword;
    public const float TIME_HOVERING_KEYWORD_FOR_TOOLTIP = 0.1f;
    private void Update()
    {
        if (!hasFocus) return;

        CheckForHoveringOverKeywords();
    }

    private void CheckForHoveringOverKeywords()
    {
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(tooltipDescriptionText, Input.mousePosition, null);
        if (linkIndex != -1) // Hovering over a TextMeshPro Link
        {
            TMP_LinkInfo linkInfo = tooltipDescriptionText.textInfo.linkInfo[linkIndex];
            string keyword = linkInfo.GetLinkID();

            timeHoveringOverKeyword += Time.deltaTime;

            if (timeHoveringOverKeyword < TIME_HOVERING_KEYWORD_FOR_TOOLTIP) return;

            // Hovering over the same keyword that's currently being displayed
            if (keywordForCurrentlyDisplayedTooltip == keyword) return;

            string keywordRefName = StringManager.KEYWORD + keyword.ToLowerInvariant() + StringManager.NAME;
            string descriptionRefName = StringManager.KEYWORD + keyword.ToLowerInvariant() + StringManager.DESCRIPTION;
            keywordTooltip.SetupTooltip(StringManager.GetString(keywordRefName), StringManager.GetString(descriptionRefName), keywordTooltip.transform.position);
            isDisplayingTooltip = true;
            keywordForCurrentlyDisplayedTooltip = keyword;
        }
        else if (isDisplayingTooltip)
        {
            DisableKeywordTooltip();
        }
    }

    private void DisableKeywordTooltip()
    {
        keywordTooltip.DisableTooltip();
        isDisplayingTooltip = false;
        keywordForCurrentlyDisplayedTooltip = "";
        timeHoveringOverKeyword = 0;
    }

    public void SetAllSkillsButtonUnequippedFromSkill(Skill skill)
    {
        if (!dictAllSkillButtons.TryGetValue(skill.refName, out EquipSkillUIButton skillButton)) return;

        skillButton.SetSkillUnequipped();
    }
}