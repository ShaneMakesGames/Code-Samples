using System.Collections.Generic;
using UnityEngine;

public class StringManager
{
    public const string TEXT = "Text/General";
    public const string STRING_TAGS = "Text/Tags/StringTags";

    public static Dictionary<string, string> dictAllStrings;
    public static Dictionary<string, string> dictAllStringTags;

    private static Dictionary<string, string> dictAllKeywordsForStringTags;
    public static Dictionary<string, List<string>> dictAllKeywordsInStrings;


    public const string NAME = "_name";
    public const string DESCRIPTION = "_desc";
    public const string BLOODTHIRSTY_DESCRIPTION = "_bloodthirstydesc";
    public const string BONUS_DESCRIPTION = "_bonusdesc";

    public const string KEYWORD = "keyword_";

    public const string ITEM = "item_";


    private static bool initialized;
    public static void Initialize()
    {
        if (initialized) return;

        initialized = true;

        dictAllStrings = new Dictionary<string, string>();
        dictAllStringTags = new Dictionary<string, string>();
        dictAllKeywordsInStrings = new Dictionary<string, List<string>>();

        dictAllKeywordsForStringTags = new Dictionary<string, string>()
        {
            { "#bloodthirsty#", "bloodthirsty"},
            { "#sacrifice#", "sacrifice"},
            { "#wound#", "wound"},
            { "#weak#", "weak"},
            { "#poison#", "poison"},
            { "#consume#", "consume"},
            { "#divinity#", "divinity"},
            { "#sabertooth_form#", "sabertooth_form"},
            { "#mammoth_form#", "mammoth_form"},
            { "#eagle_form#", "eagle_form"},
            { "#icon_sabertooth#", "sabertooth_form"},
            { "#icon_mammoth#", "mammoth_form"},
            { "#icon_eagle#", "eagle_form"},
            { "#jolted#", "jolted"},
            { "#thorny#", "thorny"},
            { "#aggro#", "aggro"},
            { "#feeble#", "feeble"},
            { "#variable_cost#", "all_in"},
        };

        TextAsset stringTagsTextAsset = Resources.Load<TextAsset>(STRING_TAGS);

        string[] newLineParsedTags = stringTagsTextAsset.text.Replace("\r", "").Split('\n');
        for (int i = 0; i < newLineParsedTags.Length; i++)
        {
            string[] tabParsedTags = newLineParsedTags[i].Split('\t');
            if (tabParsedTags.Length != 2) continue;

            dictAllStringTags.Add(tabParsedTags[0], tabParsedTags[1]);
            if (BattleManager.singleton.debugStringManager) Debug.Log("Added tag to StringManager (" + tabParsedTags[0] + ", " + tabParsedTags[1] + ")");
        }

        TextAsset[] allTextAssets = Resources.LoadAll<TextAsset>(TEXT);

        foreach (TextAsset textAsset in allTextAssets)
        {
            string[] newLineParsedText = textAsset.text.Replace("\r", "").Split('\n');
            for (int i = 0; i < newLineParsedText.Length; i++)
            {
                string[] tabParsedText = newLineParsedText[i].Split('\t');
                if (tabParsedText.Length != 2) continue;

                string convertedText = ConvertTags(tabParsedText[0], tabParsedText[1]);
                dictAllStrings.Add(tabParsedText[0], convertedText);
                if (BattleManager.singleton.debugStringManager) Debug.Log("Added string to StringManager (" + tabParsedText[0] + ", " + convertedText + ")");
            }
        }
    }

    /// <summary>
    /// Replaces tags like #bloodthirsty# with proper <textmeshpro>tags</textmeshpro>
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    public static string ConvertTags(string refName, string text)
    {
        if (!text.Contains("#")) return text;

        List<string> keywords = new List<string>();
        foreach (KeyValuePair<string, string> kvp in dictAllStringTags)
        {
            if (text.Contains(kvp.Key) && dictAllKeywordsForStringTags.ContainsKey(kvp.Key) && !keywords.Contains(dictAllKeywordsForStringTags[kvp.Key]))
            {
                keywords.Add(dictAllKeywordsForStringTags[kvp.Key]);
            }

            text = text.Replace(kvp.Key, kvp.Value);
        }

        dictAllKeywordsInStrings.Add(refName, keywords);
        if (BattleManager.singleton.debugStringManager) Debug.Log("Added Keywords to StringManager Dictionary for String (" + refName + ", " + keywords.Count + ")");

        return text;
    }

    /// <summary>
    /// Replaces tags like *calc_base_dmg* with the actual calculated damage numbers
    /// </summary>
    /// <param name="text"></param>
    /// <param name="fighter"></param>
    /// <param name="skill"></param>
    /// <returns></returns>
    public static string ConvertNumbers(string text, Fighter fighter, Skill skill)
    {
        if (!text.Contains("*")) return text;

        if (text.Contains("*calc_base_dmg*"))
        {
            int calculatedBaseDamage = CalculateDamageFromFighter(fighter, skill.baseDamage);
            text = text.Replace("*calc_base_dmg*", calculatedBaseDamage.ToString());
        }

        if (text.Contains("*calc_conditional_dmg*"))
        {
            int calculatedBaseDamage = CalculateDamageFromFighter(fighter, skill.conditionalDamage);
            text = text.Replace("*calc_conditional_dmg*", calculatedBaseDamage.ToString());
        }

        if (text.Contains("*calc_adjacent_dmg*"))
        {
            int calculatedBaseDamage = CalculateDamageFromFighter(fighter, skill.adjacentDamage);
            text = text.Replace("*calc_adjacent_dmg*", calculatedBaseDamage.ToString());
        }

        for (int i = 0; i < 3; i++)
        {
            string argsString = "*args_" + i + "*";
            if (text.Contains(argsString))
            {
                text = text.Replace(argsString, skill.customFunctionArgs[i]);
            }

            string percentString = "*args_" + i + "_percent*";
            if (text.Contains(percentString))
            {
                float.TryParse(skill.customFunctionArgs[i], out float percent);
                text = text.Replace(percentString, percent * 100f + "%");
            }
        }

        if (text.Contains("*heal_percent*"))
        {
            text = text.Replace("*heal_percent*", skill.percentToHeal * 100f + "%");
        }

        return text;
    }

    public static string ConvertClassSpecificNumbers(string text, Fighter fighter, Skill skill)
    {
        if (!text.Contains("*")) return text;

        BloodKnightSkill bkSkill = skill as BloodKnightSkill;
        if (bkSkill != null)
        {
            if (text.Contains("*sacrifice_percent*"))
            {
                text = text.Replace("*sacrifice_percent*", bkSkill.sacrificePercentOfTotalHealth * 100f + "%");
            }

            if (text.Contains("*regen_percent*"))
            {
                text = text.Replace("*regen_percent*", bkSkill.regenPercentOfHealthDuringBloodthirsty * 100f + "%");
            }

            return text;
        }


        return text;
    }

    /// <summary>
    /// Calculates the damage number to be displayed in the Skill Description based on any damage modifiers on this Fighter
    /// </summary>
    /// <param name="fighter"></param>
    /// <param name="startingDamage"></param>
    /// <returns></returns>
    private static int CalculateDamageFromFighter(Fighter fighter, int startingDamage)
    {
        float totalDamageIncrease = 0;

        for (int i = 0; i < fighter.effectsOnMe.Count; i++)
        {
            StatusEffect se = fighter.effectsOnMe[i];
            if (!se.hasDamageModifiers) continue;
            if (se.selfOutgoingDamageModifier == 1) continue;

            float damageIncrease = ((startingDamage * se.selfOutgoingDamageModifier) - startingDamage) * se.numStacks;
            totalDamageIncrease += damageIncrease;
        }

        List<float> tempDamageModifiers = fighter.GetTemporaryDamageModifiers();
        for (int i = 0; i < tempDamageModifiers.Count; i++)
        {
            totalDamageIncrease += (startingDamage * tempDamageModifiers[i]) - startingDamage;
        }

        return Mathf.RoundToInt(startingDamage + totalDamageIncrease);
    }

    public static string GetString(string refName)
    {
        if (string.IsNullOrEmpty(refName)) return null;
        if (!dictAllStrings.TryGetValue(refName, out string value)) return null;
        return value;
    }

    public static string GetSkillDescriptionString(string refName, Fighter fighter, Skill skill)
    {
        if (string.IsNullOrEmpty(refName)) return null;
        if (!dictAllStrings.TryGetValue(refName, out string value)) return null;

        if (value.Contains("*"))
        {
            value = ConvertNumbers(value, fighter, skill);
            value = ConvertClassSpecificNumbers(value, fighter, skill);
        }

        return value;
    }

    public static bool HasKeywords(string refName)
    {
        if (string.IsNullOrEmpty(refName)) return false;
        if (!dictAllKeywordsInStrings.TryGetValue(refName, out List<string> value)) return false;
        if (value.Count == 0) return false;

        return true;
    }

    public static List<string> GetKeywordsInString(string refName)
    {
        if (string.IsNullOrEmpty(refName)) return null;
        if (!dictAllKeywordsInStrings.TryGetValue(refName, out List<string> value)) return null;
        if (value.Count == 0) return null;

        return new List<string>(value);
    }
}