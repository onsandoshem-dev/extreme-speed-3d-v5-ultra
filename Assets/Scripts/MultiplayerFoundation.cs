using UnityEngine;

/// <summary>Shared race session settings and safe multiplayer capability state.</summary>
public class MultiplayerFoundation : MonoBehaviour
{
    public static MultiplayerFoundation Instance { get; private set; }
    public enum RaceMode { QuickRace, Career, OnlineReady }
    public RaceMode CurrentMode { get; private set; } = RaceMode.QuickRace;
    public string SessionStatus { get; private set; } = "SOLO RACE — AI OPPONENTS";
    void Awake() { Instance = this; }
    public void SelectQuickRace() { CurrentMode = RaceMode.QuickRace; SessionStatus = "SOLO RACE — AI OPPONENTS"; }
    public void SelectCareer() { CurrentMode = RaceMode.Career; SessionStatus = "CAREER RACE"; }
    public void SelectOnlineReady()
    {
        CurrentMode = RaceMode.OnlineReady;
        SessionStatus = "ONLINE MATCHMAKING REQUIRES A DEPLOYED MULTIPLAYER SERVER";
    }
}
