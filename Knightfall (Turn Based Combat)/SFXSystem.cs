using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXSystem : MonoBehaviour
{
    #region Singleton

    public static SFXSystem singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
            DontDestroyOnLoad(this.gameObject);
            GetSFXFromResources();
        }
        else Destroy(this.gameObject);
    }

    #endregion

    public const string path = "SFX";
    public Dictionary<string, AudioClip> dictAllSFX = new Dictionary<string, AudioClip>();

    [Header("SFX Players")]
    public List<SFXPlayer> pooledSFXPlayers;
    public List<SFXPlayer> activeSFXPlayers;
    public List<SFXPlayer> pausedSFXPlayers;

    /// <summary>
    /// Adds all SFX in "Resources/SFX" to sfxDict
    /// </summary>
    private void GetSFXFromResources()
    {
        AudioClip[] sfxArray = Resources.LoadAll<AudioClip>(path);
        if (sfxArray.Length == 0) return;

        for (int i = 0; i < sfxArray.Length; i++)
        {
            dictAllSFX.Add(sfxArray[i].name, sfxArray[i]);
        }
    }

    /// <summary>
    /// Gets SFXPlayer from pool and plays a SFX
    /// </summary>
    /// <param name="sfxID"></param>
    public static void PlaySFX(string sfxID, bool isLoop = false) => singleton._PlaySFX(sfxID, isLoop);
    public void _PlaySFX(string sfxID, bool isLoop)
    {
        AudioClip sfx;
        dictAllSFX.TryGetValue(sfxID, out sfx);

        if (sfx == null)
        {
            Debug.LogError("SFX " + sfxID + " Not Found");
            return;
        }
        if (pooledSFXPlayers.Count == 0)
        {
            Debug.LogError("No Available SFX Players");
            return;
        }

        if (isLoop) pooledSFXPlayers[0].PlaySFXOnLoop(sfx);
        else pooledSFXPlayers[0].PlaySFX(sfx);
    }

    public static void PlayRandomSFX(List<string> sfxIDs) => singleton._PlayRandomSFX(sfxIDs);
    public void _PlayRandomSFX(List<string> sfxIDs)

    {
        AudioClip sfx;
        int randIndex = Random.Range(0, sfxIDs.Count);
        dictAllSFX.TryGetValue(sfxIDs[randIndex], out sfx);

        if (sfx == null)
        {
            Debug.LogError("SFX " + sfxIDs[randIndex] + " Not Found");
            return;
        }
        if (pooledSFXPlayers.Count == 0)
        {
            Debug.LogError("No Available SFX Players");
            return;
        }

        pooledSFXPlayers[0].PlaySFX(sfx);
    }

    public void PauseAllSFX()
    {
        for (int i = 0; i < activeSFXPlayers.Count; i++)
        {
            activeSFXPlayers[i].PauseSFX();
            pausedSFXPlayers.Add(activeSFXPlayers[i]);
            activeSFXPlayers.Remove(activeSFXPlayers[i]);
        }
    }

    public void UnpauseAllSFX()
    {
        for (int i = 0; i < pausedSFXPlayers.Count; i++)
        {
            pausedSFXPlayers[i].UnpauseSFX();
            activeSFXPlayers.Add(pausedSFXPlayers[i]);
            pausedSFXPlayers.Remove(pausedSFXPlayers[i]);
        }
    }

    /// <summary>
    /// Stops all active SFXPlayers
    /// </summary>
    public void CleanUp()
    {
        List<SFXPlayer> sfxPlayers = activeSFXPlayers;
        if (activeSFXPlayers.Count == 0) return;

        for (int i = 0; i < sfxPlayers.Count; i++)
        {
            activeSFXPlayers[i].CleanUp();
        }
    }
}