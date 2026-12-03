using UnityEngine;

public class WarningFlicker : MonoBehaviour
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
    public Transform cameraOffset;
    [Range(5f, 48f)]
    public float peripheralAngle = 25f;
    public float hudDistance = 1.2f;
    public float verticalOffset = 0f;
    public bool faceCameraOffset = true;
    public bool syncWarningPosition = true;

    [Header("Warning Objects")]
    public Transform leftWarningTransform;
    public Renderer leftWarningRenderer;
    public Transform rightWarningTransform;
    public Renderer rightWarningRenderer;

    [Header("Flicker Option")]
    [Range(0.05f, 1f)]
    public float maxFlashAlpha = 0.7f;
    public float blinkFrequency = 4f;
    [Range(0.1f, 0.9f)]
    public float dutyCycle = 0.5f;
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

        leftRuntimeMat = InitWarningMaterial(leftWarningRenderer);
        rightRuntimeMat = InitWarningMaterial(rightWarningRenderer);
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
        leftDanger = HasBulletWithTagWithinDistance(leftDroneTag);
        rightDanger = HasBulletWithTagWithinDistance(rightDroneTag);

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

        UpdateSideFlash(leftWarningRenderer, leftRuntimeMat, leftDanger, ref leftCurrentAlpha);
        UpdateSideFlash(rightWarningRenderer, rightRuntimeMat, rightDanger, ref rightCurrentAlpha);

        wasAnyDanger = anyDanger;
    }

    private void LateUpdate()
    {
        if (!syncWarningPosition || cameraOffset == null) return;

        PositionAtHorizontalAngle(leftWarningTransform, -peripheralAngle);
        PositionAtHorizontalAngle(rightWarningTransform, +peripheralAngle);
    }

    private void PositionAtHorizontalAngle(Transform target, float horizontalAngleDeg)
    {
        if (target == null || cameraOffset == null) return;

        Quaternion yawRot = Quaternion.AngleAxis(horizontalAngleDeg, cameraOffset.up);
        Vector3 dir = (yawRot * cameraOffset.forward).normalized;
        Vector3 worldPos = cameraOffset.position + dir * hudDistance + cameraOffset.up * verticalOffset;

        if (target.parent != null)
            target.localPosition = target.parent.InverseTransformPoint(worldPos);
        else
            target.position = worldPos;

        if (faceCameraOffset)
        {
            Vector3 lookDir = (target.position - cameraOffset.position).normalized;
            if (lookDir.sqrMagnitude > 0.0001f)
                target.rotation = Quaternion.LookRotation(lookDir, cameraOffset.up);
        }
    }

    private bool HasBulletWithTagWithinDistance(string tagName)
    {
        if (string.IsNullOrEmpty(tagName) || tagName == "Untagged")
            return false;

        GameObject[] drones;
        try
        {
            drones = GameObject.FindGameObjectsWithTag(tagName);
        }
        catch (UnityException)
        {
            return false;
        }

        Vector3 originPos = referencePoint.position;
        float sqrWarningDist = warningDistance * warningDistance;

        for (int i = 0; i < drones.Length; i++)
        {
            GameObject drone = drones[i];
            if (drone == null || !drone.activeInHierarchy) continue;

            float sqrDist = (drone.transform.position - originPos).sqrMagnitude;
            if (sqrDist <= sqrWarningDist)
            {
                return true;
            }
        }

        return false;
    }

    private void UpdateSideFlash(Renderer rend, Material mat, bool isActive, ref float currentAlpha)
    {
        if (rend == null || mat == null) return;

        if (isActive)
        {
            if (!rend.enabled)
                rend.enabled = true;

            // 4Hz 주기의 위상(0.0 ~ 1.0)을 계산해 ON / OFF 사각파 생성
            float phase = (Time.time * blinkFrequency) % 1f;
            currentAlpha = (phase < dutyCycle) ? maxFlashAlpha : 0f;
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

        if (mat.HasProperty("_BaseColor"))
        {
            Color c = mat.GetColor("_BaseColor");
            c.a = Mathf.Clamp01(alpha);
            mat.SetColor("_BaseColor", c);
        }
        else if (mat.HasProperty("_Color"))
        {
            Color c = mat.GetColor("_Color");
            c.a = Mathf.Clamp01(alpha);
            mat.SetColor("_Color", c);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Transform pivot = referencePoint != null ? referencePoint : transform;
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.35f);
        Gizmos.DrawWireSphere(pivot.position, warningDistance);

        if (cameraOffset != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 leftDir = Quaternion.AngleAxis(-peripheralAngle, cameraOffset.up) * cameraOffset.forward;
            Vector3 rightDir = Quaternion.AngleAxis(+peripheralAngle, cameraOffset.up) * cameraOffset.forward;
            Gizmos.DrawLine(cameraOffset.position, cameraOffset.position + leftDir * hudDistance);
            Gizmos.DrawLine(cameraOffset.position, cameraOffset.position + rightDir * hudDistance);
        }
    }
}