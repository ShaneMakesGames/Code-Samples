using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FooterInputContainer : MonoBehaviour
{
    private bool isActive;

    public GameObject parent;
    public Image inputImage;
    public TextMeshProUGUI inputText;

    public GameObject fillElements;
    public Image holdFill;

    public Color holdColor;

    public void SetVisibility(bool state)
    {
        isActive = state;
        parent.SetActive(state);
    }

    public bool IsActive()
    {
        return isActive;
    }

    public void SetInputSprite(Sprite sprite)
    {
        inputImage.sprite = sprite;
    }

    public void SetActionText(string text)
    {
        inputText.text = text;
    }

    public void SetFillElementsDisplayState(bool state)
    {
        fillElements.SetActive(state);
        if (state)
        {
            inputImage.color = holdColor;
            inputText.color = holdColor;
        }
        else
        {
            inputImage.color = Color.white;
            inputText.color = Color.white;
        }
    }

    public void SetHoldFillAmount(float percent)
    {
        holdFill.fillAmount = percent;
    }
}