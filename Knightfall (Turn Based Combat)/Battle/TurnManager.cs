using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    private int turnOrderIndex;
    public List<Fighter> defaultTurnOrderList = new List<Fighter>();

    public List<Fighter> turnOrderList = new List<Fighter>();
    public const int MAX_TURNS_DISPLAYABLE_AT_ONCE = 6;

    public List<TurnOrderContainer> TurnOrderContainerList = new List<TurnOrderContainer>();

    private static int currentTurnNumber;

    #region Singleton

    public static TurnManager singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
        else Destroy(this.gameObject);

    }

    #endregion

    public void SetupInitialTurnOrder()
    {
        BattleManager.SetActiveHero(BattleManager.singleton.PlayerFightersList[0]);
        isProgressToNextTurnActive = false;
        turnOrderList.Clear();

        turnOrderIndex = 0;
        for (int i = 0; i < MAX_TURNS_DISPLAYABLE_AT_ONCE; i++)
        {
            turnOrderList.Add(defaultTurnOrderList[turnOrderIndex]);
            TurnOrderContainerList[i].UpdateFromFighterData(defaultTurnOrderList[turnOrderIndex]);
            ProgressTurnOrderIndex();
        }

        currentTurnNumber = 0;
        StartTurn();
    }

    private void ProgressTurnOrderIndex()
    {
        turnOrderIndex++;
        if (turnOrderIndex > defaultTurnOrderList.Count - 1) turnOrderIndex = 0;
    }

    public void StartTurn()
    {
        Fighter activeFighter = turnOrderList[0];
        if (activeFighter.myFaction == Faction.PLAYER)
        {
            BattleManager.SetActiveHero(activeFighter);
            // Plays Text Animation
            BattleUI.singleton.PlayTurnStartAnimationForFighter(activeFighter);

            // Updates active fighter UI with this fighter's data
            BattleUI.singleton.UpdateActiveHeroDisplayFromFighter(activeFighter);
            BattleManager.OnTurnStarted(activeFighter);
        }
        else if (activeFighter.myFaction == Faction.ENEMY)
        {
            //Debug.Log("Skip Enemy Turn");
            BattleUI.singleton.PlayTurnStartAnimationForFighter(activeFighter);
            EnemyFighter enemy = activeFighter as EnemyFighter;
            BattleManager.OnTurnStarted(enemy);
        }
    }

    /// <summary>
    /// Waits until all the visuals from the current Skill have been processed before progressing to the next turn
    /// </summary>
    public static void ProgressToNextTurn()
    {
        if (!BattleManager.isBattleActive || isProgressToNextTurnActive) return;

        isProgressToNextTurnActive = true;
        singleton.StartCoroutine(singleton.ProgressToNextTurnCoroutine());
    }

    private static bool isProgressToNextTurnActive;
    private IEnumerator ProgressToNextTurnCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        while (BattleManager.AnyQueuedCoroutinesRunning())
        {
            yield return null;
        }

        if (!BattleManager.isBattleActive) yield break;

        Fighter activeFighter = turnOrderList[0];
        activeFighter.OnTurnEnded();

        yield return new WaitForSeconds(0.25f / BattleManager.singleton.MasterGameSpeedMultiplier); // Give some time to see what just happened

        isProgressToNextTurnActive = false;
        currentTurnNumber++;
        if (!activeFighter.takeAnotherTurn) singleton.UpdateTurnOrder();
        singleton.StartTurn();
    }

    public static void FighterDiedAtTurnStart()
    {
        singleton.StartCoroutine(singleton.FighterDiedAtTurnStartCoroutine());
    }

    private IEnumerator FighterDiedAtTurnStartCoroutine()
    {
        yield return new WaitForSeconds(0.1f);
        while (BattleManager.AnyQueuedCoroutinesRunning())
        {
            yield return null;
        }

        BattleUI.OnTurnEnded();
        EventDataPooler.singleton.OnTurnEnded();

        yield return new WaitForSeconds(0.25f / BattleManager.singleton.MasterGameSpeedMultiplier); // Give some time to see what just happened

        currentTurnNumber++;
        singleton.StartTurn();
    }

    public void UpdateTurnOrder()
    {
        // Removes Fighter from the current Turn
        turnOrderList.RemoveAt(0);

        // Adds Fighter at the end of the list

        turnOrderList.Add(GetNextValidFighterInTurnOrder());
        ProgressTurnOrderIndex();

        UpdateTurnOrderDisplay();
    }

    private Fighter GetNextValidFighterInTurnOrder()
    {
        if (defaultTurnOrderList[turnOrderIndex].IsAlive()) return defaultTurnOrderList[turnOrderIndex];

        for (int i = 0; i < defaultTurnOrderList.Count; i++)
        {
            ProgressTurnOrderIndex();
            if (defaultTurnOrderList[turnOrderIndex].IsAlive()) return defaultTurnOrderList[turnOrderIndex];
        }

        Debug.LogError("NO VALID FIGHTERS REMAIN FOR TURN ORDER");
        return null;
    }

    private void UpdateTurnOrderDisplay()
    {
        for (int i = 0; i < turnOrderList.Count; i++)
        {
            TurnOrderContainerList[i].UpdateFromFighterData(turnOrderList[i]);
        }
    }

    public void RemoveFighterFromTurnOrder(Fighter fighter)
    {
        // Starts from whichever fighter's turn it currently is. Unless it's the fighter who just died, then it should start from the the next fighter

        Fighter startingFighter;
        if (turnOrderList[0] != fighter)
        {
            startingFighter = turnOrderList[0];
            turnOrderList.Clear();
            turnOrderIndex = defaultTurnOrderList.IndexOf(startingFighter);
        }
        else
        {
            startingFighter = turnOrderList[1];
            turnOrderList.Clear();
            turnOrderList.Add(fighter);
            turnOrderIndex = defaultTurnOrderList.IndexOf(startingFighter);

        }

        RebuildTurnOrderList();
    }

    public void OnFighterRevived()
    {
        Fighter startingFighter;
        startingFighter = turnOrderList[0];

        turnOrderList.Clear();
        turnOrderIndex = defaultTurnOrderList.IndexOf(startingFighter);
        RebuildTurnOrderList();
    }

    private void RebuildTurnOrderList()
    {
        for (int i = 0; i < MAX_TURNS_DISPLAYABLE_AT_ONCE; i++)
        {
            Fighter validFighter = GetNextValidFighterInTurnOrder();
            turnOrderList.Add(validFighter);
            TurnOrderContainerList[i].UpdateFromFighterData(validFighter);
            ProgressTurnOrderIndex();

            if (turnOrderList.Count == MAX_TURNS_DISPLAYABLE_AT_ONCE) return;
        }
    }

    public static Fighter GetActiveFighter()
    {
        return singleton.turnOrderList[0];
    }

    public static int GetCurrentTurnNumber()
    {
        return currentTurnNumber;
    }
}