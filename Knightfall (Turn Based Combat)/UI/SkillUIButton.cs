using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;


public class SkillUIButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Skill mySkill;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public GameObject costElements;
    public TextMeshProUGUI costText;

    public Image additionalResourceImage;
    public TextMeshProUGUI additionalResourceCostText;

    public GameObject healthCostElements;
    public Image healthCostFill;

    public const float COST_STARTING_X_POS = 345f;
    public const float COST_X_OFFSET = -75f;
    public const float COST_Y_POS = 93f;

    public Image outlineImage;
    public Color hoverStateColor;
    public Color targetingStateColor;

    public Vector2Int PositionInGrid;

    public const float FADE_ALPHA_TIME = 0.09f;

    private bool isCurrentlyHoveredOver;
    private bool isDisplayingTooltip;
    private string keywordForCurrentlyDisplayedTooltip;

    private float timeHoveringOverKeyword;
    public const float TIME_HOVERING_KEYWORD_FOR_TOOLTIP = 0.1f;

    public void UpdateFromSkillData(Skill newSkill)
    {
        mySkill = newSkill;

        if (!HandleHealthCostVisuals()) healthCostElements.SetActive(false);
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
        SetDescriptionText(mySkill.refName + StringManager.DESCRIPTION);
    }

    private bool HandleHealthCostVisuals()
    {
        BloodKnightFighter fighter = BattleManager.GetActiveHero() as BloodKnightFighter;
        if (fighter != null && fighter.isBloodthirsty) return false;

        if (mySkill.sacrificePercentOfTotalHealth > 0)
        {
            healthCostElements.SetActive(true);
            float fill = 1f - mySkill.sacrificePercentOfTotalHealth;
            if (fill > 0.7f) fill = 0.7f; // Makes it more readable
            healthCostFill.fillAmount = fill;
            return true;
        }

        return false;
    }

    public void SetDescriptionText(string descString)
    {
        descriptionText.text = StringManager.GetSkillDescriptionString(descString, BattleManager.GetActiveHero(), mySkill);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (BattleManager.AnyQueuedCoroutinesRunning()) return;

        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        //outlineImage.color = targetingStateColor;

        BattleManager.TryEnterTargetingModeForSkill(mySkill);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //if (BattleManager.AnyQueuedCoroutinesRunning()) return;

        isCurrentlyHoveredOver = true;
        BattleUI.OnCursorHoveredOverSkillButton(this);

        if (BattleUI.targetingModeActive) return;

        BattleUI.selectedSkillButton = this;

        SetOutlineColorToHoverState();
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, FADE_ALPHA_TIME));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isCurrentlyHoveredOver = false;

        BattleUI.OnCursorStoppedHoveringSkillButton();

        if (isDisplayingTooltip) DisableTooltip();
    }

    public void SetOutlineColorToHoverState()
    {
        outlineImage.color = hoverStateColor;
    }

    public void SetOutlineColorAndFadeAlphaIn()
    {
        outlineImage.color = hoverStateColor;
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 1, FADE_ALPHA_TIME));
    }

    public void SetOutlineToTargetingMode()
    {
        outlineImage.color = targetingStateColor;
    }

    public void InstantlyDisableOutlineAlpha()
    {
        outlineImage.color = new Color(1, 1, 1, 0);
    }

    public void FadeOutlineAlphaOut()
    {
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(outlineImage, 0, FADE_ALPHA_TIME));
    }

    private void Update()
    {
        if (!isCurrentlyHoveredOver) return;

        CheckForHoveringOverKeywords();
    }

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
            Vector3 tooltipPos = new Vector3(transform.position.x, 500f, 0);
            BattleUI.singleton.keywordTooltip.SetupTooltip(StringManager.GetString(keywordRefName), StringManager.GetString(descriptionRefName), tooltipPos);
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
        BattleUI.singleton.keywordTooltip.DisableTooltip();
        isDisplayingTooltip = false;
        keywordForCurrentlyDisplayedTooltip = "";
        timeHoveringOverKeyword = 0;
    }
}