using UnityEngine;

/// <summary>Runtime procedural sports-car body kit with metallic paint, glass, wheel rims and lighting.</summary>
public static class CarModelFactory
{
    public static void Build(Transform root, Color paint)
    {
        Material body = MakeMaterial(paint, .72f, .34f);
        Material glass = MakeMaterial(new Color(.018f, .055f, .075f), .92f, .12f);
        Material rubber = MakeMaterial(new Color(.018f, .02f, .023f), .08f, .88f);
        Material metal = MakeMaterial(new Color(.48f, .52f, .58f), .82f, .25f);
        Material lamp = MakeMaterial(new Color(.72f, .9f, 1f), .35f, .18f, true);
        Material red = MakeMaterial(new Color(1f, .035f, .02f), .25f, .25f, true);

        Part(root, "Wide lower chassis", new Vector3(0,.37f,0), new Vector3(2.08f,.42f,4.15f), body);
        Part(root, "Sculpted bonnet", new Vector3(0,.61f,1.13f), new Vector3(1.88f,.23f,1.55f), body);
        Part(root, "Rear deck", new Vector3(0,.61f,-1.42f), new Vector3(1.86f,.24f,1.05f), body);
        Part(root, "Roof", new Vector3(0,1.12f,-.22f), new Vector3(1.36f,.18f,1.48f), body);
        Part(root, "Windshield", new Vector3(0,.91f,.54f), new Vector3(1.34f,.1f,.68f), glass, new Vector3(-22,0,0));
        Part(root, "Rear glass", new Vector3(0,.91f,-.91f), new Vector3(1.28f,.1f,.56f), glass, new Vector3(22,0,0));
        Part(root, "Left side window", new Vector3(-.72f,1.02f,-.22f), new Vector3(.08f,.38f,1.22f), glass);
        Part(root, "Right side window", new Vector3(.72f,1.02f,-.22f), new Vector3(.08f,.38f,1.22f), glass);
        Part(root, "Front splitter", new Vector3(0,.18f,2.05f), new Vector3(2.02f,.12f,.28f), metal);
        Part(root, "Rear diffuser", new Vector3(0,.18f,-2.02f), new Vector3(1.78f,.16f,.3f), metal);
        Part(root, "Rear wing", new Vector3(0,1.35f,-1.86f), new Vector3(1.85f,.12f,.36f), body);
        Part(root, "Wing support L", new Vector3(-.55f,1.18f,-1.78f), new Vector3(.08f,.28f,.1f), metal);
        Part(root, "Wing support R", new Vector3(.55f,1.18f,-1.78f), new Vector3(.08f,.28f,.1f), metal);
        for (int side=-1; side<=1; side+=2)
        {
            Part(root, "LED headlight", new Vector3(side*.68f,.57f,1.94f), new Vector3(.48f,.12f,.08f), lamp);
            Part(root, "Tail light", new Vector3(side*.69f,.55f,-2.02f), new Vector3(.5f,.13f,.08f), red);
            Part(root, "Side skirt", new Vector3(side*1.01f,.28f,-.05f), new Vector3(.1f,.2f,2.5f), body);
        }
        for (int x=-1;x<=1;x+=2) for (int z=-1;z<=1;z+=2)
        {
            Vector3 p = new Vector3(x*1.02f,.32f,z*1.27f);
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Performance tyre"; wheel.transform.SetParent(root,false); wheel.transform.localPosition=p;
            wheel.transform.localRotation=Quaternion.Euler(0,0,90); wheel.transform.localScale=new Vector3(.68f,.24f,.68f);
            wheel.GetComponent<Renderer>().material=rubber; Object.Destroy(wheel.GetComponent<Collider>());
            GameObject rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name="Alloy rim"; rim.transform.SetParent(root,false); rim.transform.localPosition=new Vector3(p.x+x*.13f,p.y,p.z);
            rim.transform.localRotation=Quaternion.Euler(0,0,90); rim.transform.localScale=new Vector3(.42f,.255f,.42f);
            rim.GetComponent<Renderer>().material=metal; Object.Destroy(rim.GetComponent<Collider>());
            for(int spoke=0;spoke<5;spoke++)
            {
                float a=spoke*Mathf.PI*2/5f;
                Part(root,"Wheel spoke",new Vector3(p.x+x*.14f,p.y+Mathf.Sin(a)*.15f,p.z+Mathf.Cos(a)*.15f),new Vector3(.055f,.055f,.31f),metal,new Vector3(0,spoke*72f,0));
            }
        }
    }

    static void Part(Transform root,string name,Vector3 pos,Vector3 scale,Material mat,Vector3 rotation=default(Vector3))
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.SetParent(root,false);
        go.transform.localPosition=pos; go.transform.localScale=scale; go.transform.localEulerAngles=rotation;
        go.GetComponent<Renderer>().material=mat; Object.Destroy(go.GetComponent<Collider>());
    }

    static Material MakeMaterial(Color color,float metallic,float smoothness,bool emission=false)
    {
        Shader shader=Shader.Find("Standard"); Material m=new Material(shader); m.color=color;
        m.SetFloat("_Metallic",metallic); m.SetFloat("_Glossiness",smoothness);
        if(emission){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*1.6f);} return m;
    }
}
