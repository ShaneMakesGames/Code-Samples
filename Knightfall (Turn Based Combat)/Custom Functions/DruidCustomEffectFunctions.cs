using System.Collections.Generic;
using UnityEngine;

public class DruidCustomEffectFunctions
{
    public static void SabertoothFormThisTurn(DruidFighter userOfSkill, DruidSkill skill, List<string> args)
    {
        userOfSkill.SetLocalBattleInt("sabertooth_form_on_turn", TurnManager.GetCurrentTurnNumber());
    }

    public static void MammothFormThisTurn(DruidFighter userOfSkill, DruidSkill skill, List<string> args)
    {
        userOfSkill.SetLocalBattleInt("mammoth_form_on_turn", TurnManager.GetCurrentTurnNumber());
    }

    public static void EagleFormThisTurn(DruidFighter userOfSkill, DruidSkill skill, List<string> args)
    {
        userOfSkill.SetLocalBattleInt("eagle_form_on_turn", TurnManager.GetCurrentTurnNumber());
    }

    public static void BloodyRoarUsedInMammothForm(DruidFighter userOfSkill, DruidSkill skill, List<string> args)
    {
        // Add a status effect on the Druid Fighter
        BattleManager.AddCoroutineToQueue(userOfSkill.AddStatusEffectToAllTargets(new List<Fighter>() { userOfSkill }, "status_aggro"));

        List<Fighter> targetFighters = BattleManager.GetValidEnemyFighters();
        for (int i = 0; i < targetFighters.Count; i++)
        {
            if (targetFighters[i] is EnemyFighter enemy)
            {
                enemy.targetOfAggro = userOfSkill;
            }
        }
    }

    public static void TakeAnotherTurn(DruidFighter userOfSkill, DruidSkill skill, List<string> args)
    {
        int secondWindLastUsedOnTurn = userOfSkill.GetLocalBattleInt("second_wind_used_on_turn");
        if (secondWindLastUsedOnTurn == -1) secondWindLastUsedOnTurn = 0;
        int currentTurn = TurnManager.GetCurrentTurnNumber();

        // Ensures you cannot use Second Wind multiple turns in a row
        if (currentTurn == secondWindLastUsedOnTurn + 1) return;

        userOfSkill.SetLocalBattleInt("second_wind_used_on_turn", currentTurn);
        userOfSkill.takeAnotherTurn = true;
    }
}