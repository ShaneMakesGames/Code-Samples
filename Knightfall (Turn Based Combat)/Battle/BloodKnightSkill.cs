using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "ScriptableObjects/BloodKnightSkill")]
public class BloodKnightSkill : Skill
{
    [Header("Blood Knight Specific")]
    public int bloodlustGain;
    public float regenPercentOfHealthDuringBloodthirsty;
}