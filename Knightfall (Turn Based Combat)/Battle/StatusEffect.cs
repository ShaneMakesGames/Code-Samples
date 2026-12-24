using System.Reflection;
using UnityEngine;

/// <summary>
/// A Status is something that can be applied to a fighter during combat. Some have behavior that occurs during specific gameplay triggers and others simply grant a damage multiplier
/// </summary>
[System.Serializable]
public class StatusEffect
{
    public string refName;
    public Fighter myFighter;
    public bool isHiddenStatus;
    public bool isUniversalOrWeaponPassive;
    public bool isNegativeStatus;

    [Header("Visuals")]
    public string spriteRef;
    public Vector3Int bgColorInRGB;
    public Vector2 size;
    public Vector2 offset;

    [Header("Stacks")]
    public int numStacks;
    public int maxStacks;

    [Header("Duration")]
    public bool hasDuration;
    public int turnsActive;
    public int duration;
    public int stackAddedOnTurnNumber;

    [Header("Passive Triggers")]
    public bool[] triggers;
    public string[] passiveScripts;
    public string[] passiveScriptArgs;

    [Header("Damage Modifiers")]
    public bool hasDamageModifiers;
    public float selfOutgoingDamageModifier;
    public float selfIncomingDamageModifier;

    public StatusEffect()
    {
        bgColorInRGB = Vector3Int.one * 128; // Background Color Defaults to Gray
        size = new Vector2(30f, 30f); // Size defaults to 30
        offset = Vector2.zero;

        triggers = new bool[(int)BattleTrigger.COUNT];
        passiveScripts = new string[(int)BattleTrigger.COUNT];
        passiveScriptArgs = new string[(int)BattleTrigger.COUNT];

        hasDuration = false;
        hasDamageModifiers = false;
        maxStacks = 1; // Max Stacks defaults to 1
        isNegativeStatus = false; // Negative Status is set to false by default
    }

    public void SetDuration(int newDuration)
    {
        hasDuration = true;
        duration = newDuration;
    }

    public void SetDamageModifiers(float outgoingDamageMult = 1f, float incomingDamageMult = 1f)
    {
        hasDamageModifiers = true;
        selfOutgoingDamageModifier = outgoingDamageMult;
        selfIncomingDamageModifier = incomingDamageMult;

    }

    public void CopyFromTemplate(StatusEffect template)
    {
        refName = template.refName;
        isHiddenStatus = template.isHiddenStatus;
        isUniversalOrWeaponPassive = template.isUniversalOrWeaponPassive;
        isNegativeStatus = template.isNegativeStatus;
        
        spriteRef = template.spriteRef;
        bgColorInRGB = template.bgColorInRGB;
        size = template.size;
        offset = template.offset;

        maxStacks = template.maxStacks;

        hasDuration = template.hasDuration;
        duration = template.duration;

        triggers = template.triggers;
        passiveScripts = template.passiveScripts;
        passiveScriptArgs = template.passiveScriptArgs;

        hasDamageModifiers = template.hasDamageModifiers;
        selfOutgoingDamageModifier = template.selfOutgoingDamageModifier;
        selfIncomingDamageModifier = template.selfIncomingDamageModifier;
    }

    private bool HasTrigger(BattleTrigger triggerToCheck)
    {
        if (triggers[(int)triggerToCheck]) return true;

        return false;
    }

    public void AddPassive(BattleTrigger passiveTrigger, string scriptRef)
    {
        triggers[(int)passiveTrigger] = true;
        passiveScripts[(int)passiveTrigger] = scriptRef;
    }

    public void AddStacksOfStatusEffect(int stacksToAdd)
    {
        // Check for Assassin's Serpent Blades Weapon Passive
        if (refName == MagicStrings.POISON_STATUS)
        {
            for (int i = 0; i < BattleManager.singleton.PlayerFightersList.Count; i++)
            { 
                Fighter fighter = BattleManager.singleton.PlayerFightersList[i];
                if (fighter.displayName != MagicStrings.ASSASSIN) continue;

                if (fighter.weaponPassiveEffectRef == MagicStrings.MORE_POISON_STATUS)
                {
                    stacksToAdd++;
                }
            }
        }

        numStacks += stacksToAdd;
        if (numStacks > maxStacks) numStacks = maxStacks;

        turnsActive = 0;
        stackAddedOnTurnNumber = TurnManager.GetCurrentTurnNumber();
    }

    public void OnBattleTrigger(BattleTrigger trigger, EventData eventData = null)
    {
        if (!HasTrigger(trigger)) return;

        if (!string.IsNullOrEmpty(passiveScripts[(int)trigger]))
        {
            
            MethodInfo runscript = CustomFunctions.TryGetMethod(typeof(StatusEffectCustomFunctions), passiveScripts[(int)trigger]);
            if (runscript != null)
            {
                object[] paramList = new object[4];
                paramList[0] = myFighter;
                paramList[1] = this;
                paramList[2] = passiveScriptArgs[(int)trigger];
                paramList[3] = eventData;
                runscript.Invoke(null, paramList);
            }
        }
    }
}