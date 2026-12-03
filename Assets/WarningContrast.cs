using UnityEngine;

[DefaultExecutionOrder(-100)]
public class WarningContrast : MonoBehaviour
{
    [Header("Warning Tags")]
    public Transform referencePoint;
    public string leftDroneTag = "drone_left";
    public string rightDroneTag = "drone_right";
    public float warningDistance = 5.0f;

    [Header("Dodge Confirmation")]
    [Tooltip("전용 통과/소멸 스크립트에서 ConfirmDodgeSuccess()를 직접 호출하지 않는 경우, 위험 구간 이탈 시 보류된 회피 반응을 확정합니다.")]
    public bool confirmDodgeOnExitWarningZone = true;

    [Header("Warning Position (degree)")]
    public Transform userTransform;
    [Range(0f, 5f)]
    public float centerAngle = 3.0f;
    public float hudDistance = 1.2f;
    public float verticalOffset = 0f;
    public bool faceUser = true;
    public bool syncWarningPosition = true;

    [Header("Warning Objects")]
    public Transform leftCenterWarningTransform;
    public Renderer leftCenterWarningRenderer;
    public Transform rightCenterWarningTransform;
    public Renderer rightCenterWarningRenderer;

    [Header("Warning Effect color/fading")]
    public Color warningColor = Color.red;
    [Range(0.05f, 1f)]
    public float activeAlpha = 0.7f;
    public float fadeSpeed = 30f;

    private bool leftDanger = false;
    private bool rightDanger = false;

    private float leftCurrentAlpha = 0f;
    private float rightCurrentAlpha = 0f;

    private Material leftRuntimeMat;
    private Material rightRuntimeMat;

    private bool wasAnyDanger = false;

    private void Awake()
    {
        if (referencePoint == null)
            referencePoint = transform;

        leftRuntimeMat = InitWarningMaterial(leftCenterWarningRenderer);
        rightRuntimeMat = InitWarningMaterial(rightCenterWarningRenderer);
    }

    private Material InitWarningMaterial(Renderer rend)
    {
        if (rend == null) return null;
        Material mat = rend.material;
        SetMaterialAlpha(mat, 0f);
        rend.enabled = false;
        return mat;
    }

    private void Update()
    {
        leftDanger = HasThreatWithinDistance(leftDroneTag);
        rightDanger = HasThreatWithinDistance(rightDroneTag);

        bool anyDanger = leftDanger || rightDanger;

        if (anyDanger && !wasAnyDanger)
        {
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.StartResponseTimer();
        }

        if (!anyDanger && wasAnyDanger)
        {
            if (ScoreManager.Instance != null)
            {
                if (confirmDodgeOnExitWarningZone)
                    ScoreManager.Instance.ConfirmDodgeSuccess();
                else
                    ScoreManager.Instance.CancelDodgeResponseTimer();
            }
        }

        UpdateSteadyWarning(leftCenterWarningRenderer, leftRuntimeMat, leftDanger, ref leftCurrentAlpha);
        UpdateSteadyWarning(rightCenterWarningRenderer, rightRuntimeMat, rightDanger, ref rightCurrentAlpha);

        wasAnyDanger = anyDanger;
    }

    private void LateUpdate()
    {
        if (!syncWarningPosition || userTransform == null) return;

        PositionAtHorizontalAngle(leftCenterWarningTransform, -centerAngle);
        PositionAtHorizontalAngle(rightCenterWarningTransform, +centerAngle);
    }

    private void PositionAtHorizontalAngle(Transform target, float horizontalAngleDeg)
    {
        if (target == null || userTransform == null) return;

        Quaternion yawRot = Quaternion.AngleAxis(horizontalAngleDeg, userTransform.up);
        Vector3 dir = (yawRot * userTransform.forward).normalized;
        Vector3 worldPos = userTransform.position + dir * hudDistance + userTransform.up * verticalOffset;

        if (target.parent != null)
            target.localPosition = target.parent.InverseTransformPoint(worldPos);
        else
            target.position = worldPos;

        if (faceUser)
        {
            Vector3 lookDir = (target.position - userTransform.position).normalized;
            if (lookDir.sqrMagnitude > 0.0001f)
                target.rotation = Quaternion.LookRotation(lookDir, userTransform.up);
        }
    }

    private bool HasThreatWithinDistance(string tagName)
    {
        if (string.IsNullOrEmpty(tagName) || tagName == "Untagged")
            return false;

        GameObject[] threats;
        try
        {
            threats = GameObject.FindGameObjectsWithTag(tagName);
        }
        catch (UnityException)
        {
            return false;
        }

        Vector3 originPos = referencePoint.position;
        float sqrWarningDist = warningDistance * warningDistance;

        for (int i = 0; i < threats.Length; i++)
        {
            GameObject threat = threats[i];
            if (threat == null || !threat.activeInHierarchy) continue;

            float sqrDist = (threat.transform.position - originPos).sqrMagnitude;
            if (sqrDist <= sqrWarningDist)
            {
                return true;
            }
        }

        return false;
    }

    private void UpdateSteadyWarning(Renderer rend, Material mat, bool isActive, ref float currentAlpha)
    {
        if (rend == null || mat == null) return;

        if (isActive)
        {
            currentAlpha = activeAlpha;
            if (!rend.enabled)
                rend.enabled = true;
            SetMaterialAlpha(mat, currentAlpha);
        }
        else
        {
            currentAlpha = Mathf.MoveTowards(currentAlpha, 0f, Time.deltaTime * fadeSpeed);
            SetMaterialAlpha(mat, currentAlpha);

            if (currentAlpha <= 0.001f)
            {
                currentAlpha = 0f;
                SetMaterialAlpha(mat, 0f);
                rend.enabled = false;
            }
        }
    }

    private void SetMaterialAlpha(Material mat, float alpha)
    {
        if (mat == null) return;

        Color c = warningColor;
        c.a = Mathf.Clamp01(alpha);

        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", c);
        }
        else if (mat.HasProperty("_Color"))
        {
            mat.SetColor("_Color", c);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Transform pivot = referencePoint != null ? referencePoint : transform;
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.35f);
        Gizmos.DrawWireSphere(pivot.position, warningDistance);

        if (userTransform != null)
        {
            Gizmos.color = Color.cyan;
            Vector3 leftDir = Quaternion.AngleAxis(-centerAngle, userTransform.up) * userTransform.forward;
            Vector3 rightDir = Quaternion.AngleAxis(+centerAngle, userTransform.up) * userTransform.forward;
            Gizmos.DrawLine(userTransform.position, userTransform.position + leftDir * hudDistance);
            Gizmos.DrawLine(userTransform.position, userTransform.position + rightDir * hudDistance);
        }
    }
}