using System.Reflection;
using UnityEngine;

public enum AnimalForm
{
    SABERTOOTH,
    MAMMOTH,
    EAGLE,
    COUNT
}

public class DruidFighter : Fighter
{
    [Header("Druid Specific")]
    public AnimalForm myForm;

    public override void Initialize()
    {
        base.Initialize();
        AddNewStatusEffectInstantly("status_revenge");
    }

    public override void OnTurnStarted()
    {
        BattleManager.AddCoroutineToQueue(BattleUI.singleton.UpdateDruidForm(this));

        if (myForm != AnimalForm.COUNT) UpdateSkillUIButtonsWithBonusDescriptions();

        base.OnTurnStarted();
    }

    private void UpdateSkillUIButtonsWithBonusDescriptions()
    {
        for (int i = 0; i < BattleUI.singleton.AllSkillButtonsList.Count; i++)
        {
            if (skillLoadout.Count < i) return;

            DruidSkill druidSkill = skillLoadout[i] as DruidSkill;
            if (druidSkill == null) continue;
            if (myForm != druidSkill.additionalEffectInThisForm) continue;
            BattleUI.singleton.AllSkillButtonsList[i].SetDescriptionText(druidSkill.refName + StringManager.BONUS_DESCRIPTION);
        }
    }

    public override void UseSkill(Skill skill)
    {
        DruidSkill druidSkill = skill as DruidSkill;
        if (druidSkill != null)
        {
            TryAdditionalSkillLogic(druidSkill, true);
        }
        
        base.UseSkill(skill);

        if (druidSkill != null)
        {
            TryAdditionalSkillLogic(druidSkill, false);

            if (druidSkill.changeForms) ChangeForm(druidSkill.formToEnter);
        }
    }

    public void TryAdditionalSkillLogic(DruidSkill druidSkill, bool beforeSkillLogic)
    {
        if (druidSkill.runBeforeSkillLogic == beforeSkillLogic && myForm == druidSkill.additionalEffectInThisForm)
        {
            if (!string.IsNullOrEmpty(druidSkill.additionalEffectFunction))
            {
                MethodInfo runscript = CustomFunctions.TryGetMethod(typeof(DruidCustomEffectFunctions), druidSkill.additionalEffectFunction);
                object[] paramList = new object[3];
                paramList[0] = this;
                paramList[1] = druidSkill;
                paramList[2] = druidSkill.customFunctionArgs;
                runscript.Invoke(null, paramList);
            }
        }
    }

    public void ChangeForm(AnimalForm newForm, bool gainAP = true)
    {
        if (myForm == newForm) return;

        myForm = newForm;

        // Play Animation
        BattleManager.AddCoroutineToQueue(BattleUI.singleton.UpdateDruidForm(this, playAnimation: true));
        if (gainAP) BattleManager.AddCoroutineToQueue(GainAP(1));

        switch (newForm)
        {
            case AnimalForm.SABERTOOTH:
                TryRemoveStatusEffectByName(MagicStrings.MAMMOTH_PASSIVE_STATUS);
                TryRemoveStatusEffectByName(MagicStrings.EAGLE_PASSIVE_STATUS);
                AddNewStatusEffectInstantly(MagicStrings.SABERTOOTH_PASSIVE_STATUS);
                break;
            case AnimalForm.MAMMOTH:
                TryRemoveStatusEffectByName(MagicStrings.SABERTOOTH_PASSIVE_STATUS);
                TryRemoveStatusEffectByName(MagicStrings.EAGLE_PASSIVE_STATUS);
                AddNewStatusEffectInstantly(MagicStrings.MAMMOTH_PASSIVE_STATUS);
                break;
            case AnimalForm.EAGLE:
                TryRemoveStatusEffectByName(MagicStrings.SABERTOOTH_PASSIVE_STATUS);
                TryRemoveStatusEffectByName(MagicStrings.MAMMOTH_PASSIVE_STATUS);
                AddNewStatusEffectInstantly(MagicStrings.EAGLE_PASSIVE_STATUS);
                break;
            case AnimalForm.COUNT:
                TryRemoveStatusEffectByName(MagicStrings.SABERTOOTH_PASSIVE_STATUS);
                TryRemoveStatusEffectByName(MagicStrings.MAMMOTH_PASSIVE_STATUS);
                TryRemoveStatusEffectByName(MagicStrings.EAGLE_PASSIVE_STATUS);
                break;
        }
    }

    public override void CleanUp()
    {
        base.CleanUp();

        ChangeForm(AnimalForm.COUNT);
    }
}