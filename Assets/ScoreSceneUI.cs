using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreSceneUI : MonoBehaviour
{
    public TMP_Text bulletText;
    public TMP_Text droneText;
    public TMP_Text responseText;

    void Start()
    {
        var sm = ScoreManager.Instance;
        if (sm == null)
        {
            bulletText.text = "<color=white>no data";
            droneText.text = "";
            responseText.text = "";
            return;
        }

        int droneAttacks = sm.droneLeft + sm.droneRight;

        bulletText.text =
            $"<color=#FFFFFF>Bullet Hit Rate\n" +
            $"  {Rate(sm.GetBulletHitRate(), sm.bulletTotal)}";

        droneText.text =
            $"<color=#FFFFFF>Drone Hit Rate\n" +
            $"  Left:  {Rate(sm.GetDroneLeftHitRate(), sm.droneLeft)}\n" +
            $"  Right: {Rate(sm.GetDroneRightHitRate(), sm.droneRight)}\n" +
            $"  Total: {Rate(sm.GetDroneHitRate(), droneAttacks)}";

        string dodgeTime = sm.responseCount == 0
            ? "-" : sm.GetAverageDodgeResponseTime().ToString("F3")+"secw";
        responseText.text =
            $"<color=#FFFFFF>Average Response Time\n" +
            $"  {dodgeTime}";
    }

    string Rate(float value, int attackCount)
        => attackCount == 0 ? "-" : $"{value:F1}%";

    public void OnRetry()
    {
        ScoreManager.Instance?.ResetScore();
        SceneManager.LoadScene("StartMenu");
    }
}