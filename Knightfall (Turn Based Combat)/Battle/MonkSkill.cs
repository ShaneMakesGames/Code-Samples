using UnityEngine;

[CreateAssetMenu(fileName = "New Skill", menuName = "ScriptableObjects/MonkSkill")]
public class MonkSkill : Skill
{
    [Header("Monk Specific")]
    public int divinityGain;
    public int divinityCost;
}