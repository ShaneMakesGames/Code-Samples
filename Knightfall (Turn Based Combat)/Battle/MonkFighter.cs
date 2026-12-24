using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonkFighter : Fighter
{
    [Header("Monk Specific")]
    public int availableDivinity;

    public const int MAX_DIVINITY = 3;

    public override void Initialize()
    {
        base.Initialize();

        AddNewStatusEffectInstantly("status_divinity_on_basic_attacks");
    }

    public override bool CanActivateSkill(Skill skill)
    {
        if (!base.CanActivateSkill(skill)) return false;

        MonkSkill monkSkill = skill as MonkSkill;
        if (monkSkill != null)
        {
            if (availableDivinity < monkSkill.divinityCost) return false;
        }

        return true;
    }

    public override bool CanUseSkillOnTarget(Skill skill)
    {
        if (!base.CanUseSkillOnTarget(skill)) return false;

        if (skill.refName == MagicStrings.PURIFICATION_SKILL && !targetedFighter.HasAnyNegativeStatuses()) return false;

        return true;
    }

    public override void UseSkill(Skill skill)
    {
        MonkSkill monkSkill = skill as MonkSkill;
        if (monkSkill != null)
        {
            if (monkSkill.divinityGain > 0)
            {
                GainDivinity(monkSkill.divinityGain);
            }
            else if (monkSkill.divinityCost > 0)
            {
                SpendDivinity(monkSkill.divinityCost);
            }
        }
        
        base.UseSkill(skill);
    }

    public void GainDivinity(int amount)
    {
        availableDivinity += amount;
        if (availableDivinity > MAX_DIVINITY)
        {
            availableDivinity = MAX_DIVINITY;
            return;
        }

        BattleManager.AddCoroutineToPriorityQueue(BattleUI.singleton.UpdateDivinity(this, true));

        // spend_divinity_for_health_regeneration
        if (HasStatusEffectOfName(MagicStrings.SPEND_DIVINITY_FOR_HEALTH_REGEN_STATUS) && availableDivinity == MAX_DIVINITY)
        {
            BattleManager.AddCoroutineToQueue(ActivateRegenerationCoroutine());
        }
    }

    public void SpendDivinity(int amount)
    {
        availableDivinity -= amount;
        if (availableDivinity < 0)
        {
            availableDivinity = 0;
            return;
        }

        BattleManager.AddCoroutineToQueue(BattleUI.singleton.UpdateDivinity(this, false));
        if (HasStatusEffectOfName(MagicStrings.GAIN_AP_ON_DIVINITY_SPENT_STATUS)) BattleManager.AddCoroutineToQueue(GainAP(amount));
    }

    private IEnumerator ActivateRegenerationCoroutine()
    {
        List<Fighter> validPlayerFighters = BattleManager.GetValidPlayerFighters();
        BattleManager.AddCoroutineToQueue(AddStatusEffectToAllTargets(validPlayerFighters, "status_regeneration"));

        yield return new WaitForSeconds(0.1f);

        SpendDivinity(3);
    }

    public override void CleanUp()
    {
        base.CleanUp();

        availableDivinity = 0;
        StartCoroutine(BattleUI.singleton.UpdateDivinity(this, false));
    }
}