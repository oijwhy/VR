using UnityEngine;

public class HitDetection : MonoBehaviour
{
    public bool logHitmessage = true;

    public Renderer hitRenderer;

    [Range(0f, 1f)]
    public float maxIntensity = 0.5f;

    [Range(0.05f, 2f)]
    public float flashDuration = 0.25f;

    public Color hitColor = Color.red;

    private ScoreManager scoreManager;

    private Material overlayMaterial;
    private float currentAlpha = 0f;

    void Awake()
    {
        scoreManager = ScoreManager.Instance != null
            ? ScoreManager.Instance
            : FindFirstObjectByType<ScoreManager>();

        if (hitRenderer != null)
        {
            overlayMaterial = hitRenderer.material;
            SetOverlayAlpha(0f);
            hitRenderer.enabled = false;
        }
    }

    void Reset()
    {
        CapsuleCollider col = GetComponent<CapsuleCollider>();

        if (col != null)
            col.isTrigger = true;
    }

    void Update()
    {
        if (overlayMaterial == null || hitRenderer == null)
            return;

        if (currentAlpha > 0f)
        {
            float fadeSpeed = flashDuration > 0.0001f ? (maxIntensity / flashDuration) : 999f;
            currentAlpha = Mathf.MoveTowards(currentAlpha, 0f, fadeSpeed * Time.deltaTime);

            if (currentAlpha <= 0.001f)
            {
                currentAlpha = 0f;
                SetOverlayAlpha(0f);
                hitRenderer.enabled = false;
            }
            else
            {
                SetOverlayAlpha(currentAlpha);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (IsHit(other, "bullet"))
            RegisterHit("bullet");

        else if (IsHit(other, "drone_left"))
            RegisterHit("drone_left");

        else if (IsHit(other, "drone_right"))
            RegisterHit("drone_right");
    }

    private void RegisterHit(string attackType)
    {
        if (logHitmessage)
            Debug.Log(attackType + " HIT");

        TriggerHitFlash();

        ScoreManager targetManager = ScoreManager.Instance != null
            ? ScoreManager.Instance
            : scoreManager;

        if (targetManager != null)
        {
            targetManager.RegisterHit(attackType);
        }
        else
        {
            Debug.LogWarning("ScoreManager not found!");
        }
    }

    public void TriggerHitFlash()
    {
        if (overlayMaterial == null || hitRenderer == null)
            return;

        currentAlpha = Mathf.Clamp01(maxIntensity);
        hitRenderer.enabled = currentAlpha > 0f;
        SetOverlayAlpha(currentAlpha);
    }

    private void SetOverlayAlpha(float alpha)
    {
        if (overlayMaterial == null)
            return;

        Color c = hitColor;
        c.a = Mathf.Clamp01(alpha);

        if (overlayMaterial.HasProperty("_BaseColor"))
        {
            overlayMaterial.SetColor("_BaseColor", c);
        }
        else if (overlayMaterial.HasProperty("_Color"))
        {
            overlayMaterial.SetColor("_Color", c);
        }
    }

    private bool IsHit(Collider other, string targetTag)
    {
        if (other.CompareTag(targetTag))
            return true;

        if (other.attachedRigidbody != null &&
            other.attachedRigidbody.CompareTag(targetTag))
            return true;

        return false;
    }
}