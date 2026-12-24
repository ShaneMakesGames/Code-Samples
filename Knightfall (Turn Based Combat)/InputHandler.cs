using UnityEngine;
using UnityEngine.InputSystem;

public enum InputType
{
    KEYBOARD,
    MOUSE,
    GAMEPAD
}

public enum InputAction
{
    CONFIRM,
    CANCEL,
    PLAY,
    RESET,
    SCROLL_PRIMARY_LEFT,
    SCROLL_PRIMARY_RIGHT,
    SCROLL_SECONDARY_LEFT,
    SCROLL_SECONDARY_RIGHT,
    INFO,
    COUNT
}

public class InputHandler : MonoBehaviour
{
    public Mouse mouse;
    public Pointer pointer;

    public Gamepad gamepad;
    public string gamepadDisplayName;
    public bool isGamepadDisconnected;

    public float lastTimeCursorMoved;
    public const float CURSOR_MOVEMENT_COOLDOWN_TIME = 0.2f; // Time between cursor movements when holding a direction on the thumbstick

    private bool playInputHeldLastFrame;
    private bool playInputHeldThisFrame;
    private float timeAtPlayInputHeld;

    private bool resetInputHeldLastFrame;
    private bool resetInputHeldThisFrame;
    private float timeAtResetInputHeld;

    private bool holdInputOnLockout;
    public const float HOLD_INPUT_TIME = 0.375f;

    public static InputType currentInputType;
    [Header("Keyboard")]
    public Sprite keyboardPlaySprite;
    public Sprite keyboardResetSprite;
    public Sprite keyboardConfirmSprite;
    public Sprite keyboardCancelSprite;
    public Sprite keyboardScrollPrimaryLeft;
    public Sprite keyboardScrollPrimaryRight;
    public Sprite keyboardScrollSecondaryLeft;
    public Sprite keyboardScrollSecondaryRight;
    public Sprite keyboardInfoSprite;

    [Header("Mouse")]
    public Sprite mouseConfirmSprite;
    public Sprite mouseCancelSprite;

    [Header("Gamepad")]
    public Sprite gamepadPlaySprite;
    public Sprite gamepadResetSprite;
    public Sprite gamepadConfirmSprite;
    public Sprite gamepadCancelSprite;
    public Sprite gamepadScrollPrimaryLeft;
    public Sprite gamepadScrollPrimaryRight;
    public Sprite gamepadScrollSecondaryLeft;
    public Sprite gamepadScrollSecondaryRight;
    public Sprite gamepadInfoSprite;

    private static Sprite[] keyboardSpriteArray;
    private static Sprite[] mouseSpriteArray;
    private static Sprite[] gamepadSpriteArray;

    #region Singleton

    public static InputHandler singleton;

    private void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
            Initialize();
        }
        else Destroy(this.gameObject);

        currentInputType = InputType.GAMEPAD;
    }

    #endregion

    private void Initialize()
    {
        mouse = Mouse.current;
        pointer = Pointer.current;

        gamepad = Gamepad.current;
        if (gamepad == null) isGamepadDisconnected = true;
        else gamepadDisplayName = gamepad.displayName;

        // Handles controller disconnect & reconnect
        InputSystem.onDeviceChange += (device, change) =>
        {
            switch (change)
            {
                case InputDeviceChange.Added:
                    if (gamepad != null) break;
                    isGamepadDisconnected = false;
                    gamepad = Gamepad.current;
                    gamepadDisplayName = gamepad.displayName;
                    break;

                case InputDeviceChange.Removed:
                    isGamepadDisconnected = true;
                    gamepad = null;
                    break;
            }
        };

        InitializeSpriteArrays();
    }

    private void InitializeSpriteArrays()
    {
        keyboardSpriteArray = new Sprite[(int)InputAction.COUNT];
        keyboardSpriteArray[(int)InputAction.CONFIRM] = keyboardConfirmSprite;
        keyboardSpriteArray[(int)InputAction.CANCEL] = keyboardCancelSprite;
        keyboardSpriteArray[(int)InputAction.PLAY] = keyboardPlaySprite;
        keyboardSpriteArray[(int)InputAction.RESET] = keyboardResetSprite;
        keyboardSpriteArray[(int)InputAction.SCROLL_PRIMARY_LEFT] = keyboardScrollPrimaryLeft;
        keyboardSpriteArray[(int)InputAction.SCROLL_PRIMARY_RIGHT] = keyboardScrollPrimaryRight;
        keyboardSpriteArray[(int)InputAction.SCROLL_SECONDARY_LEFT] = keyboardScrollSecondaryLeft;
        keyboardSpriteArray[(int)InputAction.SCROLL_SECONDARY_RIGHT] = keyboardScrollSecondaryRight;
        keyboardSpriteArray[(int)InputAction.INFO] = keyboardInfoSprite;

        mouseSpriteArray = new Sprite[(int)InputAction.COUNT];
        mouseSpriteArray[(int)InputAction.CONFIRM] = mouseConfirmSprite;
        mouseSpriteArray[(int)InputAction.CANCEL] = mouseCancelSprite;
        mouseSpriteArray[(int)InputAction.PLAY] = keyboardPlaySprite;
        mouseSpriteArray[(int)InputAction.RESET] = keyboardResetSprite;
        mouseSpriteArray[(int)InputAction.SCROLL_PRIMARY_LEFT] = keyboardScrollPrimaryLeft;
        mouseSpriteArray[(int)InputAction.SCROLL_PRIMARY_RIGHT] = keyboardScrollPrimaryRight;
        mouseSpriteArray[(int)InputAction.SCROLL_SECONDARY_LEFT] = keyboardScrollSecondaryLeft;
        mouseSpriteArray[(int)InputAction.SCROLL_SECONDARY_RIGHT] = keyboardScrollSecondaryRight;
        mouseSpriteArray[(int)InputAction.INFO] = keyboardInfoSprite;

        gamepadSpriteArray = new Sprite[(int)InputAction.COUNT];
        gamepadSpriteArray[(int)InputAction.CONFIRM] = gamepadConfirmSprite;
        gamepadSpriteArray[(int)InputAction.CANCEL] = gamepadCancelSprite;
        gamepadSpriteArray[(int)InputAction.PLAY] = gamepadPlaySprite;
        gamepadSpriteArray[(int)InputAction.RESET] = gamepadResetSprite;
        gamepadSpriteArray[(int)InputAction.SCROLL_PRIMARY_LEFT] = gamepadScrollPrimaryLeft;
        gamepadSpriteArray[(int)InputAction.SCROLL_PRIMARY_RIGHT] = gamepadScrollPrimaryRight;
        gamepadSpriteArray[(int)InputAction.SCROLL_SECONDARY_LEFT] = gamepadScrollSecondaryLeft;
        gamepadSpriteArray[(int)InputAction.SCROLL_SECONDARY_RIGHT] = gamepadScrollSecondaryRight;
        gamepadSpriteArray[(int)InputAction.INFO] = gamepadInfoSprite;
    }

    public static Sprite GetInputSpriteFromAction(InputType inputType, InputAction action)
    {
        if (inputType == InputType.KEYBOARD) return keyboardSpriteArray[(int)action];
        if (inputType == InputType.MOUSE) return mouseSpriteArray[(int)action];
        if (inputType == InputType.GAMEPAD) return gamepadSpriteArray[(int)action];

        Debug.LogError("Input Action " + action + " does not have an associated sprite for Input Type " + inputType);
        return null;
    }

    public void TryUpdateInputType(InputType inputType)
    {
        if (currentInputType == inputType) return;
        currentInputType = inputType;

        MainMenuManager.UpdateInputSprites(currentInputType);
        BattleUI.UpdateInputSprites(currentInputType);
    }

    void Update()
    {
        HandleInput();    
    }

    private void HandleInput()
    {
        playInputHeldLastFrame = playInputHeldThisFrame;
        playInputHeldThisFrame = false;

        resetInputHeldLastFrame = resetInputHeldThisFrame;
        resetInputHeldThisFrame = false;

        // Mouse
        if (pointer.delta.ReadValue() != Vector2.zero)
        {
            TryUpdateInputType(InputType.MOUSE);
        }
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            TryUpdateInputType(InputType.MOUSE);
            return;
        }
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            OnCancel();
            TryUpdateInputType(InputType.MOUSE);
            return;
        }

        // Keyboard
        if (Input.GetKeyDown(KeyCode.Return))
        {
            OnConfirm();
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (MainMenuManager.isActive)
            {
                OnCancel();
            }
            else if (BattleUI.targetingForUniversalAction || BattleUI.isSelectingItems || BattleUI.isSelectingSkills || BattleUI.targetingModeActive)
            {
                OnCancel();
            }
            else
            {
                OnPause();
            }

            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            OnPlay();
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            OnReset();
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            OnScrollPrimary(-1);
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnScrollPrimary(1);
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            OnScrollSecondary(-1);
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            OnScrollSecondary(1);
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt))
        {
            // Toggle Info Display
            OnInfo();
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }

        if (HandleKeyboardMoveInputs())
        {
            lastTimeCursorMoved = Time.time;
            TryUpdateInputType(InputType.KEYBOARD);
            return;
        }

        // Gamepad
        if (isGamepadDisconnected) return;

        if (gamepad.buttonSouth.wasPressedThisFrame)
        {
            OnConfirm();
            TryUpdateInputType(InputType.GAMEPAD);
        }
        if (gamepad.buttonEast.wasPressedThisFrame)
        {
            OnCancel();
            TryUpdateInputType(InputType.GAMEPAD);
        }
        if (gamepad.buttonWest.isPressed)
        {
            OnPlay();
            TryUpdateInputType(InputType.GAMEPAD);
        }
        if (gamepad.buttonNorth.isPressed)
        {
            OnReset();
            TryUpdateInputType(InputType.GAMEPAD);
        }

        if (gamepad.selectButton.wasPressedThisFrame)
        {
            OnInfo();
            TryUpdateInputType(InputType.GAMEPAD);
        }

        if (gamepad.leftShoulder.wasPressedThisFrame)
        {
            OnScrollPrimary(-1);
            TryUpdateInputType(InputType.GAMEPAD);
            return;
        }
        if (gamepad.rightShoulder.wasPressedThisFrame)
        {
            OnScrollPrimary(1);
            TryUpdateInputType(InputType.GAMEPAD);
            return;
        }
        if (gamepad.leftTrigger.wasPressedThisFrame)
        {
            OnScrollSecondary(-1);
            TryUpdateInputType(InputType.GAMEPAD);
            return;
        }
        if (gamepad.rightTrigger.wasPressedThisFrame)
        {
            OnScrollSecondary(1);
            TryUpdateInputType(InputType.GAMEPAD);
            return;
        }
        if (gamepad.startButton.wasPressedThisFrame)
        {
            OnPause();
            TryUpdateInputType(InputType.GAMEPAD);
            return;
        }

        if (HandleGamepadMoveInputs())
        {
            lastTimeCursorMoved = Time.time;
            TryUpdateInputType(InputType.GAMEPAD);
        }
    }

    private void LateUpdate()
    {
        HandleHoldInputs();
    }

    private void HandleHoldInputs()
    {
        if (MainMenuManager.singleton.playContainer.IsActive())
        {
            if (!playInputHeldLastFrame && playInputHeldThisFrame) // Started Holding Play Input
            {
                timeAtPlayInputHeld = Time.time;
                MainMenuManager.singleton.playContainer.SetFillElementsDisplayState(true);
                return;
            }

            if (playInputHeldLastFrame && playInputHeldThisFrame && !holdInputOnLockout) // Continued Holding Play Input
            {
                float percent = (Time.time - timeAtPlayInputHeld) / HOLD_INPUT_TIME;
                MainMenuManager.singleton.playContainer.SetHoldFillAmount(percent);

                if (percent >= 1)
                {
                    MainMenuManager.OnPlay();
                    MainMenuManager.singleton.playContainer.SetFillElementsDisplayState(false);
                    MainMenuManager.singleton.playContainer.SetHoldFillAmount(0);

                    holdInputOnLockout = true;
                    timeAtPlayInputHeld = Time.time;
                }
                return;
            }

            if (playInputHeldLastFrame && !playInputHeldThisFrame) // Stopped Holding Play Input
            {
                MainMenuManager.singleton.playContainer.SetFillElementsDisplayState(false);
                holdInputOnLockout = false;
            }
        }

        if (MainMenuManager.singleton.resetContainer.IsActive())
        {
            if (!resetInputHeldLastFrame && resetInputHeldThisFrame) // Started Holding Reset Input
            {
                timeAtResetInputHeld = Time.time;
                MainMenuManager.singleton.resetContainer.SetFillElementsDisplayState(true);
                return;
            }

            if (resetInputHeldLastFrame && resetInputHeldThisFrame && !holdInputOnLockout) // Continued Holding Reset Input
            {
                float percent = (Time.time - timeAtResetInputHeld) / HOLD_INPUT_TIME;
                MainMenuManager.singleton.resetContainer.SetHoldFillAmount(percent);

                if (percent >= 1)
                {
                    MainMenuManager.OnReset();
                    MainMenuManager.singleton.resetContainer.SetFillElementsDisplayState(false);
                    MainMenuManager.singleton.resetContainer.SetHoldFillAmount(0);

                    holdInputOnLockout = true;
                    timeAtPlayInputHeld = Time.time;
                }
                return;
            }

            if (resetInputHeldLastFrame && !resetInputHeldThisFrame) // Stopped Holding Reset Input
            {
                MainMenuManager.singleton.resetContainer.SetFillElementsDisplayState(false);
                holdInputOnLockout = false;
            }
        }
    }

    private bool HandleKeyboardMoveInputs()
    {
        // Press Inputs
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            OnMoveCursorY(-1);
            return true;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            OnMoveCursorY(1);
            return true;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            OnMoveCursorX(-1);
            return true;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            OnMoveCursorX(1);
            return true;
        }

        if (Time.time - lastTimeCursorMoved < CURSOR_MOVEMENT_COOLDOWN_TIME) return false;

        // Held Inputs
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            OnMoveCursorY(-1);
            return true;
        }
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            OnMoveCursorY(1);
            return true;
        }
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            OnMoveCursorX(-1);
            return true;
        }
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            OnMoveCursorX(1);
            return true;
        }

        return false;
    }

    public void OnConfirm()
    {
        if (MainMenuManager.isActive)
        {
            MainMenuManager.OnConfirm();
        }
        else if (PauseMenu.isPaused)
        {
            PauseMenu.singleton.OnConfirm();
        }
        else
        {
            BattleManager.OnConfirm();
        }
    }

    public void OnCancel()
    {
        if (MainMenuManager.isActive)
        {
            MainMenuManager.OnCancel();
        }
        else if (PauseMenu.isPaused)
        {
            PauseMenu.singleton.CloseMenu();
        }
        else
        {
            BattleManager.OnCancel();
        }
    }

    public void OnPlay()
    {
        if (MainMenuManager.isActive)
        {
            playInputHeldThisFrame = true;
        }
    }

    public void OnReset()
    {
        if (MainMenuManager.isActive)
        {
            resetInputHeldThisFrame = true;
        }
    }

    public void OnInfo()
    {
        if (MainMenuManager.isActive)
        {
            MainMenuManager.OnInfo();
        }
    }

    public void OnPause()
    {
        if (!BattleManager.isBattleActive) return;

        if (!PauseMenu.isPaused) PauseMenu.singleton.OpenMenu();
        else PauseMenu.singleton.CloseMenu();
    }

    public void OnScrollPrimary(int scrollDirection)
    {
        if (!MainMenuManager.isActive) return;
        
        MainMenuManager.OnScrollPrimary(scrollDirection);
    }

    public void OnScrollSecondary(int scrollDirection)
    {
        if (!MainMenuManager.isActive) return;

        MainMenuManager.OnScrollSecondary(scrollDirection);
    }

    public void OnMoveCursorY(int moveDirection)
    {
        if (MainMenuManager.isActive)
        {
            MainMenuManager.MoveCursorY(moveDirection);
        }
        else if (PauseMenu.isPaused)
        {
            PauseMenu.singleton.MoveCursor(moveDirection);
        }
        else
        {
            BattleUI.MoveCursorY(moveDirection);
        }
    }

    public void OnMoveCursorX(int moveDirection)
    {
        if (MainMenuManager.isActive)
        {
            MainMenuManager.MoveCursorX(moveDirection);
        }
        else
        {
            BattleUI.MoveCursorX(moveDirection);
        }
    }

    private bool HandleGamepadMoveInputs()
    {
        // Press Inputs
        if (gamepad.leftStick.up.wasPressedThisFrame || gamepad.dpad.up.wasPressedThisFrame)
        {
            OnMoveCursorY(-1);
            return true;
        }
        if (gamepad.leftStick.down.wasPressedThisFrame || gamepad.dpad.down.wasPressedThisFrame)
        {
            OnMoveCursorY(1);
            return true;
        }
        if (gamepad.leftStick.left.wasPressedThisFrame || gamepad.dpad.left.wasPressedThisFrame)
        {
            OnMoveCursorX(-1);
            return true;
        }
        if (gamepad.leftStick.right.wasPressedThisFrame || gamepad.dpad.right.wasPressedThisFrame)
        {
            OnMoveCursorX(1);
            return true;
        }

        if (Time.time - lastTimeCursorMoved < CURSOR_MOVEMENT_COOLDOWN_TIME) return false;

        // Held Inputs
        if (gamepad.leftStick.up.isPressed || gamepad.dpad.up.isPressed)
        {
            OnMoveCursorY(-1);
            return true;
        }
        if (gamepad.leftStick.down.isPressed || gamepad.dpad.down.isPressed)
        {
            OnMoveCursorY(1);
            return true;
        }
        if (gamepad.leftStick.left.isPressed || gamepad.dpad.left.isPressed)
        {
            OnMoveCursorX(-1);
            return true;
        }
        if (gamepad.leftStick.right.isPressed || gamepad.dpad.right.isPressed)
        {
            OnMoveCursorX(1);
            return true;
        }

        return false;
    }
}