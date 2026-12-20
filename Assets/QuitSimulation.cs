
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class QuitSimulation : MonoBehaviour
{
    public KeyCode endKey = KeyCode.X;

    private bool prevPressed;
    private bool loading;

    void Update()
    {
        if (loading) return;

        bool pressed = false;

        InputDevice left = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (left.isValid &&
            left.TryGetFeatureValue(CommonUsages.primaryButton, out bool xPressed))
        {
            pressed |= xPressed;
        }

        InputDevice right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (right.isValid &&
            right.TryGetFeatureValue(CommonUsages.secondaryButton, out bool bPressed))
        {
            pressed |= bPressed;
        }

        if (Input.GetKey(endKey))
            pressed = true;

        if (pressed && !prevPressed)
        {
            loading = true;
            SceneManager.LoadScene("ScoreScene");
        }

        prevPressed = pressed;
    }
}
