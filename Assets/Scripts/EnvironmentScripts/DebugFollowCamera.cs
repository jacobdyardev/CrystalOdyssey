using UnityEngine;

public class DebugFollowCamera : MonoBehaviour
{
    public Camera cam;

    void LateUpdate()
    {
        Vector3 p = cam.transform.position;
        transform.position = new Vector3(
            p.x,
            p.y,
            transform.position.z
        );
    }
}
