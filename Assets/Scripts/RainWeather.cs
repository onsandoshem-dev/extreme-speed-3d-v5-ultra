using UnityEngine;

/// <summary>Local rain volume and wet-road ambience. Toggle with F8 or the on-screen WEATHER control.</summary>
public class RainWeather : MonoBehaviour
{
    public static RainWeather Instance { get; private set; }
    public bool RainEnabled { get; private set; }
    ParticleSystem rain;
    Transform follow;
    float originalFog;

    void Awake()
    {
        Instance=this; originalFog=RenderSettings.fogDensity;
        GameObject volume=new GameObject("V5 Rain Volume"); volume.transform.SetParent(transform,false);
        rain=volume.AddComponent<ParticleSystem>(); var main=rain.main; main.loop=true; main.startLifetime=1.25f; main.startSpeed=24f; main.startSize=.035f; main.startColor=new Color(.68f,.78f,.9f,.7f); main.simulationSpace=ParticleSystemSimulationSpace.Local; main.maxParticles=2600;
        var emission=rain.emission; emission.rateOverTime=0; var shape=rain.shape; shape.shapeType=ParticleSystemShapeType.Box; shape.scale=new Vector3(32,18,32);
        var renderer=rain.GetComponent<ParticleSystemRenderer>(); renderer.renderMode=ParticleSystemRenderMode.Stretch; renderer.velocityScale=.04f; renderer.lengthScale=2.5f; renderer.material=new Material(Shader.Find("Particles/Standard Unlit"));
        rain.Play();
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F8)) Toggle();
        if(!follow){var player=FindObjectOfType<PlayerCarController>();if(player)follow=player.transform;}
        if(follow)transform.position=follow.position+Vector3.up*7f;
    }
    public void Toggle()
    {
        RainEnabled=!RainEnabled; var e=rain.emission; e.rateOverTime=RainEnabled?1800:0;
        RenderSettings.fogDensity=RainEnabled?originalFog*1.45f:originalFog;
        RenderSettings.ambientLight=RainEnabled?new Color(.38f,.43f,.5f):new Color(.52f,.56f,.62f);
    }
}
