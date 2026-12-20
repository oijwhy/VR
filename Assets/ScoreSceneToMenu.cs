using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ScoreSceneToMenu : MonoBehaviour
{
    public string startMenuSceneName = "StartMenu";

    public float inputCooldown = 0.5f;

    private InputAction questAButtonAction;
    private float timer = 0f;
    private bool isTransitioning = false;

    private void Awake()
    {
        questAButtonAction = new InputAction(
            "QuestAButton",
            InputActionType.Button
        );
        questAButtonAction.AddBinding("<XRController>{RightHand}/primaryButton");
        questAButtonAction.AddBinding("<XRController>/buttonSouth");
    }

    private void OnEnable()
    {
        isTransitioning = false;
        timer = 0f;
        questAButtonAction.Enable();
    }

    private void OnDisable()
    {
        questAButtonAction.Disable();
    }

    private void Update()
    {
        if (isTransitioning) return;

        timer += Time.deltaTime;
        if (timer < inputCooldown) return;

        if (questAButtonAction.WasPressedThisFrame())
        {
            GoToStartMenu();
        }
    }

    public void GoToStartMenu()
    {
        if (isTransitioning) return;
        isTransitioning = true;

        if (GameFlowManager.Instance != null)
        {
            GameFlowManager.Instance.StopSessionTimer();
        }

        if (!string.IsNullOrEmpty(startMenuSceneName))
        {
            SceneManager.LoadScene(startMenuSceneName);
        }
    }
}
