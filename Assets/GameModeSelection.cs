using UnityEngine;

public enum GameMode
{
    Fovea = 0,
    Peripheral = 1,
    Practice = 2
}

public enum SessionKind
{
    Main = 0,
    Practice = 1
}

public static class GameModeSelection
{
    private const string ALERT_MODE_KEY = "SelectedGameMode";
    private const string SESSION_KIND_KEY = "SelectedSessionKind";

    public static GameMode SavedAlertMode
    {
        get
        {
            int value = PlayerPrefs.GetInt(ALERT_MODE_KEY, 0);
            return value == 1 ? GameMode.Peripheral : GameMode.Fovea;
        }
    }
    public static SessionKind CurrentSessionKind
    {
        get
        {
            int value = PlayerPrefs.GetInt(SESSION_KIND_KEY, (int)SessionKind.Main);
            return value == (int)SessionKind.Practice ? SessionKind.Practice : SessionKind.Main;
        }
    }

    public static bool IsPractice => CurrentSessionKind == SessionKind.Practice;

    public static GameMode CurrentMode
    {
        get
        {
            if (IsPractice)
                return GameMode.Practice;

            return SavedAlertMode;
        }
    }
    public static void SetMode(GameMode mode)
    {
        if (mode == GameMode.Practice)
        {
            SetSessionKind(SessionKind.Practice);
            return;
        }

        PlayerPrefs.SetInt(ALERT_MODE_KEY, mode == GameMode.Peripheral ? 1 : 0);
        PlayerPrefs.Save();
    }
    public static void SetSessionKind(SessionKind kind)
    {
        PlayerPrefs.SetInt(SESSION_KIND_KEY, (int)kind);
        PlayerPrefs.Save();
    }
    public static void ResetToDefault()
    {
        PlayerPrefs.SetInt(ALERT_MODE_KEY, 0);
        PlayerPrefs.SetInt(SESSION_KIND_KEY, (int)SessionKind.Main);
        PlayerPrefs.Save();
    }
}