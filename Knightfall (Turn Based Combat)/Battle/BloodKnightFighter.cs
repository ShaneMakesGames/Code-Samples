using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class BloodKnightFighter : Fighter
{
    [Header("Blood Knight Specific")]
    public int currentBloodlust;
    public bool isBloodthirsty;

    public int remainingBloodthirstyTurns;

    public List<string> buildBloodlustSFXList = new List<string>();
    public List<string> enterBloodthirstySFXList = new List<string>();

    public Sprite bloodthirstySprite;

    protected const int PORTRAIT_SPRITE_SIZE = 96;
    protected const int BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE = 110;

    public override void UseSkill(Skill skill)
    {
        BloodKnightSkill bkSkill = skill as BloodKnightSkill;
        if (bkSkill != null)
        {
            // Sacrifice health if relevant
            if (!isBloodthirsty && bkSkill.sacrificePercentOfTotalHealth != 0)
            {
                int healthToSacrifice = Mathf.RoundToInt(maxHealth * bkSkill.sacrificePercentOfTotalHealth);
                StartCoroutine(SacrificeHealthCoroutine(healthToSacrifice));
            }

            if (!isBloodthirsty) // Builds Bloodlust if relevant
            {
                IncreaseBloodlust(bkSkill.bloodlustGain);
            }
            else if (bkSkill.regenPercentOfHealthDuringBloodthirsty != 0 && !HasStatusEffectOfName(MagicStrings.NO_LIFESTEAL_IN_BLOODTHIRSTY_STATUS)) // If in Bloodthristy, lifesteal if relevant
            {
                int healthToRestore = Mathf.RoundToInt(maxHealth * bkSkill.regenPercentOfHealthDuringBloodthirsty);
                RestoreHealth(healthToRestore);
            }
        }

        base.UseSkill(skill);
    }

    public void IncreaseBloodlust(int bloodlustGain)
    {
        if (bloodlustGain <= 0) return;

        BattleManager.AddCoroutineToPriorityQueue(IncreaseBloodlustCoroutine(bloodlustGain));
    }

    private IEnumerator IncreaseBloodlustCoroutine(int bloodlustGain)
    {
        if (HasStatusEffectOfName(MagicStrings.FASTER_BLOODLUST_STATUS))
        {
            float calculatedBloodlust = bloodlustGain * 1.5f;
            bloodlustGain = Mathf.RoundToInt(calculatedBloodlust);
        }

        currentBloodlust += bloodlustGain;

        float targetFill = currentBloodlust / 100f;

        if (currentBloodlust < 100)
        {
            if (buildBloodlustSFXList.Count > 0) SFXSystem.PlayRandomSFX(buildBloodlustSFXList);
        }

        yield return UIAnimations.ChangeImageFill(BattleUI.singleton.bloodlustFill, targetFill, 0.1f);
        yield return new WaitForSeconds(0.25f);

        if (currentBloodlust >= 100)
        {
            BattleManager.AddCoroutineToPriorityQueue(EnterBloodthirstyCoroutine());
        }
    }

    private IEnumerator EnterBloodthirstyCoroutine()
    {
        if (enterBloodthirstySFXList.Count > 0) SFXSystem.PlayRandomSFX(enterBloodthirstySFXList);

        fighterUIContainer.fighterPortrait.sprite = bloodthirstySprite;
        fighterUIContainer.fighterPortrait.rectTransform.sizeDelta = new Vector2(BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE, BLOODTHIRSTY_PORTRAIT_SPRITE_SIZE);

        currentBloodlust = 0;
        remainingBloodthirstyTurns = 2;
        isBloodthirsty = true;
        BattleUI.singleton.EnterBloodthirsty();

        UpdateSkillUIButtonsWithBloodthirstyDescriptions();

        // Adds the Buff Status Effect
        string statusToAdd = MagicStrings.BLOODTHIRSTY_STATUS;

        if (HasStatusEffectOfName(MagicStrings.NO_LIFESTEAL_IN_BLOODTHIRSTY_STATUS)) statusToAdd = MagicStrings.BLOODTHIRSTY_MORE_DAMAGE_STATUS;

        BattleManager.AddCoroutineToQueue(AddStatusEffectToAllTargets(new List<Fighter>(){ this }, statusToAdd));

        // Restores 15% of Max Health upon entering Bloodthirsty
        if (!HasStatusEffectOfName(MagicStrings.NO_LIFESTEAL_IN_BLOODTHIRSTY_STATUS))
        {
            int healthToRestore = Mathf.RoundToInt(maxHealth * 0.15f);
            RestoreHealth(healthToRestore);
        }

        yield return new WaitForSeconds(0.75f);
    }

    public override void OnTurnStarted()
    {
        if (isBloodthirsty)
        {
            UpdateSkillUIButtonsWithBloodthirstyDescriptions();
            remainingBloodthirstyTurns--;
        }

        base.OnTurnStarted();
    }

    private void UpdateSkillUIButtonsWithBloodthirstyDescriptions()
    {
        for (int i = 0; i < BattleUI.singleton.AllSkillButtonsList.Count; i++)
        {
            if (skillLoadout.Count < i) return;

            BloodKnightSkill bkSkill = skillLoadout[i] as BloodKnightSkill;
            BattleUI.singleton.AllSkillButtonsList[i].SetDescriptionText(bkSkill.refName + StringManager.BLOODTHIRSTY_DESCRIPTION);
        }
    }

    public override void OnTurnEnded()
    {
        if (isBloodthirsty)
        {
            if (remainingBloodthirstyTurns <= 0)
            {
                ExitBloodthirsty();
            }
        }

        base.OnTurnEnded();
    }

    private void ExitBloodthirsty()
    {
        StatusEffect bloodthirstyEffect = GetActiveEffectByName("status_bloodthirsty");
        if (bloodthirstyEffect != null) RemoveStatusEffect(bloodthirstyEffect);

        fighterUIContainer.fighterPortrait.sprite = portraitSprite;
        fighterUIContainer.fighterPortrait.rectTransform.sizeDelta = new Vector2(PORTRAIT_SPRITE_SIZE, PORTRAIT_SPRITE_SIZE);

        isBloodthirsty = false;

        BattleUI.singleton.ExitBloodthirsty();

        BattleUI.singleton.UpdateSkillUIButtonsFromFighter(this);

        BattleManager.AddCoroutineToQueue(UIAnimations.ChangeImageFill(BattleUI.singleton.bloodlustFill, 0f, 0.1f));
        BattleManager.AddCoroutineToQueue(DelayCoroutine(0.25f));
    }

    public override void CleanUp()
    {
        base.CleanUp();

        isBloodthirsty = false;
        currentBloodlust = 0;
        BattleUI.singleton.CleanUpBloodKnightElements();
    }
}