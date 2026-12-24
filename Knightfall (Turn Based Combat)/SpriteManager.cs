using UnityEngine;
using System.Collections.Generic;

public class SpriteManager : MonoBehaviour
{
    public static Dictionary<string, Sprite> dictAllSprites;
    public const string SPRITES = "Sprites";

    private static bool initialized;
    public static void Initialize()
    {
        if (initialized) return;

        initialized = true;

        dictAllSprites = new Dictionary<string, Sprite>();
        Sprite[] loadedSpriteArray = Resources.LoadAll<Sprite>(SPRITES);
        for (int i = 0; i < loadedSpriteArray.Length; i++)
        {
            Sprite sprite = loadedSpriteArray[i];
            //Debug.Log("Loaded Sprite: " + sprite.name.ToLowerInvariant());
            dictAllSprites.Add(sprite.name.ToLowerInvariant(), sprite);
        }
    }

    public static Sprite GetSprite(string refName)
    {
        if (string.IsNullOrEmpty(refName)) return null;
        if (!dictAllSprites.TryGetValue(refName, out Sprite value)) return null;
        return value;
    }
}