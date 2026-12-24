using System.Collections.Generic;
using UnityEngine;

public class SkillCustomEffectFunctions
{
    public static void UseDeathsBiteSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        Fighter target = BattleUI.targetedFighter;
        userOfSkill.AddNewStatusEffectInstantly("status_deathsbitecheck");

        AttackData attackData = new AttackData(skill);
        userOfSkill.Attack(target, attackData);
    }

    public static void UseCleaveSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // args format
        // 0 = Bloodlust gain on execute
        // 1 = Health regen percentage during bloodthirsty

        BloodKnightFighter bloodKnight = userOfSkill as BloodKnightFighter;
        int.TryParse(args[0], out int bloodlustGain);
        float.TryParse(args[1], out float regenPercent);
        int regenAmount = Mathf.RoundToInt(bloodKnight.maxHealth * regenPercent);

        List<Fighter> validEnemyFighters = BattleManager.GetValidEnemyFighters();
        if (validEnemyFighters.Count == 0) return;

        AttackData attackData = new AttackData(skill);
        userOfSkill.AttackAllTargets(validEnemyFighters, attackData);

        if (!bloodKnight.isBloodthirsty) bloodKnight.IncreaseBloodlust(bloodlustGain * validEnemyFighters.Count);
        else bloodKnight.RestoreHealth(regenAmount * validEnemyFighters.Count);
    }

    public static void UseOverkillSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        BloodKnightFighter bloodKnight = userOfSkill as BloodKnightFighter;

        int damage = skill.baseDamage;
        if (bloodKnight.isBloodthirsty)
        {
            damage = skill.conditionalDamage;
        }

        AttackData attackData = new AttackData(damage, 1);
        userOfSkill.Attack(userOfSkill.targetedFighter, attackData);
    }

    public static void UseEviscerateSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // args format
        // 0 = Bloodlust gain if target is wounded

        Fighter target = BattleUI.targetedFighter;
        BloodKnightFighter bloodKnight = userOfSkill as BloodKnightFighter;
        bool hasWound = target.HasStatusEffectOfName(MagicStrings.WOUND_STATUS);

        AttackData attackData = new AttackData(skill);
        userOfSkill.Attack(target, attackData, guaranteeCrit:hasWound);
        if (hasWound)
        {
            int.TryParse(args[0], out int bloodlustGain);
            bloodKnight.IncreaseBloodlust(bloodlustGain);
        }
    }


    public static void UseBackstabSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // args format
        // 0 = Base Damage if Target is Full Health

        Fighter target = BattleUI.targetedFighter;

        int damage = skill.baseDamage;
        if (target.currentHealth == target.maxHealth)
        {
            damage = skill.conditionalDamage;
        }

        AttackData attackData = new AttackData(damage, 1);
        userOfSkill.Attack(target, attackData);

        BattleManager.AddCoroutineToQueue(userOfSkill.AddStatusEffectToAllTargets(new List<Fighter>() { target }, "status_wound"));
    }

    public static void UseTwistTheKnifeSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // args format
        // 0 = Base Damage if Wounded

        Fighter target = BattleUI.targetedFighter;

        int damage = skill.baseDamage;
        StatusEffect woundEffect = target.GetActiveEffectByName(MagicStrings.WOUND_STATUS);
        if (woundEffect != null)
        {
            damage = skill.conditionalDamage;
            target.RemoveStatusEffect(woundEffect);
        }

        AttackData attackData = new AttackData(damage, 1);
        userOfSkill.Attack(target, attackData);
    }

    public static void UseWinningHandSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        userOfSkill.AddNewStatusEffectInstantly("status_winninghandcritcheck");

        Fighter target = BattleUI.targetedFighter;
        AttackData attackData = new AttackData(skill);
        userOfSkill.Attack(target, attackData);
    }

    public static void UseConsecrationSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        for (int i = 0; i < 3; i++)
        {
            // Recreates valid fighters list each time in case any enemies have died during this attack
            List<Fighter> validFighters = BattleManager.GetValidEnemyFighters();
            Fighter targetFighter = validFighters[Random.Range(0, validFighters.Count)];
            AttackData attackData = new AttackData(skill);
            userOfSkill.Attack(targetFighter, attackData, isMultiHit: true);
        }
    }

    public static void UseSolemnVowSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        BattleManager.AddCoroutineToQueue(userOfSkill.AddStatusEffectToAllTargets(new List<Fighter>() { userOfSkill }, "status_solemnvowbuff"));
    }

    public static void UseBlessingOfPurificationSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // Removes all negative status effects from the target
        Fighter target = BattleUI.targetedFighter;
        target.RemoveNegativeStatuses();
    }

    public static void UseDivineJusticeSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        List<Fighter> validPlayerFighters = BattleManager.GetValidPlayerFighters();
        List<Fighter> validEnemyFighters = BattleManager.GetValidEnemyFighters();

        for (int i = 0; i < validPlayerFighters.Count; i++)
        {
            Fighter fighter = validPlayerFighters[i];
            int regenAmount = Mathf.RoundToInt(fighter.maxHealth * skill.percentToHeal);
            fighter.RestoreHealth(regenAmount, false);
        }

        AttackData attackData = new AttackData(skill);
        userOfSkill.AttackAllTargets(validEnemyFighters, attackData);
    }

    public static void UseThunderFangSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        Fighter target = BattleUI.targetedFighter;
        AttackData attackData = new AttackData(skill);
        userOfSkill.Attack(target, attackData);

        if (target.HasStatusEffectOfName(MagicStrings.JOLTED_STATUS))
        {
            BattleManager.AddCoroutineToQueue(userOfSkill.AddStatusEffectToAllTargets(new List<Fighter>() { userOfSkill }, "status_thunderfangbuff"));
        }
    }

    public static void UseSavageSlashesSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        int numAttacks = 2;

        int lastTurnUsingThisSkillInSabertoothForm = userOfSkill.GetLocalBattleInt("sabertooth_form_on_turn");
        int currentTurnNumber = TurnManager.GetCurrentTurnNumber();
        if (lastTurnUsingThisSkillInSabertoothForm == currentTurnNumber) numAttacks = 3;

        Fighter target = BattleUI.targetedFighter;
        AttackData attackData = new AttackData(skill.baseDamage, numAttacks);
        userOfSkill.Attack(target, attackData, isMultiHit: true);
    }

    public static void UseRelentlessAssaultSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // Number of Attacks is based on current AP
        int numAttacks = userOfSkill.currentAP;

        Fighter target = BattleUI.targetedFighter;
        AttackData attackData = new AttackData(skill.baseDamage, numAttacks);
        userOfSkill.Attack(target, attackData, isMultiHit: true);
        BattleManager.AddCoroutineToQueue(userOfSkill.LoseAP(numAttacks)); // Spends AP
    }

    public static void GainArmor(Fighter userOfSkill, Skill skill, List<string> args)
    {
        int.TryParse(args[0], out int armorAmount);
        userOfSkill.GainArmor(armorAmount);
    }

    public static void UseToughSkinSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        GainArmor(userOfSkill, skill, args);
        BattleManager.AddCoroutineToQueue(userOfSkill.AddStatusEffectToAllTargets(new List<Fighter>() { userOfSkill }, "status_thorny"));
    }

    public static void UseRevengeSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        // Deals increased damage if you were attacked last turn
        Fighter target = BattleUI.targetedFighter;
        int damage = skill.baseDamage;

        int lastTurnUsingThisSkillInMammothForm = userOfSkill.GetLocalBattleInt("mammoth_form_on_turn");
        int currentTurnNumber = TurnManager.GetCurrentTurnNumber();
        if (lastTurnUsingThisSkillInMammothForm == currentTurnNumber && userOfSkill.GetLocalBattleInt("revenge_was_attacked_last_turn") == 1)
        {
            damage = skill.conditionalDamage;
        }

        AttackData attackData = new AttackData(damage, 1);
        userOfSkill.Attack(target, attackData);
    }

    public static void UseIceAgeSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        int.TryParse(args[0], out int apGain);

        if (userOfSkill.GetLocalBattleInt("eagle_form_on_turn") == TurnManager.GetCurrentTurnNumber())
        {
            int.TryParse(args[1], out apGain);
        }

        List<Fighter> validPlayerFighters = BattleManager.GetValidPlayerFighters();
        for (int i = 0; i < validPlayerFighters.Count; i++)
        {
            Fighter fighter = validPlayerFighters[i];
            if (userOfSkill == fighter) continue;

            BattleManager.AddCoroutineToPriorityQueue(fighter.GainAP(apGain));
        }
    }

    public static void UseDivebombSkill(Fighter userOfSkill, Skill skill, List<string> args)
    {
        AttackData attackData = new AttackData(skill);
        int.TryParse(args[0], out int additionalAPCost);
        if (userOfSkill.currentAP - skill.apCost >= additionalAPCost)
        {
            attackData.numberOfHits++;
            BattleManager.AddCoroutineToQueue(userOfSkill.LoseAP(additionalAPCost)); // Spends AP
        }

        Fighter target = userOfSkill.targetedFighter;
        userOfSkill.Attack(target, attackData, isMultiHit: attackData.numberOfHits > 1);
    }

    // Enemy Skills
    public static void UseShieldSlam(Fighter userOfSkill, Skill skill, List<string> args)
    {
        int damage = skill.baseDamage;
        damage += userOfSkill.currentArmor;

        Fighter target = userOfSkill.targetedFighter;
        AttackData attackData = new AttackData(damage, 1);
        userOfSkill.Attack(target, attackData);
    }
}