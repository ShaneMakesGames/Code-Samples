using UnityEngine;

public class BaseCustomizationUI : MonoBehaviour
{
    public MainMenuUIScreens myScreenType;
    public GameObject parentObj;
    public RectTransform parentRT;
    //public CanvasGroup myCG;
    public bool hasFocus;

    public const float FADE_ANIM_TIME = 0.15f;

    public virtual void Initialize()
    {

    }

    public virtual void OpenMenu()
    {
        hasFocus = true;
        parentObj.SetActive(true);
    }

    public virtual void CloseMenu()
    {
        hasFocus = false;
        parentObj.SetActive(false);
    }

    public virtual void MoveCursorY(int moveDirection)
    {

    }

    public virtual void MoveCursorX(int moveDirection)
    {

    }

    public virtual void OnScrollSecondary()
    {

    }

    public virtual void OnConfirm()
    {

    }

    public virtual void OnCancel()
    {

    }

    public virtual void OnPlay()
    {

    }

    public virtual void OnReset()
    {

    }

    public virtual void OnInfo()
    {

    }

    public virtual bool CanScroll()
    {
        return false;
    }
}