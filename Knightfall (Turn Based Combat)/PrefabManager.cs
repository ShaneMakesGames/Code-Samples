using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabManager : MonoBehaviour
{
    public List<GameObject> allPrefabsToPool = new List<GameObject>();
    static Dictionary<string, GameObject> dictAllPrefabsByName = new Dictionary<string, GameObject>();
    public static Dictionary<string, Queue<GameObject>> dictAllPrefabQueues;

    public const int NUMBER_OF_PREFABS_TO_SPAWN = 10;

    #region Singleton

    public static PrefabManager singleton;

    void Awake()
    {
        if (singleton != null && singleton != this)
        {
            Destroy(gameObject);
            return;
        }

        singleton = this;
        DontDestroyOnLoad(gameObject);

        dictAllPrefabsByName = new Dictionary<string, GameObject>();
        dictAllPrefabQueues = new Dictionary<string, Queue<GameObject>>();
        for (int i = 0; i < allPrefabsToPool.Count; i++)
        {
            Queue<GameObject> goQueue = new Queue<GameObject>();
            for (int x = 0; x < NUMBER_OF_PREFABS_TO_SPAWN; x++)
            {
                GameObject go = Instantiate(allPrefabsToPool[i], transform);
                go.SetActive(false);
                goQueue.Enqueue(go);
            }
            dictAllPrefabsByName.Add(allPrefabsToPool[i].name.ToLowerInvariant(), allPrefabsToPool[i]);
            dictAllPrefabQueues.Add(allPrefabsToPool[i].name.ToLowerInvariant(), goQueue);
        }
    }

    #endregion

    public static GameObject SpawnPrefab(string refName, Vector3 worldPos, Vector3 eulerAngles, Transform parent = null)
    {
        GameObject prefab = GetPrefab(refName, overrideDontEnableGameObject: true);
        if (prefab == null) return null;

        if (parent != null) prefab.transform.SetParent(parent);
        prefab.transform.position = worldPos;
        prefab.transform.eulerAngles = eulerAngles;
        prefab.SetActive(true);

        return prefab;
    }

    public static GameObject GetPrefab(string refName, bool overrideDontEnableGameObject = false)
    {
        refName = refName.ToLowerInvariant();
        if (!dictAllPrefabQueues.ContainsKey(refName))
        {
            //Debug.Log("Prefab " + refName + " does not exist.");
            return null;
        }
        if (dictAllPrefabQueues[refName].Count == 0)
        {
            //Debug.Log("Prefab Queue " + refName + " is empty, instantiate a new gameObject");
            dictAllPrefabsByName.TryGetValue(refName, out GameObject prefab);
            return Instantiate(prefab, singleton.transform);
        }

        GameObject obj = dictAllPrefabQueues[refName].Dequeue();
        if (!overrideDontEnableGameObject) obj.SetActive(true);
        return obj;
    }

    public static void ReturnPrefabToPool(string refName, GameObject prefab)
    {
        refName = refName.ToLowerInvariant();
        if (!dictAllPrefabQueues.ContainsKey(refName))
        {
            //Debug.Log("Prefab Queue " + refName + " does not exist.");
            return;
        }

        prefab.transform.SetParent(singleton.transform);
        prefab.SetActive(false);
        dictAllPrefabQueues[refName].Enqueue(prefab);
    }

    public static void WaitThenReturnPrefabToPool(string refName, GameObject prefab, float timeToWait)
    {
        refName = refName.ToLowerInvariant();
        if (!dictAllPrefabQueues.ContainsKey(refName))
        {
            //Debug.Log("Prefab Queue " + refName + " does not exist.");
            return;
        }

        singleton.StartCoroutine(singleton.WaitThenReturnPrefabToPoolCoroutine(refName, prefab, timeToWait));
    }

    private IEnumerator WaitThenReturnPrefabToPoolCoroutine(string refName, GameObject prefab, float timeToWait)
    {
        yield return new WaitForSeconds(timeToWait);
        ReturnPrefabToPool(refName, prefab);
    }
}