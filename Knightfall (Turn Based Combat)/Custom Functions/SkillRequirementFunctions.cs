using System.Collections.Generic;
using UnityEngine;

public class SkillRequirementFunctions
{
    public static bool CanUseBuffSkill(Fighter userOfSkill, EnemySkill skill, List<string> args)
    {
        Fighter fighterToCheck;
        bool alreadyHasStatus;
        if (skill.targetingType == TargetingType.SELF)
        {
            fighterToCheck = userOfSkill;
            alreadyHasStatus = fighterToCheck.HasStatusEffectOfName(args[0]);
            return !alreadyHasStatus;
        }
        if (skill.targetingType == TargetingType.SINGLE_ALLY || skill.targetingType == TargetingType.ALL_ALLIES)
        {
            List<Fighter> validFighters = BattleManager.GetValidEnemyFighters();
            for (int i = 0; i < validFighters.Count; i++)
            {
                fighterToCheck = validFighters[i];
                alreadyHasStatus = fighterToCheck.HasStatusEffectOfName(args[0]);

                if (!alreadyHasStatus) return true;
            }
        }

        return false;
    }
}