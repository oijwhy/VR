using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Buttons")]
    public Button[] menuButtons;

    [Header("Alert Mode Indicators")]
    public GameObject foveaIndicator;
    public GameObject peripheralIndicator;

    [Header("Navigation")]
    public float stickThreshold = 0.65f;
    public float releaseThreshold = 0.25f;

    private int selectedIndex = 0;
    private bool stickReady = true;

    private InputAction rightStickAction;
    private InputAction rightTriggerAction;

    private void Awake()
    {
        rightStickAction = new InputAction(
            "RightHandStick",
            InputActionType.Value,
            "<XRController>{RightHand}/primary2DAxis"
        );

        rightTriggerAction = new InputAction(
            "RightHandTrigger",
            InputActionType.Button,
            "<XRController>{RightHand}/trigger"
        );

        if (!PlayerPrefs.HasKey("SelectedGameMode"))
            GameModeSelection.SetMode(GameMode.Fovea);

        GameModeSelection.SetSessionKind(SessionKind.Main);

        UpdateAlertIndicators();
    }

    private void OnEnable()
    {
        rightStickAction.Enable();
        rightTriggerAction.Enable();
    }

    private void OnDisable()
    {
        rightStickAction.Disable();
        rightTriggerAction.Disable();
    }

    private void Start()
    {
        if (menuButtons != null && menuButtons.Length > 0)
            SelectMenu(0);
    }

    private void Update()
    {
        HandleJoystick();
        HandleTrigger();
    }

    private void HandleJoystick()
    {
        Vector2 stick = rightStickAction.ReadValue<Vector2>();

        if (Mathf.Abs(stick.y) < releaseThreshold)
        {
            stickReady = true;
        }

        if (!stickReady)
            return;

        if (stick.y > stickThreshold)
        {
            MoveSelection(-1);
            stickReady = false;
        }
        else if (stick.y < -stickThreshold)
        {
            MoveSelection(1);
            stickReady = false;
        }
    }

    private void MoveSelection(int direction)
    {
        if (menuButtons == null || menuButtons.Length == 0) return;

        selectedIndex += direction;

        if (selectedIndex < 0)
            selectedIndex = menuButtons.Length - 1;

        if (selectedIndex >= menuButtons.Length)
            selectedIndex = 0;

        SelectMenu(selectedIndex);
    }

    private void SelectMenu(int index)
    {
        selectedIndex = index;

        if (EventSystem.current != null && menuButtons[selectedIndex] != null)
        {
            EventSystem.current.SetSelectedGameObject(
                menuButtons[selectedIndex].gameObject
            );
        }
    }

    private void HandleTrigger()
    {
        if (rightTriggerAction.WasPressedThisFrame() &&
            menuButtons != null &&
            selectedIndex >= 0 &&
            selectedIndex < menuButtons.Length &&
            menuButtons[selectedIndex] != null)
        {
            menuButtons[selectedIndex].onClick.Invoke();
        }
    }

    public void StartGame()
    {
        GameModeSelection.SetSessionKind(SessionKind.Main);
        SceneManager.LoadScene("Simulation");
    }

    public void StartPractice()
    {
        GameModeSelection.SetSessionKind(SessionKind.Practice);
        SceneManager.LoadScene("Simulation");
    }

    public void SelectFovea()
    {
        GameModeSelection.SetMode(GameMode.Fovea);
        UpdateAlertIndicators();
    }

    public void SelectPeripheral()
    {
        GameModeSelection.SetMode(GameMode.Peripheral);
        UpdateAlertIndicators();
    }

    private void UpdateAlertIndicators()
    {
        GameMode savedAlert = GameModeSelection.SavedAlertMode;

        if (foveaIndicator != null)
            foveaIndicator.SetActive(savedAlert == GameMode.Fovea);

        if (peripheralIndicator != null)
            peripheralIndicator.SetActive(savedAlert == GameMode.Peripheral);
    }
}