using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    public KeyCode fireKey;
    public GameObject bulletPrefab;
    public Transform muzzle;
    public float firerate = 0.5f;
    public bool showRay = false;

    private ScoreManager scoreManager;
    private string attackType;

    private float nextFire;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
        attackType = ResolveAttackType(bulletPrefab);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(fireKey) && Time.time >= nextFire)
        {
            Fire();
            nextFire = Time.time + firerate;
        }
    }

    public void Fire()
    {
        if (showRay)
            Debug.DrawRay(muzzle.position, muzzle.forward * 50f, Color.red, 30f);
        Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        if (scoreManager != null && attackType != null)
            scoreManager.RegisterAttack(attackType);
    }
    private string ResolveAttackType(GameObject prefab)
    {
        if (prefab == null)
            return null;

        string n = prefab.name.ToLower();

        if (n.Contains("bullet")) return "bullet";
        if (n.Contains("drone_left")) return "drone_left";
        if (n.Contains("drone_right")) return "drone_right";

        return null;
    }
}
