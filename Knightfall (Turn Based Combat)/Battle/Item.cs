using UnityEngine;

public enum ItemTypes
{
    HEAL,
    AP_GAIN,
    REVIVE,
    COUNT
}

[System.Serializable]
public class Item
{
    public ItemTypes myItemType;
    public int chargesRemaining;

    public const float PERCENT_HEALTH_TO_RECOVER_FROM_HEALING_ITEM = 0.3f;
    public const int AP_TO_GAIN = 3;
    public const float PERCENT_HEALTH_TO_RECOVER_FROM_REVIVE_ITEM = 0.4f;

    public bool CanUseItemOnTarget(Fighter target)
    {
        if (chargesRemaining <= 0) return false;

        if (myItemType == ItemTypes.HEAL && target.currentHealth == target.maxHealth) return false;
        if (myItemType == ItemTypes.AP_GAIN && target.currentAP == Fighter.MAX_AP) return false;
        if (myItemType == ItemTypes.REVIVE && target.currentHealth > 0) return false;

        return true;
    }

    public void UseItem(Fighter target)
    {
        switch (myItemType)
        {
            case ItemTypes.HEAL:
                UseHealingItem(target);
                break;
            case ItemTypes.AP_GAIN:
                UseAPItem(target);
                break;
            case ItemTypes.REVIVE:
                UseReviveItem(target);
                break;
        }

        chargesRemaining--;

        BattleUI.UpdateSelectedItemButtonsQuantityText();
    }

    private void UseHealingItem(Fighter target)
    {
        // Heals a percentage of their max health

        int healthToRecover = Mathf.RoundToInt(target.maxHealth * PERCENT_HEALTH_TO_RECOVER_FROM_HEALING_ITEM);
        target.RestoreHealth(healthToRecover);
    }

    private void UseAPItem(Fighter target)
    {
        BattleManager.AddCoroutineToPriorityQueue(target.GainAP(AP_TO_GAIN));       
    }

    private void UseReviveItem(Fighter target)
    {
        // Revives them and restore 30% health
        target.ReviveAndRestoreHealth(PERCENT_HEALTH_TO_RECOVER_FROM_REVIVE_ITEM);
    }
}