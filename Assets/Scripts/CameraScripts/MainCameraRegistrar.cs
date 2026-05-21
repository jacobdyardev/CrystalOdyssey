using UnityEngine;

public class MainCameraRegistrar : MonoBehaviour
{
    private void Awake()
    {
        CameraRegistry.MainCamera = GetComponent<Camera>();
    }
}