using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerCarController : MonoBehaviour
{
    public float acceleration = 24f;
    public float reverseAcceleration = 12f;
    public float maxSpeed = 42f;
    public float turnRate = 95f;
    public float brakePower = 35f;
    public float lateralGrip = 7f;
    public float nitroMultiplier = 1.45f;
    [Header("V5 Suspension / Grip")]
    public float suspensionStiffness = 12000f;
    public float suspensionDamping = 2200f;
    public float suspensionRestLength = .38f;
    public float wheelRadius = .34f;
    public float downforce = .004f;
    public float driftGrip = 2.2f;

    Rigidbody rb;
    float steerInput, throttleInput, brakeInput;
    bool handbrake;
    public bool Nitro { get; set; }
    public bool NitroActive { get; private set; }
    public bool IsDrifting { get; private set; }
    public float NitroCharge { get; private set; } = 100f;
    public float DriftScore { get; private set; }
    public float SpeedKmh => rb ? rb.velocity.magnitude * 3.6f : 0f;

    void Awake()
    {
        rb=GetComponent<Rigidbody>(); rb.mass=1280f; rb.drag=.035f; rb.angularDrag=1.8f;
        rb.centerOfMass=new Vector3(0,.22f,.08f);
        rb.interpolation=RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
    }

    void Update()
    {
        float keySteer=Input.GetAxisRaw("Horizontal");
        float keyThrottle=Input.GetAxisRaw("Vertical");
        steerInput=Mathf.Abs(keySteer)>.01f ? keySteer : MobileInput.Steer;
        throttleInput=Mathf.Abs(keyThrottle)>.01f ? keyThrottle : MobileInput.Throttle;
        brakeInput=Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow) ? 1f : MobileInput.Brake;
        handbrake=Input.GetKey(KeyCode.Space) || MobileInput.Drift > .5f;
        Nitro=Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || MobileInput.Nitro > .5f;
        if (Input.GetKeyDown(KeyCode.R)) ResetCar();
    }

    void FixedUpdate()
    {
        if (RaceManager.Instance==null || !RaceManager.Instance.racing || RaceManager.Instance.finished)
        { NitroActive=false; IsDrifting=false; return; }
        Vector3 localVel=transform.InverseTransformDirection(rb.velocity);
        ApplySuspension();
        rb.AddForce(-transform.up * rb.velocity.sqrMagnitude * downforce, ForceMode.Acceleration);
        float speedFactor=Mathf.Clamp01(rb.velocity.magnitude/5f);
        NitroActive = Nitro && NitroCharge > 0f && racingInputAllowed();
        NitroCharge = Mathf.Clamp(NitroCharge + (NitroActive ? -34f : 13f) * Time.fixedDeltaTime, 0f, 100f);
        float power=NitroActive ? nitroMultiplier : 1f;
        IsDrifting = handbrake && rb.velocity.magnitude > 8f && Mathf.Abs(steerInput) > .15f;
        if (IsDrifting) DriftScore += rb.velocity.magnitude * Mathf.Abs(steerInput) * Time.fixedDeltaTime;
        if (throttleInput>.05f && rb.velocity.magnitude<maxSpeed*power)
            rb.AddForce(transform.forward*throttleInput*acceleration*power,ForceMode.Acceleration);
        else if (throttleInput<-.05f && localVel.z>-8f)
            rb.AddForce(-transform.forward*-throttleInput*reverseAcceleration,ForceMode.Acceleration);
        if (brakeInput>.05f) rb.AddForce(-rb.velocity.normalized*brakeInput*brakePower,ForceMode.Acceleration);
        float steer=steerInput*turnRate*Mathf.Lerp(.35f,1f,speedFactor);
        if (rb.velocity.magnitude>1f) rb.MoveRotation(rb.rotation*Quaternion.Euler(0,steer*Time.fixedDeltaTime,0));
        float grip = handbrake ? driftGrip : lateralGrip;
        rb.AddForce(-transform.right*localVel.x*grip,ForceMode.Acceleration);
        rb.AddTorque(-transform.up * rb.angularVelocity.y * 1.35f, ForceMode.Acceleration);
        if (rb.velocity.magnitude>maxSpeed*power) rb.velocity=rb.velocity.normalized*maxSpeed*power;
        if (rb.position.y<.2f) rb.position=new Vector3(rb.position.x,.2f,rb.position.z);
    }

    void ApplySuspension()
    {
        Vector3[] wheels = { new Vector3(-.82f,.45f,1.25f), new Vector3(.82f,.45f,1.25f), new Vector3(-.82f,.45f,-1.25f), new Vector3(.82f,.45f,-1.25f) };
        float rayLength = suspensionRestLength + wheelRadius;
        for(int i=0;i<wheels.Length;i++)
        {
            Vector3 origin=transform.TransformPoint(wheels[i]);
            if(Physics.Raycast(origin,-transform.up,out RaycastHit hit,rayLength,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            {
                float compression=(suspensionRestLength+wheelRadius)-hit.distance;
                if(compression>0f)
                {
                    Vector3 pointVelocity=rb.GetPointVelocity(hit.point);
                    float spring=suspensionStiffness*compression;
                    float damper=-Vector3.Dot(pointVelocity,transform.up)*suspensionDamping;
                    rb.AddForceAtPosition(transform.up*Mathf.Max(0f,spring+damper),hit.point,ForceMode.Force);
                }
            }
        }
    }

    bool racingInputAllowed() { return RaceManager.Instance != null && RaceManager.Instance.racing && !RaceManager.Instance.finished; }

    public void ResetCar()
    {
        rb.velocity=Vector3.zero; rb.angularVelocity=Vector3.zero;
        IsDrifting=false; NitroActive=false;
        transform.SetPositionAndRotation(new Vector3(0,.8f,-8),Quaternion.identity);
    }
}

public static class MobileInput { public static float Steer,Throttle,Brake,Nitro,Drift; }
