using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "ScriptableObjects/DruidSkill")]
public class DruidSkill : Skill
{
    [Header("Druid Specific")]
    public AnimalForm additionalEffectInThisForm;
    public string additionalEffectFunction;
    [Tooltip("Whether to run the additional effect logic BEFORE or AFTER the base skill logic")]
    public bool runBeforeSkillLogic;
    public bool changeForms;
    public AnimalForm formToEnter;
}