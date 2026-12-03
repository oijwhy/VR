using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public int bulletTotal = 0;
    public int bulletHits = 0;

    public int droneLeft = 0;
    public int droneLeftHits = 0;
    public int droneRight = 0;
    public int droneRightHits = 0;
    public int droneTotal = 0;
    public int droneTotalHits = 0;

    [Header("response time")]
    public float responseTotalTime = 0f;
    public int responseCount = 0;

    private float warningStartTime = 0f;
    private bool isDodgeTimerRunning = false;

    private float pendingResponseTime = 0f;
    private bool hasPendingDodgeResponse = false;

    public static ScoreManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetScore()
    {
        bulletTotal = bulletHits = 0;
        droneLeft = droneLeftHits = droneRight = droneRightHits = 0;
        droneTotal = droneTotalHits = 0;
        ClearDodgeResponseState();
        responseTotalTime = 0f;
        responseCount = 0;
    }

    public void RegisterAttack(string attackType)
    {
        if (attackType == "bullet")
            bulletTotal++;
        else if (attackType == "drone_left")
            droneLeft++;
        else if (attackType == "drone_right")
            droneRight++;
    }

    public void RegisterHit(string attackType)
    {
        if (attackType == "bullet")
            bulletHits++;
        else if (attackType == "drone_left")
            droneLeftHits++;
        else if (attackType == "drone_right")
            droneRightHits++;

        // 피격된 공격의 반응 시간은 회피 성공 통계에서 제외
        InvalidateDodgeResponse();
        PrintScore();
    }

    public float GetBulletHitRate()
    {
        if (bulletTotal == 0) return 0f;
        return (float)bulletHits / bulletTotal * 100f;
    }

    public float GetDroneLeftHitRate()
    {
        if (droneLeft == 0) return 0f;
        return (float)droneLeftHits / droneLeft * 100f;
    }

    public float GetDroneRightHitRate()
    {
        if (droneRight == 0) return 0f;
        return (float)droneRightHits / droneRight * 100f;
    }

    public float GetDroneHitRate()
    {
        droneTotal = droneLeft + droneRight;
        droneTotalHits = droneLeftHits + droneRightHits;
        if (droneTotal == 0) return 0f;
        return (float)droneTotalHits / droneTotal * 100f;
    }

    // 위협 경고 시작 시 호출 (드론/HUD 스크립트에서 연결)
    public void StartResponseTimer()
    {
        if (isDodgeTimerRunning) return;

        warningStartTime = Time.time;
        isDodgeTimerRunning = true;
        hasPendingDodgeResponse = false;
        pendingResponseTime = 0f;
    }

    // 회피 버튼 입력 시 호출 (PlayerDodge에서 연결)
    public void RegisterDodgeResponse()
    {
        if (!isDodgeTimerRunning || hasPendingDodgeResponse) return;

        pendingResponseTime = Mathf.Max(0f, Time.time - warningStartTime);
        hasPendingDodgeResponse = true;
        isDodgeTimerRunning = false;
    }

    // 회피 성공 판정 시 호출 (투사체/드론 통과 또는 소멸 스크립트에서 연결)
    public void ConfirmDodgeSuccess()
    {
        if (!hasPendingDodgeResponse) return;

        responseTotalTime += pendingResponseTime;
        responseCount++;

        Debug.Log(
            $"Confirmed Dodge Response: {pendingResponseTime:F3}s | " +
            $"Average: {GetAverageDodgeResponseTime():F3}s"
        );

        ClearDodgeResponseState();
    }

    // 피격 또는 회피 실패 시 보류 반응 시간 폐기
    public void InvalidateDodgeResponse()
    {
        ClearDodgeResponseState();
    }

    public void CancelDodgeResponseTimer()
    {
        ClearDodgeResponseState();
    }

    private void ClearDodgeResponseState()
    {
        warningStartTime = 0f;
        isDodgeTimerRunning = false;
        pendingResponseTime = 0f;
        hasPendingDodgeResponse = false;
    }

    public float GetAverageDodgeResponseTime()
    {
        if (responseCount == 0) return 0f;
        return responseTotalTime / responseCount;
    }

    public void PrintScore()
    {
        Debug.Log(
            "===== SCORE =====\n" +
            $"Bullet: {bulletHits}/{bulletTotal} " +
            $"({GetBulletHitRate():F1}%)\n" +
            $"Drone: {droneTotalHits}/{droneTotal} " +
            $"({GetDroneHitRate():F1}%)\n" +
            $"Dodge Avg: {GetAverageDodgeResponseTime():F3}s (n={responseCount})"
        );
    }
}