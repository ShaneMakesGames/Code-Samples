using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurnOrderContainer : MonoBehaviour
{
    public Image fighterPortrait;
    public Image containerBG;
    public TextMeshProUGUI fighterNameText;

    public Color friendlyColor;
    public Color enemyColor;

    public void UpdateFromFighterData(Fighter fighter)
    {
        fighterNameText.text = fighter.displayName;
        //fighterPortrait.sprite = fighter.portraitSprite;

        if (fighter.myFaction == Faction.PLAYER) containerBG.color = friendlyColor;
        else containerBG.color = enemyColor;
    }
}