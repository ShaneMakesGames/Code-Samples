using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum Faction
{
    PLAYER,
    ENEMY
}

/// <summary>
/// Fighters are actors/entities that can take turns and engage in combat. Playable party members and enemies inherit from Fighter.cs
/// </summary>
public class Fighter : MonoBehaviour
{
    public int uniqueID;
    public string refName;
    public string displayName;

    public List<string> roleStrings = new List<string>();
    public string descriptorAttributeString;

    public Sprite portraitSprite;
    public Color partyMemberColor;

    public FighterUIContainer fighterUIContainer;
    public int currentHealth;
    public int maxHealth;

    public int currentArmor;

    public Faction myFaction;

    public List<Skill> skillLoadout = new List<Skill>();
    public string lastUsedSkillRef;
    public int numberOfHitsInLastUsedAttack;

    public List<Skill> defaultSkillLoadout = new List<Skill>();
    public List<Skill> allAvailableSkills = new List<Skill>();

    public int currentAP;

    public const int MAX_AP = 10;

    public List<StatusEffect> effectsOnMe;
    public string weaponPassiveEffectRef;
    public List<string> passiveEffectRefs = new List<string>();

    protected List<float> temporaryDamageModifierList = new List<float>();
    protected List<float> temporaryCritChanceModifierList;

    protected int temporaryMultiHitModifier;

    public Fighter targetedFighter;

    protected List<Fighter> targetsOfMostRecentAttack;

    protected Skill queuedSkillToActivateNextTurn;

    public bool takeAnotherTurn;

    protected static Dictionary<string, string> dictLocalBattleStrings;
    protected static Dictionary<string, int> dictLocalBattleInts;
    protected static Dictionary<string, float> dictLocalBattleFloats;

    public const float BASE_CRIT_CHANCE = 0.05f;
    public const float MAX_CRIT_CHANCE = 0.75f;
    public const float CRIT_DAMAGE_MODIFIER = 1.5f;
    public const float GREATER_CRIT_DAMAGE_MODIFIER = 1.75f;

    [Header("SFX")]
    public List<string> turnStartSFXList = new List<string>();

    public virtual void Initialize()
    {
        uniqueID = BattleManager.CreateUniqueFighterID();

        currentHealth = maxHealth;
        currentAP = 2;
        effectsOnMe = new List<StatusEffect>();
        targetsOfMostRecentAttack = new List<Fighter>();
        temporaryCritChanceModifierList = new List<float>();

        dictLocalBattleStrings = new Dictionary<string, string>();
        dictLocalBattleInts = new Dictionary<string, int>();
        dictLocalBattleFloats = new Dictionary<string, float>();

        fighterUIContainer.UpdateDisplayFromFighter(this);

        for (int i = 0; i < passiveEffectRefs.Count; i++)
        {
            if (string.IsNullOrEmpty(passiveEffectRefs[i])) continue;
            AddNewStatusEffectInstantly(passiveEffectRefs[i]);
        }

        if (string.IsNullOrEmpty(weaponPassiveEffectRef)) return;
        AddNewStatusEffectInstantly(weaponPassiveEffectRef);
    }

    public virtual void OnTurnStarted()
    {
        targetsOfMostRecentAttack.Clear();
        temporaryDamageModifierList.Clear();
        temporaryCritChanceModifierList.Clear();
        temporaryMultiHitModifier = 0;

        if (turnStartSFXList.Count > 0) SFXSystem.PlayRandomSFX(turnStartSFXList);


        // Gain 1 AP at the start of every turn
        if (myFaction == Faction.PLAYER) BattleManager.AddCoroutineToPriorityQueue(GainAP(1));

        OnBattleTrigger(BattleTrigger.MY_TURN_STARTED);

        int statusVisualIndex = 0;
        int maxStatusVisuals = fighterUIContainer.StatusEffectVisualsList.Count - 1;
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            StatusEffect se = effectsOnMe[i];
            if (se.isHiddenStatus) continue;
            if (!se.hasDuration)
            {
                statusVisualIndex++;
                continue;
            }
            if (statusVisualIndex > maxStatusVisuals) break;

            se.turnsActive++;
            fighterUIContainer.StatusEffectVisualsList[statusVisualIndex].TryUpdateRadialFillFromStatus(se);
            BattleUI.singleton.activeHeroUIContainer.StatusEffectVisualsList[statusVisualIndex].TryUpdateRadialFillFromStatus(se);
            statusVisualIndex++;
        }

        if (queuedSkillToActivateNextTurn != null)
        {
            // Accounts for if the targeted fighter has died. If they have died, get the next valid target
            if (!targetedFighter.IsAlive())
            {
                List<Fighter> validFighters = BattleManager.GetValidEnemyFighters();
                targetedFighter = validFighters[0];
            }

            BattleManager.UseSkill(this, queuedSkillToActivateNextTurn);
            TurnManager.ProgressToNextTurn();
        }

        takeAnotherTurn = false;
    }

    public virtual void OnTurnEnded()
    {
        OnBattleTrigger(BattleTrigger.MY_TURN_ENDED);

        int turnNumber = TurnManager.GetCurrentTurnNumber();
        List<StatusEffect> effectsToRemove = new List<StatusEffect>();
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            StatusEffect se = effectsOnMe[i];
            if (!se.hasDuration) continue;
            if (se.stackAddedOnTurnNumber == turnNumber) continue;

            if (se.turnsActive >= se.duration)
            {
                effectsToRemove.Add(se);
            }
        }

        for (int i = 0; i < effectsToRemove.Count; i++)
        {
            RemoveStatusEffect(effectsToRemove[i]);
        }

        BattleUI.OnTurnEnded();
    }

    public IEnumerator GainAP(int amount)
    {
        currentAP += amount;

        if (currentAP > MAX_AP) currentAP = MAX_AP;

        if (BattleManager.GetActiveHero() == this) BattleUI.singleton.UpdateActiveHeroAPDisplay(this, true);
        yield return fighterUIContainer.UpdateAP(this, true);
    }

    public IEnumerator LoseAP(int amount)
    {
        currentAP -= amount;

        if (currentAP < 0) currentAP = 0;

        if (BattleManager.GetActiveHero() == this) BattleUI.singleton.UpdateActiveHeroAPDisplay(this, false);
        yield return fighterUIContainer.UpdateAP(this, false);
    }

    public void DisableTargetingArrowVisual()
    {
        fighterUIContainer.SetTargetingArrowState(false);
    }

    public void SetAsTargetedFighter()
    {
        fighterUIContainer.SetTargetingArrowState(true);
    }

    public void DisableMiniTargetingArrowVisual()
    {
        fighterUIContainer.SetMiniTargetingArrowState(false);
    }

    public void SetAsAdjacentFighter()
    {
        fighterUIContainer.SetMiniTargetingArrowState(true);
    }

    /// <summary>
    /// Checks whether this type of Skill can be used this turn
    /// </summary>
    /// <param name="skill"></param>
    /// <returns></returns>
    public virtual bool CanActivateSkill(Skill skill)
    {
        if (currentAP < skill.apCost) return false;

        if (skill.skillType == SkillType.HEAL || skill.skillType == SkillType.REVIVE)
        {
            bool anyValidTargetsForSupportSkill = false;
            List<Fighter> possibleTargetsList;
            if (myFaction == Faction.PLAYER) possibleTargetsList = new List<Fighter>(BattleManager.singleton.PlayerFightersList);
            else possibleTargetsList = new List<Fighter>(BattleManager.singleton.EnemyFightersList);

            if (skill.targetingType == TargetingType.SINGLE_ALLY)
            {
                for (int i = 0; i < possibleTargetsList.Count; i++)
                {
                    targetedFighter = possibleTargetsList[i];
                    if (CanUseSkillOnTarget(skill))
                    {
                        anyValidTargetsForSupportSkill = true;
                        break;
                    }
                }
            }
            else if (skill.targetingType == TargetingType.ALL_ALLIES)
            {
                if (CanUseSkillOnTarget(skill)) anyValidTargetsForSupportSkill = true;
            }

            if (!anyValidTargetsForSupportSkill) return false;
            targetedFighter = null;
        }

        return true;
    }

    /// <summary>
    /// Checks whether this skill can be used on a given fighter(s)
    /// </summary>
    /// <param name="skill"></param>
    /// <returns></returns>
    public virtual bool CanUseSkillOnTarget(Skill skill)
    {
        if (skill.targetingType == TargetingType.SELF || skill.targetingType == TargetingType.SINGLE_ALLY)
        {
            // Cannot use a revive skill on a living ally
            if (skill.skillType == SkillType.REVIVE && targetedFighter.IsAlive()) return false;
            // Cannot heal an ally if they are already full health
            if (skill.skillType == SkillType.HEAL && targetedFighter.GetHealthAsPercentage() == 1) return false;
        }
        else if (skill.targetingType == TargetingType.ALL_ALLIES &&  skill.skillType == SkillType.HEAL)
        {
            bool anyValidFighters = false;
            for (int i = 0; i < BattleManager.singleton.PlayerFightersList.Count; i++)
            {
                Fighter f = BattleManager.singleton.PlayerFightersList[i];
                if (f.IsAlive() && f.GetHealthAsPercentage() < 1) anyValidFighters = true;
            }

            return anyValidFighters;
        }
        else if (skill.targetingType == TargetingType.SINGLE_ENEMY || skill.targetingType == TargetingType.SINGLE_ENEMY_AND_ADJACENT_ENEMIES)
        {
            // Cannot use any skills on a dead enemy
            if (!targetedFighter.IsAlive()) return false;
        }

        return true;
    }

    public virtual void UseSkill(Skill skill)
    {
        if (!IsAlive())
        {
            TurnManager.FighterDiedAtTurnStart();
            return;
        }

        lastUsedSkillRef = skill.refName;

        if (skill.apCost > 0) BattleManager.AddCoroutineToPriorityQueue(LoseAP(skill.apCost));

        BattleManager.DisableAllTargetingArrows();

        if (queuedSkillToActivateNextTurn == null && skill.activateNextTurn)
        {
            // Sets a variable which queues this skill up to be used at the start of next turn
            queuedSkillToActivateNextTurn = skill;
            return;
        }

        switch (skill.skillType)
        {
            case SkillType.ATTACK:
                TryUseAttackSkill(skill);
                break;
            case SkillType.BUFF_OR_DEBUFF:
                UseBuffOrDebuffSkill(skill);
                break;
            case SkillType.CUSTOM_EFFECT:
                if (!string.IsNullOrEmpty(skill.customFunctionString))
                {
                    MethodInfo runscript = CustomFunctions.TryGetMethod(typeof(SkillCustomEffectFunctions), skill.customFunctionString);
                    object[] paramList = new object[3];
                    paramList[0] = this;
                    paramList[1] = skill;
                    paramList[2] = skill.customFunctionArgs;
                    runscript.Invoke(null, paramList);
                }
                break;
            case SkillType.ATTACK_AND_APPLY_STATUS:
                TryUseAttackSkill(skill);
                UseBuffOrDebuffSkill(skill);
                break;
            case SkillType.HEAL:
                UseHealingSkill(skill);
                break;
            case SkillType.REVIVE:
                UseReviveSkill(skill);
                break;
        }

        queuedSkillToActivateNextTurn = null;
    }

    private void TryUseAttackSkill(Skill skill)
    {
        if (skill.targetingType == TargetingType.SINGLE_ENEMY)
        {
            UseAttackSkill(skill, targetedFighter);
        }
        else if (skill.targetingType == TargetingType.SINGLE_ENEMY_AND_ADJACENT_ENEMIES)
        {
            UseAttackSkill(skill, targetedFighter);
            List<Fighter> adjacentFighters = BattleUI.GetAdjacentFighters(BattleUI.targetedFighterIndex, BattleManager.singleton.EnemyFightersList);
            UseAttackSkillOnAdjacentTargets(skill, adjacentFighters);
        }
        else if (skill.targetingType == TargetingType.ALL_ENEMIES)
        {
            UseAttackSkillOnAllTargets(skill, BattleManager.GetValidEnemyFighters());
        }
    }

    private void UseAttackSkill(Skill skill, Fighter target)
    {
        AttackData attackData = new AttackData(skill);
        Attack(target, attackData, isMultiHit: attackData.numberOfHits > 1, isBasicAttack: skill.refName == MagicStrings.BASIC_ATTACK_SKILL);
    }

    private void UseBuffOrDebuffSkill(Skill skill)
    {
        for (int i = 0; i < skill.statusesToApplyToAllies.Count; i++)
        {
            List<Fighter> targets = new List<Fighter>();

            if (skill.targetingType == TargetingType.SELF) targets.Add(this);
            else if (skill.targetingType == TargetingType.SINGLE_ALLY)
            {
                if (myFaction == Faction.PLAYER) targets.Add(BattleUI.targetedFighter);
                else
                {
                    Fighter validEnemyFighter = BattleManager.GetRandomValidEnemyFighter();
                    if (validEnemyFighter != null) targets.Add(validEnemyFighter);
                }
            }
            else if (skill.targetingType == TargetingType.ALL_ALLIES)
            {
                if (myFaction == Faction.PLAYER) targets.AddRange(BattleManager.GetValidPlayerFighters());
                else targets.AddRange(BattleManager.GetValidEnemyFighters());
            }

            BattleManager.AddCoroutineToQueue(AddStatusEffectToAllTargets(targets, skill.statusesToApplyToAllies[i]));
        }

        for (int i = 0; i < skill.statusesToApplyToEnemies.Count; i++)
        {
            List<Fighter> targets = new List<Fighter>();
            if (skill.targetingType == TargetingType.SINGLE_ENEMY)
            {
                if (myFaction == Faction.PLAYER) targets.Add(BattleUI.targetedFighter);
                else targets.Add(targetedFighter);
            }
            else if (skill.targetingType == TargetingType.ALL_ENEMIES)
            {
                if (myFaction == Faction.PLAYER) targets.AddRange(BattleManager.GetValidEnemyFighters());
                else targets.AddRange(BattleManager.GetValidPlayerFighters());
            }

            BattleManager.AddCoroutineToQueue(AddStatusEffectToAllTargets(targets, skill.statusesToApplyToEnemies[i]));
        }
    }

    public void RemoveNegativeStatuses()
    {
        List<StatusEffect> effectsToRemove = new List<StatusEffect>();

        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            if (!effectsOnMe[i].isNegativeStatus) continue;

            effectsToRemove.Add(effectsOnMe[i]);
        }

        for (int i = 0; i < effectsToRemove.Count; i++)
        {
            RemoveStatusEffect(effectsToRemove[i]);
        }
    }

    /// <summary>
    /// Called when a the game ends. Cleans up any statuses active on them and any other class specific data
    /// </summary>
    public virtual void CleanUp()
    {
        // Remove any active Status Effects
        List<StatusEffect> activeEffects = new List<StatusEffect>(effectsOnMe);
        for (int i = 0; i < activeEffects.Count; i++)
        {
            StatusEffect status = activeEffects[i];
            if (status.isUniversalOrWeaponPassive) continue;

            RemoveStatusEffect(status);
        }
    }

    public void AddTemporaryDamageModifier(float value)
    {
        temporaryDamageModifierList.Add(value);
    }

    public List<float> GetTemporaryDamageModifiers()
    {
        return temporaryDamageModifierList;
    }

    public void AddTemporaryCritChanceModifier(float value)
    {
        temporaryCritChanceModifierList.Add(value);
    }

    public List<float> GetTemporaryCritChanceModifiers()
    {
        return temporaryCritChanceModifierList;
    }

    public void AddTemporaryMultiHitModifier(int value)
    {
        temporaryMultiHitModifier += value;
    }

    public void Attack(Fighter target, AttackData attackData, bool checkForCrit = true, bool guaranteeCrit = false, bool isMultiHit = false, bool isBasicAttack = false)
    {
        EventData attackEventData = EventDataPooler.GetEventData();
        attackEventData.attackerOrUserOfSkill = this;
        attackEventData.defenderOrTargetOfSkill = target;
        attackEventData.isAttack = true;
        attackEventData.isMultiHit = isMultiHit;

        OnBattleTrigger(BattleTrigger.CALCULATE_MULTIHIT_AMOUNT, attackEventData);
        int numberOfHits = attackData.numberOfHits + temporaryMultiHitModifier;
        numberOfHitsInLastUsedAttack = numberOfHits;

        for (int i = 0; i < numberOfHits; i++)
        {
            BattleManager.AddCoroutineToQueue(PhysicalAttackAnimation(target, isMultiHit));

            if (isBasicAttack) OnBattleTrigger(BattleTrigger.PRE_BASIC_ATTACK_USE, attackEventData);
            OnBattleTrigger(BattleTrigger.PRE_DEALING_DAMAGE, attackEventData);
            target.OnBattleTrigger(BattleTrigger.PRE_TAKING_DAMAGE, attackEventData);

            int calculatedDamage = BattleManager.CalculateFinalDamage(attackData.baseDamage, this, target);
            //Debug.Log("Target should take damage (" + calculatedDamage + ")");
            bool isCrit = RollForCriticalHit(checkForCrit, guaranteeCrit);
            target.TakeDamage(calculatedDamage, isCrit, this, false, attackEventData, isMultiHit);

            temporaryDamageModifierList.Clear();
            temporaryCritChanceModifierList.Clear();
            target.temporaryDamageModifierList.Clear();
            if (!targetsOfMostRecentAttack.Contains(target)) targetsOfMostRecentAttack.Add(target);
        }
    }

    private void UseAttackSkillOnAllTargets(Skill skill, List<Fighter> targets)
    {
        AttackData attackData = new AttackData(skill);
        AttackAllTargets(targets, attackData, isMultiHit: attackData.numberOfHits > 1);
    }

    private void UseAttackSkillOnAdjacentTargets(Skill skill, List<Fighter> targets)
    {
        AttackData attackData = new AttackData(skill.adjacentDamage, skill.numberOfHits);
        AttackAllTargets(targets, attackData);
    }

    public void AttackAllTargets(List<Fighter> targets, AttackData attackData, bool checkForCrit = true, bool guaranteeCrit = false, bool isMultiHit = false)
    {
        BattleManager.AddCoroutineToQueue(AttackAllTargetsCoroutine(targets, attackData, checkForCrit, guaranteeCrit, isMultiHit));
    }

    public IEnumerator AttackAllTargetsCoroutine(List<Fighter> targets, AttackData attackData, bool checkForCrit, bool guaranteeCrit, bool isMultiHit)
    {
        EventData attackEventData = EventDataPooler.GetEventData();
        attackEventData.attackerOrUserOfSkill = this;
        attackEventData.isAttack = true;
        attackEventData.isMultiHit = isMultiHit;

        OnBattleTrigger(BattleTrigger.CALCULATE_MULTIHIT_AMOUNT, attackEventData);
        int numberOfHits = attackData.numberOfHits + temporaryMultiHitModifier;
        numberOfHitsInLastUsedAttack = numberOfHits;

        for (int i = 0; i < numberOfHits; i++)
        {
            foreach (Fighter fighter in targets)
            {
                StartCoroutine(ThrowDaggerAtTargetAnimation(fighter));
            }

            yield return new WaitForSeconds(0.25f / BattleManager.singleton.MasterGameSpeedMultiplier);

            foreach (Fighter fighter in targets)
            {
                attackEventData.defenderOrTargetOfSkill = fighter;
                OnBattleTrigger(BattleTrigger.PRE_DEALING_DAMAGE, attackEventData);
                fighter.OnBattleTrigger(BattleTrigger.PRE_TAKING_DAMAGE, attackEventData);

                int calculatedDamage = BattleManager.CalculateFinalDamage(attackData.baseDamage, this, fighter);

                bool isCrit = RollForCriticalHit(checkForCrit, guaranteeCrit);
                if (isCrit)
                {
                    if (HasStatusEffectOfName(MagicStrings.CRITICAL_EXPERT_STATUS)) calculatedDamage = Mathf.RoundToInt(calculatedDamage * GREATER_CRIT_DAMAGE_MODIFIER);
                    else calculatedDamage = Mathf.RoundToInt(calculatedDamage * CRIT_DAMAGE_MODIFIER);
                }

                fighter.TryDecreaseArmorAndThenHealth(calculatedDamage);
                fighter.fighterUIContainer.QuickPunchToHealthbarScale();

                StartCoroutine(fighter.SpawnTextAnimation("-" + calculatedDamage.ToString(), isCriticalHit: isCrit));

                if (isCrit) OnBattleTrigger(BattleTrigger.POST_CRITICAL_HIT, attackEventData);
                temporaryDamageModifierList.Clear();
                temporaryCritChanceModifierList.Clear();
                fighter.temporaryDamageModifierList.Clear();

                if (!targetsOfMostRecentAttack.Contains(fighter)) targetsOfMostRecentAttack.Add(fighter);
            }

            yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);

            foreach (Fighter fighter in targets)
            {
                attackEventData.defenderOrTargetOfSkill = fighter;
                OnBattleTrigger(BattleTrigger.MY_INSTANCE_OF_DAMAGE_CONNECTED, attackEventData);

                if (fighter.myFaction == Faction.PLAYER) BattleManager.OnBattleTrigger(BattleTrigger.ANY_HERO_TAKES_DAMAGE, attackEventData);
                else BattleManager.OnBattleTrigger(BattleTrigger.ANY_ENEMY_TAKES_DAMAGE, attackEventData);

                fighter.OnBattleTrigger(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, attackEventData);
                fighter.OnBattleTrigger(BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE, attackEventData);

                StartCoroutine(fighter.UpdateHealthbarVisual());

                if (attackData.baseDamage < 100) StartCoroutine(fighter.fighterUIContainer.ShakeEntireContainerCoroutine(new Vector2(5f, 5f), 0.03f, 0.09f));
                else StartCoroutine(fighter.fighterUIContainer.ShakeEntireContainerCoroutine(new Vector2(15f, 15f), 0.03f, 0.25f));

                fighter.CheckForDeath();
            }

            OnBattleTrigger(BattleTrigger.POST_ATTACKING, attackEventData);

            yield return new WaitForSeconds(0.15f / BattleManager.singleton.MasterGameSpeedMultiplier);
        }
    }

    public void UseHealingSkill(Skill skill)
    {
        EventData eventData = EventDataPooler.GetEventData();
        eventData.attackerOrUserOfSkill = this;

        if (skill.targetingType == TargetingType.SELF)
        {
            eventData.defenderOrTargetOfSkill = this;

            int healthToRestore = Mathf.RoundToInt(maxHealth * skill.percentToHeal);
            RestoreHealth(healthToRestore);
            OnBattleTrigger(BattleTrigger.THIS_FIGHTER_USED_HEALING, eventData);
        }
        else if (skill.targetingType == TargetingType.SINGLE_ALLY)
        {
            eventData.defenderOrTargetOfSkill = targetedFighter;

            int healthToRestore = Mathf.RoundToInt(targetedFighter.maxHealth * skill.percentToHeal);
            targetedFighter.RestoreHealth(healthToRestore);
            OnBattleTrigger(BattleTrigger.THIS_FIGHTER_USED_HEALING, eventData);
        }
        else if (skill.targetingType == TargetingType.ALL_ALLIES)
        {
            List<Fighter> validPlayerFighters = BattleManager.GetValidPlayerFighters();
            for (int i = 0; i < validPlayerFighters.Count; i++)
            {
                Fighter fighter = validPlayerFighters[i];
                if (!fighter.IsAlive()) continue;


                eventData.defenderOrTargetOfSkill = fighter;
                int healthToRestore = Mathf.RoundToInt(fighter.maxHealth * skill.percentToHeal);
                fighter.RestoreHealth(healthToRestore, useCoroutineQueue: false);
                OnBattleTrigger(BattleTrigger.THIS_FIGHTER_USED_HEALING, eventData);
            }
        }

    }

    public void UseReviveSkill(Skill skill)
    {
        if (skill.targetingType == TargetingType.SINGLE_ALLY)
        {
            targetedFighter.ReviveAndRestoreHealth(skill.percentToHeal);
        }
    }

    public void ReviveAndRestoreHealth(float healthPercent)
    {
        BattleManager.AddCoroutineToQueue(ReviveCoroutine(healthPercent));
    }

    private IEnumerator ReviveCoroutine(float healthPercent)
    {
        int healthToRestore = Mathf.RoundToInt(maxHealth * healthPercent);
        yield return RestoreHealthCoroutine(healthToRestore);

        fighterUIContainer.OnFighterRevived();

        TurnManager.singleton.OnFighterRevived();
    }

    public void GainArmor(int amount)
    {
        if (currentArmor <= 0)
        {
            fighterUIContainer.SetArmorVisualState(true);
            if (BattleManager.GetActiveHero() == this) BattleUI.singleton.activeHeroUIContainer.SetArmorVisualState(true);
        }

        currentArmor += amount;
        fighterUIContainer.UpdateHealth(this);
        if (BattleManager.GetActiveHero() == this) BattleUI.singleton.activeHeroUIContainer.UpdateHealth(this);
    }

    /// <summary>
    /// Returns a bool for whether there's armor remaining or not
    /// </summary>
    /// <param name="amount"></param>
    /// <returns></returns>
    public void LoseArmor(int amount)
    {
        currentArmor -= amount;

        if (currentArmor <= 0)
        {
            currentArmor = 0;
            fighterUIContainer.SetArmorVisualState(false);
            if (BattleManager.GetActiveHero() == this) BattleUI.singleton.activeHeroUIContainer.SetArmorVisualState(false);
        }
    }


    protected IEnumerator DelayCoroutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime / BattleManager.singleton.MasterGameSpeedMultiplier);
    }

    public virtual void TakeDamage(int damage, bool isCriticalHit, Fighter attacker = null, bool addToPriorityQueue = false, EventData eventData = null, bool isMultiHit = false, bool overrideFastAnim = false)
    {
        if (addToPriorityQueue) BattleManager.AddCoroutineToPriorityQueue(TakeDamageCoroutine(damage, isCriticalHit, attacker, eventData, isMultiHit, overrideFastAnim));
        else BattleManager.AddCoroutineToQueue(TakeDamageCoroutine(damage, isCriticalHit, attacker, eventData, isMultiHit, overrideFastAnim));
    }

    private bool RollForCriticalHit(bool checkForCrit, bool guaranteeCrit)
    {
        if (!checkForCrit && !guaranteeCrit) return false;

        if (guaranteeCrit) return true;

        float calculatedCritChance = BASE_CRIT_CHANCE;
        OnBattleTrigger(BattleTrigger.PRE_CRIT_CHECK); // For any conditional logic that modifies Critical Hit Chance
        List<float> tempCritChanceModifiers = GetTemporaryCritChanceModifiers();
        for (int i = 0; i < tempCritChanceModifiers.Count; i++)
        {
            calculatedCritChance += tempCritChanceModifiers[i];
        }
        if (calculatedCritChance > MAX_CRIT_CHANCE) calculatedCritChance = MAX_CRIT_CHANCE; // 75% is the MAX crit chance from a non-guaranteed crit
        //Debug.Log("Calculated Crit Chance: " + calculatedCritChance);

        return Random.Range(0f, 1f) < calculatedCritChance;
    }

    private IEnumerator TakeDamageCoroutine(int damage, bool isCriticalHit, Fighter attacker, EventData eventData, bool isMultiHit, bool overrideFastAnim)
    {
        float animSpeedModifier = !isMultiHit ? 1f : 0.5f;
        if (overrideFastAnim) animSpeedModifier = 0.5f;

        if (isCriticalHit)
        {
            if (attacker != null && attacker.HasStatusEffectOfName(MagicStrings.CRITICAL_EXPERT_STATUS)) damage = Mathf.RoundToInt(damage * GREATER_CRIT_DAMAGE_MODIFIER);
            else damage = Mathf.RoundToInt(damage * CRIT_DAMAGE_MODIFIER);
        }

        TryDecreaseArmorAndThenHealth(damage);
        fighterUIContainer.QuickPunchToHealthbarScale();

        yield return SpawnTextAnimation("-" + damage.ToString(), isCriticalHit: isCriticalHit);
        yield return new WaitForSeconds(0.1f * animSpeedModifier / BattleManager.singleton.MasterGameSpeedMultiplier);

        if (eventData != null && eventData.isAttack) OnBattleTrigger(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, eventData);

        if (myFaction == Faction.PLAYER)
        {
            BattleManager.OnBattleTrigger(BattleTrigger.ANY_HERO_TAKES_DAMAGE);
            OnBattleTrigger(BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE);
        }
        else
        {
            BattleManager.OnBattleTrigger(BattleTrigger.ANY_ENEMY_TAKES_DAMAGE);
            OnBattleTrigger(BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE);
        }

        yield return UpdateHealthbarVisual();
        yield return new WaitForSeconds(0.15f * animSpeedModifier / BattleManager.singleton.MasterGameSpeedMultiplier);

        // Maybe only use this for reaally big damage
        // Play Taking Damage visual (Shake the FighterUIContainer a bit)
        if (damage < 100) yield return fighterUIContainer.ShakeEntireContainerCoroutine(new Vector2(5f, 5f), 0.03f, 0.09f);
        else yield return fighterUIContainer.ShakeEntireContainerCoroutine(new Vector2(15f, 15f), 0.03f, 0.25f);

        if (attacker != null)
        {
            attacker.OnBattleTrigger(BattleTrigger.MY_INSTANCE_OF_DAMAGE_CONNECTED, eventData);
            attacker.OnBattleTrigger(BattleTrigger.POST_ATTACKING, eventData);
            if (attacker.lastUsedSkillRef == MagicStrings.BASIC_ATTACK_SKILL)
            {
                int apGain = !attacker.HasStatusEffectOfName(MagicStrings.AP_ON_BASIC_ATTACK_STATUS) ? 1 : 2;
                BattleManager.AddCoroutineToQueue(attacker.GainAP(apGain));
                attacker.OnBattleTrigger(BattleTrigger.POST_BASIC_ATTACK_USE, eventData);

            }
            if (isCriticalHit) attacker.OnBattleTrigger(BattleTrigger.POST_CRITICAL_HIT, eventData);
        }

        CheckForDeath();
    }

    private void TryDecreaseArmorAndThenHealth(int damage)
    {
        // Decrease Armor first. And then with any remaining damage, decrease health
        int damageRemainingAfterArmor = damage - currentArmor;
        LoseArmor(damage);
        if (damageRemainingAfterArmor <= 0) return;

        currentHealth -= damageRemainingAfterArmor;
        if (currentHealth < 0) currentHealth = 0;
    }

    private void CheckForDeath()
    {
        if (currentHealth <= 0)
        {
            // Check for status_second_chance and if its been used once already during this battle
            if (HasStatusEffectOfName(MagicStrings.SECOND_CHANCE_STATUS) && GetLocalBattleInt(MagicStrings.SECOND_CHANCE_USED) != 1)
            {
                currentHealth = 1;
                StartCoroutine(UpdateHealthbarVisual());
                StartCoroutine(SpawnTextAnimation(StringManager.GetString(MagicStrings.SECOND_CHANCE_STATUS + "_name"), isDamage: false));
                SetLocalBattleInt(MagicStrings.SECOND_CHANCE_USED, 1);
                return;
            }

            OnDeath();
        }
    }

    private void OnDeath()
    {
        // Remove any active Status Effects
        List<StatusEffect> activeEffects = new List<StatusEffect>(effectsOnMe);
        for (int i = 0; i < activeEffects.Count; i++)
        {
            StatusEffect status = activeEffects[i];
            if (status.isUniversalOrWeaponPassive) continue;

            RemoveStatusEffect(status);
        }

        // Visually show that this fighter is dead
        fighterUIContainer.OnFighterDied();
        // Remove me from the turn order
        TurnManager.singleton.RemoveFighterFromTurnOrder(this);

        // Check if all allies or enemies are dead
        // If so, display "You Win" or "You Lose" text
        // Lockout inputs
        // Fade out to the main menu
        if (myFaction == Faction.PLAYER && BattleManager.GetValidPlayerFighters().Count == 0)
        {
            BattleManager.GameOver(GameOverType.DEFEAT);
            return;
        }
        else if (BattleManager.GetValidEnemyFighters().Count == 0)
        {
            BattleManager.GameOver(GameOverType.VICTORY);
            return;
        }

        if (this == TurnManager.singleton.turnOrderList[0]) TurnManager.ProgressToNextTurn();
    }

    public IEnumerator SacrificeHealthCoroutine(int healthToSacrifice)
    {
        currentHealth -= healthToSacrifice;
        // It is impossible to kill yourself from sacrificing health
        if (currentHealth < 1) currentHealth = 1;

        fighterUIContainer.QuickPunchToHealthbarScale();

        yield return SpawnTextAnimation("-" + healthToSacrifice.ToString());
        yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);

        yield return UpdateHealthbarVisual();
        yield return new WaitForSeconds(0.15f / BattleManager.singleton.MasterGameSpeedMultiplier);

        OnBattleTrigger(BattleTrigger.THIS_FIGHTER_SACRIFICED_HEALTH);
        OnBattleTrigger(BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE);
    }

    public virtual void RestoreHealth(int healthToRestore, bool useCoroutineQueue = true)
    {
        if (useCoroutineQueue) BattleManager.AddCoroutineToQueue(RestoreHealthCoroutine(healthToRestore));
        else StartCoroutine(RestoreHealthCoroutine(healthToRestore));
    }

    private IEnumerator RestoreHealthCoroutine(int healthToRestore)
    {
        currentHealth += healthToRestore;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        yield return SpawnTextAnimation("+" + healthToRestore.ToString(), isDamage: false);
        yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);

        yield return UpdateHealthbarVisual();
        yield return new WaitForSeconds(0.15f / BattleManager.singleton.MasterGameSpeedMultiplier);
    }


    public IEnumerator SpawnTextAnimation(string textString, bool isDamage = true, bool isCriticalHit = false)
    {
        yield return new WaitForEndOfFrame();

        // Text Animation
        GameObject damageTextObj = PrefabManager.SpawnPrefab("Damage Text", fighterUIContainer.fighterPortrait.rectTransform.position + new Vector3(50f, 0), Vector2.zero, fighterUIContainer.transform);
        DamageTextHandler damageTextHandler = damageTextObj.GetComponent<DamageTextHandler>();
        damageTextHandler.SetupDamageText(textString, isDamage, isCriticalHit);

        if (BattleManager.GetActiveHero() == this)
        {
            GameObject secondaryDamageTextObj = PrefabManager.SpawnPrefab("Damage Text", BattleUI.singleton.activeHeroUIContainer.fighterPortrait.rectTransform.position + new Vector3(50f, 0), Vector2.zero, BattleUI.singleton.activeHeroUIContainer.transform);
            DamageTextHandler secondaryDamageTextHandler = secondaryDamageTextObj.GetComponent<DamageTextHandler>();
            secondaryDamageTextHandler.SetupDamageText(textString, isDamage, isCriticalHit);
        }
    }

    public float GetHealthAsPercentage()
    {
        return currentHealth / (float)maxHealth;
    }

    public string GetHealthbarString()
    {
        return currentHealth + "/" + maxHealth;
    }

    public bool IsAlive()
    {
        return currentHealth > 0;
    }

    public IEnumerator UpdateHealthbarVisual()
    {
        yield return new WaitForEndOfFrame();

        fighterUIContainer.UpdateHealth(this);
        if (BattleManager.GetActiveHero() == this) BattleUI.singleton.UpdateActiveHeroHealth(this);
    }

    public void AddNewStatusEffectInstantly(string statusRefName, int numStacks = 1)
    {        
        StatusEffect existingEffect = GetActiveEffectByName(statusRefName);
        if (existingEffect != null) return;

        StatusEffect newStatus = StatusEffectTemplates.GetStatusEffectFromTemplate(statusRefName);
        effectsOnMe.Add(newStatus);
        newStatus.myFighter = this;
        newStatus.AddStacksOfStatusEffect(numStacks);

        if (!newStatus.isHiddenStatus)
        {
            StartCoroutine(fighterUIContainer.AddStatusEffect(newStatus));
            if (BattleManager.GetActiveHero() == this) StartCoroutine(BattleUI.singleton.activeHeroUIContainer.AddStatusEffect(newStatus));
        }
    }

    public IEnumerator AddStatusEffectToAllTargets(List<Fighter> targets, string statusRefName, int numStacks = 1)
    {
        EventData eventData = EventDataPooler.GetEventData();
        eventData.attackerOrUserOfSkill = this;

        bool anyNewStatuses = false;
        foreach (Fighter targetFighter in targets)
        {
            if (!targetFighter.IsAlive()) continue;
            eventData.defenderOrTargetOfSkill = targetFighter;
            
            StatusEffect existingEffect = targetFighter.GetActiveEffectByName(statusRefName);
            if (existingEffect != null)
            {
                existingEffect.AddStacksOfStatusEffect(numStacks);

                if (!existingEffect.isHiddenStatus)
                {
                    StartCoroutine(targetFighter.fighterUIContainer.UpdateStatusEffectStackCount(existingEffect));
                    if (BattleManager.GetActiveHero() == targetFighter) StartCoroutine(BattleUI.singleton.activeHeroUIContainer.UpdateStatusEffectStackCount(existingEffect));
                }

                eventData.effectApplied = existingEffect;
                if (myFaction != targetFighter.myFaction) OnBattleTrigger(BattleTrigger.STATUS_EFFECT_ADDED_TO_ENEMY, eventData);
                existingEffect.OnBattleTrigger(BattleTrigger.MY_STATUS_EFFECT_STACKS_INCREASED, eventData);
            }
            else
            {
                StatusEffect newStatus = StatusEffectTemplates.GetStatusEffectFromTemplate(statusRefName);
                if (newStatus == null) continue;
                anyNewStatuses = true;
                targetFighter.effectsOnMe.Add(newStatus);
                newStatus.myFighter = targetFighter;
                newStatus.AddStacksOfStatusEffect(numStacks);

                if (!newStatus.isHiddenStatus)
                {
                    StartCoroutine(targetFighter.fighterUIContainer.AddStatusEffect(newStatus));
                    if (BattleManager.GetActiveHero() == targetFighter) StartCoroutine(BattleUI.singleton.activeHeroUIContainer.AddStatusEffect(newStatus));
                }

                eventData.effectApplied = newStatus;
                if (myFaction != targetFighter.myFaction) OnBattleTrigger(BattleTrigger.STATUS_EFFECT_ADDED_TO_ENEMY, eventData);
                targetFighter.OnBattleTrigger(BattleTrigger.STATUS_EFFECT_ADDED_TO_ME, eventData);
                newStatus.OnBattleTrigger(BattleTrigger.MY_STATUS_EFFECT_STACKS_INCREASED, eventData);
            }
        }

        float timeToWait = anyNewStatuses ? 0.25f : 0.1f;
        yield return new WaitForSeconds(timeToWait / BattleManager.singleton.MasterGameSpeedMultiplier);
    }

    public void RemoveStatusEffect(StatusEffect status, bool addToPriorityQueue = false)
    {
        effectsOnMe.Remove(status);

        if (status.isHiddenStatus) return;

        if (addToPriorityQueue)
        {
            BattleManager.AddCoroutineToPriorityQueue(fighterUIContainer.RemoveStatusEffect(status.refName));
            if (BattleManager.GetActiveHero() == this) StartCoroutine(BattleUI.singleton.activeHeroUIContainer.RemoveStatusEffect(status.refName));
        }
        else
        {
            BattleManager.AddCoroutineToQueue(fighterUIContainer.RemoveStatusEffect(status.refName));
            if (BattleManager.GetActiveHero() == this) StartCoroutine(BattleUI.singleton.activeHeroUIContainer.RemoveStatusEffect(status.refName));
        }
    }


    public bool HasStatusEffectOfName(string refName)
    {
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            StatusEffect se = effectsOnMe[i];
            if (se.refName == refName) return true;
        }

        return false;
    }

    public bool HasAnyNegativeStatuses()
    {
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            StatusEffect se = effectsOnMe[i];
            if (se.isNegativeStatus) return true;
        }

        return false;
    }

    public StatusEffect GetActiveEffectByName(string refName)
    {
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            StatusEffect se = effectsOnMe[i];
            if (se.refName == refName) return se;
        }

        return null;
    }

    public void TryRemoveStatusEffectByName(string refName)
    {
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            StatusEffect se = effectsOnMe[i];
            if (se.refName == refName)
            {
                RemoveStatusEffect(se);
                return;
            }
        }
    }

    /// <summary>
    /// Iterates over our status effects and call OnBattleTrigger() on each one
    /// </summary>
    /// <param name="trigger"></param>
    public void OnBattleTrigger(BattleTrigger trigger, EventData eventData = null)
    {
        for (int i = 0; i < effectsOnMe.Count; i++)
        {
            effectsOnMe[i].OnBattleTrigger(trigger, eventData);
        }
    }

    public List<Fighter> GetTargetsOfRecentAttack()
    {
        return targetsOfMostRecentAttack;
    }

    #region Attack Animations

    public IEnumerator PhysicalAttackAnimation(Fighter target, bool isMultiHit = false)
    {

        float animSpeedModifier = !isMultiHit? 1f: 0.65f;

        float windUpXOffset = myFaction == Faction.PLAYER ? -50f : 50f;
        float windUpYOffset = 0f;
        if (fighterUIContainer.fighterIndex > target.fighterUIContainer.fighterIndex) windUpYOffset = -50f;
        if (fighterUIContainer.fighterIndex < target.fighterUIContainer.fighterIndex) windUpYOffset = 50f;

        Vector3 windUpPos = fighterUIContainer.portraitPos + new Vector3(windUpXOffset, windUpYOffset, 0);
        yield return UIAnimations.Move(fighterUIContainer.fighterPortraitElements, windUpPos, 0.2f * animSpeedModifier);

        float overshootOffset = myFaction == Faction.PLAYER ? -50f : 50f;
        Vector3 overshootPos = target.fighterUIContainer.fighterPortraitElements.position + new Vector3(overshootOffset, 0, 0);
        yield return UIAnimations.Move(fighterUIContainer.fighterPortraitElements, overshootPos, 0.15f * animSpeedModifier);

        BattleManager.singleton.camScript.TryScreenShake();

        yield return UIAnimations.MoveLocal(fighterUIContainer.fighterPortraitElements, fighterUIContainer.localPortraitPos, 0.25f);
    }

    public IEnumerator ThrowDaggerAtTargetAnimation(Fighter target)
    {
        GameObject daggerOBJ = PrefabManager.SpawnPrefab("Throwing Dagger", fighterUIContainer.fighterPortrait.rectTransform.position + new Vector3(50f, 0), Vector2.zero, BattleUI.singleton.parentObj.transform);
        Image image = daggerOBJ.GetComponent<Image>();

        // Has to be the top child so it renders behind the fighters
        image.rectTransform.SetAsFirstSibling();

        // Needs to be rotated to face the target
        RectTransform userRT = fighterUIContainer.fighterPortrait.rectTransform;
        float angle = -Vector3.Angle(userRT.up, target.fighterUIContainer.fighterPortrait.rectTransform.position - userRT.position);
        image.rectTransform.localEulerAngles = new Vector3(0, 0, angle);

        Vector3 targetPos = target.fighterUIContainer.fighterPortrait.transform.position + new Vector3(-50f, 0, 0);
        StartCoroutine(UIAnimations.Move(image.rectTransform, targetPos, 0.15f));

        yield return new WaitForSeconds(0.15f);
        StartCoroutine(UIAnimations.FadeImageAlphaOverTimeCoroutine(image, 0, 0.15f));
        PrefabManager.WaitThenReturnPrefabToPool("Throwing Dagger", daggerOBJ, 1.5f);
    }

    #endregion

    #region Local Battle Dictionary

    public void SetLocalBattleString(string refName, string value)
    {
        if (dictLocalBattleStrings.ContainsKey(refName)) dictLocalBattleStrings[refName] = value;
        else dictLocalBattleStrings.Add(refName, value);
    }

    public string GetLocalBattleString(string refName)
    {
        // If int exists return it, otherwise return 0
        if (!dictLocalBattleStrings.TryGetValue(refName, out string value))
        {
            dictLocalBattleStrings.Add(refName, "");
        }

        return value;
    }

    public void SetLocalBattleInt(string refName, int value)
    {
        if (dictLocalBattleInts.ContainsKey(refName)) dictLocalBattleInts[refName] = value;
        else dictLocalBattleInts.Add(refName, value);
    }

    public int IncrementLocalBattleInt(string refName)
    {
        // If it exists increment it and return the new value, otherwise create a new dictionary entry with a value of 1 and return that value
        if (dictLocalBattleInts.ContainsKey(refName)) dictLocalBattleInts[refName]++;
        else dictLocalBattleInts.Add(refName, 1);

        return dictLocalBattleInts[refName];
    }

    public int GetLocalBattleInt(string refName)
    {
        // If int exists return it, otherwise return -1
        if (!dictLocalBattleInts.TryGetValue(refName, out int value))
        {
            value = -1;
            Debug.Log("Battle Int '" + refName + "' did not exist, setting its value to " + value);
            dictLocalBattleInts.Add(refName, value);
        }

        return value;
    }

    public void SetLocalBattleFloat(string refName, float value)
    {
        if (dictLocalBattleFloats.ContainsKey(refName)) dictLocalBattleFloats[refName] = value;
        else dictLocalBattleFloats.Add(refName, value);
    }

    public float IncreaseLocalBattleFloatByAmount(string refName, float amount)
    {
        if (!dictLocalBattleFloats.TryGetValue(refName, out float value))
        {
            value = 1f + amount;
            dictLocalBattleFloats.Add(refName, value);

        }

        dictLocalBattleFloats[refName] = value + amount;
        return dictLocalBattleFloats[refName];
    }

    public float GetLocalBattleFloat(string refName)
    {
        // If float exists return it, otherwise return 0
        if (!dictLocalBattleFloats.TryGetValue(refName, out float value))
        {
            value = 0;
            Debug.Log("Battle Float '" + refName + "' did not exist, setting its value to " + value);
            dictLocalBattleFloats.Add(refName, value);
        }

        return value;
    }

    #endregion
}