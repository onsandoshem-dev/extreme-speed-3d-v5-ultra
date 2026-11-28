using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    Material roadMat, grassMat, lineMat, barrierMat;

    void Start()
    {
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        gameObject.AddComponent<UltraGraphicsSettings>();
        BuildMaterials();
        BuildWorld();
        if (UltraGraphicsSettings.Instance) UltraGraphicsSettings.Instance.Apply(UltraGraphicsSettings.Instance.Current);
        BuildPlayer();
        gameObject.AddComponent<RainWeather>();
        BuildOpponents();
        gameObject.AddComponent<AI_RaceDirector>();
        gameObject.AddComponent<MultiplayerFoundation>();
        gameObject.AddComponent<GlobalLeaderboard>();
        gameObject.AddComponent<RaceManager>();
        gameObject.AddComponent<RaceHUD>();
        gameObject.AddComponent<GarageUI>();
    }

    void BuildMaterials()
    {
        roadMat = Mat(new Color(.055f, .062f, .075f)); roadMat.SetFloat("_Metallic", .18f); roadMat.SetFloat("_Glossiness", .48f);
        grassMat = Mat(new Color(.12f, .29f, .13f)); grassMat.SetFloat("_Glossiness", .12f);
        lineMat = Mat(new Color(1f, .82f, .12f));
        barrierMat = Mat(new Color(.78f, .12f, .08f)); barrierMat.SetFloat("_Metallic", .25f); barrierMat.SetFloat("_Glossiness", .35f);
    }

    Material Mat(Color c)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.color = c;
        return m;
    }

    void BuildWorld()
    {
        RenderSettings.ambientLight = new Color(.52f, .56f, .62f);
        RenderSettings.reflectionIntensity = 1.05f;
        RenderSettings.defaultReflectionResolution = 128;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        Shader proceduralSky = Shader.Find("Skybox/Procedural");
        if (proceduralSky) { RenderSettings.skybox = new Material(proceduralSky); RenderSettings.skybox.SetFloat("_AtmosphereThickness", 1.15f); RenderSettings.skybox.SetFloat("_Exposure", 1.15f); }
        RenderSettings.ambientSkyColor = new Color(.48f,.58f,.72f);
        RenderSettings.ambientEquatorColor = new Color(.34f,.36f,.38f);
        RenderSettings.ambientGroundColor = new Color(.16f,.17f,.15f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.55f, .62f, .68f);
        RenderSettings.fogDensity = .0018f;
        GameObject ground = Cube("Ground", new Vector3(0, -0.7f, 150), new Vector3(220, 1, 500), grassMat);
        GameObject road = Cube("Street", new Vector3(0, -0.1f, 150), new Vector3(22, .3f, 500), roadMat);
        for (int z = -90; z < 400; z += 12)
        {
            Cube("Centre dash", new Vector3(0, .07f, z), new Vector3(.22f, .04f, 5), lineMat);
            Cube("Left lane", new Vector3(-7.2f, .07f, z), new Vector3(.12f, .04f, 5), lineMat);
            Cube("Right lane", new Vector3(7.2f, .07f, z), new Vector3(.12f, .04f, 5), lineMat);
        }
        for (int z = -100; z < 420; z += 18)
        {
            Cube("Barrier L", new Vector3(-11.5f, .5f, z), new Vector3(.6f, 1.2f, 16), barrierMat);
            Cube("Barrier R", new Vector3(11.5f, .5f, z), new Vector3(.6f, 1.2f, 16), barrierMat);
            if (z % 36 == 0)
            {
                float h1 = Random.Range(8, 24), h2 = Random.Range(8, 28);
                Cube("City block", new Vector3(-25, h1 / 2 - .2f, z), new Vector3(16, h1, 14), Mat(new Color(.22f, .27f, .34f)));
                Cube("City block", new Vector3(25, h2 / 2 - .2f, z + 12), new Vector3(16, h2, 14), Mat(new Color(.32f, .29f, .28f)));
            }
        }
        // Detailed roadside props: lamps, trees and reflective road studs.
        Material trunkMat = Mat(new Color(.20f,.11f,.055f));
        Material leafMat = Mat(new Color(.075f,.24f,.10f));
        Material lampMat = Mat(new Color(.78f,.86f,1f)); lampMat.EnableKeyword("_EMISSION"); lampMat.SetColor("_EmissionColor",new Color(.65f,.78f,1f)*1.5f);
        for (int z=-70; z<390; z+=28)
        {
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*15.5f;
                Cube("Street lamp pole",new Vector3(x,4.2f,z),new Vector3(.16f,8.4f,.16f),barrierMat);
                Cube("Street lamp arm",new Vector3(x-side*1.25f,8.25f,z),new Vector3(2.6f,.14f,.16f),barrierMat);
                Cube("LED street lamp",new Vector3(x-side*2.35f,8.15f,z),new Vector3(.72f,.18f,.48f),lampMat);
                if(z%56==0)
                {
                    Cube("Tree trunk",new Vector3(side*23f,2.1f,z+7),new Vector3(.75f,4.2f,.75f),trunkMat);
                    GameObject crown=GameObject.CreatePrimitive(PrimitiveType.Sphere); crown.name="Roadside tree crown"; crown.transform.position=new Vector3(side*23f,5.1f,z+7); crown.transform.localScale=new Vector3(4.8f,5.4f,4.8f); crown.GetComponent<Renderer>().material=leafMat;
                }
            }
        }
        // Procedural sky lighting and soft contact shadows.
        // Finish gantry
        Cube("Finish beam", new Vector3(0, 6, 275), new Vector3(23, .7f, .8f), lineMat);
        Cube("Finish post L", new Vector3(-10.5f, 3, 275), new Vector3(.7f, 6, .8f), lineMat);
        Cube("Finish post R", new Vector3(10.5f, 3, 275), new Vector3(.7f, 6, .8f), lineMat);
        GameObject finish = new GameObject("Finish Trigger");
        finish.transform.position = new Vector3(0, 1, 275);
        BoxCollider bc = finish.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(22, 4, 2);
        finish.AddComponent<FinishTrigger>();

        GameObject sun = new GameObject("Sun");
        Light l = sun.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.35f; l.shadows = LightShadows.Soft; l.shadowStrength = .82f;
        sun.transform.rotation = Quaternion.Euler(48, -28, 0);

        GameObject cam = new GameObject("Main Camera");
        Camera camera = cam.AddComponent<Camera>(); camera.fieldOfView = 68;
        cam.tag = "MainCamera";
        cam.AddComponent<AudioListener>();
        ChaseCamera follow = cam.AddComponent<ChaseCamera>();
        follow.offset = new Vector3(0, 5.5f, -10.5f);
    }

    void BuildPlayer()
    {
        int selected = GarageData.Selected;
        CarSpec spec = GarageData.Cars[selected];
        Color paint = GarageData.Paints[GarageData.PaintIndex];
        GameObject car = MakeCar("PLAYER", new Vector3(0, .85f, -8), paint);
        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.None;
        PlayerCarController controller = car.AddComponent<PlayerCarController>();
        controller.maxSpeed = spec.topSpeed + GarageData.EngineLevel * 2.5f;
        controller.acceleration = spec.acceleration + GarageData.EngineLevel * 1.8f;
        controller.lateralGrip = spec.handling + GarageData.HandlingLevel * .55f;
        controller.suspensionStiffness = 12000f;
        controller.suspensionDamping = 2200f;
        car.AddComponent<AdvancedRaceEffects>();
        car.AddComponent<VehicleSurfaceEffects>();
        Camera.main.GetComponent<ChaseCamera>().target = car.transform;
    }

    void BuildOpponents()
    {
        float[] xs = { -4.5f, 4.5f, 0f };
        float[] zs = { -16f, -22f, -30f };
        Transform[] path = new Transform[4];
        Vector3[] points = { new Vector3(-5, .8f, 40), new Vector3(5, .8f, 120), new Vector3(-5, .8f, 205), new Vector3(0, .8f, 265) };
        for (int i = 0; i < 4; i++) { GameObject p = new GameObject("AI waypoint"); p.transform.position = points[i]; path[i] = p.transform; }
        for (int i = 0; i < 3; i++)
        {
            GameObject ai = MakeCar("RIVAL " + (i + 1), new Vector3(xs[i], .85f, zs[i]), new Color(.85f - i * .18f, .12f + i * .2f, .16f));
            ai.AddComponent<Rigidbody>();
            AIRacer racer = ai.AddComponent<AIRacer>();
            racer.waypoints = path;
            racer.racerIndex = i;
            racer.speed = 23f + i * 2.5f;
        }
    }

    GameObject MakeCar(string name, Vector3 pos, Color color)
    {
        GameObject root = new GameObject(name);
        root.transform.position = pos;
        BoxCollider carCollider = root.AddComponent<BoxCollider>();
        carCollider.center = new Vector3(0, 0.55f, 0);
        carCollider.size = new Vector3(2.05f, 1.15f, 4.1f);
        CarModelFactory.Build(root.transform, color);
        return root;
    }

    void CubeChild(Transform parent, string name, Vector3 local, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.SetParent(parent); go.transform.localPosition = local; go.transform.localScale = scale;
        go.GetComponent<Renderer>().material = mat;
        Collider c = go.GetComponent<Collider>(); if (c) Destroy(c);
    }

    GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.position = pos; go.transform.localScale = scale;
        go.GetComponent<Renderer>().material = mat;
        return go;
    }
}

public class FinishTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerCarController>()) RaceManager.Instance?.Finish();
    }
}
