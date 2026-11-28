using UnityEngine;

[RequireComponent(typeof(PlayerCarController))]
public class VehicleSurfaceEffects : MonoBehaviour
{
    PlayerCarController car; ParticleSystem dust, tyre;
    void Awake()
    {
        car=GetComponent<PlayerCarController>();
        dust=Make("Road Dust",new Vector3(0,.12f,-1.25f),new Color(.58f,.48f,.34f),18,1.3f,.55f);
        tyre=Make("Tyre Smoke",new Vector3(0,.12f,-1.25f),new Color(.7f,.72f,.74f),38,.8f,.4f);
    }
    void Update()
    {
        if(!car)return;
        bool onRoad=Mathf.Abs(transform.position.x)<10.5f;
        var d=dust.emission; d.enabled=onRoad&&car.SpeedKmh>18&&!car.IsDrifting;
        var t=tyre.emission; t.enabled=car.IsDrifting;
    }
    ParticleSystem Make(string name,Vector3 pos,Color color,float rate,float life,float size)
    {
        GameObject go=new GameObject(name);go.transform.SetParent(transform,false);go.transform.localPosition=pos;
        ParticleSystem ps=go.AddComponent<ParticleSystem>();var main=ps.main;main.loop=true;main.startLifetime=life;main.startSpeed=2.2f;main.startSize=size;main.startColor=color;main.simulationSpace=ParticleSystemSimulationSpace.World;
        var em=ps.emission;em.rateOverTime=rate;em.enabled=false;var sh=ps.shape;sh.shapeType=ParticleSystemShapeType.Cone;sh.angle=25;sh.radius=.45f;
        var r=ps.GetComponent<ParticleSystemRenderer>();r.material=new Material(Shader.Find("Sprites/Default"));r.material.color=color;ps.Play();return ps;
    }
}
