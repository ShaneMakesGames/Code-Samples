using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;

public class BattleUI : MonoBehaviour
{
    public GameObject parentObj;

    [Header("Active Hero")]
    public FighterUIContainer activeHeroUIContainer;
    public TextMeshProUGUI heroNameText;
    public Image heroPortrait;
    public Image heroHealthbarFill;
    public TextMeshProUGUI heroHealthText;

    public const int PORTRAIT_SPRITE_SIZE = 128;
    public const int BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE = 150;

    [Header("Blood Knight")]
    public GameObject bloodKnightElements;
    public Image bloodlustFill;
    public Image bloodlustBG;
    public Image vampireFangsImage;
    public Sprite cleanFangsSprite;
    public Sprite bloodyFangsSprite;

    [Header("Monk")]
    public GameObject monkElements;
    public List<Image> divinityIcons;

    [Header("Primal Druid")]
    public GameObject primalDruidElements;
    public Image animalFormImage;
    public Image animatedAnimalFormImage;
    public TextMeshProUGUI animalFormText;
    public List<Sprite> animalFormSprites = new List<Sprite>();

    [Header("Base Actions")]
    public GameObject baseActionsParentObj;
    public List<BaseActionUIButton> AllBaseActionButtonsList = new List<BaseActionUIButton>();
    public static BaseActionUIButton hoveredActionButton; // Action that the cursor is currently hovering over
    public static BaseActionUIButton selectedActionButton; // Action that is currently selected (Either from hoverstate or selected for targeting/activation)
    public static bool isSelectingBaseActions;
    public static bool targetingForUniversalAction;

    private static Vector2Int baseActionButtonIndex;
    private static BaseActionUIButton[,] baseActionButton2DArray;

    public const int HORIZONTAL_AND_VERTICAL_NUMBER_OF_ACTIONS = 2;

    [Header("Input Icons")]
    public static bool inputsBeingDisplayed;
    public GameObject inputIconsParentObj;
    public Image confirmImage;
    public Image cancelImage;

    [Header("Skills")]
    public GameObject skillsParentObj;
    public List<SkillUIButton> AllSkillButtonsList = new List<SkillUIButton>();
    public static SkillUIButton hoveredSkillButton; // Skill that the cursor is currently hovering over
    public static SkillUIButton selectedSkillButton; // Skill that is currently selected (Either from hoverstate or selected for targeting/activation)
    public static bool isSelectingSkills;

    public KeywordTooltip keywordTooltip;

    private static Vector2Int skillButtonIndex;
    private static SkillUIButton[,] skillButton2DArray;

    public const int HORIZONTAL_NUMBER_OF_SKILLS = 3;
    public const int VERTICAL_NUMBER_OF_SKILLS = 2;

    [Header("Items")]
    public GameObject itemsParentObj;
    public List<ItemUIButton> AllItemButtonsList = new List<ItemUIButton>();
    public static ItemUIButton hoveredItemButton; // Skill that the cursor is currently hovering over
    public static ItemUIButton selectedItemButton; // Skill that is currently selected (Either from hoverstate or selected for targeting/activation)
    public static bool isSelectingItems;

    private static int itemButtonIndex;

    public const int NUMBER_OF_ITEMS = 3;

    // Fighters & Targeting
    public static bool targetingModeActive;
    public static bool targetingCursorLocked;

    public static Fighter targetedFighter;
    public static int targetedFighterIndex;

    [Header("Action Name Elements")]
    public GameObject actionNameParent;
    public TextMeshProUGUI actionNameText;

    [Header("Turn Start Elements")]
    public Image turnStartBG;
    public TextMeshProUGUI turnStartText;

    public const float TURN_START_BG_STARTING_X_POS = 2888f;
    public const float TURN_START_TEXT_STARTING_X_POS = -1210;

    public const float TURN_START_FAST_ANIM_TIME = 0.2f;
    public const float TURN_START_SLOW_ANIM_TIME = 0.75f;

    #region Singleton

    public static BattleUI singleton;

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
        baseActionButton2DArray = new BaseActionUIButton[HORIZONTAL_AND_VERTICAL_NUMBER_OF_ACTIONS, HORIZONTAL_AND_VERTICAL_NUMBER_OF_ACTIONS];
        baseActionButton2DArray[0, 0] = AllBaseActionButtonsList[0];
        baseActionButton2DArray[1, 0] = AllBaseActionButtonsList[1];
        baseActionButton2DArray[0, 1] = AllBaseActionButtonsList[2];
        baseActionButton2DArray[1, 1] = AllBaseActionButtonsList[3];

        baseActionButtonIndex = Vector2Int.zero;
        selectedActionButton = AllBaseActionButtonsList[0];

        skillButton2DArray = new SkillUIButton[HORIZONTAL_NUMBER_OF_SKILLS, VERTICAL_NUMBER_OF_SKILLS];
        skillButton2DArray[0, 0] = AllSkillButtonsList[0];
        skillButton2DArray[1, 0] = AllSkillButtonsList[1];
        skillButton2DArray[2, 0] = AllSkillButtonsList[2];
        skillButton2DArray[0, 1] = AllSkillButtonsList[3];
        skillButton2DArray[1, 1] = AllSkillButtonsList[4];
        skillButton2DArray[2, 1] = AllSkillButtonsList[5];

        skillButtonIndex = Vector2Int.zero;
        selectedSkillButton = AllSkillButtonsList[0];

        selectedItemButton = AllItemButtonsList[0];
        for (int i = 0; i < BattleManager.singleton.AllItems.Count; i++)
        {
            if (i > AllItemButtonsList.Count - 1) break;
            AllItemButtonsList[i].UpdateFromItemData(BattleManager.singleton.AllItems[i]);
        }

        isSelectingBaseActions = true;
    }

    public void PlayTurnStartAnimationForFighter(Fighter fighter)
    {
        if (!BattleManager.isBattleActive) return;
        
        turnStartText.text = fighter.displayName + "'s Turn";
        BattleManager.AddCoroutineToPriorityQueue(TurnStartAnimationCoroutine());
    }

    private IEnumerator TurnStartAnimationCoroutine()
    {
        LeanTween.moveLocalX(turnStartBG.gameObject, 50, TURN_START_FAST_ANIM_TIME);
        LeanTween.moveLocalX(turnStartText.gameObject, -50, TURN_START_FAST_ANIM_TIME);
        yield return new WaitForSeconds(TURN_START_FAST_ANIM_TIME);
        LeanTween.moveLocalX(turnStartBG.gameObject, 0, TURN_START_SLOW_ANIM_TIME);
        LeanTween.moveLocalX(turnStartText.gameObject, 0, TURN_START_SLOW_ANIM_TIME);
        yield return new WaitForSeconds(TURN_START_SLOW_ANIM_TIME);
        LeanTween.moveLocalX(turnStartBG.gameObject, -TURN_START_BG_STARTING_X_POS, TURN_START_FAST_ANIM_TIME);
        LeanTween.moveLocalX(turnStartText.gameObject, -TURN_START_TEXT_STARTING_X_POS, TURN_START_FAST_ANIM_TIME);
        yield return new WaitForSeconds(TURN_START_FAST_ANIM_TIME);
        turnStartBG.transform.localPosition = new Vector3(TURN_START_BG_STARTING_X_POS, 0, 0);
        turnStartText.transform.localPosition = new Vector3(TURN_START_TEXT_STARTING_X_POS, 0, 0);

        if (BattleManager.isBattleActive) OnTurnStarted();
    }

    public static void SetInputIconDisplayState(bool state)
    {
        if (inputsBeingDisplayed == state) return;

        inputsBeingDisplayed = state;

        if (state)
        {
            singleton.inputIconsParentObj.SetActive(true);
        }
        else
        {
            singleton.inputIconsParentObj.SetActive(false);
        }
    }

    public static void UpdateInputSprites(InputType inputType)
    {
        singleton.confirmImage.sprite = InputHandler.GetInputSpriteFromAction(inputType, InputAction.CONFIRM);
        singleton.cancelImage.sprite = InputHandler.GetInputSpriteFromAction(inputType, InputAction.CANCEL);
    }

    public void UpdateActiveHeroDisplayFromFighter(Fighter fighter)
    {
        if (keywordTooltip.isDisplayingStatusFromActiveHeroElements) keywordTooltip.DisableTooltip();

        activeHeroUIContainer.nameText.text = fighter.displayName;
        activeHeroUIContainer.fighterPortrait.sprite = fighter.fighterUIContainer.fighterPortrait.sprite;
        if (!activeHeroUIContainer.fighterPortrait.sprite.name.Contains("Bloodthirsty"))
        {
            activeHeroUIContainer.fighterPortrait.rectTransform.sizeDelta = new Vector2(PORTRAIT_SPRITE_SIZE, PORTRAIT_SPRITE_SIZE);
        }
        else
        {
            activeHeroUIContainer.fighterPortrait.rectTransform.sizeDelta = new Vector2(BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE, BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE);
        }

        bool hasArmor = fighter.currentArmor > 0;
        activeHeroUIContainer.SetArmorVisualState(hasArmor);
        activeHeroUIContainer.UpdateHealth(fighter);

        UpdateSkillUIButtonsFromFighter(fighter);
        UpdateStatusEffectVisualsFromFighter(fighter);
        SetActiveHeroAPDisplay(fighter);

        SetVisibilityOfBloodKnightElements(fighter.displayName == MagicStrings.BLOOD_KNIGHT);
        SetVisibilityOfMonkElements(fighter.displayName == MagicStrings.MONK);
        SetVisibilityOfPrimalDruidElements(fighter.displayName == MagicStrings.DRUID);
    }

    public void UpdateSkillUIButtonsFromFighter(Fighter fighter)
    {
        for (int i = 0; i < AllSkillButtonsList.Count; i++)
        {
            if (fighter.skillLoadout.Count < i) return;

            AllSkillButtonsList[i].UpdateFromSkillData(fighter.skillLoadout[i]);
        }
    }

    public void UpdateStatusEffectVisualsFromFighter(Fighter fighter)
    {
        for (int i = 0; i < fighter.fighterUIContainer.StatusEffectVisualsList.Count; i++)
        {
            activeHeroUIContainer.StatusEffectVisualsList[i].CopyDataFromExistingStatusEffectVisual(fighter.fighterUIContainer.StatusEffectVisualsList[i]);
        }
        activeHeroUIContainer.RefreshStatusEffectVisualPositions();
    }

    private void SetVisibilityOfBloodKnightElements(bool value)
    {
        bloodKnightElements.SetActive(value);
    }

    private void SetVisibilityOfMonkElements(bool value)
    {
        monkElements.SetActive(value);
    }

    private void SetVisibilityOfPrimalDruidElements(bool value)
    {
        primalDruidElements.SetActive(value);
    }

    public void EnterBloodthirsty()
    {
        vampireFangsImage.sprite = bloodyFangsSprite;
        bloodlustBG.gameObject.SetActive(false);
        activeHeroUIContainer.fighterPortrait.sprite = BattleManager.GetActiveHero().fighterUIContainer.fighterPortrait.sprite;
        activeHeroUIContainer.fighterPortrait.rectTransform.sizeDelta = new Vector2(BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE, BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE);
    }

    public void ExitBloodthirsty()
    {
        vampireFangsImage.sprite = cleanFangsSprite;
        bloodlustBG.gameObject.SetActive(true);
    }

    public void CleanUpBloodKnightElements()
    {
        bloodlustFill.fillAmount = 0;
        vampireFangsImage.sprite = cleanFangsSprite;
        bloodlustBG.gameObject.SetActive(true);
    }

    public IEnumerator UpdateDivinity(MonkFighter fighter, bool gainedDivinity)
    {
        if (gainedDivinity)
        {
            for (int i = 0; i < divinityIcons.Count; i++)
            {
                if (fighter.availableDivinity <= i) continue;
                LeanTween.scale(divinityIcons[i].gameObject, Vector3.one, 0.15f);
                yield return new WaitForSeconds(0.05f);
            }
        }
        else
        {
            for (int i = divinityIcons.Count - 1; i >= 0; i--)
            {
                if (fighter.availableDivinity > i) continue;
                LeanTween.scale(divinityIcons[i].gameObject, Vector3.zero, 0.15f);
                yield return new WaitForSeconds(0.05f);
            }
        }
    }

    public IEnumerator UpdateDruidForm(DruidFighter fighter, bool playAnimation = false)
    {
        switch (fighter.myForm)
        {
            case AnimalForm.SABERTOOTH:
            case AnimalForm.MAMMOTH:
            case AnimalForm.EAGLE:
                animalFormImage.sprite = animalFormSprites[(int)fighter.myForm];
                animatedAnimalFormImage.sprite = animalFormSprites[(int)fighter.myForm];
                fighter.fighterUIContainer.fighterPortrait.sprite = animalFormSprites[(int)fighter.myForm];
                if (BattleManager.GetActiveHero().refName == fighter.refName) activeHeroUIContainer.fighterPortrait.sprite = animalFormSprites[(int)fighter.myForm];
                animalFormText.text = StringManager.GetString(fighter.myForm.ToString().ToLowerInvariant() + StringManager.NAME);
                break;
            case AnimalForm.COUNT:
                animalFormImage.sprite = animalFormSprites[(int)fighter.myForm];
                animatedAnimalFormImage.sprite = animalFormSprites[(int)fighter.myForm];
                fighter.fighterUIContainer.fighterPortrait.sprite = animalFormSprites[(int)fighter.myForm];
                if (BattleManager.GetActiveHero().refName == fighter.refName) activeHeroUIContainer.fighterPortrait.sprite = animalFormSprites[(int)fighter.myForm];
                animalFormText.text = "Base Form";
                break;
        }


        if (!playAnimation) yield break;
 
        // Animation for form change
        animatedAnimalFormImage.transform.localScale = Vector3.one * 3f;
        animatedAnimalFormImage.color = new Color(1, 1, 1, 0.75f);
        animatedAnimalFormImage.rectTransform.localPosition = new Vector3(0, 150f, 0);
        animatedAnimalFormImage.gameObject.SetActive(true);

        float scaleUpTime = 0.15f;
        LeanTween.scale(animatedAnimalFormImage.gameObject, Vector3.one * 3.5f, scaleUpTime);
        StartCoroutine(UIAnimations.MoveLocalY(animatedAnimalFormImage.rectTransform, 250f, scaleUpTime));
        yield return new WaitForSeconds(scaleUpTime);

        float scaleDownTime = 0.5f;
        LeanTween.scale(animatedAnimalFormImage.gameObject, Vector3.one, scaleDownTime);
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(animatedAnimalFormImage, 0, scaleDownTime));
        StartCoroutine(UIAnimations.MoveLocalY(animatedAnimalFormImage.rectTransform, 30f, scaleDownTime));
        yield return new WaitForSeconds(scaleDownTime);
        animatedAnimalFormImage.gameObject.SetActive(false);
    }

    public void UpdateActiveHeroHealth(Fighter fighter)
    {
        activeHeroUIContainer.UpdateHealth(fighter);

        //heroHealthbarFill.fillAmount = fighter.GetHealthAsPercentage();
        //heroHealthText.text = fighter.GetHealthbarString();
    }

    public void SetActiveHeroAPDisplay(Fighter fighter)
    {
        activeHeroUIContainer.SetAP(fighter);
    }

    public void UpdateActiveHeroAPDisplay(Fighter fighter, bool gainedAP)
    {
        StartCoroutine(activeHeroUIContainer.UpdateAP(fighter, gainedAP));
    }

    public static void OnTurnStarted()
    {
        if (hoveredActionButton != null && hoveredActionButton != selectedActionButton)
        {
            selectedActionButton.FadeOutlineAlphaOut();
            selectedActionButton = hoveredActionButton;
            selectedActionButton.SetOutlineColorToHoverState();
        }
    }

    public static void OnTurnEnded()
    {
        if (!isSelectingBaseActions)
        {
            SetBaseActionsDisplay(true);
            SetSkillsDisplay(false);
            SetItemsDisplay(false);
        }

        targetingModeActive = false;

        if (hoveredActionButton != null)
        {
            hoveredActionButton.SetOutlineColorToHoverState();
            return;
        }

        if (selectedActionButton != singleton.AllBaseActionButtonsList[0]) selectedActionButton.InstantlyDisableOutlineAlpha();
        selectedActionButton = singleton.AllBaseActionButtonsList[0];
        baseActionButtonIndex = Vector2Int.zero;
        selectedActionButton.SetOutlineColorToHoverState();
    }

    public static Skill GetSelectedSkill()
    {
        if (targetingForUniversalAction)
        {
            if (selectedActionButton.myAction == BaseActionTypes.ATTACK) return BattleManager.singleton.universalAttackSkill;
            if (selectedActionButton.myAction == BaseActionTypes.GUARD) return BattleManager.singleton.universalGuardSkill;
        }

        return selectedSkillButton.mySkill;
    }

    public static BaseActionTypes GetSelectedBaseAction()
    {
        return selectedActionButton.myAction;
    }

    public static Item GetSelectedItem()
    {
        return selectedItemButton.myItem;
    }

    public static void UpdateSelectedItemButtonsQuantityText()
    {
        selectedItemButton.UpdateQuantityText();
    }

    public static void SetBaseActionsDisplay(bool value)
    {
        if (!value) hoveredActionButton = null;

        isSelectingBaseActions = value;
        singleton.baseActionsParentObj.SetActive(value);
    }

    public static void SetSkillsDisplay(bool value)
    {
        if (!value)
        {
            hoveredSkillButton = null;
            if (singleton.keywordTooltip.isDisplayingTooltip) singleton.keywordTooltip.DisableTooltip();
        }

        isSelectingSkills = value;
        singleton.skillsParentObj.SetActive(value);
    }

    public static void SetItemsDisplay(bool value)
    {
        if (!value) hoveredItemButton = null;

        isSelectingItems = value;
        singleton.itemsParentObj.SetActive(value);
    }

    public static void OnConfirmBaseActionSkillButton()
    {
        SetBaseActionsDisplay(false);
        SetSkillsDisplay(true);

        if (selectedSkillButton != singleton.AllSkillButtonsList[0]) selectedSkillButton.InstantlyDisableOutlineAlpha();
        selectedSkillButton = singleton.AllSkillButtonsList[0];
        skillButtonIndex = Vector2Int.zero;
        selectedSkillButton.SetOutlineColorToHoverState();
    }

    public static void OnConfirmBaseActionItemButton()
    {
        SetBaseActionsDisplay(false);
        SetItemsDisplay(true);

        if (selectedItemButton != singleton.AllItemButtonsList[0]) selectedItemButton.InstantlyDisableOutlineAlpha();
        selectedItemButton = singleton.AllItemButtonsList[0];
        itemButtonIndex = 0;
        selectedItemButton.SetOutlineColorToHoverState();
    }

    public static void OnCancel()
    {
        if (isSelectingBaseActions)
        {
            if (targetingForUniversalAction)
            {
                if (hoveredActionButton != null && hoveredActionButton != selectedActionButton)
                {
                    selectedActionButton.FadeOutlineAlphaOut();
                    selectedActionButton = hoveredActionButton;
                    baseActionButtonIndex = selectedActionButton.positionInGrid;
                    selectedActionButton.SetOutlineColorToHoverState();
                }

                DisableActionNameDisplay();
                SetTargetingFalse();
            }
            return;
        }

        if (isSelectingSkills)
        {
            if (!targetingModeActive)
            {
                if (singleton.keywordTooltip.isDisplayingTooltip) singleton.keywordTooltip.DisableTooltip();

                SetBaseActionsDisplay(true);
                SetSkillsDisplay(false);
            }
            else
            {
                if (hoveredSkillButton != null && hoveredSkillButton != selectedSkillButton)
                {
                    selectedSkillButton.FadeOutlineAlphaOut();
                    selectedSkillButton = hoveredSkillButton;
                    skillButtonIndex = selectedSkillButton.PositionInGrid;
                    selectedSkillButton.SetOutlineColorToHoverState();
                }
                else selectedSkillButton.SetOutlineColorToHoverState();

                DisableActionNameDisplay();
                SetTargetingFalse();
            }

            return;
        }

        if (isSelectingItems)
        {
            if (!targetingModeActive)
            {
                SetBaseActionsDisplay(true);
                SetItemsDisplay(false);
            }
            else
            {
                if (hoveredItemButton != null && hoveredItemButton != selectedItemButton)
                {
                    selectedItemButton.FadeOutlineAlphaOut();
                    selectedItemButton = hoveredItemButton;
                    itemButtonIndex = selectedItemButton.itemIndex;
                    selectedItemButton.SetOutlineColorToHoverState();
                }
                else selectedItemButton.SetOutlineColorToHoverState();

                DisableActionNameDisplay();
                SetTargetingFalse();
            }
        }
    }


    public static void SetTargetedFighter(Fighter fighter)
    {
        targetedFighter = fighter;
        targetedFighter.SetAsTargetedFighter();
        BattleManager.GetActiveHero().targetedFighter = fighter;
        targetedFighterIndex = targetedFighter.fighterUIContainer.fighterIndex;
    }

    public static void EnterTargetingModeForItem(Item item)
    {
        if (targetingModeActive) return;

        SetupActionNameDisplay(StringManager.GetString(StringManager.ITEM + item.myItemType.ToString().ToLowerInvariant() + StringManager.NAME));

        SetInputIconDisplayState(true);

        targetingCursorLocked = false;

        bool isReviveItem = item.myItemType == ItemTypes.REVIVE;
        SetTargetedFighter(GetFirstTargetablePlayerFighter(checkForLivingFighters: !isReviveItem));

        targetingModeActive = true;

        selectedItemButton.SetOutlineToTargetingMode(); // Set the ItemUIButton's Outline to targeting mode color
    }

    public static void EnterTargetingModeForSkill(Skill skill)
    {
        if (targetingModeActive) return;
        if (BattleManager.AnyQueuedCoroutinesRunning()) return;

        SetupActionNameDisplay(StringManager.GetString(skill.refName + StringManager.NAME));

        SetInputIconDisplayState(true);

        targetingCursorLocked = false;
        switch (skill.targetingType)
        {
            default:
            case TargetingType.SELF:
                SetTargetedFighter(BattleManager.GetActiveHero());
                targetingCursorLocked = true;
                break;
            case TargetingType.SINGLE_ALLY:
                bool isReviveSkill = skill.skillType == SkillType.REVIVE;
                SetTargetedFighter(GetFirstTargetablePlayerFighter(checkForLivingFighters: !isReviveSkill));
                break;
            case TargetingType.ALL_ALLIES:
                for (int i = 0; i < BattleManager.singleton.PlayerFightersList.Count; i++)
                {
                    Fighter fighter = BattleManager.singleton.PlayerFightersList[i];
                    if (fighter.IsAlive()) fighter.SetAsTargetedFighter();
                }
                targetingCursorLocked = true;
                break;
            case TargetingType.SINGLE_ENEMY:
                SetTargetedFighter(GetFirstTargetableEnemyFighter());
                break;
            case TargetingType.ALL_ENEMIES:
                for (int i = 0; i < BattleManager.singleton.EnemyFightersList.Count; i++)
                {
                    Fighter fighter = BattleManager.singleton.EnemyFightersList[i];
                    if (fighter.IsAlive()) fighter.SetAsTargetedFighter();
                }
                targetingCursorLocked = true;
                break;
            case TargetingType.ALL_FIGHTERS:
                for (int i = 0; i < BattleManager.singleton.AllFightersList.Count; i++)
                {
                    Fighter fighter = BattleManager.singleton.AllFightersList[i];
                    if (fighter.IsAlive()) fighter.SetAsTargetedFighter();
                }
                targetingCursorLocked = true;
                break;
            case TargetingType.SINGLE_ENEMY_AND_ADJACENT_ENEMIES:

                Fighter targetFighter = GetFirstTargetableEnemyFighter();
                SetTargetedFighter(targetFighter);
                int fighterIndex = BattleManager.singleton.EnemyFightersList.IndexOf(targetFighter);
                List<Fighter> adjacentFighters = GetAdjacentFighters(fighterIndex, BattleManager.singleton.EnemyFightersList);
                for (int i = 0; i < adjacentFighters.Count; i++)
                {
                    adjacentFighters[i].SetAsAdjacentFighter();
                }
                break;
        }

        targetingModeActive = true;

        selectedSkillButton.SetOutlineToTargetingMode(); // Set the SkillUIButton's Outline to targeting mode color
    }

    private static Fighter GetFirstTargetablePlayerFighter(bool checkForLivingFighters = true)
    {
        for (int i = 0; i < BattleManager.singleton.PlayerFightersList.Count; i++)
        {
            Fighter fighter = BattleManager.singleton.PlayerFightersList[i];
            if (checkForLivingFighters && fighter.IsAlive()) return fighter;
            if (!checkForLivingFighters && !fighter.IsAlive()) return fighter;
        }

        Debug.LogError("NO LIVING PLAYER FIGHTERS");
        return null;
    }

    private static Fighter GetFirstTargetableEnemyFighter(bool checkForLivingFighters = true)
    {
        for (int i = 0; i < BattleManager.singleton.EnemyFightersList.Count; i++)
        {
            Fighter fighter = BattleManager.singleton.EnemyFightersList[i];
            if (checkForLivingFighters && fighter.IsAlive()) return fighter;
            if (!checkForLivingFighters && !fighter.IsAlive()) return fighter;
        }

        Debug.LogError("NO LIVING ENEMY FIGHTERS");
        return null;
    }

    public static void SetTargetingFalse()
    {
        targetingModeActive = false;
        targetingForUniversalAction = false;
    }

    public static void OnCursorHoveredOverActionButton(BaseActionUIButton actionUIButton)
    {
        hoveredActionButton = actionUIButton;
        baseActionButtonIndex = actionUIButton.positionInGrid;

        //if (BattleManager.AnyQueuedCoroutinesRunning()) return;
        if (targetingForUniversalAction) return;

        if (actionUIButton != selectedActionButton) selectedActionButton.FadeOutlineAlphaOut();
        selectedActionButton = actionUIButton;
        selectedActionButton.SetOutlineColorToHoverState();
    }

    public static void OnCursorStoppedHoveringActionButton()
    {
        hoveredActionButton = null;
    }


    public static void OnCursorHoveredOverSkillButton(SkillUIButton skillUIButton)
    {
        hoveredSkillButton = skillUIButton;
        skillButtonIndex = skillUIButton.PositionInGrid;

        if (!targetingModeActive)
        {
            selectedSkillButton.FadeOutlineAlphaOut();
            selectedSkillButton = skillUIButton;
        }
    }

    public static void OnCursorStoppedHoveringSkillButton()
    {
        if (targetingModeActive)
        {
            skillButtonIndex = selectedSkillButton.PositionInGrid;
        }

        hoveredSkillButton = null;
    }

    public static void OnCursorHoveredOverItemButton(ItemUIButton itemUIButton)
    {
        hoveredItemButton = itemUIButton;
        itemButtonIndex = itemUIButton.itemIndex;

        if (!targetingModeActive)
        {
            selectedItemButton.FadeOutlineAlphaOut();
            selectedItemButton = itemUIButton;
        }
    }

    public static void OnCursorStoppedHoveringItemButton()
    {
        if (targetingModeActive)
        {
            itemButtonIndex = selectedItemButton.itemIndex;
        }

        hoveredItemButton = null;
    }

    public static void MoveCursorX(int moveDirection)
    {
        if (TurnManager.GetActiveFighter().myFaction == Faction.ENEMY) return;
        if (BattleManager.AnyQueuedCoroutinesRunning()) return;
        if (targetingModeActive) return;

        if (isSelectingBaseActions)
        {
            if (baseActionButtonIndex.x == 0 && moveDirection < 0) return;
            if (baseActionButtonIndex.x == HORIZONTAL_AND_VERTICAL_NUMBER_OF_ACTIONS - 1 && moveDirection > 0) return;

            selectedActionButton.InstantlyDisableOutlineAlpha();
            baseActionButtonIndex.x += moveDirection;

            selectedActionButton = baseActionButton2DArray[baseActionButtonIndex.x, baseActionButtonIndex.y];
            selectedActionButton.SetOutlineColorToHoverState();
            return;
        }
        if (isSelectingSkills)
        {
            if (skillButtonIndex.x == 0 && moveDirection < 0) return;
            if (skillButtonIndex.x == HORIZONTAL_NUMBER_OF_SKILLS - 1 && moveDirection > 0) return;

            selectedSkillButton.InstantlyDisableOutlineAlpha();
            skillButtonIndex.x += moveDirection;

            selectedSkillButton = skillButton2DArray[skillButtonIndex.x, skillButtonIndex.y];
            selectedSkillButton.SetOutlineColorToHoverState();
            return;
        }
        if (isSelectingItems)
        {
            if (itemButtonIndex == 0 && moveDirection < 0) return;
            if (itemButtonIndex == NUMBER_OF_ITEMS - 1 && moveDirection > 0) return;

            selectedItemButton.InstantlyDisableOutlineAlpha();
            itemButtonIndex += moveDirection;

            selectedItemButton = singleton.AllItemButtonsList[itemButtonIndex];
            selectedItemButton.SetOutlineColorToHoverState();
        }
    }

    public static void MoveCursorY(int moveDirection)
    {
        if (TurnManager.GetActiveFighter().myFaction == Faction.ENEMY) return;
        if (BattleManager.AnyQueuedCoroutinesRunning()) return;
        if (isSelectingItems && !targetingModeActive) return;

        if (isSelectingBaseActions && !targetingModeActive)
        {
            if (baseActionButtonIndex.y == 0 && moveDirection < 0) return;
            if (baseActionButtonIndex.y == HORIZONTAL_AND_VERTICAL_NUMBER_OF_ACTIONS - 1 && moveDirection > 0) return;

            selectedActionButton.InstantlyDisableOutlineAlpha();
            baseActionButtonIndex.y += moveDirection;

            selectedActionButton = baseActionButton2DArray[baseActionButtonIndex.x, baseActionButtonIndex.y];
            selectedActionButton.SetOutlineColorToHoverState();
            return;
        }

        if (targetingModeActive)
        {
            if (targetingCursorLocked) return;

            if (isSelectingItems)
            {
                // Only uses TargetingType.SINGLE_ALLY
                if (targetedFighterIndex == 0 && moveDirection < 0) return;
                if (targetedFighterIndex == BattleManager.singleton.PlayerFightersList.Count - 1 && moveDirection > 0) return;

                Item item = GetSelectedItem();
                bool reviveItem = item.myItemType == ItemTypes.REVIVE;
                Fighter nextValidFighter = GetNextValidFighterInDirection(targetedFighterIndex, moveDirection, BattleManager.singleton.PlayerFightersList, checkForLivingFighters:!reviveItem);
                if (nextValidFighter != null)
                {
                    targetedFighter.DisableTargetingArrowVisual();
                    targetedFighterIndex = BattleManager.singleton.PlayerFightersList.IndexOf(nextValidFighter);
                    SetTargetedFighter(nextValidFighter);
                }
            }
            else
            {
                Skill skill = GetSelectedSkill();
                if (skill.targetingType == TargetingType.SINGLE_ALLY)
                {
                    if (targetedFighterIndex == 0 && moveDirection < 0) return;
                    if (targetedFighterIndex == BattleManager.singleton.PlayerFightersList.Count - 1 && moveDirection > 0) return;

                    bool reviveSkill = skill.skillType == SkillType.REVIVE;
                    Fighter nextValidFighter = GetNextValidFighterInDirection(targetedFighterIndex, moveDirection, BattleManager.singleton.PlayerFightersList, checkForLivingFighters:!reviveSkill);
                    if (nextValidFighter != null)
                    {
                        targetedFighter.DisableTargetingArrowVisual();
                        targetedFighterIndex = BattleManager.singleton.PlayerFightersList.IndexOf(nextValidFighter);
                        SetTargetedFighter(nextValidFighter);
                    }
                }
                else if (skill.targetingType == TargetingType.SINGLE_ENEMY)
                {
                    if (targetedFighterIndex == 0 && moveDirection < 0) return;
                    if (targetedFighterIndex == BattleManager.singleton.EnemyFightersList.Count - 1 && moveDirection > 0) return;

                    Fighter nextValidFighter = GetNextValidFighterInDirection(targetedFighterIndex, moveDirection, BattleManager.singleton.EnemyFightersList);
                    if (nextValidFighter != null)
                    {
                        targetedFighter.DisableTargetingArrowVisual();
                        targetedFighterIndex = BattleManager.singleton.EnemyFightersList.IndexOf(nextValidFighter);
                        SetTargetedFighter(nextValidFighter);
                    }
                }
                else if (skill.targetingType == TargetingType.SINGLE_ENEMY_AND_ADJACENT_ENEMIES)
                {
                    if (targetedFighterIndex == 0 && moveDirection < 0) return;
                    if (targetedFighterIndex == BattleManager.singleton.EnemyFightersList.Count - 1 && moveDirection > 0) return;

                    Fighter nextValidFighter = GetNextValidFighterInDirection(targetedFighterIndex, moveDirection, BattleManager.singleton.EnemyFightersList);
                    if (nextValidFighter != null)
                    {
                        targetedFighter.DisableTargetingArrowVisual();
                        SetAdjacentFightersTargetingVisualState(false);
                        targetedFighterIndex = BattleManager.singleton.EnemyFightersList.IndexOf(nextValidFighter);
                        SetTargetedFighter(BattleManager.singleton.EnemyFightersList[targetedFighterIndex]);
                        SetAdjacentFightersTargetingVisualState(true);
                    }
                }
            }
        }
        else
        {
            if (skillButtonIndex.y == 0 && moveDirection < 0) return;
            if (skillButtonIndex.y == VERTICAL_NUMBER_OF_SKILLS - 1 && moveDirection > 0) return;

            selectedSkillButton.InstantlyDisableOutlineAlpha();
            skillButtonIndex.y += moveDirection;

            selectedSkillButton = skillButton2DArray[skillButtonIndex.x, skillButtonIndex.y];
            selectedSkillButton.SetOutlineColorToHoverState();
        }
    }

    public static Fighter GetNextValidFighterInDirection(int startingIndex, int moveDirection, List<Fighter> possibleFighters, bool checkForLivingFighters = true)
    {
        if (startingIndex == 0 && moveDirection < 0) return null;
        if (startingIndex == possibleFighters.Count - 1 && moveDirection > 0) return null;

        for (int i = 1; i < possibleFighters.Count; i++)
        {
            int indexToCheck = startingIndex + (i * moveDirection);

            if (indexToCheck < 0) return null;
            if (indexToCheck > possibleFighters.Count - 1) return null;

            if (checkForLivingFighters && possibleFighters[indexToCheck].IsAlive()) return possibleFighters[indexToCheck];
            if (!checkForLivingFighters && !possibleFighters[indexToCheck].IsAlive()) return possibleFighters[indexToCheck];
        }

        // No Valid Fighters found
        return null;
    }

    public static void SetAdjacentFightersTargetingVisualState(bool value)
    {
        List<Fighter> oldAdjacentFighters = GetAdjacentFighters(targetedFighterIndex, BattleManager.singleton.EnemyFightersList);
        for (int i = 0; i < oldAdjacentFighters.Count; i++)
        {
            if (value) oldAdjacentFighters[i].SetAsAdjacentFighter();
            else oldAdjacentFighters[i].DisableMiniTargetingArrowVisual();
        }
    }

    public static List<Fighter> GetAdjacentFighters(int startingIndex, List<Fighter> possibleFighters)
    {
        List<Fighter> adjacentFighterList = new List<Fighter>();
        if (startingIndex != 0 && possibleFighters[startingIndex - 1].IsAlive())
        {
            adjacentFighterList.Add(possibleFighters[startingIndex - 1]);
        }
        if (startingIndex != possibleFighters.Count - 1 && possibleFighters[startingIndex + 1].IsAlive())
        {
            adjacentFighterList.Add(possibleFighters[startingIndex + 1]);
        }

        return adjacentFighterList;
    }

    public static void SetupActionNameDisplay(string actionName)
    {
        singleton.actionNameText.text = actionName;
        singleton.actionNameParent.SetActive(true);
    }

    public static void DisableActionNameDisplay()
    {
        singleton.actionNameParent.SetActive(false);
    }

    public void CleanUp(GameOverType got)
    {
        switch (got)
        {
            case GameOverType.VICTORY:
                turnStartText.text = "You Win!";
                BattleManager.AddCoroutineToQueue(TurnStartAnimationCoroutine());
                break;
            case GameOverType.DEFEAT:
                turnStartText.text = "You Lose!";
                BattleManager.AddCoroutineToQueue(TurnStartAnimationCoroutine());
                break;
        }

        selectedItemButton.InstantlyDisableOutlineAlpha();
        selectedSkillButton.InstantlyDisableOutlineAlpha();

        DisableActionNameDisplay();
        SetSkillsDisplay(false);
        SetItemsDisplay(false);
        SetBaseActionsDisplay(true);
    }
}