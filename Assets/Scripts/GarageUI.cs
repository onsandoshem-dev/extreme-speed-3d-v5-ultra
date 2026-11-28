using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GarageUI : MonoBehaviour
{
    PlayerCarController player;
    Text title, detail, credits, feedback, engineLabel, handlingLabel, careerLabel;
    GameObject panel;
    int current;
    bool racing;

    void Start()
    {
        player = FindObjectOfType<PlayerCarController>();
        current = GarageData.Selected;
        BuildUI();
        Refresh();
    }

    void BuildUI()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }
        GameObject canvasGO = new GameObject("Garage Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGO.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Garage Panel");
        panel.transform.SetParent(canvas.transform, false);
        RectTransform pr = panel.AddComponent<RectTransform>();
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = Vector2.zero; pr.offsetMax = Vector2.zero;
        Image bg = panel.AddComponent<Image>(); bg.color = new Color(.015f,.025f,.055f,.94f);

        title = Label(panel.transform, "EXTREME SPEED 3D  |  STREET GARAGE", 34, new Vector2(.5f,.91f), new Vector2(900,60), TextAnchor.MiddleCenter);
        credits = Label(panel.transform, "CREDITS: 0", 22, new Vector2(.86f,.91f), new Vector2(280,50), TextAnchor.MiddleRight);
        detail = Label(panel.transform, "", 25, new Vector2(.5f,.66f), new Vector2(760,110), TextAnchor.MiddleCenter);
        feedback = Label(panel.transform, "Choose your ride. Upgrade it. Own the streets.", 18, new Vector2(.5f,.49f), new Vector2(850,40), TextAnchor.MiddleCenter);
        engineLabel = Label(panel.transform, "", 17, new Vector2(.31f,.31f), new Vector2(280,35), TextAnchor.MiddleCenter);
        handlingLabel = Label(panel.transform, "", 17, new Vector2(.69f,.31f), new Vector2(280,35), TextAnchor.MiddleCenter);
        careerLabel = Label(panel.transform, "", 16, new Vector2(.5f,.145f), new Vector2(900,42), TextAnchor.MiddleCenter);

        ButtonAt(panel.transform, "PREVIOUS CAR", new Vector2(.17f,.66f), new Vector2(210,65), () => ChangeCar(-1));
        ButtonAt(panel.transform, "NEXT CAR", new Vector2(.83f,.66f), new Vector2(210,65), () => ChangeCar(1));
        ButtonAt(panel.transform, "BUY / SELECT", new Vector2(.5f,.40f), new Vector2(260,58), BuySelect);
        ButtonAt(panel.transform, "CHANGE PAINT", new Vector2(.25f,.21f), new Vector2(230,58), ChangePaint);
        ButtonAt(panel.transform, "ENGINE UPGRADE", new Vector2(.5f,.21f), new Vector2(230,58), UpgradeEngine);
        ButtonAt(panel.transform, "HANDLING UPGRADE", new Vector2(.75f,.21f), new Vector2(250,58), UpgradeHandling);
        ButtonAt(panel.transform, "CAREER / CHAMPIONSHIP", new Vector2(.32f,.075f), new Vector2(330,62), StartCareer);
        ButtonAt(panel.transform, "QUICK RACE", new Vector2(.68f,.075f), new Vector2(260,62), StartRace);
    }

    Text Label(Transform parent, string value, int size, Vector2 anchor, Vector2 dims, TextAnchor align)
    {
        GameObject go = new GameObject("Label"); go.transform.SetParent(parent,false);
        RectTransform rt=go.AddComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=anchor; rt.pivot=new Vector2(.5f,.5f); rt.anchoredPosition=Vector2.zero; rt.sizeDelta=dims;
        Text t=go.AddComponent<Text>(); t.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize=size; t.alignment=align; t.color=Color.white; t.fontStyle=FontStyle.Bold; t.text=value; return t;
    }

    void ButtonAt(Transform parent, string caption, Vector2 anchor, Vector2 dims, UnityEngine.Events.UnityAction action)
    {
        GameObject go=new GameObject(caption); go.transform.SetParent(parent,false);
        RectTransform rt=go.AddComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=anchor; rt.pivot=new Vector2(.5f,.5f); rt.anchoredPosition=Vector2.zero; rt.sizeDelta=dims;
        Image img=go.AddComponent<Image>(); img.color=new Color(.04f,.38f,.72f,.96f);
        Button b=go.AddComponent<Button>(); b.onClick.AddListener(action);
        GameObject label=new GameObject("Text"); label.transform.SetParent(go.transform,false);
        RectTransform tr=label.AddComponent<RectTransform>(); tr.anchorMin=Vector2.zero; tr.anchorMax=Vector2.one; tr.offsetMin=Vector2.zero; tr.offsetMax=Vector2.zero;
        Text tx=label.AddComponent<Text>(); tx.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); tx.text=caption; tx.fontSize=17; tx.fontStyle=FontStyle.Bold; tx.alignment=TextAnchor.MiddleCenter; tx.color=Color.white; tx.raycastTarget=false;
    }

    void ChangeCar(int delta)
    {
        current=(current+delta+GarageData.Cars.Length)%GarageData.Cars.Length;
        Refresh();
    }

    void BuySelect()
    {
        if (!GarageData.IsUnlocked(current))
        {
            if (!GarageData.Purchase(current)) { feedback.text="Not enough credits. Win races to earn more."; return; }
            feedback.text="Vehicle purchased and selected!";
        }
        else { GarageData.Selected=current; feedback.text="Vehicle selected!"; }
        ApplyCar();
        Refresh();
    }

    void ChangePaint()
    {
        GarageData.PaintIndex=(GarageData.PaintIndex+1)%GarageData.Paints.Length;
        ApplyCar(); feedback.text="Paint updated.";
    }

    void UpgradeEngine()
    {
        int level=GarageData.EngineLevel;
        int cost=2500+(level*2500);
        if (level>=5) { feedback.text="Engine is fully upgraded."; return; }
        if (GarageData.Credits<cost) { feedback.text="Not enough credits for engine upgrade."; return; }
        GarageData.Credits-=cost; GarageData.EngineLevel=level+1; ApplyCar(); Refresh();
        feedback.text="Engine upgraded!";
    }

    void UpgradeHandling()
    {
        int level=GarageData.HandlingLevel;
        int cost=2000+(level*2000);
        if (level>=5) { feedback.text="Handling is fully upgraded."; return; }
        if (GarageData.Credits<cost) { feedback.text="Not enough credits for handling upgrade."; return; }
        GarageData.Credits-=cost; GarageData.HandlingLevel=level+1; ApplyCar(); Refresh();
        feedback.text="Handling upgraded!";
    }

    void ApplyCar()
    {
        if (!player) return;
        CarSpec spec=GarageData.Cars[GarageData.Selected];
        player.maxSpeed=spec.topSpeed+GarageData.EngineLevel*2.5f;
        player.acceleration=spec.acceleration+GarageData.EngineLevel*1.8f;
        player.lateralGrip=spec.handling+GarageData.HandlingLevel*.55f;
        Transform body=player.transform.Find("Body");
        if (body)
        {
            Renderer r=body.GetComponent<Renderer>();
            if (r) r.material.color=GarageData.Paints[GarageData.PaintIndex];
        }
    }

    void Refresh()
    {
        CarSpec c=GarageData.Cars[current];
        bool unlocked=GarageData.IsUnlocked(current);
        title.text="EXTREME SPEED 3D  |  STREET GARAGE";
        credits.text="CREDITS: "+GarageData.Credits.ToString("N0");
        detail.text=c.name+"\n"+c.className+"  |  TOP SPEED "+Mathf.RoundToInt(c.topSpeed)+"  |  POWER "+Mathf.RoundToInt(c.acceleration*10);
        engineLabel.text="ENGINE LEVEL: "+GarageData.EngineLevel+"/5";
        handlingLabel.text="HANDLING LEVEL: "+GarageData.HandlingLevel+"/5";
        feedback.text=unlocked ? "UNLOCKED  •  "+(current==GarageData.Selected ? "CURRENT RIDE" : "READY TO SELECT") : "LOCKED  •  PRICE: "+c.price.ToString("N0")+" CREDITS";
        careerLabel.text = CareerProgression.ProgressText();
    }

    void StartCareer()
    {
        if (!GarageData.IsUnlocked(GarageData.Selected)) { feedback.text="Select an unlocked vehicle first."; return; }
        if (CareerProgression.UnlockedEvents >= CareerProgression.EventCount) { feedback.text="CAREER COMPLETE! You conquered all championships."; return; }
        CareerProgression.BeginNextEvent();
        int eventIndex = CareerProgression.CurrentEvent;
        feedback.text = CareerProgression.ChampionshipName(eventIndex) + "  |  " + CareerProgression.EventName(eventIndex);
        ApplyCar();
        panel.SetActive(false);
        RaceManager.CareerRaceRequested = true;
        RaceManager.BeginRace();
    }

    public static void ShowGarage()
    {
        GarageUI ui = FindObjectOfType<GarageUI>();
        if (ui != null && ui.panel != null) { ui.panel.SetActive(true); ui.Refresh(); }
    }

    void StartRace()
    {
        if (!GarageData.IsUnlocked(GarageData.Selected)) { feedback.text="Select an unlocked vehicle first."; return; }
        ApplyCar();
        panel.SetActive(false);
        racing=true;
        RaceManager.BeginRace();
    }
}
