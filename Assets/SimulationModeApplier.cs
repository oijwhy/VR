using UnityEngine;

[DefaultExecutionOrder(-200)]
public class SimulationModeApplier : MonoBehaviour
{
    private void Start()
    {
        GameMode mode = GameModeSelection.CurrentMode;

        Behaviour flicker = FindWarningComponent("WarningFlicker");
        Behaviour contrast = FindWarningComponent("WarningContrast");

        bool enableFlicker = false;
        bool enableContrast = false;

        if (mode == GameMode.Fovea)
        {
            enableFlicker = false;
            enableContrast = true;
        }
        else if (mode == GameMode.Peripheral)
        {
            enableFlicker = true;
            enableContrast = false;
        }
        // GameMode.Practice일 때는 둘 다 false 유지

        if (flicker != null)
            flicker.enabled = enableFlicker;
        else
            Debug.LogWarning("WarningFlicker not found!");

        if (contrast != null)
            contrast.enabled = enableContrast;
        else
            Debug.LogWarning("WarningContrast not found!");

        Debug.Log("Current Game Mode: " + mode);
    }

    private Behaviour FindWarningComponent(string className)
    {
        MonoBehaviour[] components = GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour component in components)
        {
            if (component == null)
                continue;

            if (component.GetType().Name == className)
                return component;
        }

        return null;
    }
}