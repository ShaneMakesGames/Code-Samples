using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatusEffectCustomFunctions
{
    public static void IncreaseBloodlustByAmount(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int bloodlustGain);

        BloodKnightFighter bloodKnight = fighterWithStatus as BloodKnightFighter;
        if (!bloodKnight.isBloodthirsty) bloodKnight.IncreaseBloodlust(bloodlustGain);
    }

    public static void TriggerPoison(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int poisonDamagePerStack = 5;
        int poisonDamage = Mathf.RoundToInt(poisonDamagePerStack * status.numStacks);
        fighterWithStatus.TakeDamage(poisonDamage, isCriticalHit: false, addToPriorityQueue: true, overrideFastAnim: true);
    }

    /// <summary>
    /// Resets the turnsActive timer
    /// </summary>
    /// <param name="fighterWithStatus"></param>
    /// <param name="status"></param>
    /// <param name="args"></param>
    public static void RefreshStatus(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        status.turnsActive = 0;
    }

    public static void ApplyPoisonToTarget(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int lastEventDataID = fighterWithStatus.GetLocalBattleInt("apply_poison_event_data_id");
        if (eventData.uniqueID == lastEventDataID) return; // Ensures that the same attack/event does not apply poison multiple times

        fighterWithStatus.SetLocalBattleInt("apply_poison_event_data_id", eventData.uniqueID);

        List<Fighter> targets = fighterWithStatus.GetTargetsOfRecentAttack();
        int.TryParse(args, out int numStacks);
        BattleManager.AddCoroutineToQueue(fighterWithStatus.AddStatusEffectToAllTargets(targets, MagicStrings.POISON_STATUS, numStacks));
    }

    public static void RemoveWeakEffect(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (BattleManager.GetActiveHero().lastUsedSkillRef == "skill_crossslash") return;

        fighterWithStatus.RemoveStatusEffect(status);
    }

    public static void RemoveThisEffect(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        //Debug.Log("RemoveThisEffect");
        fighterWithStatus.RemoveStatusEffect(status);
    }

    public static void TakeDamageFromWound(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int woundDamage);
        fighterWithStatus.TakeDamage(woundDamage, addToPriorityQueue: true, isCriticalHit:false, overrideFastAnim: true);
    }

    public static void TakeDamageFromJolted(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int joltedDamage);

        if (fighterWithStatus.GetLocalBattleInt("weak_to_jolted") == 1) joltedDamage = Mathf.RoundToInt(joltedDamage * 1.25f);
        if (fighterWithStatus.GetLocalBattleInt("jolted_hits_all_enemies") != 1)
        {
            fighterWithStatus.TakeDamage(joltedDamage, addToPriorityQueue: true, isCriticalHit: false, overrideFastAnim: true);
        }
        else
        {
            List<Fighter> validEnemyFighters = BattleManager.GetValidEnemyFighters();
            for (int i = 0; i < validEnemyFighters.Count; i++)
            {
                validEnemyFighters[i].TakeDamage(joltedDamage, addToPriorityQueue: true, isCriticalHit: false, overrideFastAnim: true);
            }
        }
    }

    public static void AttackerTakesDamage(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int toughSkinDamage);
        eventData.attackerOrUserOfSkill.TakeDamage(toughSkinDamage, isCriticalHit: false);
    }

    public static void IncreaseCriticalHitChance(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        float.TryParse(args, out float critChanceIncrease);
        fighterWithStatus.AddTemporaryCritChanceModifier(critChanceIncrease);
    }

    public static void RetriggerWinningHand(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        Fighter targetFighter = eventData.defenderOrTargetOfSkill;
        int turnLastUsedOn = targetFighter.GetLocalBattleInt("winning_hand_last_used_on_turn_number");
        int currentTurnNumber = TurnManager.GetCurrentTurnNumber();
        if (turnLastUsedOn != currentTurnNumber)
        {
            targetFighter.SetLocalBattleInt("winning_hand_last_used_on_turn_number", currentTurnNumber);
            targetFighter.SetLocalBattleInt("winning_hand_used_this_many_times", 1);
        }
        else
        {
            int timesRetriggered = targetFighter.IncrementLocalBattleInt("winning_hand_used_this_many_times");
            if (timesRetriggered > 2) return;
        }
        
        int.TryParse(args, out int damage);
        AttackData attackData = new AttackData(damage, 1);
        fighterWithStatus.Attack(targetFighter, attackData, isMultiHit: true);
    }

    public static void CheckForKillFromDeathsBite(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        Fighter targetFighter = eventData.defenderOrTargetOfSkill;

        if (targetFighter.currentHealth <= 0) // If attack kills them, builds Bloodlust or lifesteals
        {
            string[] splitArgs = args.Split(',');

            BloodKnightFighter bloodKnight = fighterWithStatus as BloodKnightFighter;
            if (!bloodKnight.isBloodthirsty)
            {
                int.TryParse(splitArgs[0], out int bloodlustGain);
                bloodKnight.IncreaseBloodlust(bloodlustGain);
            }
            else
            {
                float.TryParse(splitArgs[1], out float regenPercent);
                int regenAmount = Mathf.RoundToInt(bloodKnight.maxHealth * regenPercent);
                bloodKnight.RestoreHealth(regenAmount);
            }

            fighterWithStatus.RemoveStatusEffect(status);
        }
    }

    public static void HealSelfByPercentage(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        float.TryParse(args, out float percent);
        int amountToHeal = Mathf.RoundToInt(fighterWithStatus.maxHealth * percent); 

        fighterWithStatus.RestoreHealth(amountToHeal);
    }

    public static void TryGainAPFromMammothPassive(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int turnLastUsedOn = fighterWithStatus.GetLocalBattleInt("mammoth_passive_last_used_on_turn_number");
        int currentTurnNumber = TurnManager.GetCurrentTurnNumber();
        if (turnLastUsedOn != currentTurnNumber)
        {
            int.TryParse(args, out int APToGain);
            BattleManager.AddCoroutineToPriorityQueue(fighterWithStatus.GainAP(APToGain));
        }
    }

    public static void RevengeEffectTurnEnded(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        fighterWithStatus.SetLocalBattleInt("revenge_was_attacked_last_turn", 0);
    }

    public static void RevengeEffectWasAttacked(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        fighterWithStatus.SetLocalBattleInt("revenge_was_attacked_last_turn", 1);
    }

    public static void TryGainDivinityFromBasicAttacks(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        MonkFighter monkFighter = fighterWithStatus as MonkFighter;
        if (monkFighter != null) monkFighter.GainDivinity(1);
    }

    // Weapon Passives
    public static void IncreaseDamageBasedOnHealthLost(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        float healthPercent = fighterWithStatus.GetHealthAsPercentage();
        if (healthPercent == 1) return;

        float convertedDamagePercent = 1 - healthPercent;
        float finalDamagePercent = 1 + (0.25f * convertedDamagePercent);
        fighterWithStatus.AddTemporaryDamageModifier(finalDamagePercent);
    }

    public static void GainArmorOnSacrificingHealth(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int armorAmount);
        fighterWithStatus.GainArmor(armorAmount);
    }

    public static void ThrowDaggerAtRandomEnemy(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        Fighter targetFighter = BattleManager.GetRandomValidEnemyFighter();
        if (targetFighter == null) return;

        BattleManager.AddCoroutineToPriorityQueue(fighterWithStatus.ThrowDaggerAtTargetAnimation(targetFighter));

        // I don't think this should be affected by damage buffs and it also shouldn't trigger any on attack battle triggers
        int.TryParse(args, out int daggerDamage);
        targetFighter.TakeDamage(daggerDamage, isCriticalHit:false, addToPriorityQueue:true, isMultiHit:true);
    }

    public static void EnvenomWeapon(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        List<Fighter> targets = new List<Fighter>() { fighterWithStatus };
        BattleManager.AddCoroutineToPriorityQueue(fighterWithStatus.AddStatusEffectToAllTargets(targets, "status_poisonblade"));
    }

    public static void TryApplyAdditionalStackOfPoison(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (status.refName != MagicStrings.POISON_STATUS) return;

        status.AddStacksOfStatusEffect(1);
        BattleManager.AddCoroutineToPriorityQueue(fighterWithStatus.fighterUIContainer.UpdateStatusEffectStackCount(status));
    }

    public static void TryIncreaseDamageIfEnemyIsTargeted(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        // Check if fighter is targeted and if so, applies the targeted damage boost
        int targetedFighterID = fighterWithStatus.GetLocalBattleInt("assassin_targeted_fighter_id");

        if (targetedFighterID != eventData.defenderOrTargetOfSkill.uniqueID) return;

        float damageMult = fighterWithStatus.GetLocalBattleFloat("assassin_targeted_damage_increase");
        fighterWithStatus.AddTemporaryDamageModifier(damageMult);
    }

    public static void SetTargetedFighterAndIncreaseDamage(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        // Sets fighter as targeted
        int previousTargetedFighterName = fighterWithStatus.GetLocalBattleInt("assassin_targeted_fighter_id");
        int newTargetedFighterName = eventData.defenderOrTargetOfSkill.uniqueID;
        
        if (previousTargetedFighterName != newTargetedFighterName)
        {
            // Resets the targeted damage boost
            fighterWithStatus.SetLocalBattleFloat("assassin_targeted_damage_increase", 1f);
        }

        fighterWithStatus.SetLocalBattleInt("assassin_targeted_fighter_id", newTargetedFighterName);

        // Increases the targeted damage boost float
        float damageMult = fighterWithStatus.GetLocalBattleFloat("assassin_targeted_damage_increase");
        damageMult += 0.1f;
        if (damageMult > 1.5f)
        {
            damageMult = 1.5f;
        }

        fighterWithStatus.SetLocalBattleFloat("assassin_targeted_damage_increase", damageMult);
    }

    public static void IncreaseDamageBasedOnDivinity(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        MonkFighter monk = fighterWithStatus as MonkFighter;
        if (monk == null || monk.availableDivinity <= 0) return;

        float.TryParse(args, out float damageModifierPerDivinity);
        float damageModifier = 1 + (monk.availableDivinity * damageModifierPerDivinity);
        fighterWithStatus.AddTemporaryDamageModifier(damageModifier);
    }

    public static void TryUseRighteousFury(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        List<Fighter> targets = new List<Fighter>() { fighterWithStatus };
        BattleManager.AddCoroutineToQueue(fighterWithStatus.AddStatusEffectToAllTargets(targets, MagicStrings.RIGHTEOUS_FURY_BUFF_STATUS, 1));
    }

    public static void RemoveNegativeStatusesFromTarget(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        eventData.defenderOrTargetOfSkill.RemoveNegativeStatuses();
    }

    public static void GiveRandomDebuff(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        Fighter targetFighter = eventData.defenderOrTargetOfSkill;
        List<string> possibleDebuffList = new List<string>() { MagicStrings.POISON_STATUS, MagicStrings.WOUND_STATUS, MagicStrings.WEAK_STATUS };
        if (targetFighter.HasAnyNegativeStatuses())
        {
            // Since these debuffs don't stack, don't try to add them if the target already has them
            if (targetFighter.HasStatusEffectOfName(MagicStrings.WOUND_STATUS)) possibleDebuffList.Remove(MagicStrings.WOUND_STATUS);
            if (targetFighter.HasStatusEffectOfName(MagicStrings.WEAK_STATUS)) possibleDebuffList.Remove(MagicStrings.WEAK_STATUS);
        }

        string debuffToApply = possibleDebuffList[Random.Range(0, possibleDebuffList.Count)];
        List<Fighter> targets = new List<Fighter>() { targetFighter };
        BattleManager.AddCoroutineToQueue(fighterWithStatus.AddStatusEffectToAllTargets(targets, debuffToApply, 1));
    }

    public static void SetupStrongerJolted(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        DruidFighter druidFighter = fighterWithStatus as DruidFighter;
        druidFighter.ChangeForm(AnimalForm.EAGLE, gainAP: false);

        List<Fighter> validEnemies = BattleManager.GetValidEnemyFighters();
        for (int i = 0; i < validEnemies.Count; i++)
        {
            Debug.Log("Add Weak To Jolted to enemy " + validEnemies[i].displayName);
            validEnemies[i].SetLocalBattleInt("weak_to_jolted", 1);
        }
    }
    public static void SetupEyeInTheSkyAtBattleStart(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        fighterWithStatus.AddNewStatusEffectInstantly("status_eyeinthesky", 1);

        DruidFighter druidFighter = fighterWithStatus as DruidFighter;
        druidFighter.ChangeForm(AnimalForm.EAGLE, gainAP: false);
    }

    public static void EnterSabertoothForm(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        DruidFighter druidFighter = fighterWithStatus as DruidFighter;
        druidFighter.ChangeForm(AnimalForm.SABERTOOTH, gainAP: false);
    }

    public static void MultiHitsDealMoreDamage(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (!eventData.isMultiHit) return;

        float.TryParse(args, out float damageModifier);
        fighterWithStatus.AddTemporaryDamageModifier(damageModifier);
    }

    public static void AdditionalHitFromMultiHittingAttacks(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (!eventData.isMultiHit) return;

        fighterWithStatus.AddTemporaryMultiHitModifier(1);
        Debug.Log("AddTemporaryMultiHitMod for Multihitting Attacks");
    }

    public static void SetupJoltedHitsAllEnemies(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        DruidFighter druidFighter = fighterWithStatus as DruidFighter;
        druidFighter.ChangeForm(AnimalForm.SABERTOOTH, gainAP: false);

        List<Fighter> validEnemies = BattleManager.GetValidEnemyFighters();
        for (int i = 0; i < validEnemies.Count; i++)
        {
            validEnemies[i].SetLocalBattleInt("jolted_hits_all_enemies", 1);
        }
    }

    public static void EnterMammothForm(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        DruidFighter druidFighter = fighterWithStatus as DruidFighter;
        druidFighter.ChangeForm(AnimalForm.MAMMOTH, gainAP: false);
    }

    public static void RevengeWeaponWasAttacked(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        List<Fighter> targets = new List<Fighter>() { fighterWithStatus };
        BattleManager.AddCoroutineToPriorityQueue(fighterWithStatus.AddStatusEffectToAllTargets(targets, "status_revenge_damage", 1));
    }


    // Universal Passives
    public static void AddTemporaryDamageModifier(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        float.TryParse(args, out float damageModifier);
        fighterWithStatus.AddTemporaryDamageModifier(damageModifier);
    }

    public static void TryUseSecondImpact(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (fighterWithStatus.lastUsedSkillRef != MagicStrings.BASIC_ATTACK_SKILL) return;

        fighterWithStatus.AddTemporaryMultiHitModifier(1);
        eventData.isMultiHit = true;
    }

    public static void AddTemporaryMultihitModifier(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int multiHitMod);
        fighterWithStatus.AddTemporaryMultiHitModifier(multiHitMod);
        eventData.isMultiHit = true;
    }

    public static void GainAP(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int APToGain);
        BattleManager.AddCoroutineToPriorityQueue(fighterWithStatus.GainAP(APToGain));
    }

    public static void TryUseSurvivor(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        float healthPercent = fighterWithStatus.GetHealthAsPercentage();
        if (healthPercent >= 0.5f) return;

        float convertedDamagePercent = 1 - healthPercent;
        float finalDamagePercent = 1 - (0.5f * convertedDamagePercent);
        fighterWithStatus.AddTemporaryDamageModifier(finalDamagePercent);
    }

    public static void TryUseAegisProtection(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int aegisProtectionUsed = fighterWithStatus.GetLocalBattleInt(args);
        if (aegisProtectionUsed == 1) return;

        float healthPercent = fighterWithStatus.GetHealthAsPercentage();
        if (healthPercent >= 0.5f) return;

        fighterWithStatus.GainArmor(20);
        fighterWithStatus.SetLocalBattleInt(args, 1);
    }

    public static void GainArmor(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        int.TryParse(args, out int armorToGain);
        fighterWithStatus.GainArmor(armorToGain);
    }

    public static void DealMoreDamageToWoundedTargets(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (!eventData.defenderOrTargetOfSkill.HasStatusEffectOfName(MagicStrings.WOUND_STATUS)) return;

        float.TryParse(args, out float damageMult);
        fighterWithStatus.AddTemporaryDamageModifier(damageMult);
    }

    public static void IncreaseDamageWhenLowHealth(Fighter fighterWithStatus, StatusEffect status, string args, EventData eventData)
    {
        if (fighterWithStatus.GetHealthAsPercentage() >= 0.3f) return;

        float.TryParse(args, out float damageMult);
        fighterWithStatus.AddTemporaryDamageModifier(damageMult);
    }
}