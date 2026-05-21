using UnityEngine;

public class CameraLookAhead : MonoBehaviour
{
    public Transform target;
    public float distance = 1.5f;
    public float smoothing = 10f;

    private Vector3 offset;
    private Vector2 lastPos;

    private void Start()
    {
        lastPos = target.position;
    }

    private void LateUpdate()
    {
        Vector2 dir = ((Vector2)target.position - lastPos).normalized;
        lastPos = target.position;

        Vector3 targetOffset = new Vector3(dir.x * distance, 0, 0);

        offset = Vector3.Lerp(offset, targetOffset, smoothing * Time.deltaTime);

        transform.position += offset * Time.deltaTime;
    }

    public void ResetLookAhead()
    {
        if (target == null) return;

        offset = Vector3.zero;
        lastPos = target.position;
    }
}
