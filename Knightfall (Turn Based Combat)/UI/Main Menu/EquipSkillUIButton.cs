using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class EquipSkillUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Skill mySkill;
    public bool isEmpty;

    public GameObject allVisualElements;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;

    public GameObject costElements;
    public TextMeshProUGUI costText;

    public Image additionalResourceImage;
    public TextMeshProUGUI additionalResourceCostText;

    public GameObject healthCostElements;
    public Image healthCostFill;

    public const float COST_STARTING_X_POS = 119.5f;
    public const float COST_X_OFFSET = -40f;
    public const float COST_Y_POS = 45f;

    public Image outlineImage;
    public Color unequippedColor;
    public Color equippedColor;

    public Color unequippedBackgroundColor;
    public Color equippedBackgroundColor;
    public Image bg;

    public List<GameObject> darkeningElements = new List<GameObject>();

    public Vector2Int PositionInGrid;

    public bool isSelectedForSwap;
    public bool inAllSkillsList;

    public RectTransform skillTooltipRT;
    public KeywordTooltip keywordTooltip;

    private bool isDisplayingTooltip;
    private string keywordForCurrentlyDisplayedTooltip;

    private float timeHoveringOverKeyword;
    public const float TIME_HOVERING_KEYWORD_FOR_TOOLTIP = 0.1f;

    public void UpdateFromSkillData(Skill newSkill)
    {
        allVisualElements.SetActive(true);

        SetDarkeningElementsVisibility(false);

        mySkill = newSkill;
        isEmpty = false;

        if (mySkill.sacrificePercentOfTotalHealth > 0)
        {
            healthCostElements.SetActive(true);
            float fill = 1f - mySkill.sacrificePercentOfTotalHealth;
            if (fill > 0.7f) fill = 0.7f; // Makes it more readable
            healthCostFill.fillAmount = fill;
        }
        else healthCostElements.SetActive(false);

        // Support for Additional Resources Costs other than just AP
        if (mySkill.apCost > 0)
        {
            costElements.SetActive(true);
            costText.text = mySkill.apCost.ToString();
        }
        else if (mySkill.isVariableAPCost)
        {
            costElements.SetActive(true);
            costText.text = "X";
        }
        else costElements.SetActive(false);

        if (newSkill.additionalResourceCostSprite != null)
        {
            additionalResourceImage.gameObject.SetActive(true);
            additionalResourceImage.sprite = newSkill.additionalResourceCostSprite;
        }
        else additionalResourceImage.gameObject.SetActive(false);
        if (newSkill.additionalResourceCostAmount > 0)
        {
            additionalResourceCostText.gameObject.SetActive(true);
            additionalResourceCostText.text = newSkill.additionalResourceCostAmount.ToString();
        }
        else additionalResourceCostText.gameObject.SetActive(false);

        int costElementsActive = 0;
        if (costElements.activeSelf)
        {
            costElements.transform.localPosition = new Vector3(COST_STARTING_X_POS + (costElementsActive * COST_X_OFFSET), COST_Y_POS, 0);
            costElementsActive++;
        }
        if (additionalResourceImage.gameObject.activeSelf)
        {
            additionalResourceImage.transform.localPosition = new Vector3(COST_STARTING_X_POS + (costElementsActive * COST_X_OFFSET), COST_Y_POS, 0);
            costElementsActive++;
        }
        if (healthCostElements.activeSelf)
        {
            healthCostElements.transform.localPosition = new Vector3(COST_STARTING_X_POS + (costElementsActive * COST_X_OFFSET), COST_Y_POS, 0);
        }

        nameText.text = StringManager.GetString(mySkill.refName + StringManager.NAME);
    }

    public void SetEmpty()
    {
        mySkill = null;
        isEmpty = true;
        SetSkillUnequipped();
        SetDarkeningElementsVisibility(true);
        costElements.SetActive(false);
        additionalResourceImage.gameObject.SetActive(false);
        healthCostElements.SetActive(false);
        nameText.text = "";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isEmpty) return;
        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        MainMenuManager.singleton.skillUI.OnConfirm();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isEmpty) return;

        MainMenuManager.singleton.skillUI.OnCursorHoveredOverSkillButton(this);

        if (inAllSkillsList && SkillCustomizationUI.equipModeIsActive) return;

        MainMenuManager.singleton.skillUI.SetSelectedSkillButton(this);
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, SkillUIButton.FADE_ALPHA_TIME));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isEmpty) return;

        MainMenuManager.singleton.skillUI.OnCursorStoppedHoveringSkillButton();
    }

    public void SetSkillUnequipped()
    {
        nameText.color = unequippedColor;
        bg.color = unequippedBackgroundColor;
    }

    public void SetSkillEquipped()
    {
        nameText.color = equippedColor;
        bg.color = equippedBackgroundColor;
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

    /*
    private void Update()
    {
        CheckForHoveringOverKeywords();
    }
    */

    private void CheckForHoveringOverKeywords()
    {
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(descriptionText, Input.mousePosition, null);
        if (linkIndex != -1) // Hovering over a TextMeshPro Link
        {
            TMP_LinkInfo linkInfo = descriptionText.textInfo.linkInfo[linkIndex];
            string keyword = linkInfo.GetLinkID();

            timeHoveringOverKeyword += Time.deltaTime;

            if (timeHoveringOverKeyword < TIME_HOVERING_KEYWORD_FOR_TOOLTIP) return;

            // Hovering over the same keyword that's currently being displayed
            if (keywordForCurrentlyDisplayedTooltip == keyword) return;

            string keywordRefName = StringManager.KEYWORD + keyword.ToLowerInvariant() + StringManager.NAME;
            string descriptionRefName = StringManager.KEYWORD + keyword.ToLowerInvariant() + StringManager.DESCRIPTION;
            Vector3 tooltipPos = new Vector3(skillTooltipRT.position.x + 450f, skillTooltipRT.position.y, 0);
            keywordTooltip.SetupTooltip(StringManager.GetString(keywordRefName), StringManager.GetString(descriptionRefName), tooltipPos);
            isDisplayingTooltip = true;
            keywordForCurrentlyDisplayedTooltip = keyword;
        }
        else if (isDisplayingTooltip)
        {
            DisableTooltip();
        }
    }

    private void DisableTooltip()
    {
        keywordTooltip.DisableTooltip();
        isDisplayingTooltip = false;
        keywordForCurrentlyDisplayedTooltip = "";
        timeHoveringOverKeyword = 0;
    }

    public void SetDarkeningElementsVisibility(bool value)
    {
        for (int i = 0; i < darkeningElements.Count; i++)
        {
            darkeningElements[i].SetActive(value);
        }
    }
}