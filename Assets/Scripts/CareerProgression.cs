using UnityEngine;

/// <summary>Local, offline career and championship progression for EXTREME SPEED 3D.</summary>
public static class CareerProgression
{
    public const int EventCount = 9;
    public static readonly string[] Championships = { "ROOKIE CUP", "STREET ELITE", "HYPER SERIES" };
    public static readonly string[] Events = {
        "Harbour Sprint", "Industrial Run", "Sunset Boulevard",
        "Mountain Pass", "Neon District", "Coastal Grand Prix",
        "Desert Velocity", "Capital Showdown", "Extreme World Final"
    };

    public static int UnlockedEvents { get { return Mathf.Clamp(PlayerPrefs.GetInt("ES3_CareerUnlocked", 0), 0, EventCount); } }
    public static int CompletedEvents { get { return Mathf.Clamp(PlayerPrefs.GetInt("ES3_CareerCompleted", 0), 0, EventCount); } }
    public static int CurrentEvent { get { return Mathf.Clamp(PlayerPrefs.GetInt("ES3_CareerCurrent", 0), 0, EventCount - 1); } }
    public static int TotalWins { get { return PlayerPrefs.GetInt("ES3_CareerWins", 0); } }
    public static int TotalPodiums { get { return PlayerPrefs.GetInt("ES3_CareerPodiums", 0); } }

    public static string ChampionshipName(int eventIndex) { return Championships[Mathf.Clamp(eventIndex / 3, 0, 2)]; }
    public static string EventName(int eventIndex) { return Events[Mathf.Clamp(eventIndex, 0, EventCount - 1)]; }
    public static bool IsChampionshipUnlocked(int championship) { return UnlockedEvents >= championship * 3 + 1; }
    public static bool IsChampionshipComplete(int championship) { return CompletedEvents >= (championship + 1) * 3; }

    public static bool BeginNextEvent()
    {
        if (UnlockedEvents >= EventCount) return false;
        PlayerPrefs.SetInt("ES3_CareerCurrent", UnlockedEvents);
        PlayerPrefs.Save();
        return true;
    }

    public static int RecordFinish(int position)
    {
        int index = CurrentEvent;
        int reward = position == 1 ? 5000 : position == 2 ? 3000 : position == 3 ? 2000 : 1000;
        string bestKey = "ES3_CareerBest_" + index;
        int oldBest = PlayerPrefs.GetInt(bestKey, 0);
        if (oldBest == 0 || position < oldBest) PlayerPrefs.SetInt(bestKey, position);
        if (position == 1) PlayerPrefs.SetInt("ES3_CareerWins", TotalWins + 1);
        if (position <= 3) PlayerPrefs.SetInt("ES3_CareerPodiums", TotalPodiums + 1);
        if (index >= UnlockedEvents) PlayerPrefs.SetInt("ES3_CareerUnlocked", Mathf.Min(EventCount, index + 1));
        if (index >= CompletedEvents) PlayerPrefs.SetInt("ES3_CareerCompleted", Mathf.Min(EventCount, index + 1));
        PlayerPrefs.Save();
        return reward;
    }

    public static int BestPosition(int eventIndex) { return PlayerPrefs.GetInt("ES3_CareerBest_" + eventIndex, 0); }
    public static string ProgressText()
    {
        return "CHAMPIONSHIPS  " + Mathf.Min(3, CompletedEvents / 3 + (CompletedEvents == 9 ? 0 : 0)) + "/3   |   EVENTS  " + CompletedEvents + "/9\nWINS  " + TotalWins + "   |   PODIUMS  " + TotalPodiums;
    }
}
