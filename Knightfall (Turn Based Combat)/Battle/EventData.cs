using UnityEngine;

public class EventData
{
    public int uniqueID;

    public Fighter attackerOrUserOfSkill;
    public Fighter defenderOrTargetOfSkill;

    // If this event caused damage, whether it was from an Attack or some other source
    public bool isAttack;
    public bool isMultiHit;

    public int attackDamage;

    public StatusEffect effectApplied;

    public int turnCreated;

    public void Initialize()
    {
        uniqueID = EventDataPooler.CreateUniqueEventDataID();

        attackerOrUserOfSkill = null;
        defenderOrTargetOfSkill = null;

        attackDamage = 0;

        isAttack = false;
        isMultiHit = false;

        effectApplied = null;
    }
}