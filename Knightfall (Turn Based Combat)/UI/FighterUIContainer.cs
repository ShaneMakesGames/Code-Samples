using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.EventSystems;

public class FighterUIContainer : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI nameText;
    public RectTransform fighterPortraitElements;
    public Image fighterPortrait;
    public Image fighterPortraitBG;
    public Vector3 portraitPos;
    public Vector3 localPortraitPos;

    private bool isAlive;
    public Color aliveColor;
    public Color deadColor;

    public RectTransform heatlhbarElements;
    public Image healthbarFill;
    public TextMeshProUGUI healthText;

    public Sprite healthbarDefaultSprite;
    public Sprite healthbarArmorSprite;

    public RectTransform armorElements;
    public TextMeshProUGUI armorText;

    public List<StatusEffectVisual> StatusEffectVisualsList = new List<StatusEffectVisual>();
    public HorizontalLayoutGroup layoutGroupForStatusEffectVisuals;

    public List<Image> APVisualsList = new List<Image>();
    public Color availableAPColor;
    public Color unavailableAPColor;
    public TextMeshProUGUI APText;

    public Image targetingArrow;
    public Image miniTargetingArrow;

    public bool isActiveHeroContainer;
    public Faction myFaction;
    public int fighterIndex;

    private void Start()
    {
        if (!isActiveHeroContainer)
        {
            portraitPos = fighterPortraitElements.position;
            localPortraitPos = fighterPortraitElements.localPosition;
        }
    }

    public void UpdateDisplayFromFighter(Fighter fighter)
    {
        nameText.text = fighter.displayName;
        fighterPortrait.sprite = fighter.portraitSprite;

        bool shouldBeAlive = fighter.IsAlive();

        if (!isAlive && shouldBeAlive) OnFighterRevived();
        if (isAlive && !shouldBeAlive) OnFighterDied();

        isAlive = fighter.IsAlive();
        UpdateHealth(fighter);
        if (myFaction == Faction.PLAYER) SetAP(fighter);
    }


    public void UpdateHealth(Fighter fighter)
    {
        if (fighter.currentArmor > 0)
        {
            armorText.text = fighter.currentArmor.ToString();
        }

        healthbarFill.fillAmount = fighter.GetHealthAsPercentage();
        healthText.text = fighter.GetHealthbarString();
    }

    public void SetAP(Fighter fighter)
    {
        for (int i = 0; i < APVisualsList.Count; i++)
        {
            if (fighter.currentAP > i) APVisualsList[i].transform.localScale = Vector3.one;
            else APVisualsList[i].transform.localScale = Vector3.zero;
        }
        APText.text = fighter.currentAP.ToString();
    }

    public IEnumerator UpdateAP(Fighter fighter, bool gainedAP)
    {
        if (gainedAP)
        {
            for (int i = 0; i < APVisualsList.Count; i++)
            {
                if (fighter.currentAP <= i) continue;
                LeanTween.scale(APVisualsList[i].gameObject, Vector3.one, 0.1f);
                yield return new WaitForSeconds(0.05f);
            }
        }
        else
        {
            for (int i = APVisualsList.Count - 1; i >= 0; i--)
            {
                if (fighter.currentAP > i) continue;
                LeanTween.scale(APVisualsList[i].gameObject, Vector3.zero, 0.1f);
                yield return new WaitForSeconds(0.05f);
            }
        }

        APText.text = fighter.currentAP.ToString();
    }

    public void QuickPunchToHealthbarScale()
    {
        heatlhbarElements.transform.localScale = Vector3.one * 1.5f;
        LeanTween.scale(heatlhbarElements, Vector3.one, 0.075f);
    }

    public IEnumerator ShakeEntireContainerCoroutine(Vector2 shakeVector, float shakeDuration, float totalTimeToShakeFor)
    {
        float totalTimePassed = 0;
        float currentMoveTimePassed = 0;

        Vector3 startPos = transform.localPosition;
        Vector3 posAtMoveStart = startPos;
        int sign = 1;
        Vector3 targetPos = new Vector3(startPos.x + (shakeVector.x * sign), startPos.y + (shakeVector.y * sign), startPos.z);

        while (totalTimePassed < totalTimeToShakeFor)
        {
            if (currentMoveTimePassed < shakeDuration)
            {
                transform.localPosition = Vector3.Lerp(posAtMoveStart, targetPos, currentMoveTimePassed / shakeDuration);
                currentMoveTimePassed += Time.deltaTime;
            }
            else
            {
                posAtMoveStart = transform.localPosition;
                sign = -sign;
                targetPos = new Vector3(startPos.x + (shakeVector.x * sign), startPos.y + (shakeVector.y * sign), startPos.z);
                currentMoveTimePassed = 0;
            }

            totalTimePassed += Time.deltaTime;
            yield return null;
        }

        posAtMoveStart = transform.localPosition;
        totalTimePassed = 0;

        while (totalTimePassed < shakeDuration)
        {
            transform.localPosition = Vector3.Lerp(posAtMoveStart, startPos, totalTimePassed / shakeDuration);
            totalTimePassed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = startPos;
    }

    public IEnumerator AddStatusEffect(StatusEffect newStatus)
    {
        for (int i = 0; i < StatusEffectVisualsList.Count; i++)
        {
            StatusEffectVisual sev = StatusEffectVisualsList[i];
            if (sev.isActive) continue;

            sev.SetupStatusEffectVisual(newStatus);
            sev.transform.SetAsLastSibling();
            yield return UpdateStatusEffectVisualPositions();
            yield return sev.ScaleStatusEffectVisualInCoroutine();
            yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
            yield break;
        }
    }

    public IEnumerator UpdateStatusEffectStackCount(StatusEffect existingStatus)
    {
        for (int i = 0; i < StatusEffectVisualsList.Count; i++)
        {
            StatusEffectVisual sev = StatusEffectVisualsList[i];
            if (sev.refName != existingStatus.refName) continue;

            sev.TryUpdateRadialFillFromStatus(existingStatus);

            yield return sev.UpdateStackCount(existingStatus.numStacks);
            yield return new WaitForSeconds(0.05f / BattleManager.singleton.MasterGameSpeedMultiplier);

            yield break;
        }
    }

    public IEnumerator RemoveStatusEffect(string refName)
    {
        for (int i = 0; i < StatusEffectVisualsList.Count; i++)
        {
            StatusEffectVisual sev = StatusEffectVisualsList[i];
            if (sev.refName != refName) continue;

            sev.DisableStatusEffectVisual();
            yield return sev.ScaleStatusEffectVisualOutCoroutine();
            yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
            yield return UpdateStatusEffectVisualPositions();
            yield break;
        }
    }

    public void RefreshStatusEffectVisualPositions()
    {
        StartCoroutine(UpdateStatusEffectVisualPositions());
    }

    private IEnumerator UpdateStatusEffectVisualPositions()
    {
        layoutGroupForStatusEffectVisuals.enabled = true;
        yield return new WaitForEndOfFrame();
        layoutGroupForStatusEffectVisuals.enabled = false;

        yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
    }

    public void SetTargetingArrowState(bool state)
    {
        targetingArrow.gameObject.SetActive(state);
    }

    public void SetMiniTargetingArrowState(bool state)
    {
        miniTargetingArrow.gameObject.SetActive(state);
    }

    public void SetArmorVisualState(bool state)
    {
        armorElements.gameObject.SetActive(state);
        healthbarFill.sprite = !state ? healthbarDefaultSprite : healthbarArmorSprite;
    }

    public void OnFighterDied()
    {
        isAlive = false;
        fighterPortraitBG.color = deadColor;
        nameText.color = deadColor;
    }

    public void OnFighterRevived()
    {
        isAlive = true;
        fighterPortraitBG.color = aliveColor;
        nameText.color = aliveColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Ensures, that Left Click was inputted
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (isActiveHeroContainer) return;
        if (!BattleUI.targetingModeActive) return;
        if (BattleUI.isSelectingItems)
        {
            if (myFaction == Faction.ENEMY) return;

            Item currentItem = BattleUI.GetSelectedItem();
            if (!isAlive && currentItem.myItemType != ItemTypes.REVIVE) return;
            if (isAlive && currentItem.myItemType == ItemTypes.REVIVE) return;

            BattleManager.OnConfirm();
            return;
        }

        if (BattleUI.isSelectingSkills || BattleUI.isSelectingBaseActions)
        {
            // Checks against the current skill's targeting type and make sure we actually can adjust 
            Skill currentSkill = BattleUI.GetSelectedSkill();
            if (!currentSkill.CanTargetFighter(myFaction))
            {
                if (currentSkill.targetingType == TargetingType.ALL_ENEMIES && myFaction != Faction.ENEMY) return;
                if (currentSkill.targetingType == TargetingType.ALL_ALLIES && myFaction != Faction.PLAYER) return;
            }
            
            BattleManager.OnConfirm();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isActiveHeroContainer) return;
        if (!BattleUI.targetingModeActive) return;
        if (BattleUI.isSelectingItems)
        {
            if (myFaction == Faction.ENEMY) return;

            Item currentItem = BattleUI.GetSelectedItem();
            if (!isAlive && currentItem.myItemType != ItemTypes.REVIVE) return;
            if (isAlive && currentItem.myItemType == ItemTypes.REVIVE) return;

            BattleUI.targetedFighterIndex = fighterIndex;
            BattleUI.targetedFighter.DisableTargetingArrowVisual();
            BattleUI.SetTargetedFighter(BattleManager.singleton.PlayerFightersList[BattleUI.targetedFighterIndex]);
            return;
        }

        if (BattleUI.isSelectingSkills || BattleUI.isSelectingBaseActions)
        {
            // Checks against the current skill's targeting type and make sure we actually can adjust 
            Skill currentSkill = BattleUI.GetSelectedSkill();
            if (!currentSkill.CanTargetFighter(myFaction)) return;

            if (currentSkill.targetingType == TargetingType.SINGLE_ALLY)
            {
                if (!isAlive && currentSkill.skillType != SkillType.REVIVE) return;
                if (isAlive && currentSkill.skillType == SkillType.REVIVE) return;

                BattleUI.targetedFighterIndex = fighterIndex;
                BattleUI.targetedFighter.DisableTargetingArrowVisual();
                BattleUI.SetTargetedFighter(BattleManager.singleton.PlayerFightersList[fighterIndex]);
            }
            else if (currentSkill.targetingType == TargetingType.SINGLE_ENEMY)
            {
                if (!isAlive) return;

                BattleUI.targetedFighterIndex = fighterIndex;
                BattleUI.targetedFighter.DisableTargetingArrowVisual();
                BattleUI.SetTargetedFighter(BattleManager.singleton.EnemyFightersList[fighterIndex]);
            }
            else if (currentSkill.targetingType == TargetingType.SINGLE_ENEMY_AND_ADJACENT_ENEMIES)
            {
                if (!isAlive) return;

                BattleUI.SetAdjacentFightersTargetingVisualState(false);
                BattleUI.targetedFighterIndex = fighterIndex;
                BattleUI.targetedFighter.DisableTargetingArrowVisual();
                BattleUI.SetTargetedFighter(BattleManager.singleton.EnemyFightersList[fighterIndex]);
                BattleUI.SetAdjacentFightersTargetingVisualState(true);
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!BattleUI.targetingModeActive) return;

    }
}