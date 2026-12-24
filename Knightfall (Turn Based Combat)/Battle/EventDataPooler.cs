using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventDataPooler : MonoBehaviour
{
    static List<EventData> globalUnpooledList;
    static List<EventData> tempList;
    static Stack<EventData> eventPool;
    static bool initialized;

    static int eventDataUniqueIDCount;

    const int NUM_EVENTS_TO_POOL = 10;

    #region Singleton

    public static EventDataPooler singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }
        else Destroy(this.gameObject);

        Initialize();
    }

    #endregion

    public void Initialize()
    {
        if (initialized) return;

        eventPool = new Stack<EventData>();
        tempList = new List<EventData>();

        for (int i = 0; i < NUM_EVENTS_TO_POOL; i++)
        {
            EventData e = new EventData();
            eventPool.Push(e);
        }

        globalUnpooledList = new List<EventData>();

        initialized = true;
    }

    public static EventData GetEventData()
    {
        if (eventPool.Count == 0)
        {
            // Create a few more events for safety
            for (int i = 0; i < NUM_EVENTS_TO_POOL; i++)
            {
                EventData e = new EventData();
                eventPool.Push(e);
            }
        }

        EventData returnEvent = eventPool.Pop();
        returnEvent.Initialize();
        returnEvent.turnCreated = TurnManager.GetCurrentTurnNumber();

        globalUnpooledList.Add(returnEvent);

        return returnEvent;
    }

    private static void ReturnMessageToStack(EventData ev)
    {
        //ev.pooled = true;
        eventPool.Push(ev);
    }

    public void OnTurnEnded()
    {
        // Automatically repool messages that are 2 turns old.
        int turnNumber = TurnManager.GetCurrentTurnNumber();
        foreach (var unpooled in globalUnpooledList)
        {
            if (turnNumber - unpooled.turnCreated < 2) continue;

            ReturnMessageToStack(unpooled);
            tempList.Add(unpooled);
        }

        foreach (var t in tempList)
        {
            globalUnpooledList.Remove(t);
        }

        tempList.Clear();
    }

    public static int CreateUniqueEventDataID()
    {
        eventDataUniqueIDCount++;
        return eventDataUniqueIDCount;
    }
}
