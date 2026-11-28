using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class AIRacer : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 25f;
    public float turnSpeed = 3f;
    public int racerIndex;
    int index;
    Rigidbody rb;
    float laneX;
    float laneChangeAt;

    void Awake()
    {
        rb = GetComponent<Rigidbody>(); rb.mass = 1100f; rb.drag = 0.3f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        laneX = transform.position.x;
    }

    void FixedUpdate()
    {
        if (RaceManager.Instance == null || !RaceManager.Instance.racing || RaceManager.Instance.finished) return;
        if (waypoints == null || waypoints.Length == 0) return;
        Transform target = waypoints[index];
        Vector3 flat = target.position - transform.position; flat.y = 0;
        if (flat.magnitude < 9f) index = (index + 1) % waypoints.Length;
        if (Time.time >= laneChangeAt)
        {
            laneChangeAt = Time.time + Random.Range(1.8f, 3.5f);
            if (AI_RaceDirector.Instance) laneX = AI_RaceDirector.Instance.ChooseLane(this, laneX);
        }
        Vector3 aim = target.position; aim.x = Mathf.Lerp(aim.x, laneX, .72f);
        Vector3 direction = aim - transform.position; direction.y = 0;
        if (direction.sqrMagnitude > .1f)
        {
            Quaternion desired = Quaternion.LookRotation(direction.normalized);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, desired, turnSpeed * Time.fixedDeltaTime));
        }
        float multiplier = AI_RaceDirector.Instance ? AI_RaceDirector.Instance.SpeedMultiplier(racerIndex) : 1f;
        float targetSpeed = speed * multiplier;
        Vector3 forward = transform.forward * targetSpeed;
        rb.velocity = Vector3.Lerp(rb.velocity, new Vector3(forward.x, rb.velocity.y, forward.z), Time.fixedDeltaTime * 1.8f);
    }
}
