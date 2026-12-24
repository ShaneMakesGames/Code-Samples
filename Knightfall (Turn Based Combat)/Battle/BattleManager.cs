using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleTrigger
{
    MY_TURN_STARTED, // This Fighter's turn has started (Runs only on that specific fighter)
    MY_TURN_ENDED, // This Fighter's turn has ended (Runs only on that specific fighter)
    MY_INSTANCE_OF_DAMAGE_CONNECTED, // This Fighter's attack or damage skill connected (Runs only on that specific fighter)
    THIS_FIGHTER_WAS_ATTACKED, // This figher was attacked (Runs only on that specific hero)
    ANY_HERO_TAKES_DAMAGE, // Any hero fighter takes damage (Runs on all hero fighters)
    THIS_FIGHTER_TAKES_DAMAGE, // This figher took any form of damage
    ANY_ENEMY_TAKES_DAMAGE, // Any enemy fighter takes damage (Runs on all enemy fighters)
    STATUS_EFFECT_ADDED_TO_ME,
    MY_STATUS_EFFECT_STACKS_INCREASED,
    STATUS_EFFECT_ADDED_TO_ENEMY,
    POST_BASIC_ATTACK_USE,
    BATTLE_STARTED,
    PRE_BASIC_ATTACK_USE,
    PRE_DEALING_DAMAGE,
    PRE_TAKING_DAMAGE,
    BASIC_GUARD_USED,
    THIS_FIGHTER_USED_HEALING, // This Fighter used a Healing Skill or Item (Runs only on that specific fighter)
    THIS_FIGHTER_WAS_HEALED, // This Fighter was healed (Runs only on that specific fighter)
    THIS_FIGHTER_SACRIFICED_HEALTH,
    PRE_CRIT_CHECK,
    POST_CRITICAL_HIT,
    POST_ATTACKING,
    CALCULATE_MULTIHIT_AMOUNT,
    COUNT
}

public enum GameOverType
{
    VICTORY,
    DEFEAT,
    RESET
}

/// <summary>
/// A manager script that handles the logic that occurs during combat. Also contains some useful helper functions that can be used in other classes
/// </summary>
public class BattleManager : MonoBehaviour
{
    public static bool isBattleActive;

    private Fighter HeroFighter;
    public List<Fighter> PlayerFightersList;
    public List<Fighter> EnemyFightersList;
    public List<Fighter> AllFightersList;

    public List<FighterUIContainer> PlayerFighterContainersList = new List<FighterUIContainer>();

    private static int fighterUniqueIDCount;

    public List<Item> AllItems = new List<Item>();

    public Skill universalAttackSkill;
    public Skill universalGuardSkill;

    private Queue<IEnumerator> PriorityVisualCoroutineQueue;
    private Queue<IEnumerator> VisualCoroutineQueue;
    private bool anyCoroutinesRunning;
    private bool currentCoroutineRunning;
    public bool actionHasBeenLocked; // If your action for this turn has been selected and confirmed, then you are locked out of doing anything else

    public float MasterGameSpeedMultiplier = 1f;

    private static Dictionary<string, int> dictGlobalBattleInts;

    public CameraScript camScript;

    [Header("Debug Flags")]
    public bool debugCoroutineQueue;
    public bool debugStringManager;
    public bool debugDamageCalculation;

    #region Singleton

    public static BattleManager singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
        else Destroy(this.gameObject);

        InitializeManagerScripts();
        PriorityVisualCoroutineQueue = new Queue<IEnumerator>();
        VisualCoroutineQueue = new Queue<IEnumerator>();
        dictGlobalBattleInts = new Dictionary<string, int>();
    }

    #endregion

    private void InitializeManagerScripts()
    {
        CustomFunctions.Initialize();
        SpriteManager.Initialize();
        StringManager.Initialize();
        StatusEffectTemplates.Initialize();
    }

    public static int CreateUniqueFighterID()
    {
        fighterUniqueIDCount++;
        return fighterUniqueIDCount;
    }

    public static void SetPlayerFighter(Fighter fighter, int index)
    {
        if (index < 0 || index > singleton.PlayerFightersList.Count - 1) return;

        singleton.PlayerFightersList[index] = fighter;
        singleton.AllFightersList[index] = fighter;
        TurnManager.singleton.defaultTurnOrderList[index] = fighter;
        fighter.fighterUIContainer = singleton.PlayerFighterContainersList[index];
    }

    public static void StartTheGame()
    {
        isBattleActive = true;

        dictGlobalBattleInts.Clear();

        BattleUI.singleton.parentObj.SetActive(true);
        for (int i = 0; i < singleton.AllFightersList.Count; i++)
        {
            singleton.AllFightersList[i].Initialize();
        }
        // Only trigger BATTLE_STARTED after all fighters have been initialized
        for (int i = 0; i < singleton.AllFightersList.Count; i++)
        {
            singleton.AllFightersList[i].OnBattleTrigger(BattleTrigger.BATTLE_STARTED);
        }
        TurnManager.singleton.SetupInitialTurnOrder();
    }

    public static void GameOver(GameOverType got)
    {
        if (!isBattleActive) return;

        isBattleActive = false;

        for (int i = 0; i < singleton.AllFightersList.Count; i++)
        {
            singleton.AllFightersList[i].CleanUp();
        }

        singleton.StartCoroutine(singleton.GameOverCoroutine(got));
    }

    private IEnumerator GameOverCoroutine(GameOverType got)
    {
        BattleManager.OnCancel();
        BattleUI.singleton.CleanUp(got);
        while (AnyQueuedCoroutinesRunning())
        {
            yield return null;
        }
        yield return new WaitForSeconds(0.1f);

        FadeManager.singleton.InitiateFade(true);
        yield return new WaitForSeconds(FadeManager.FADE_TIME + 0.05f);

        BattleUI.singleton.parentObj.SetActive(false);
        MainMenuManager.OpenTitleScreen();

        FadeManager.singleton.InitiateFade(false);
    }

    public static void OnBattleTrigger(BattleTrigger trigger, EventData eventData = null)
    {
        for (int i = 0; i < singleton.AllFightersList.Count; i++)
        {
            singleton.AllFightersList[i].OnBattleTrigger(trigger, eventData);
        }
    }

    public static void SetActiveHero(Fighter fighter)
    {
        singleton.HeroFighter = fighter;
    }

    public static Fighter GetActiveHero()
    {
        return singleton.HeroFighter;
    }

    public static void OnTurnStarted(Fighter fighter)
    {
        singleton.actionHasBeenLocked = false;
        fighter.OnTurnStarted();
    }

    public static void OnConfirm()
    {
        if (TurnManager.GetActiveFighter().myFaction == Faction.ENEMY) return;
        if (singleton.actionHasBeenLocked) return;
        if (AnyQueuedCoroutinesRunning()) return;

        if (BattleUI.isSelectingBaseActions && !BattleUI.targetingModeActive)
        {
            TryUseBaseAction(BattleUI.GetSelectedBaseAction());
            return;
        }

        Skill skill = BattleUI.GetSelectedSkill();
        Item item = BattleUI.GetSelectedItem();
        if (!BattleUI.targetingModeActive)
        {
            if (BattleUI.isSelectingItems) TryEnterTargetingModeForItem(item);
            else TryEnterTargetingModeForSkill(skill);
        }
        else
        {
            Fighter hero = GetActiveHero();
            if (BattleUI.isSelectingItems)
            {
                if (!item.CanUseItemOnTarget(BattleUI.targetedFighter))
                {
                    Debug.Log("Cannot Use Item " + item.myItemType + " on Fighter " + BattleUI.targetedFighter.displayName);
                    return;
                }

                item.UseItem(BattleUI.targetedFighter);
                DisableAllTargetingArrows();
                singleton.actionHasBeenLocked = true;
            }
            else
            {
                if (!hero.CanUseSkillOnTarget(skill))
                {
                    Debug.Log("Cannot Use Skill " + skill.refName);
                    return;
                }

                UseSkill(hero, skill);
            }

            BattleUI.DisableActionNameDisplay();
            BattleUI.SetInputIconDisplayState(false);
            BattleUI.SetTargetingFalse();
            TurnManager.ProgressToNextTurn();
        }
    }

    public static void UseSkill(Fighter fighter, Skill skill)
    {
        singleton.actionHasBeenLocked = true;

        if (fighter.myFaction == Faction.PLAYER && BattleUI.singleton.keywordTooltip.isDisplayingTooltip) BattleUI.singleton.keywordTooltip.DisableTooltip();

        fighter.UseSkill(skill);

        if (skill.refName == MagicStrings.BASIC_GUARD_SKILL)
        {
            AddCoroutineToQueue(fighter.GainAP(1));
            fighter.OnBattleTrigger(BattleTrigger.BASIC_GUARD_USED);            
        }
    }

    public static void TryUseBaseAction(BaseActionTypes actionType)
    {
        switch (actionType)
        {
            case BaseActionTypes.ATTACK:
                BattleUI.targetingForUniversalAction = true;
                BattleUI.selectedActionButton.SetOutlineToTargetingMode();
                BattleUI.SetInputIconDisplayState(true);
                TryEnterTargetingModeForSkill(singleton.universalAttackSkill);
                break;
            case BaseActionTypes.GUARD:
                BattleUI.targetingForUniversalAction = true;
                BattleUI.selectedActionButton.SetOutlineToTargetingMode();
                BattleUI.SetInputIconDisplayState(true);
                TryEnterTargetingModeForSkill(singleton.universalGuardSkill);
                break;
            case BaseActionTypes.SKILLS:
                BattleUI.OnConfirmBaseActionSkillButton();
                break;
            case BaseActionTypes.ITEMS:
                BattleUI.OnConfirmBaseActionItemButton();
                break;
        }
    }

    public static void TryEnterTargetingModeForSkill(Skill skill)
    {
        if (!GetActiveHero().CanActivateSkill(skill))
        {
            Debug.Log("Cannot Use Skill " + skill.refName);
            return;
        }

        BattleUI.EnterTargetingModeForSkill(skill);

    }

    public static void TryEnterTargetingModeForItem(Item item)
    {
        if (item.chargesRemaining <= 0)
        {
            Debug.Log("Cannot Use Item " + item.myItemType);
            return;
        }

        bool anyValidTargetsForItem = false;
        for (int i = 0; i < singleton.PlayerFightersList.Count; i++)
        {
            if (item.CanUseItemOnTarget(singleton.PlayerFightersList[i]))
            {
                anyValidTargetsForItem = true;
                break;
            }
        }

        if (!anyValidTargetsForItem) return;

        BattleUI.EnterTargetingModeForItem(item);
    }

    public static void OnCancel()
    {
        BattleUI.OnCancel();
        BattleUI.selectedActionButton.SetOutlineColorToHoverState();
        DisableAllTargetingArrows();
        BattleUI.DisableActionNameDisplay();
        BattleUI.SetInputIconDisplayState(false);
    }

    public static void DisableAllTargetingArrows()
    {
        for (int i = 0; i < singleton.AllFightersList.Count; i++)
        {
            singleton.AllFightersList[i].DisableTargetingArrowVisual();
            singleton.AllFightersList[i].DisableMiniTargetingArrowVisual();
        }
    }

    /// <summary>
    /// Calculates the actual damage amount by checking damage modifiers on the attacker and defender
    /// </summary>
    /// <param name="baseDamage"></param>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <returns></returns>
    public static int CalculateFinalDamage(int baseDamage, Fighter attacker, Fighter defender)
    {
        float totalDamageIncrease = 0;
        float totalDamageDecrease = 0;

        for (int i = 0; i < attacker.effectsOnMe.Count; i++)
        {
            StatusEffect se = attacker.effectsOnMe[i];
            if (!se.hasDamageModifiers) continue;
            if (se.selfOutgoingDamageModifier == 1) continue;

            float damageIncrease = ((baseDamage * se.selfOutgoingDamageModifier) - baseDamage) * se.numStacks;
            if (singleton.debugDamageCalculation) Debug.Log("Damage Increase: " + damageIncrease);
            totalDamageIncrease += damageIncrease;
        }

        List<float> tempDamageModifiers = attacker.GetTemporaryDamageModifiers();
        for (int i = 0; i < tempDamageModifiers.Count; i++)
        {
            totalDamageIncrease += (baseDamage * tempDamageModifiers[i]) - baseDamage;
        }

        for (int i = 0; i < defender.effectsOnMe.Count; i++)
        {
            StatusEffect se = defender.effectsOnMe[i];
            if (!se.hasDamageModifiers) continue;
            if (se.selfIncomingDamageModifier == 1) continue;

            float damageDecrease = ((baseDamage * se.selfIncomingDamageModifier) - baseDamage) * se.numStacks;
            if (singleton.debugDamageCalculation) Debug.Log("Damage Decrease: " + damageDecrease);
            totalDamageDecrease += damageDecrease;
        }

        tempDamageModifiers = defender.GetTemporaryDamageModifiers();
        for (int i = 0; i < tempDamageModifiers.Count; i++)
        {
            totalDamageDecrease += (baseDamage * tempDamageModifiers[i]) - baseDamage;
        }

        int finalDamage = Mathf.RoundToInt(baseDamage + totalDamageIncrease + totalDamageDecrease);
        if (singleton.debugDamageCalculation) Debug.Log("(Base Damage) " + baseDamage + " (Damage Increase) " + totalDamageIncrease + " (Damage Decrease) " + totalDamageDecrease + " (Final Damage) " + finalDamage);

        return finalDamage;
    }

    public static List<Fighter> GetValidPlayerFighters()
    {
        List<Fighter> validFighters = new List<Fighter>();
        for (int i = 0; i < singleton.PlayerFightersList.Count; i++)
        {
            Fighter fighter = singleton.PlayerFightersList[i];
            if (fighter.IsAlive()) validFighters.Add(fighter);
        }

        return validFighters;
    }

    public static Fighter GetRandomValidPlayerFighter()
    {
        List<Fighter> validFighters = new List<Fighter>();
        for (int i = 0; i < singleton.PlayerFightersList.Count; i++)
        {
            Fighter fighter = singleton.PlayerFightersList[i];
            if (fighter.IsAlive()) validFighters.Add(fighter);
        }

        return validFighters[Random.Range(0, validFighters.Count)];
    }

    public static List<Fighter> GetValidEnemyFighters()
    {
        List<Fighter> validFighters = new List<Fighter>();
        for (int i = 0; i < singleton.EnemyFightersList.Count; i++)
        {
            Fighter fighter = singleton.EnemyFightersList[i];
            if (fighter.IsAlive()) validFighters.Add(fighter);
        }

        return validFighters;
    }

    public static Fighter GetRandomValidEnemyFighter()
    {
        List<Fighter> validFighters = new List<Fighter>();
        for (int i = 0; i < singleton.EnemyFightersList.Count; i++)
        {
            Fighter fighter = singleton.EnemyFightersList[i];
            if (fighter.IsAlive()) validFighters.Add(fighter);
        }

        if (validFighters.Count == 0) return null;
        return validFighters[Random.Range(0, validFighters.Count)];
    }

    /// <summary>
    /// Used whenever a visual needs to play outside of regular Skill usage (Ex. Passive Effects triggering) 
    /// </summary>
    /// <param name="coroutine"></param>
    public static void AddCoroutineToPriorityQueue(IEnumerator coroutine)
    {
        if (singleton.debugCoroutineQueue) Debug.Log("Added Coroutine to Priority Queue: " + coroutine.ToString());
        singleton.PriorityVisualCoroutineQueue.Enqueue(coroutine);
    }

    public static void AddCoroutineToQueue(IEnumerator coroutine)
    {
        if (singleton.debugCoroutineQueue) Debug.Log("Added Coroutine to Queue: " + coroutine.ToString());
        singleton.VisualCoroutineQueue.Enqueue(coroutine);
    }

    private void Update()
    {
        ProcessCoroutines();
    }

    public static bool AnyQueuedCoroutinesRunning()
    {
        return singleton.anyCoroutinesRunning;
    }

    public void ProcessCoroutines()
    {
        if (currentCoroutineRunning) return;
        if (PauseMenu.isPaused) return;

        if (PriorityVisualCoroutineQueue.Count > 0 || VisualCoroutineQueue.Count > 0)
        {
            StartCoroutine(HandleQueuedCoroutine());
            return;
        }

        anyCoroutinesRunning = false;
    }

    private IEnumerator HandleQueuedCoroutine()
    {
        anyCoroutinesRunning = true;
        currentCoroutineRunning = true;

        if (PriorityVisualCoroutineQueue.Count > 0)
        {
            IEnumerator coroutine = PriorityVisualCoroutineQueue.Dequeue();
            yield return coroutine;
        }
        else
        {
            IEnumerator coroutine = VisualCoroutineQueue.Dequeue();
            yield return coroutine;
        }

        currentCoroutineRunning = false;
    }

    public void SetGlobalBattleInt(string refName, int value)
    {
        if (dictGlobalBattleInts.ContainsKey(refName)) dictGlobalBattleInts[refName] = value;
        else dictGlobalBattleInts.Add(refName, value);
    }

    public int IncrementGlobalBattleInt(string refName)
    {
        // If it exists increment it and return the new value, otherwise create a new dictionary entry with a value of 1 and return that value
        if (dictGlobalBattleInts.ContainsKey(refName)) dictGlobalBattleInts[refName]++;
        else dictGlobalBattleInts.Add(refName, 1);

        return dictGlobalBattleInts[refName];
    }

    public int GetGlobalBattleInt(string refName)
    {
        // If int exists return it, otherwise return 0
        if (!dictGlobalBattleInts.TryGetValue(refName, out int value)) dictGlobalBattleInts.Add(refName, value);

        return value;
    }
}