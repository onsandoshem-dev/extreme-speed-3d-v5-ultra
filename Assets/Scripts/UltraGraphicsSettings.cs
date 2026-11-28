using UnityEngine;

/// <summary>Platform-aware graphics presets. F6 (Windows) or the GRAPHICS button (mobile) cycles presets.</summary>
public class UltraGraphicsSettings : MonoBehaviour
{
    public enum Profile { AndroidLow, AndroidBalanced, AndroidHigh, WindowsHigh, WindowsUltra }
    public static UltraGraphicsSettings Instance { get; private set; }
    public Profile Current { get; private set; }
    bool panelOpen;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Current = Application.isMobilePlatform ? Profile.AndroidBalanced : Profile.WindowsHigh;
        Apply(Current);
    }

    void Update()
    {
        if (!Application.isMobilePlatform && Input.GetKeyDown(KeyCode.F6)) panelOpen = !panelOpen;
        if (!Application.isMobilePlatform && Input.GetKeyDown(KeyCode.F7)) Cycle();
    }

    public void Cycle()
    {
        int max = Application.isMobilePlatform ? 3 : 2;
        int next = (int)Current + 1;
        if (Application.isMobilePlatform && next > (int)Profile.AndroidHigh) next = 0;
        if (!Application.isMobilePlatform && next > (int)Profile.WindowsUltra) next = (int)Profile.WindowsHigh;
        Apply((Profile)next);
    }

    public void SetProfile(int index) { Apply((Profile)Mathf.Clamp(index, 0, 4)); }

    public void Apply(Profile profile)
    {
        Current = profile;
        bool ultra = profile == Profile.WindowsUltra;
        bool high = profile == Profile.WindowsHigh || profile == Profile.AndroidHigh;
        bool balanced = profile == Profile.AndroidBalanced;
        QualitySettings.vSyncCount = Application.isMobilePlatform ? 0 : (ultra ? 1 : 0);
        Application.targetFrameRate = Application.isMobilePlatform ? (profile == Profile.AndroidLow ? 30 : 60) : (ultra ? 120 : 60);
        QualitySettings.antiAliasing = ultra ? 8 : high ? 4 : balanced ? 2 : 0;
        QualitySettings.shadowResolution = ultra ? ShadowResolution.VeryHigh : high ? ShadowResolution.High : balanced ? ShadowResolution.Medium : ShadowResolution.Low;
        QualitySettings.shadowDistance = ultra ? 180 : high ? 100 : balanced ? 55 : 25;
        QualitySettings.shadowCascades = ultra ? 4 : high ? 2 : 0;
        QualitySettings.pixelLightCount = ultra ? 8 : high ? 4 : balanced ? 2 : 1;
        QualitySettings.softParticles = ultra || high || balanced;
        QualitySettings.realtimeReflectionProbes = ultra || high;
        QualitySettings.anisotropicFiltering = ultra ? AnisotropicFiltering.ForceEnable : AnisotropicFiltering.Enable;
        QualitySettings.lodBias = ultra ? 2.2f : high ? 1.5f : balanced ? 1f : .65f;
        QualitySettings.maximumLODLevel = profile == Profile.AndroidLow ? 1 : 0;
        if (Camera.main)
        {
            Camera.main.allowHDR = ultra || high;
            Camera.main.allowMSAA = ultra || high || balanced;
            Camera.main.farClipPlane = ultra ? 650 : high ? 500 : 320;
        }
    }

    void OnGUI()
    {
        if (Application.isMobilePlatform)
        {
            if (GUI.Button(new Rect(Screen.width - 150, 12, 138, 42), "GRAPHICS: " + ShortName())) Cycle();
            if (GUI.Button(new Rect(Screen.width - 150, 60, 138, 42), "WEATHER: " + (RainWeather.Instance && RainWeather.Instance.RainEnabled ? "RAIN" : "CLEAR"))) { if(RainWeather.Instance) RainWeather.Instance.Toggle(); }
            return;
        }
        if (!panelOpen) return;
        GUI.Box(new Rect(18, 18, 300, 215), "EXTREME SPEED 3D  |  GRAPHICS");
        GUI.Label(new Rect(34, 52, 260, 28), "Current: " + Current);
        if (GUI.Button(new Rect(34, 84, 260, 32), "HIGH - 60 FPS")) Apply(Profile.WindowsHigh);
        if (GUI.Button(new Rect(34, 122, 260, 32), "ULTRA - 120 FPS / HDR")) Apply(Profile.WindowsUltra);
        if (GUI.Button(new Rect(34, 160, 260, 32), "CLOSE  (F6)")) panelOpen = false;
    }

    string ShortName() { return Current.ToString().Replace("Android", "").Replace("Windows", "").ToUpperInvariant(); }
}
