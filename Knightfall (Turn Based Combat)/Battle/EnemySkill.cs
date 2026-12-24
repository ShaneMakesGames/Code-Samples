using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "ScriptableObjects/EnemySkill")]
public class EnemySkill : Skill
{
    [Header("Enemy Specific")]
    public string requirementsFunction;
    public List<string> requirementsFunctionArgs = new List<string>();
    public bool canUseConsecutively;
    public bool useLessFrequently;
}