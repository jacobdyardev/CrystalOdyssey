using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.06f; // VERY snappy
    private Vector3 velocity;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPos = target.position;
        targetPos.z = transform.position.z; // keep camera Z

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref velocity,
            smoothTime
        );
    }

    public void SnapToTarget()
    {
        if (target == null) return;

        Vector3 pos = target.position;
        pos.z = transform.position.z;

        transform.position = pos;
        velocity = Vector3.zero;
    }
}
