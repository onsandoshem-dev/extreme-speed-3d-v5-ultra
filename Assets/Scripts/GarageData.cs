using UnityEngine;

[System.Serializable]
public class CarSpec
{
    public string name;
    public string className;
    public int price;
    public float topSpeed;
    public float acceleration;
    public float handling;
    public Color paint;
    public CarSpec(string n, string c, int p, float s, float a, float h, Color col)
    { name=n; className=c; price=p; topSpeed=s; acceleration=a; handling=h; paint=col; }
}

public static class GarageData
{
    public static readonly CarSpec[] Cars = {
        new CarSpec("NIGHTFALL GT", "STREET", 0, 42, 24, 7.0f, new Color(.04f,.38f,.95f)),
        new CarSpec("VORTEX S", "SPORT", 4500, 47, 27, 7.5f, new Color(.85f,.08f,.08f)),
        new CarSpec("PHANTOM R", "MUSCLE", 6500, 49, 28, 6.0f, new Color(.12f,.12f,.14f)),
        new CarSpec("NEON X", "SPORT", 8500, 51, 29, 8.0f, new Color(.1f,.8f,.45f)),
        new CarSpec("APEX GT-R", "SUPERCAR", 11000, 55, 31, 8.2f, new Color(.95f,.55f,.04f)),
        new CarSpec("FALCON RS", "SUPERCAR", 13500, 57, 32, 8.5f, new Color(.65f,.1f,.8f)),
        new CarSpec("STORM V12", "HYPERCAR", 16000, 61, 34, 8.0f, new Color(.85f,.85f,.88f)),
        new CarSpec("TITAN X", "MUSCLE", 18500, 59, 35, 6.8f, new Color(.05f,.65f,.72f)),
        new CarSpec("ECLIPSE Z", "HYPERCAR", 22000, 65, 36, 9.0f, new Color(.9f,.05f,.35f)),
        new CarSpec("INFERNO ONE", "ULTIMATE", 28000, 70, 39, 9.2f, new Color(.98f,.32f,.02f))
    };

    public static int Selected
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt("ES3_SelectedCar", 0), 0, Cars.Length-1); }
        set { PlayerPrefs.SetInt("ES3_SelectedCar", Mathf.Clamp(value,0,Cars.Length-1)); PlayerPrefs.Save(); }
    }
    public static int Credits
    {
        get { if (!PlayerPrefs.HasKey("ES3_Credits")) PlayerPrefs.SetInt("ES3_Credits", 25000); return PlayerPrefs.GetInt("ES3_Credits"); }
        set { PlayerPrefs.SetInt("ES3_Credits", Mathf.Max(0,value)); PlayerPrefs.Save(); }
    }
    public static bool IsUnlocked(int i) => i == 0 || PlayerPrefs.GetInt("ES3_Unlocked_"+i, 0) == 1;
    public static bool Purchase(int i)
    {
        if (i < 0 || i >= Cars.Length) return false;
        if (IsUnlocked(i)) { Selected=i; return true; }
        if (Credits < Cars[i].price) return false;
        Credits -= Cars[i].price; PlayerPrefs.SetInt("ES3_Unlocked_"+i,1); Selected=i; PlayerPrefs.Save(); return true;
    }
    public static int EngineLevel { get => PlayerPrefs.GetInt("ES3_Engine",0); set { PlayerPrefs.SetInt("ES3_Engine",value); PlayerPrefs.Save(); } }
    public static int HandlingLevel { get => PlayerPrefs.GetInt("ES3_Handling",0); set { PlayerPrefs.SetInt("ES3_Handling",value); PlayerPrefs.Save(); } }
    public static int PaintIndex { get => PlayerPrefs.GetInt("ES3_Paint",0); set { PlayerPrefs.SetInt("ES3_Paint",value); PlayerPrefs.Save(); } }
    public static readonly Color[] Paints = {
        new Color(.04f,.38f,.95f), new Color(.9f,.04f,.06f), new Color(.04f,.04f,.05f),
        new Color(.98f,.68f,.02f), new Color(.05f,.78f,.42f), new Color(.82f,.82f,.88f),
        new Color(.58f,.08f,.82f), new Color(.02f,.72f,.82f)
    };
}
