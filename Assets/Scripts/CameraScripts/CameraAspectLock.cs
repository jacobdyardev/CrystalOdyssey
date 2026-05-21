using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectLock : MonoBehaviour
{
    private Camera cam;

    // Your design resolution
    private const float targetAspect = 16f / 9f;
    private float initialOrthoSize;

    void Awake()
    {
        cam = GetComponent<Camera>();
        initialOrthoSize = cam.orthographicSize;

        ApplyAspect();
    }

    void Update()
    {
        ApplyAspect(); // WebGL resizes dynamically
    }

    void ApplyAspect()
    {
        float windowAspect = (float)Screen.width / Screen.height;
        float scale = targetAspect / windowAspect;

        if (scale < 1f)
        {
            // Wider screen increase vertical size
            cam.orthographicSize = initialOrthoSize / scale;
        }
        else
        {
            // Taller screen keep original framing
            cam.orthographicSize = initialOrthoSize;
        }
    }
}