using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

[Serializable] public class ES3LeaderboardEntry
{
    public string playerName;
    public string carName;
    public float raceTime;
    public int finishPosition;
    public int score;
    public string createdUtc;
}
[Serializable] public class ES3LeaderboardResponse { public List<ES3LeaderboardEntry> entries = new List<ES3LeaderboardEntry>(); }

/// <summary>
/// Online leaderboard adapter. Set ES3_LeaderboardUrl to a deployed HTTPS API endpoint.
/// If no endpoint is configured, scores are stored locally and no fake online result is shown.
/// </summary>
public class GlobalLeaderboard : MonoBehaviour
{
    public static GlobalLeaderboard Instance { get; private set; }
    public string PlayerName { get { return PlayerPrefs.GetString("ES3_PlayerName", "RACER"); } }
    public string ApiUrl { get { return PlayerPrefs.GetString("ES3_LeaderboardUrl", "").Trim().TrimEnd('/'); } }
    public string LastStatus { get; private set; } = "LOCAL LEADERBOARD";
    public bool IsOnlineConfigured { get { return ApiUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase); } }
    const string LocalKey = "ES3_LocalLeaderboard_v1";

    void Awake() { if (Instance && Instance != this) { Destroy(gameObject); return; } Instance = this; DontDestroyOnLoad(gameObject); }

    public void Submit(float time, int position, string carName)
    {
        ES3LeaderboardEntry entry = new ES3LeaderboardEntry {
            playerName = PlayerName, carName = carName, raceTime = time,
            finishPosition = position, score = Mathf.Max(0, 10000 - Mathf.RoundToInt(time * 10) - (position - 1) * 1000),
            createdUtc = DateTime.UtcNow.ToString("o")
        };
        SaveLocal(entry);
        if (IsOnlineConfigured) StartCoroutine(PostScore(entry));
        else LastStatus = "SAVED LOCALLY — ONLINE API NOT CONFIGURED";
    }

    void SaveLocal(ES3LeaderboardEntry entry)
    {
        List<ES3LeaderboardEntry> list = GetLocalEntries(); list.Add(entry);
        list.Sort((a,b) => b.score.CompareTo(a.score));
        if (list.Count > 20) list.RemoveRange(20, list.Count - 20);
        PlayerPrefs.SetString(LocalKey, JsonUtility.ToJson(new ES3LeaderboardResponse { entries = list })); PlayerPrefs.Save();
    }
    public List<ES3LeaderboardEntry> GetLocalEntries()
    {
        string json = PlayerPrefs.GetString(LocalKey, "");
        if (string.IsNullOrEmpty(json)) return new List<ES3LeaderboardEntry>();
        try { ES3LeaderboardResponse r = JsonUtility.FromJson<ES3LeaderboardResponse>(json); return r != null && r.entries != null ? r.entries : new List<ES3LeaderboardEntry>(); }
        catch { return new List<ES3LeaderboardEntry>(); }
    }
    IEnumerator PostScore(ES3LeaderboardEntry entry)
    {
        string url = ApiUrl + "/scores";
        byte[] body = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(entry));
        using (UnityWebRequest req = new UnityWebRequest(url, "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(body); req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json"); req.timeout = 12;
            yield return req.SendWebRequest();
            LastStatus = req.result == UnityWebRequest.Result.Success ? "ONLINE SCORE SUBMITTED" : "ONLINE SUBMISSION FAILED — LOCAL SAVE KEPT";
            if (req.result != UnityWebRequest.Result.Success) Debug.LogWarning("Leaderboard submit failed: " + req.error);
        }
    }
    public void Configure(string playerName, string httpsApiUrl)
    {
        PlayerPrefs.SetString("ES3_PlayerName", string.IsNullOrWhiteSpace(playerName) ? "RACER" : playerName.Trim());
        PlayerPrefs.SetString("ES3_LeaderboardUrl", httpsApiUrl == null ? "" : httpsApiUrl.Trim()); PlayerPrefs.Save();
    }
}
