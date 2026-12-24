using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Reflection;

/// <summary>
/// Handles the AI behaviors of enemies in combat
/// </summary>
public class EnemyFighter : Fighter
{
    // If this exists, you are forced to attack this fighter with any single-target attacks
    public Fighter targetOfAggro;

    public const float CHANCE_TO_USE_RARE_SKILLS = 0.25f;

    public override void OnTurnStarted()
    {
        base.OnTurnStarted();

        TakeTurnAction();
    }

    public override void OnTurnEnded()
    {
        targetOfAggro = null;

        base.OnTurnEnded();
    }

    public void TakeTurnAction()
    {
        BattleManager.AddCoroutineToPriorityQueue(HandleEnemyTurnActionCoroutine());
    }

    private IEnumerator HandleEnemyTurnActionCoroutine()
    {
        // If they die at turn start (Ex. Poison damage)
        if (!IsAlive())
        {
            TurnManager.FighterDiedAtTurnStart();
            yield break;
        }

        // Iterates over Skill Loadout and creates a list of usable skills
        List<EnemySkill> validSkills = CreateValidSkillsList();
        Skill skillToUse = validSkills[Random.Range(0, validSkills.Count)];

        BattleUI.SetupActionNameDisplay(StringManager.GetString(skillToUse.refName + StringManager.NAME));

        switch (skillToUse.skillType)
        {
            case SkillType.ATTACK:
                if (skillToUse.targetingType == TargetingType.SINGLE_ENEMY)
                {
                    HandleTargetingForSingleEnemy();
                    break;
                }

                break;
            case SkillType.ATTACK_AND_APPLY_STATUS:
                if (skillToUse.targetingType == TargetingType.SINGLE_ENEMY)
                {
                    HandleTargetingForSingleEnemy();
                    break;
                }

                break;
            case SkillType.BUFF_OR_DEBUFF:
                if (skillToUse.targetingType == TargetingType.SELF) SetAsTargetedFighter();

                break;
            case SkillType.CUSTOM_EFFECT:
                if (skillToUse.targetingType == TargetingType.SINGLE_ENEMY)
                {
                    HandleTargetingForSingleEnemy();
                    break;
                }

                break;
        }

        yield return new WaitForSeconds(0.5f);
        BattleUI.DisableActionNameDisplay();
        BattleManager.UseSkill(this, skillToUse);
        TurnManager.ProgressToNextTurn();
    }

    private void HandleTargetingForSingleEnemy()
    {
        if (targetOfAggro != null && targetOfAggro.IsAlive())
        {
            targetedFighter = targetOfAggro;
            targetOfAggro.SetAsTargetedFighter();
            return;
        }

        List<Fighter> possibleTargets = BattleManager.GetValidPlayerFighters();
        Fighter target = possibleTargets[Random.Range(0, possibleTargets.Count)];
        targetedFighter = target;
        target.SetAsTargetedFighter();

    }

    public List<EnemySkill> CreateValidSkillsList()
    {
        List<EnemySkill> validSkills = new List<EnemySkill>();
        for (int i = 0; i < skillLoadout.Count; i++)
        {
            // These should all be enemy skills
            EnemySkill enemySkill = skillLoadout[i] as EnemySkill;
            if (!string.IsNullOrEmpty(enemySkill.requirementsFunction))
            {
                MethodInfo runscript = CustomFunctions.TryGetMethod(typeof(SkillRequirementFunctions), enemySkill.requirementsFunction);
                object[] paramList = new object[3];
                paramList[0] = this;
                paramList[1] = enemySkill;
                paramList[2] = enemySkill.requirementsFunctionArgs;
                object returnValue = runscript.Invoke(null, paramList);
                bool canUseSkill = (bool)returnValue;

                if (!canUseSkill) continue;
            }
            if (!enemySkill.canUseConsecutively && lastUsedSkillRef == enemySkill.refName) continue;
            if (enemySkill.useLessFrequently && Random.Range(0, 1f) > CHANCE_TO_USE_RARE_SKILLS) continue;

            validSkills.Add(enemySkill);
        }

        return validSkills;
    }
}