using UnityEngine;
using System.Collections.Generic;

public class StatusEffectTemplates
{
    public static Dictionary<string, StatusEffect> dictAllStatusEffectTemplates;

    public static List<StatusEffect> allPerksList;

    public static Dictionary<string, List<StatusEffect>> dictAllWeaponPassivesPerFighter;

    static bool initialized;

    public static void Initialize()
    {
        if (initialized) return;

        CreateAllTemplates();
        initialized = true;
    }

    static void CreateAllTemplates()
    {
        dictAllStatusEffectTemplates = new Dictionary<string, StatusEffect>();
        allPerksList = new List<StatusEffect>();
        dictAllWeaponPassivesPerFighter = new Dictionary<string, List<StatusEffect>>();
        dictAllWeaponPassivesPerFighter.Add(MagicStrings.BLOOD_KNIGHT, new List<StatusEffect>());
        dictAllWeaponPassivesPerFighter.Add(MagicStrings.ASSASSIN, new List<StatusEffect>());
        dictAllWeaponPassivesPerFighter.Add(MagicStrings.MONK, new List<StatusEffect>());
        dictAllWeaponPassivesPerFighter.Add(MagicStrings.DRUID, new List<StatusEffect>());

        StatusEffect bloodKnightBuffEffect = new StatusEffect();
        bloodKnightBuffEffect.refName = "status_bkselfbuff";
        bloodKnightBuffEffect.spriteRef = "muscle";
        bloodKnightBuffEffect.size = new Vector2(28f, 28f);
        bloodKnightBuffEffect.offset = new Vector2(1.5f, 2f);
        bloodKnightBuffEffect.bgColorInRGB = new Vector3Int(106, 8, 8); // Red
        bloodKnightBuffEffect.SetDuration(3);
        bloodKnightBuffEffect.SetDamageModifiers(outgoingDamageMult: 1.25f);
        dictAllStatusEffectTemplates.Add(bloodKnightBuffEffect.refName, bloodKnightBuffEffect);

        StatusEffect bloodthirstyEffect = new StatusEffect();
        bloodthirstyEffect.refName = "status_bloodthirsty";
        bloodthirstyEffect.spriteRef = "vampire_fangs";
        bloodthirstyEffect.bgColorInRGB = new Vector3Int(106, 8, 8); // Red
        bloodthirstyEffect.size = new Vector2(28f, 28f);
        bloodthirstyEffect.offset = new Vector2(0f, -1.5f);
        bloodthirstyEffect.SetDamageModifiers(outgoingDamageMult: 2f);
        bloodthirstyEffect.AddPassive(BattleTrigger.POST_BASIC_ATTACK_USE, "HealSelfByPercentage");
        bloodthirstyEffect.passiveScriptArgs[(int)BattleTrigger.POST_BASIC_ATTACK_USE] = "0.2";
        dictAllStatusEffectTemplates.Add(bloodthirstyEffect.refName, bloodthirstyEffect);

        StatusEffect moreDamageBloodthirstyEffect = new StatusEffect();
        moreDamageBloodthirstyEffect.refName = "status_moredamagebloodthirsty";
        moreDamageBloodthirstyEffect.spriteRef = "vampire_fangs_red";
        moreDamageBloodthirstyEffect.bgColorInRGB = new Vector3Int(106, 8, 8); // Red
        moreDamageBloodthirstyEffect.size = new Vector2(28f, 28f);
        moreDamageBloodthirstyEffect.offset = new Vector2(0f, -1.5f);
        moreDamageBloodthirstyEffect.SetDamageModifiers(outgoingDamageMult: 2.5f);
        dictAllStatusEffectTemplates.Add(moreDamageBloodthirstyEffect.refName, moreDamageBloodthirstyEffect);

        StatusEffect defensiveStanceEffect = new StatusEffect();
        defensiveStanceEffect.refName = "status_defensivestance";
        defensiveStanceEffect.spriteRef = "checkered_shield";
        defensiveStanceEffect.size = new Vector2(28, 28);
        defensiveStanceEffect.offset = new Vector2(0, -2f);
        defensiveStanceEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "IncreaseBloodlustByAmount");
        defensiveStanceEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_WAS_ATTACKED] = "25";
        defensiveStanceEffect.SetDuration(1);
        defensiveStanceEffect.SetDamageModifiers(incomingDamageMult: 0.8f);
        dictAllStatusEffectTemplates.Add(defensiveStanceEffect.refName, defensiveStanceEffect);

        StatusEffect poisonEffect = new StatusEffect();
        poisonEffect.refName = "status_poison";
        poisonEffect.spriteRef = "poison_bottle";
        poisonEffect.bgColorInRGB = new Vector3Int(8, 115, 8); // Green
        poisonEffect.offset = new Vector2(0, 1f);
        poisonEffect.isNegativeStatus = true;
        poisonEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "TriggerPoison");
        poisonEffect.AddPassive(BattleTrigger.MY_STATUS_EFFECT_STACKS_INCREASED, "RefreshStatus");
        poisonEffect.SetDuration(2);
        poisonEffect.maxStacks = 999;
        dictAllStatusEffectTemplates.Add(poisonEffect.refName, poisonEffect);

        StatusEffect poisonBladeEffect = new StatusEffect();
        poisonBladeEffect.refName = "status_poisonblade";
        poisonBladeEffect.spriteRef = "dagger_and_rose";
        poisonBladeEffect.bgColorInRGB = new Vector3Int(8, 115, 8); // Green
        poisonBladeEffect.size = new Vector2(26f, 26f);
        poisonBladeEffect.AddPassive(BattleTrigger.MY_INSTANCE_OF_DAMAGE_CONNECTED, "ApplyPoisonToTarget");
        poisonBladeEffect.passiveScriptArgs[(int)BattleTrigger.MY_INSTANCE_OF_DAMAGE_CONNECTED] = "1";
        poisonBladeEffect.SetDuration(3);
        poisonBladeEffect.maxStacks = 1;
        dictAllStatusEffectTemplates.Add(poisonBladeEffect.refName, poisonBladeEffect);

        StatusEffect woundEffect = new StatusEffect();
        woundEffect.refName = "status_wound";
        woundEffect.spriteRef = "broken_bone";
        woundEffect.bgColorInRGB = new Vector3Int(115, 10, 115); // Purple
        woundEffect.size = new Vector2(28f, 28f);
        woundEffect.offset = new Vector2(0, 1.5f);
        woundEffect.isNegativeStatus = true;
        woundEffect.AddPassive(BattleTrigger.POST_ATTACKING, "TakeDamageFromWound");
        woundEffect.passiveScriptArgs[(int)BattleTrigger.POST_ATTACKING] = "5";
        woundEffect.SetDuration(3);
        woundEffect.maxStacks = 1;
        dictAllStatusEffectTemplates.Add(woundEffect.refName, woundEffect);

        StatusEffect weakEffect = new StatusEffect();
        weakEffect.refName = "status_weak";
        weakEffect.spriteRef = "shattered_heart";
        weakEffect.bgColorInRGB = new Vector3Int(115, 10, 115); // Purple
        weakEffect.size = new Vector2(28f, 28f);
        weakEffect.offset = new Vector2(0, -1.5f);
        weakEffect.isNegativeStatus = true;
        weakEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "RemoveWeakEffect");
        weakEffect.SetDamageModifiers(incomingDamageMult: 1.5f);
        dictAllStatusEffectTemplates.Add(weakEffect.refName, weakEffect);

        StatusEffect universalGuardEffect = new StatusEffect();
        universalGuardEffect.refName = "status_guard";
        universalGuardEffect.spriteRef = "checkered_shield";
        universalGuardEffect.size = new Vector2(28, 28);
        universalGuardEffect.offset = new Vector2(0, -2f);
        universalGuardEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "RemoveThisEffect");
        universalGuardEffect.SetDamageModifiers(incomingDamageMult: 0.75f);
        dictAllStatusEffectTemplates.Add(universalGuardEffect.refName, universalGuardEffect);

        StatusEffect monkBuffEffect = new StatusEffect();
        monkBuffEffect.refName = "status_monkbuff";
        monkBuffEffect.spriteRef = "mighty_force";
        monkBuffEffect.SetDuration(3);
        monkBuffEffect.bgColorInRGB = new Vector3Int(255, 200, 0); // Yellow
        monkBuffEffect.size = new Vector2(28f, 28f);
        monkBuffEffect.offset = new Vector2(0, 2f);
        monkBuffEffect.SetDamageModifiers(outgoingDamageMult: 1.25f);
        monkBuffEffect.AddPassive(BattleTrigger.MY_INSTANCE_OF_DAMAGE_CONNECTED, "RemoveThisEffect");
        dictAllStatusEffectTemplates.Add(monkBuffEffect.refName, monkBuffEffect);

        StatusEffect solemnVowEffect = new StatusEffect();
        solemnVowEffect.refName = "status_solemnvowbuff";
        solemnVowEffect.spriteRef = "mighty_force";
        solemnVowEffect.bgColorInRGB = new Vector3Int(255, 200, 0); // Yellow
        solemnVowEffect.size = new Vector2(28f, 28f);
        solemnVowEffect.offset = new Vector2(0, 2f);
        solemnVowEffect.SetDamageModifiers(outgoingDamageMult: 1.5f);
        solemnVowEffect.SetDuration(1);
        dictAllStatusEffectTemplates.Add(solemnVowEffect.refName, solemnVowEffect);

        StatusEffect righteousFuryBuffEffect = new StatusEffect();
        righteousFuryBuffEffect.refName = "status_righteousfurybuff";
        righteousFuryBuffEffect.spriteRef = "mighty_force";
        righteousFuryBuffEffect.bgColorInRGB = new Vector3Int(255, 200, 0); // Yellow
        righteousFuryBuffEffect.offset = new Vector2(0, 2f);
        righteousFuryBuffEffect.SetDamageModifiers(outgoingDamageMult: 1.25f);
        righteousFuryBuffEffect.SetDuration(1);
        dictAllStatusEffectTemplates.Add(righteousFuryBuffEffect.refName, righteousFuryBuffEffect);

        StatusEffect increasedCritChanceEffect = new StatusEffect();
        increasedCritChanceEffect.refName = "status_increasedcritchance";
        increasedCritChanceEffect.spriteRef = "flaming_dice";
        increasedCritChanceEffect.AddPassive(BattleTrigger.PRE_CRIT_CHECK, "IncreaseCriticalHitChance");
        increasedCritChanceEffect.passiveScriptArgs[(int)BattleTrigger.PRE_CRIT_CHECK] = "0.35";
        increasedCritChanceEffect.SetDuration(3);
        dictAllStatusEffectTemplates.Add(increasedCritChanceEffect.refName, increasedCritChanceEffect);

        StatusEffect winningHandCheckForCritEffect = new StatusEffect();
        winningHandCheckForCritEffect.refName = "status_winninghandcritcheck";
        winningHandCheckForCritEffect.isHiddenStatus = true;
        winningHandCheckForCritEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "RemoveThisEffect");
        winningHandCheckForCritEffect.AddPassive(BattleTrigger.POST_CRITICAL_HIT, "RetriggerWinningHand");
        winningHandCheckForCritEffect.passiveScriptArgs[(int)BattleTrigger.POST_CRITICAL_HIT] = "20";
        dictAllStatusEffectTemplates.Add(winningHandCheckForCritEffect.refName, winningHandCheckForCritEffect);

        StatusEffect deathsBiteCheckForKill = new StatusEffect();
        deathsBiteCheckForKill.refName = "status_deathsbitecheck";
        deathsBiteCheckForKill.isHiddenStatus = true;
        deathsBiteCheckForKill.AddPassive(BattleTrigger.MY_TURN_ENDED, "RemoveThisEffect");
        deathsBiteCheckForKill.AddPassive(BattleTrigger.POST_ATTACKING, "CheckForKillFromDeathsBite");
        deathsBiteCheckForKill.passiveScriptArgs[(int)BattleTrigger.POST_ATTACKING] = "50,0.4";
        dictAllStatusEffectTemplates.Add(deathsBiteCheckForKill.refName, deathsBiteCheckForKill);

        StatusEffect regenerationEffect = new StatusEffect();
        regenerationEffect.refName = "status_regeneration";
        regenerationEffect.spriteRef = "health_white";
        regenerationEffect.bgColorInRGB = new Vector3Int(255, 200, 0); // Yellow
        regenerationEffect.size = new Vector2(24f, 24f);
        regenerationEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "HealSelfByPercentage");
        regenerationEffect.passiveScriptArgs[(int)BattleTrigger.MY_TURN_STARTED] = "0.2";
        regenerationEffect.SetDuration(3);
        dictAllStatusEffectTemplates.Add(regenerationEffect.refName, regenerationEffect);

        StatusEffect joltedEffect = new StatusEffect();
        joltedEffect.refName = "status_jolted";
        joltedEffect.spriteRef = "lightning_angled";
        joltedEffect.bgColorInRGB = new Vector3Int(0, 220, 220); // Cyan
        joltedEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "TakeDamageFromJolted");
        joltedEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_WAS_ATTACKED] = "8";
        joltedEffect.SetDuration(3);
        dictAllStatusEffectTemplates.Add(joltedEffect.refName, joltedEffect);

        StatusEffect thunderFangEffect = new StatusEffect();
        thunderFangEffect.refName = "status_thunderfangbuff";
        thunderFangEffect.spriteRef = "vampire_fangs";
        thunderFangEffect.bgColorInRGB = new Vector3Int(154, 106, 8); // Brown
        thunderFangEffect.size = new Vector2(28f, 28f);
        thunderFangEffect.offset = new Vector2(0f, -1.5f);
        thunderFangEffect.SetDamageModifiers(outgoingDamageMult: 1.5f);
        thunderFangEffect.SetDuration(1);
        dictAllStatusEffectTemplates.Add(thunderFangEffect.refName, thunderFangEffect);

        StatusEffect thornyEffect = new StatusEffect();
        thornyEffect.refName = "status_thorny";
        thornyEffect.spriteRef = "thorns";
        thornyEffect.bgColorInRGB = new Vector3Int(154, 106, 8); // Brown
        thornyEffect.SetDuration(3);
        thornyEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "AttackerTakesDamage");
        thornyEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_WAS_ATTACKED] = "10";
        dictAllStatusEffectTemplates.Add(thornyEffect.refName, thornyEffect);

        StatusEffect sabertoothFormEffect = new StatusEffect();
        sabertoothFormEffect.refName = "status_sabertooth";
        sabertoothFormEffect.isHiddenStatus = true;
        sabertoothFormEffect.AddPassive(BattleTrigger.PRE_DEALING_DAMAGE, "MultiHitsDealMoreDamage");
        sabertoothFormEffect.passiveScriptArgs[(int)BattleTrigger.PRE_DEALING_DAMAGE] = "1.25";
        dictAllStatusEffectTemplates.Add(sabertoothFormEffect.refName, sabertoothFormEffect);

        StatusEffect mammothFormEffect = new StatusEffect();
        mammothFormEffect.refName = "status_mammoth";
        mammothFormEffect.isHiddenStatus = true;
        mammothFormEffect.SetDamageModifiers(incomingDamageMult: 0.9f);
        mammothFormEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "TryGainAPFromMammothPassive");
        mammothFormEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_WAS_ATTACKED] = "1";
        dictAllStatusEffectTemplates.Add(mammothFormEffect.refName, mammothFormEffect);

        StatusEffect eagleFormEffect = new StatusEffect();
        eagleFormEffect.refName = "status_eagle";
        eagleFormEffect.isHiddenStatus = true;
        eagleFormEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "GainAP");
        eagleFormEffect.passiveScriptArgs[(int)BattleTrigger.MY_TURN_STARTED] = "1";
        dictAllStatusEffectTemplates.Add(eagleFormEffect.refName, eagleFormEffect);

        StatusEffect feebleEffect = new StatusEffect();
        feebleEffect.refName = "status_feeble";
        feebleEffect.spriteRef = "back_pain";
        feebleEffect.bgColorInRGB = new Vector3Int(115, 10, 115); // Purple
        feebleEffect.SetDamageModifiers(outgoingDamageMult: 0.75f);
        feebleEffect.SetDuration(2);
        dictAllStatusEffectTemplates.Add(feebleEffect.refName, feebleEffect);

        StatusEffect aggroEffect = new StatusEffect();
        aggroEffect.refName = "status_aggro";
        aggroEffect.spriteRef = "human_target";
        aggroEffect.bgColorInRGB = new Vector3Int(115, 10, 115); // Red
        aggroEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "RemoveThisEffect");
        dictAllStatusEffectTemplates.Add(aggroEffect.refName, aggroEffect);

        StatusEffect revengeEffect = new StatusEffect();
        revengeEffect.refName = "status_revenge";
        revengeEffect.isHiddenStatus = true;
        revengeEffect.AddPassive(BattleTrigger.MY_TURN_ENDED, "RevengeEffectTurnEnded");
        revengeEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "RevengeEffectWasAttacked");
        dictAllStatusEffectTemplates.Add(revengeEffect.refName, revengeEffect);

        StatusEffect eyeInTheSkyEffect = new StatusEffect();
        eyeInTheSkyEffect.refName = "status_eyeinthesky";
        eyeInTheSkyEffect.spriteRef = "eye";
        eyeInTheSkyEffect.bgColorInRGB = new Vector3Int(154, 106, 8); // Brown
        eyeInTheSkyEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "GainAP");
        eyeInTheSkyEffect.passiveScriptArgs[(int)BattleTrigger.MY_TURN_STARTED] = "2";
        eyeInTheSkyEffect.SetDuration(2);
        dictAllStatusEffectTemplates.Add(eyeInTheSkyEffect.refName, eyeInTheSkyEffect);

        StatusEffect strengthEffect = new StatusEffect();
        strengthEffect.refName = "status_strength";
        strengthEffect.spriteRef = "muscle";
        strengthEffect.size = new Vector2(28f, 28f);
        strengthEffect.offset = new Vector2(1.5f, 2f);
        strengthEffect.bgColorInRGB = new Vector3Int(106, 8, 8); // Red
        strengthEffect.SetDuration(3);
        strengthEffect.SetDamageModifiers(outgoingDamageMult: 1.25f);
        dictAllStatusEffectTemplates.Add(strengthEffect.refName, strengthEffect);

        StatusEffect divinityOnBasicAttacks = new StatusEffect();
        divinityOnBasicAttacks.refName = "status_divinity_on_basic_attacks";
        divinityOnBasicAttacks.isHiddenStatus = true;
        divinityOnBasicAttacks.AddPassive(BattleTrigger.POST_BASIC_ATTACK_USE, "TryGainDivinityFromBasicAttacks");
        dictAllStatusEffectTemplates.Add(divinityOnBasicAttacks.refName, divinityOnBasicAttacks);

        // Enemy Passives
        StatusEffect gainArmorOnBattleStartEffect = new StatusEffect();
        gainArmorOnBattleStartEffect.refName = "status_armor_on_battle_start";
        gainArmorOnBattleStartEffect.isHiddenStatus = true;
        gainArmorOnBattleStartEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "GainArmor");
        gainArmorOnBattleStartEffect.passiveScriptArgs[(int)BattleTrigger.BATTLE_STARTED] = "15";
        dictAllStatusEffectTemplates.Add(gainArmorOnBattleStartEffect.refName, gainArmorOnBattleStartEffect);

        // Weapon Passives
        StatusEffect increasedDamageBasedOnHealthLostEffect = new StatusEffect();
        increasedDamageBasedOnHealthLostEffect.refName = "status_increased_damage_based_on_hp_lost"; // Ritual Blade
        increasedDamageBasedOnHealthLostEffect.isHiddenStatus = true;
        increasedDamageBasedOnHealthLostEffect.isUniversalOrWeaponPassive = true;
        increasedDamageBasedOnHealthLostEffect.AddPassive(BattleTrigger.PRE_DEALING_DAMAGE, "IncreaseDamageBasedOnHealthLost");
        AddWeaponPassiveForFighter(increasedDamageBasedOnHealthLostEffect, MagicStrings.BLOOD_KNIGHT);
        dictAllStatusEffectTemplates.Add(increasedDamageBasedOnHealthLostEffect.refName, increasedDamageBasedOnHealthLostEffect);

        StatusEffect baseAttacksBuildBloodlustEffect = new StatusEffect();
        baseAttacksBuildBloodlustEffect.refName = "status_base_attacks_build_bloodlust"; // Trusty Claymore
        baseAttacksBuildBloodlustEffect.isHiddenStatus = true;
        baseAttacksBuildBloodlustEffect.isUniversalOrWeaponPassive = true;
        baseAttacksBuildBloodlustEffect.AddPassive(BattleTrigger.POST_BASIC_ATTACK_USE, "IncreaseBloodlustByAmount");
        baseAttacksBuildBloodlustEffect.passiveScriptArgs[(int)BattleTrigger.POST_BASIC_ATTACK_USE] = "15";
        AddWeaponPassiveForFighter(baseAttacksBuildBloodlustEffect, MagicStrings.BLOOD_KNIGHT);
        dictAllStatusEffectTemplates.Add(baseAttacksBuildBloodlustEffect.refName, baseAttacksBuildBloodlustEffect);

        StatusEffect gainArmorOnSacrificeEffect = new StatusEffect();
        gainArmorOnSacrificeEffect.refName = "status_gain_armor_on_sacrifice"; // Bastard Sword
        gainArmorOnSacrificeEffect.isHiddenStatus = true;
        gainArmorOnSacrificeEffect.isUniversalOrWeaponPassive = true;
        gainArmorOnSacrificeEffect.AddPassive(BattleTrigger.THIS_FIGHTER_SACRIFICED_HEALTH, "GainArmorOnSacrificingHealth");
        gainArmorOnSacrificeEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_SACRIFICED_HEALTH] = "15";
        AddWeaponPassiveForFighter(gainArmorOnSacrificeEffect, MagicStrings.BLOOD_KNIGHT);
        dictAllStatusEffectTemplates.Add(gainArmorOnSacrificeEffect.refName, gainArmorOnSacrificeEffect);

        StatusEffect noLifestealInBloodthirstyEffect = new StatusEffect();
        noLifestealInBloodthirstyEffect.refName = "status_no_lifesteal_in_bloodthirsty"; // Marauder Axe
        noLifestealInBloodthirstyEffect.isHiddenStatus = true;
        noLifestealInBloodthirstyEffect.isUniversalOrWeaponPassive = true;
        AddWeaponPassiveForFighter(noLifestealInBloodthirstyEffect, MagicStrings.BLOOD_KNIGHT);
        dictAllStatusEffectTemplates.Add(noLifestealInBloodthirstyEffect.refName, noLifestealInBloodthirstyEffect);

        StatusEffect moreBloodlustBuildEffect = new StatusEffect();
        moreBloodlustBuildEffect.refName = "status_faster_bloodlust"; // Hungry Blade
        moreBloodlustBuildEffect.isHiddenStatus = true;
        moreBloodlustBuildEffect.isUniversalOrWeaponPassive = true;
        AddWeaponPassiveForFighter(moreBloodlustBuildEffect, MagicStrings.BLOOD_KNIGHT);
        dictAllStatusEffectTemplates.Add(moreBloodlustBuildEffect.refName, moreBloodlustBuildEffect);

        StatusEffect throwingKnifeEffect = new StatusEffect();
        throwingKnifeEffect.refName = "status_throwing_knife"; // Throwing Daggers
        throwingKnifeEffect.isHiddenStatus = true;
        throwingKnifeEffect.isUniversalOrWeaponPassive = true;
        throwingKnifeEffect.AddPassive(BattleTrigger.POST_ATTACKING, "ThrowDaggerAtRandomEnemy");
        throwingKnifeEffect.passiveScriptArgs[(int)BattleTrigger.POST_ATTACKING] = "8";
        AddWeaponPassiveForFighter(throwingKnifeEffect, MagicStrings.ASSASSIN);
        dictAllStatusEffectTemplates.Add(throwingKnifeEffect.refName, throwingKnifeEffect);

        StatusEffect morePoisonEffect = new StatusEffect();
        morePoisonEffect.refName = "status_more_poison"; // Serpent Blades
        morePoisonEffect.isHiddenStatus = true;
        morePoisonEffect.isUniversalOrWeaponPassive = true;
        morePoisonEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "EnvenomWeapon");
        AddWeaponPassiveForFighter(morePoisonEffect, MagicStrings.ASSASSIN);
        dictAllStatusEffectTemplates.Add(morePoisonEffect.refName, morePoisonEffect);

        StatusEffect APOnApplyDebuffEffect = new StatusEffect();
        APOnApplyDebuffEffect.refName = "status_ap_on_debuff_enemy"; // Charged Switchblade
        APOnApplyDebuffEffect.isHiddenStatus = true;
        APOnApplyDebuffEffect.isUniversalOrWeaponPassive = true;
        APOnApplyDebuffEffect.AddPassive(BattleTrigger.STATUS_EFFECT_ADDED_TO_ENEMY, "GainAP");
        APOnApplyDebuffEffect.passiveScriptArgs[(int)BattleTrigger.STATUS_EFFECT_ADDED_TO_ENEMY] = "1";
        AddWeaponPassiveForFighter(APOnApplyDebuffEffect, MagicStrings.ASSASSIN);
        dictAllStatusEffectTemplates.Add(APOnApplyDebuffEffect.refName, APOnApplyDebuffEffect);

        StatusEffect applyRandomDebuffOnCritEffect = new StatusEffect();
        applyRandomDebuffOnCritEffect.isHiddenStatus = true;
        applyRandomDebuffOnCritEffect.refName = "status_apply_random_debuff_on_crit"; // Lucky Kukri
        applyRandomDebuffOnCritEffect.isUniversalOrWeaponPassive = true;
        applyRandomDebuffOnCritEffect.AddPassive(BattleTrigger.PRE_CRIT_CHECK, "IncreaseCriticalHitChance");
        applyRandomDebuffOnCritEffect.passiveScriptArgs[(int)BattleTrigger.PRE_CRIT_CHECK] = "0.1";
        applyRandomDebuffOnCritEffect.AddPassive(BattleTrigger.POST_CRITICAL_HIT, "GiveRandomDebuff");
        AddWeaponPassiveForFighter(applyRandomDebuffOnCritEffect, MagicStrings.ASSASSIN);
        dictAllStatusEffectTemplates.Add(applyRandomDebuffOnCritEffect.refName, applyRandomDebuffOnCritEffect);

        StatusEffect dealsMoreDamageToTargetedEnemyEffect = new StatusEffect();
        dealsMoreDamageToTargetedEnemyEffect.isHiddenStatus = true;
        dealsMoreDamageToTargetedEnemyEffect.refName = "status_targeted"; // Hunting Knife
        dealsMoreDamageToTargetedEnemyEffect.isUniversalOrWeaponPassive = true;
        dealsMoreDamageToTargetedEnemyEffect.AddPassive(BattleTrigger.PRE_DEALING_DAMAGE, "TryIncreaseDamageIfEnemyIsTargeted");
        dealsMoreDamageToTargetedEnemyEffect.AddPassive(BattleTrigger.MY_INSTANCE_OF_DAMAGE_CONNECTED, "SetTargetedFighterAndIncreaseDamage");
        AddWeaponPassiveForFighter(dealsMoreDamageToTargetedEnemyEffect, MagicStrings.ASSASSIN);
        dictAllStatusEffectTemplates.Add(dealsMoreDamageToTargetedEnemyEffect.refName, dealsMoreDamageToTargetedEnemyEffect);

        StatusEffect damageIncreasePerCurrentDivinityEffect = new StatusEffect();
        damageIncreasePerCurrentDivinityEffect.refName = "status_divinity_damage"; // Gauntlets of Absolution
        damageIncreasePerCurrentDivinityEffect.isHiddenStatus = true;
        damageIncreasePerCurrentDivinityEffect.isUniversalOrWeaponPassive = true;
        damageIncreasePerCurrentDivinityEffect.AddPassive(BattleTrigger.PRE_DEALING_DAMAGE, "IncreaseDamageBasedOnDivinity");
        damageIncreasePerCurrentDivinityEffect.passiveScriptArgs[(int)BattleTrigger.PRE_DEALING_DAMAGE] = "0.15";
        AddWeaponPassiveForFighter(damageIncreasePerCurrentDivinityEffect, MagicStrings.MONK);
        dictAllStatusEffectTemplates.Add(damageIncreasePerCurrentDivinityEffect.refName, damageIncreasePerCurrentDivinityEffect);

        StatusEffect APOnSpendDivinityEffect = new StatusEffect();
        APOnSpendDivinityEffect.refName = "status_ap_on_spend_divinity"; // Staff of Good Fortune
        APOnSpendDivinityEffect.isHiddenStatus = true;
        APOnSpendDivinityEffect.isUniversalOrWeaponPassive = true;
        AddWeaponPassiveForFighter(APOnSpendDivinityEffect, MagicStrings.MONK);
        dictAllStatusEffectTemplates.Add(APOnSpendDivinityEffect.refName, APOnSpendDivinityEffect);

        StatusEffect righteousFuryEffect = new StatusEffect();
        righteousFuryEffect.refName = "status_righteous_fury"; // Versatile Pole
        righteousFuryEffect.isHiddenStatus = true;
        righteousFuryEffect.isUniversalOrWeaponPassive = true;
        righteousFuryEffect.AddPassive(BattleTrigger.THIS_FIGHTER_USED_HEALING, "TryUseRighteousFury");
        AddWeaponPassiveForFighter(righteousFuryEffect, MagicStrings.MONK);
        dictAllStatusEffectTemplates.Add(righteousFuryEffect.refName, righteousFuryEffect);

        StatusEffect spendDivinityForHealthRegenEffect = new StatusEffect();
        spendDivinityForHealthRegenEffect.refName = "spend_divinity_for_health_regen"; // Protective Gauntlets
        spendDivinityForHealthRegenEffect.isHiddenStatus = true;
        spendDivinityForHealthRegenEffect.isUniversalOrWeaponPassive = true;
        AddWeaponPassiveForFighter(spendDivinityForHealthRegenEffect, MagicStrings.MONK);
        dictAllStatusEffectTemplates.Add(spendDivinityForHealthRegenEffect.refName, spendDivinityForHealthRegenEffect);

        StatusEffect healingAlsoCleansesEffect = new StatusEffect();
        healingAlsoCleansesEffect.refName = "status_healing_also_cleanses"; // Purifying Staff
        healingAlsoCleansesEffect.isHiddenStatus = true;
        healingAlsoCleansesEffect.isUniversalOrWeaponPassive = true;
        healingAlsoCleansesEffect.AddPassive(BattleTrigger.THIS_FIGHTER_USED_HEALING, "RemoveNegativeStatusesFromTarget");
        AddWeaponPassiveForFighter(healingAlsoCleansesEffect, MagicStrings.MONK);
        dictAllStatusEffectTemplates.Add(healingAlsoCleansesEffect.refName, healingAlsoCleansesEffect);

        StatusEffect strongerJoltedEffect = new StatusEffect();
        strongerJoltedEffect.refName = "status_stronger_jolted"; // Path of Storms
        strongerJoltedEffect.isHiddenStatus = true;
        strongerJoltedEffect.isUniversalOrWeaponPassive = true;
        strongerJoltedEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "SetupStrongerJolted");
        AddWeaponPassiveForFighter(strongerJoltedEffect, MagicStrings.DRUID);
        dictAllStatusEffectTemplates.Add(strongerJoltedEffect.refName, strongerJoltedEffect);

        StatusEffect apAtBattleStartEffect = new StatusEffect();
        apAtBattleStartEffect.refName = "status_ap_at_battle_start"; // Path of Flight
        apAtBattleStartEffect.isHiddenStatus = true;
        apAtBattleStartEffect.isUniversalOrWeaponPassive = true;
        apAtBattleStartEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "SetupEyeInTheSkyAtBattleStart");
        AddWeaponPassiveForFighter(apAtBattleStartEffect, MagicStrings.DRUID);
        dictAllStatusEffectTemplates.Add(apAtBattleStartEffect.refName, apAtBattleStartEffect);

        StatusEffect additionalMultihitAttacksEffect = new StatusEffect();
        additionalMultihitAttacksEffect.refName = "status_multihits_additional_hit"; // Path of Savagery
        additionalMultihitAttacksEffect.isHiddenStatus = true;
        additionalMultihitAttacksEffect.isUniversalOrWeaponPassive = true;
        additionalMultihitAttacksEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "EnterSabertoothForm");
        additionalMultihitAttacksEffect.AddPassive(BattleTrigger.CALCULATE_MULTIHIT_AMOUNT, "AdditionalHitFromMultiHittingAttacks");
        AddWeaponPassiveForFighter(additionalMultihitAttacksEffect, MagicStrings.DRUID);
        dictAllStatusEffectTemplates.Add(additionalMultihitAttacksEffect.refName, additionalMultihitAttacksEffect);


        StatusEffect joltedHitsAllEnemiesStatus = new StatusEffect();
        joltedHitsAllEnemiesStatus.refName = "status_jolted_hits_all_enemies"; // Path of Lightning
        joltedHitsAllEnemiesStatus.isHiddenStatus = true;
        joltedHitsAllEnemiesStatus.isUniversalOrWeaponPassive = true;
        joltedHitsAllEnemiesStatus.AddPassive(BattleTrigger.BATTLE_STARTED, "SetupJoltedHitsAllEnemies");
        AddWeaponPassiveForFighter(joltedHitsAllEnemiesStatus, MagicStrings.DRUID);
        dictAllStatusEffectTemplates.Add(joltedHitsAllEnemiesStatus.refName, joltedHitsAllEnemiesStatus);

        StatusEffect strongerRevengeEffect = new StatusEffect();
        strongerRevengeEffect.refName = "status_stronger_revenge"; // Path of Revenge
        strongerRevengeEffect.isHiddenStatus = true;
        strongerRevengeEffect.isUniversalOrWeaponPassive = true;
        strongerRevengeEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "EnterMammothForm");
        strongerRevengeEffect.AddPassive(BattleTrigger.THIS_FIGHTER_WAS_ATTACKED, "RevengeWeaponWasAttacked");
        AddWeaponPassiveForFighter(strongerRevengeEffect, MagicStrings.DRUID);
        dictAllStatusEffectTemplates.Add(strongerRevengeEffect.refName, strongerRevengeEffect);

        StatusEffect revengeFromWeaponEffect = new StatusEffect();
        revengeFromWeaponEffect.refName = "status_revenge_damage";
        revengeFromWeaponEffect.isHiddenStatus = true;
        revengeFromWeaponEffect.SetDamageModifiers(outgoingDamageMult: 1.25f);
        revengeFromWeaponEffect.maxStacks = 3;
        revengeFromWeaponEffect.AddPassive(BattleTrigger.MY_TURN_ENDED, "RemoveThisEffect");
        dictAllStatusEffectTemplates.Add(revengeFromWeaponEffect.refName, revengeFromWeaponEffect);

        // Universal Passives
        StatusEffect strongBasicAttacksEffect = new StatusEffect();
        strongBasicAttacksEffect.refName = "status_strong_basic_attacks"; // Empowered Attacks
        strongBasicAttacksEffect.isHiddenStatus = true;
        strongBasicAttacksEffect.isUniversalOrWeaponPassive = true;
        strongBasicAttacksEffect.AddPassive(BattleTrigger.PRE_BASIC_ATTACK_USE, "AddTemporaryDamageModifier");
        strongBasicAttacksEffect.passiveScriptArgs[(int)BattleTrigger.PRE_BASIC_ATTACK_USE] = "1.2";
        dictAllStatusEffectTemplates.Add(strongBasicAttacksEffect.refName, strongBasicAttacksEffect);
        allPerksList.Add(strongBasicAttacksEffect);

        StatusEffect secondImpactEffect = new StatusEffect();
        secondImpactEffect.refName = "status_second_basic_attack"; // 2nd Impact
        secondImpactEffect.isHiddenStatus = true;
        secondImpactEffect.isUniversalOrWeaponPassive = true;
        secondImpactEffect.AddPassive(BattleTrigger.CALCULATE_MULTIHIT_AMOUNT, "TryUseSecondImpact");
        secondImpactEffect.passiveScriptArgs[(int)BattleTrigger.CALCULATE_MULTIHIT_AMOUNT] = "1";
        dictAllStatusEffectTemplates.Add(secondImpactEffect.refName, secondImpactEffect);
        allPerksList.Add(secondImpactEffect);

        StatusEffect lifestealBasicAttacksEffect = new StatusEffect();
        lifestealBasicAttacksEffect.refName = "status_lifesteal_attacks"; // Lifesteal Attacks
        lifestealBasicAttacksEffect.isHiddenStatus = true;
        lifestealBasicAttacksEffect.isUniversalOrWeaponPassive = true;
        lifestealBasicAttacksEffect.AddPassive(BattleTrigger.POST_BASIC_ATTACK_USE, "HealSelfByPercentage");
        lifestealBasicAttacksEffect.passiveScriptArgs[(int)BattleTrigger.POST_BASIC_ATTACK_USE] = "0.1";
        dictAllStatusEffectTemplates.Add(lifestealBasicAttacksEffect.refName, lifestealBasicAttacksEffect);
        allPerksList.Add(lifestealBasicAttacksEffect);

        StatusEffect APOnBasicAttackEffect = new StatusEffect();
        APOnBasicAttackEffect.refName = "status_ap_on_basic_attack"; // Energized Attacks
        APOnBasicAttackEffect.isHiddenStatus = true;
        APOnBasicAttackEffect.isUniversalOrWeaponPassive = true;
        dictAllStatusEffectTemplates.Add(APOnBasicAttackEffect.refName, APOnBasicAttackEffect);
        allPerksList.Add(APOnBasicAttackEffect);

        StatusEffect APOnBattleStartEffect = new StatusEffect();
        APOnBattleStartEffect.refName = "status_ap_on_battle_start"; // Energized Start
        APOnBattleStartEffect.isHiddenStatus = true;
        APOnBattleStartEffect.isUniversalOrWeaponPassive = true;
        APOnBattleStartEffect.AddPassive(BattleTrigger.BATTLE_STARTED, "GainAP");
        APOnBattleStartEffect.passiveScriptArgs[(int)BattleTrigger.BATTLE_STARTED] = "1";
        dictAllStatusEffectTemplates.Add(APOnBattleStartEffect.refName, APOnBattleStartEffect);
        allPerksList.Add(APOnBattleStartEffect);

        StatusEffect APEachTurnEffect = new StatusEffect();
        APEachTurnEffect.refName = "status_ap_each_turn"; // Energized Turn
        APEachTurnEffect.isHiddenStatus = true;
        APEachTurnEffect.isUniversalOrWeaponPassive = true;
        APEachTurnEffect.AddPassive(BattleTrigger.MY_TURN_STARTED, "GainAP");
        APEachTurnEffect.passiveScriptArgs[(int)BattleTrigger.MY_TURN_STARTED] = "1";
        dictAllStatusEffectTemplates.Add(APEachTurnEffect.refName, APEachTurnEffect);
        allPerksList.Add(APEachTurnEffect);

        StatusEffect APOnTakeDamageEffect = new StatusEffect();
        APOnTakeDamageEffect.refName = "status_ap_on_take_damage"; // No Pain No Gain
        APOnTakeDamageEffect.isHiddenStatus = true;
        APOnTakeDamageEffect.isUniversalOrWeaponPassive = true;
        APOnTakeDamageEffect.AddPassive(BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE, "GainAP");
        APOnTakeDamageEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE] = "1";
        dictAllStatusEffectTemplates.Add(APOnTakeDamageEffect.refName, APOnTakeDamageEffect);
        allPerksList.Add(APOnTakeDamageEffect);

        StatusEffect survivorEffect = new StatusEffect();
        survivorEffect.refName = "status_survivor"; // Survivor
        survivorEffect.isHiddenStatus = true;
        survivorEffect.isUniversalOrWeaponPassive = true;
        survivorEffect.AddPassive(BattleTrigger.PRE_TAKING_DAMAGE, "TryUseSurvivor");
        survivorEffect.passiveScriptArgs[(int)BattleTrigger.PRE_TAKING_DAMAGE] = "0.75";
        dictAllStatusEffectTemplates.Add(survivorEffect.refName, survivorEffect);
        allPerksList.Add(survivorEffect);


        StatusEffect secondChanceEffect = new StatusEffect();
        secondChanceEffect.refName = "status_second_chance"; // Second Chance
        secondChanceEffect.isHiddenStatus = true;
        secondChanceEffect.isUniversalOrWeaponPassive = true;
        dictAllStatusEffectTemplates.Add(secondChanceEffect.refName, secondChanceEffect);
        allPerksList.Add(secondChanceEffect);
        
        StatusEffect aegisProtectionEffect = new StatusEffect();
        aegisProtectionEffect.refName = "status_aegis_protection"; // Aegis Protection
        aegisProtectionEffect.isHiddenStatus = true;
        aegisProtectionEffect.isUniversalOrWeaponPassive = true;
        aegisProtectionEffect.AddPassive(BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE, "TryUseAegisProtection");
        aegisProtectionEffect.passiveScriptArgs[(int)BattleTrigger.THIS_FIGHTER_TAKES_DAMAGE] = "aegis_protection_used";
        dictAllStatusEffectTemplates.Add(aegisProtectionEffect.refName, aegisProtectionEffect);
        allPerksList.Add(aegisProtectionEffect);

        StatusEffect armoredGuardEffect = new StatusEffect();
        armoredGuardEffect.refName = "status_armored_guard"; // Armored Guard
        armoredGuardEffect.isHiddenStatus = true;
        armoredGuardEffect.isUniversalOrWeaponPassive = true;
        armoredGuardEffect.AddPassive(BattleTrigger.BASIC_GUARD_USED, "GainArmor");
        armoredGuardEffect.passiveScriptArgs[(int)BattleTrigger.BASIC_GUARD_USED] = "10";
        dictAllStatusEffectTemplates.Add(armoredGuardEffect.refName, armoredGuardEffect);
        allPerksList.Add(armoredGuardEffect);

        StatusEffect woundExpertEffect = new StatusEffect();
        woundExpertEffect.refName = "status_wound_expert"; // Wound Expert
        woundExpertEffect.isHiddenStatus = true;
        woundExpertEffect.isUniversalOrWeaponPassive = true;
        woundExpertEffect.AddPassive(BattleTrigger.PRE_DEALING_DAMAGE, "DealMoreDamageToWoundedTargets");
        woundExpertEffect.passiveScriptArgs[(int)BattleTrigger.PRE_DEALING_DAMAGE] = "1.2";
        dictAllStatusEffectTemplates.Add(woundExpertEffect.refName, woundExpertEffect);
        allPerksList.Add(woundExpertEffect);

        StatusEffect criticalExpertEffect = new StatusEffect();
        criticalExpertEffect.refName = "status_critical_expert"; // Critical Expert
        criticalExpertEffect.isHiddenStatus = true;
        criticalExpertEffect.isUniversalOrWeaponPassive = true;
        dictAllStatusEffectTemplates.Add(criticalExpertEffect.refName, criticalExpertEffect);
        allPerksList.Add(criticalExpertEffect);

        StatusEffect deathwishEffect = new StatusEffect();
        deathwishEffect.refName = "status_deathwish"; // Deathwish
        deathwishEffect.isHiddenStatus = true;
        deathwishEffect.isUniversalOrWeaponPassive = true;
        deathwishEffect.AddPassive(BattleTrigger.PRE_DEALING_DAMAGE, "IncreaseDamageWhenLowHealth");
        deathwishEffect.passiveScriptArgs[(int)BattleTrigger.PRE_DEALING_DAMAGE] = "1.25";
        dictAllStatusEffectTemplates.Add(deathwishEffect.refName, deathwishEffect);
        allPerksList.Add(deathwishEffect);
    }

    public static StatusEffect GetStatusEffectFromTemplate(string templateName)
    {
        if (!dictAllStatusEffectTemplates.TryGetValue(templateName, out StatusEffect template))
        {
            return null;
        }

        StatusEffect status = new StatusEffect();
        status.CopyFromTemplate(template);

        return status;
    }

    private static void AddWeaponPassiveForFighter(StatusEffect statusEffect, string FighterName)
    {
        if (!dictAllWeaponPassivesPerFighter.ContainsKey(FighterName)) return;

        dictAllWeaponPassivesPerFighter[FighterName].Add(statusEffect);
    }

    public static List<StatusEffect> GetWeaponPassivesForFighter(string FighterName)
    {
        if (!dictAllWeaponPassivesPerFighter.ContainsKey(FighterName)) return null;

        return dictAllWeaponPassivesPerFighter[FighterName];
    }
}