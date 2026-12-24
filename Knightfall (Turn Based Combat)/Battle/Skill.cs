using System.Collections.Generic;
using UnityEngine;

public enum SkillType
{
    ATTACK,
    BUFF_OR_DEBUFF,
    CUSTOM_EFFECT,
    ATTACK_AND_APPLY_STATUS,
    HEAL,
    REVIVE,
    COUNT
}

public enum TargetingType
{
    SELF,
    SINGLE_ALLY,
    ALL_ALLIES,
    SINGLE_ENEMY,
    ALL_ENEMIES,
    ALL_FIGHTERS,
    SINGLE_ENEMY_AND_ADJACENT_ENEMIES,
    COUNT
}

public class AttackData
{
    public int baseDamage;
    public int numberOfHits;

    public AttackData(int _baseDamage, int _numberOfHits)
    {
        baseDamage = _baseDamage;
        numberOfHits = _numberOfHits;
    }

    public AttackData(Skill skill)
    {
        baseDamage = skill.baseDamage;
        numberOfHits = skill.numberOfHits;
    }
}

/// <summary>
/// Skills are abilities that cost AP or sometimes a fighter specific resource that can be used during combat
/// </summary>
[CreateAssetMenu(fileName = "New Skill", menuName = "ScriptableObjects/Skill")]
public class Skill : ScriptableObject
{
    [Header("Text")]
    public string refName;

    [Header("Universal Data")]
    public SkillType skillType;
    public TargetingType targetingType;
    public int apCost;
    [Tooltip("If True, spends ALL of your available AP")]
    public bool isVariableAPCost;
    public string customFunctionString;
    public List<string> customFunctionArgs = new List<string>();

    public bool activateNextTurn;

    [Header("Attack Data")]
    public int baseDamage;
    public int conditionalDamage;

    /// <summary>
    /// The damage dealt to adjacent enemies
    /// </summary>
    public int adjacentDamage;
    public int numberOfHits;

    [Header("Heal Data")]
    public float percentToHeal;

    [Header("Buff/Debuff Data")]
    public List<string> statusesToApplyToAllies = new List<string>();
    public List<string> statusesToApplyToEnemies = new List<string>();

    [Header("Additional Resource Cost")]
    public float sacrificePercentOfTotalHealth;
    public int additionalResourceCostAmount;
    public Sprite additionalResourceCostSprite;

    public bool CanTargetFighter(Faction myFaction)
    {
        if (targetingType == TargetingType.SELF || targetingType == TargetingType.ALL_ALLIES ||
            targetingType == TargetingType.ALL_ENEMIES || targetingType == TargetingType.ALL_FIGHTERS) return false;

        if (targetingType == TargetingType.SINGLE_ALLY) return myFaction == Faction.PLAYER;
        if (targetingType == TargetingType.SINGLE_ENEMY || targetingType == TargetingType.SINGLE_ENEMY_AND_ADJACENT_ENEMIES) return myFaction == Faction.ENEMY;

        return false;
    }
}