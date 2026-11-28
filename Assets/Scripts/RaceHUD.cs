using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RaceHUD : MonoBehaviour
{
    PlayerCarController player;
    Text speedText, timerText, positionText, statusText, hintText, nitroText, driftText;
    GameObject resultPanel;
    bool resultShown;

    void Start()
    {
        player = FindObjectOfType<PlayerCarController>();
        Canvas canvas = new GameObject("Race HUD").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.gameObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        speedText = MakeText(canvas.transform, "000 KM/H", 26, TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(-24, 22), new Vector2(260, 60));
        timerText = MakeText(canvas.transform, "00:00.0", 22, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(24, -22), new Vector2(220, 50));
        positionText = MakeText(canvas.transform, "POSITION 1/4", 20, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(24, -62), new Vector2(240, 45));
        statusText = MakeText(canvas.transform, "3", 48, TextAnchor.MiddleCenter, new Vector2(.5f, .72f), Vector2.zero, new Vector2(500, 100));
        hintText = MakeText(canvas.transform, "WASD / ARROWS DRIVE  •  SHIFT NITRO  •  SPACE DRIFT  •  R RESET", 15, TextAnchor.LowerCenter, new Vector2(.5f, 0), new Vector2(0, 18), new Vector2(760, 35));
        nitroText = MakeText(canvas.transform, "NITRO 100%  [SHIFT]", 18, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(-24, -28), new Vector2(260, 38));
        driftText = MakeText(canvas.transform, "", 22, TextAnchor.MiddleCenter, new Vector2(.5f, .58f), Vector2.zero, new Vector2(420, 42));

        if (Application.isMobilePlatform) CreateTouchControls(canvas.transform);
        BuildResultPanel(canvas.transform);
    }

    Text MakeText(Transform parent, string value, int size, TextAnchor anchor, Vector2 pivot, Vector2 pos, Vector2 dims)
    {
        GameObject go = new GameObject(value);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = pivot;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = dims;
        Text t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size;
        t.alignment = anchor;
        t.color = Color.white;
        t.fontStyle = FontStyle.Bold;
        t.text = value;
        return t;
    }

    void Update()
    {
        if (!player) return;
        speedText.text = Mathf.RoundToInt(player.SpeedKmh).ToString("000") + " KM/H";
        float t = RaceManager.Instance ? RaceManager.Instance.raceTime : 0;
        timerText.text = string.Format("{0:00}:{1:00}.{2:0}", Mathf.Floor(t / 60), Mathf.Floor(t % 60), (t * 10) % 10);
        statusText.text = RaceManager.Instance ? RaceManager.Instance.status : "";
        positionText.text = "POSITION  " + EstimatePosition() + "/4";
        nitroText.text = "NITRO  " + Mathf.RoundToInt(player.NitroCharge) + "%  [SHIFT]";
        driftText.text = player.IsDrifting ? "DRIFT  +" + Mathf.RoundToInt(player.DriftScore) : "";
        RaceManager rm = RaceManager.Instance;
        if (rm != null && rm.finished && !resultShown) ShowResults(rm);
    }


    void BuildResultPanel(Transform parent)
    {
        resultPanel = new GameObject("Race Results Panel");
        resultPanel.transform.SetParent(parent, false);
        RectTransform rt = resultPanel.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(.5f, .5f); rt.anchorMax = new Vector2(.5f, .5f);
        rt.pivot = new Vector2(.5f, .5f); rt.sizeDelta = new Vector2(620, 330);
        Image bg = resultPanel.AddComponent<Image>(); bg.color = new Color(.015f, .025f, .06f, .96f);
        resultPanel.SetActive(false);
        MakeText(resultPanel.transform, "RACE COMPLETE", 34, TextAnchor.MiddleCenter, new Vector2(.5f, .82f), Vector2.zero, new Vector2(560, 60));
        MakeText(resultPanel.transform, "", 22, TextAnchor.MiddleCenter, new Vector2(.5f, .53f), Vector2.zero, new Vector2(560, 115)).name = "ResultDetails";
        GameObject button = new GameObject("BACK TO GARAGE"); button.transform.SetParent(resultPanel.transform, false);
        RectTransform br = button.AddComponent<RectTransform>(); br.anchorMin = br.anchorMax = new Vector2(.5f, .18f); br.pivot = new Vector2(.5f, .5f); br.sizeDelta = new Vector2(260, 58);
        Image bi = button.AddComponent<Image>(); bi.color = new Color(.04f, .38f, .72f, 1f);
        Button b = button.AddComponent<Button>(); b.onClick.AddListener(() => { resultPanel.SetActive(false); GarageUI.ShowGarage(); });
        GameObject label = new GameObject("Text"); label.transform.SetParent(button.transform, false);
        RectTransform lr = label.AddComponent<RectTransform>(); lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = Vector2.zero; lr.offsetMax = Vector2.zero;
        Text tx = label.AddComponent<Text>(); tx.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); tx.text = "BACK TO GARAGE"; tx.fontSize = 19; tx.fontStyle = FontStyle.Bold; tx.alignment = TextAnchor.MiddleCenter; tx.color = Color.white; tx.raycastTarget = false;
    }

    void ShowResults(RaceManager rm)
    {
        resultShown = true;
        resultPanel.SetActive(true);
        Transform details = resultPanel.transform.Find("ResultDetails");
        Text t = details ? details.GetComponent<Text>() : null;
        string place = rm.finishPosition == 1 ? "1ST PLACE" : rm.finishPosition == 2 ? "2ND PLACE" : rm.finishPosition == 3 ? "3RD PLACE" : "4TH PLACE";
        string eventLine = rm.isCareerRace ? CareerProgression.ChampionshipName(CareerProgression.CurrentEvent) + "\n" + CareerProgression.EventName(CareerProgression.CurrentEvent) : "QUICK RACE";
        string board = GlobalLeaderboard.Instance ? GlobalLeaderboard.Instance.LastStatus : "LOCAL LEADERBOARD";
        if (t) t.text = eventLine + "\n" + place + "   |   TIME " + rm.raceTime.ToString("0.0") + "s\nREWARD  +" + rm.careerReward.ToString("N0") + " CREDITS\n" + board;
    }

    int EstimatePosition()
    {
        if (!player) return 1;
        int pos = 1;
        foreach (AIRacer ai in FindObjectsOfType<AIRacer>())
            if (ai.transform.position.z > player.transform.position.z) pos++;
        return Mathf.Clamp(pos, 1, 4);
    }

    void CreateTouchControls(Transform parent)
    {
        AddHoldButton(parent, "◀", new Vector2(0, 0), new Vector2(85, 85), () => MobileInput.Steer = -1, () => MobileInput.Steer = 0);
        AddHoldButton(parent, "▶", new Vector2(0, 0), new Vector2(185, 85), () => MobileInput.Steer = 1, () => MobileInput.Steer = 0);
        AddHoldButton(parent, "BRAKE", new Vector2(1, 0), new Vector2(-190, 85), () => MobileInput.Brake = 1, () => MobileInput.Brake = 0);
        AddHoldButton(parent, "GO", new Vector2(1, 0), new Vector2(-85, 85), () => MobileInput.Throttle = 1, () => MobileInput.Throttle = 0);
        AddHoldButton(parent, "NITRO", new Vector2(1, 0), new Vector2(-90, 175), () => MobileInput.Nitro = 1, () => MobileInput.Nitro = 0);
        AddHoldButton(parent, "DRIFT", new Vector2(1, 0), new Vector2(-195, 175), () => MobileInput.Drift = 1, () => MobileInput.Drift = 0);
    }

    void AddHoldButton(Transform parent, string label, Vector2 anchor, Vector2 pos, System.Action down, System.Action up)
    {
        GameObject go = new GameObject(label);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor; rt.pivot = new Vector2(.5f, .5f);
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(88, 72);
        Image img = go.AddComponent<Image>(); img.color = new Color(0.05f, 0.08f, 0.12f, .68f);
        Text txt = MakeText(go.transform, label, 18, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), Vector2.zero, new Vector2(88, 72));
        txt.raycastTarget = false;
        HoldButton hold = go.AddComponent<HoldButton>();
        hold.down = down; hold.up = up;
    }
}

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public System.Action down, up;
    public void OnPointerDown(PointerEventData e) { down?.Invoke(); }
    public void OnPointerUp(PointerEventData e) { up?.Invoke(); }
    public void OnPointerExit(PointerEventData e) { up?.Invoke(); }
}
