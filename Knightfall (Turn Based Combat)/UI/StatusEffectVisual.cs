using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;

public class StatusEffectVisual : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string refName;
    public Image statusIcon;
    public Image statusBG;
    public Image durationRadialFill;
    public TextMeshProUGUI stackCountText;
    public bool isActive;

    public bool isPartOfActiveHeroDisplay;

    public void SetupStatusEffectVisual(StatusEffect se)
    {
        isActive = true;
        refName = se.refName;
        
        Sprite iconSprite = SpriteManager.GetSprite(se.spriteRef);
        if (iconSprite != null)
        {
            statusIcon.sprite = iconSprite;
            statusIcon.rectTransform.sizeDelta = se.size;
            statusIcon.transform.localPosition = se.offset;
            statusBG.color = GetColorFromRGBInts(se.bgColorInRGB);
        }

        if (se.numStacks > 1) stackCountText.text = se.numStacks.ToString(); 
        else stackCountText.text = "";

        durationRadialFill.fillAmount = 1;

        transform.localScale = Vector3.zero;
        gameObject.SetActive(true);
    }

    public Color GetColorFromRGBInts(Vector3Int rgb)
    {
        return new Color(rgb.x / 255f, rgb.y / 255f, rgb.z / 255f, 1f);
    }

    public void CopyDataFromExistingStatusEffectVisual(StatusEffectVisual sev)
    {
        if (sev.isActive)
        {
            isActive = true;
            refName = sev.refName;
            statusIcon.sprite = sev.statusIcon.sprite;
            stackCountText.text = sev.stackCountText.text;
            statusBG.color = sev.statusBG.color;

            durationRadialFill.fillAmount = sev.durationRadialFill.fillAmount;

            transform.localScale = Vector3.one * 0.8f;
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void TryUpdateRadialFillFromStatus(StatusEffect status)
    {
        if (!status.hasDuration)
        {
            Debug.Log("Status " + status.refName + " does not have duration");
            return;
        }

        //Debug.Log("Fill amount : " + (float)status.turnsActive / status.duration);

        float fillAmount = 1 - ((float)status.turnsActive / status.duration);
        durationRadialFill.fillAmount = fillAmount;
    }

    public IEnumerator ScaleStatusEffectVisualInCoroutine()
    {
        LeanTween.scale(gameObject, Vector3.one * 1.25f, 0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
        yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
        LeanTween.scale(gameObject, Vector3.one * 0.8f, 0.025f / BattleManager.singleton.MasterGameSpeedMultiplier);
        yield return new WaitForSeconds(0.025f / BattleManager.singleton.MasterGameSpeedMultiplier);
        yield return new WaitForSeconds(0.05f / BattleManager.singleton.MasterGameSpeedMultiplier);
    }

    public IEnumerator ScaleStatusEffectVisualOutCoroutine()
    {
        LeanTween.scale(gameObject, Vector3.zero, 0.1f);
        yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
        gameObject.SetActive(false);
        yield return new WaitForSeconds(0.05f / BattleManager.singleton.MasterGameSpeedMultiplier);
    }

    public IEnumerator UpdateStackCount(int newStackCount)
    {
        if (newStackCount > 1)
        {
            stackCountText.text = newStackCount.ToString();
            PlayStackCountPunchyAnimation();
            yield return new WaitForSeconds(0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
        }
        else stackCountText.text = "";
    }

    private void PlayStackCountPunchyAnimation()
    {
        transform.localScale = Vector3.one * 1.25f;
        LeanTween.scale(gameObject, Vector3.one * 0.8f, 0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);


        stackCountText.transform.localScale = Vector3.one * 1.25f;
        LeanTween.scale(stackCountText.gameObject, Vector3.one * 0.8f, 0.1f / BattleManager.singleton.MasterGameSpeedMultiplier);
    }

    public void DisableStatusEffectVisual()
    {
        isActive = false;
        refName = "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        string statusDescDisplayNameRef = refName + StringManager.NAME;
        string statusDescRefName = refName + StringManager.DESCRIPTION;
        Vector3 tooltipPos = new Vector3(950f, transform.position.y, 0);
        if (isPartOfActiveHeroDisplay)
        {
            tooltipPos = new Vector3(510f, 190f, 0);
            BattleUI.singleton.keywordTooltip.isDisplayingStatusFromActiveHeroElements = true;
        }
        BattleUI.singleton.keywordTooltip.SetupTooltip(StringManager.GetString(statusDescDisplayNameRef), StringManager.GetString(statusDescRefName), tooltipPos);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        BattleUI.singleton.keywordTooltip.DisableTooltip();
    }
}