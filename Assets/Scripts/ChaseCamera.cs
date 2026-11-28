using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 5.2f, -9.5f);
    public float smooth = 6f;

    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * smooth);
        Quaternion look = Quaternion.LookRotation((target.position + Vector3.up * 1.1f) - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * smooth);
    }
}
