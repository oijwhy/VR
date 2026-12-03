using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class PlayerDodge : MonoBehaviour
{
    [Header("tilt")]
    public Transform tiltPivot;
    public bool usePivotObject = true;

    public float maxTiltAngle = 15f;
    public float tiltMoveSpeed = 12f;
    public bool invertRollDirection = false;

    public bool keepBottomAnchored = true;
    public float capsuleHeightHalf = 0.75f;

    [Header("step back button")]
    public Transform stepbackTarget;
    public Vector3 backAxis = new Vector3(0f, 0f, -1f);
    public float maxBackDistance = 0.3f;
    public float backMoveSpeed = 12f;

    public float deadzone = 0.2f;

    [Range(0f, 1f)]
    public float HoldDuration = 0.5f;
    public bool showPivotGizmo = true;
    public float gizmoRadius = 0.12f;

    private Vector3 baseLocalPosition;
    private Quaternion baseLocalRotation;
    private Vector3 pivotLocalPosition;

    private Vector3 baseBackLocalPosition;
    private float currentRollAngle = 0f;
    private float currentBackOffset = 0f;

    private bool wasPressed = false;
    private float ducktimer = 0f;
    private bool isBacking = false;

    private void Awake()
    {
        baseLocalPosition = transform.localPosition;
        baseLocalRotation = transform.localRotation;

        if (tiltPivot != null)
        {
            Transform parent = transform.parent;
            pivotLocalPosition = parent != null
                ? parent.InverseTransformPoint(tiltPivot.position)
                : tiltPivot.position;
        }
        else
        {
            pivotLocalPosition = baseLocalPosition;
        }

        if (stepbackTarget != null)
            baseBackLocalPosition = stepbackTarget.localPosition;
    }

    void Start()
    {
    }

    void Update()
    {
        Vector2 stick = ReadRightThumbstick();

        float stickX = Mathf.Abs(stick.x) > deadzone ? stick.x : 0f;
        float stickY = Mathf.Abs(stick.y) > deadzone ? stick.y : 0f;

        float rollSign = invertRollDirection ? 1f : -1f;
        float targetRoll = stickX * maxTiltAngle * rollSign;
        currentRollAngle = Mathf.Lerp(currentRollAngle, targetRoll, Time.deltaTime * tiltMoveSpeed);

        Quaternion deltaRoll = Quaternion.Euler(0f, 0f, currentRollAngle);
        transform.localRotation = deltaRoll * baseLocalRotation;

        if (usePivotObject && tiltPivot != null)
        {
            Vector3 offsetFromPivot = baseLocalPosition - pivotLocalPosition;
            transform.localPosition = pivotLocalPosition + (deltaRoll * offsetFromPivot);
        }

        if (stepbackTarget != null)
        {
            bool pressed = ReadBackbutton();
            bool JustPressed = pressed && !wasPressed;
            wasPressed = pressed;

            if (JustPressed)
            {
                isBacking = true;
                ducktimer = HoldDuration;

                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.RegisterDodgeResponse();
            }

            if (isBacking)
            {
                ducktimer -= Time.deltaTime;
                if (ducktimer <= 0f)
                {
                    ducktimer = 0f;
                    isBacking = false;
                }
            }

            float targetBackOffset = isBacking ? Mathf.Abs(maxBackDistance) : 0f;
            currentBackOffset = Mathf.Lerp(currentBackOffset, targetBackOffset, Time.deltaTime * backMoveSpeed);

            Vector3 normalizedBack = backAxis.sqrMagnitude > 0.0001f ? backAxis.normalized : Vector3.back;
            stepbackTarget.localPosition = baseBackLocalPosition + (normalizedBack * currentBackOffset);
        }
    }

    private Vector2 ReadRightThumbstick()
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count == 0) return Vector2.zero;

        if (devices[0].TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
            return axis;

        return Vector2.zero;
    }

    private bool ReadBackbutton()
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count == 0) return false;

        if (devices[0].TryGetFeatureValue(CommonUsages.gripButton, out bool pressed))
            return pressed;

        return false;
    }

    void OnDrawGizmosSelected()
    {
        if (!showPivotGizmo || !usePivotObject || tiltPivot == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(tiltPivot.position, gizmoRadius);
        Gizmos.DrawLine(tiltPivot.position, transform.position);
    }
}