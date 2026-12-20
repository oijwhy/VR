using UnityEngine;

public class GunTimedShooter : MonoBehaviour
{
    public Shooter sourceShooter;

    public GameObject bulletPrefab;
    public Transform muzzle;
    public bool showRay = false;

    public float[] fireTimes = { 2f, 5f, 7f };

    public bool autoStartOnEnable = false;

    private float elapsedTime = 0f;
    private bool isRunning = false;
    private bool[] firedFlags;
    private string attackType;

    private void Awake()
    {
        if (sourceShooter == null)
            sourceShooter = GetComponent<Shooter>();

        GameObject targetPrefab = sourceShooter != null ? sourceShooter.bulletPrefab : bulletPrefab;
        attackType = ResolveAttackType(targetPrefab);
    }

    private void OnEnable()
    {
        if (autoStartOnEnable)
            StartTimer();
    }

    public void StartTimer()
    {
        elapsedTime = 0f;
        isRunning = true;

        int count = fireTimes != null ? fireTimes.Length : 0;
        firedFlags = new bool[count];
    }

    public void StopTimer()
    {
        isRunning = false;
    }

    private void Update()
    {
        if (!isRunning) return;

        elapsedTime += Time.deltaTime;

        if (fireTimes != null && firedFlags != null)
        {
            for (int i = 0; i < fireTimes.Length; i++)
            {
                if (!firedFlags[i] && elapsedTime >= fireTimes[i])
                {
                    firedFlags[i] = true;
                    FireScheduled();
                }
            }
        }
    }

    private void FireScheduled()
    {
        GameObject prefab = sourceShooter != null ? sourceShooter.bulletPrefab : bulletPrefab;
        Transform firePoint = sourceShooter != null ? sourceShooter.muzzle : muzzle;
        bool drawRay = sourceShooter != null ? sourceShooter.showRay : showRay;

        if (prefab == null || firePoint == null) return;

        if (drawRay)
            Debug.DrawRay(firePoint.position, firePoint.forward * 50f, Color.red, 30f);

        Instantiate(prefab, firePoint.position, firePoint.rotation);

        if (ScoreManager.Instance != null && !string.IsNullOrEmpty(attackType))
            ScoreManager.Instance.RegisterAttack(attackType);
    }

    private string ResolveAttackType(GameObject prefab)
    {
        if (prefab == null) return null;

        string n = prefab.name.ToLower();
        if (n.Contains("drone_left")) return "drone_left";
        if (n.Contains("drone_right")) return "drone_right";
        if (n.Contains("bullet_left") || n.Contains("bullet_right") || n.Contains("bullet"))
            return "bullet";

        return null;
    }
}
