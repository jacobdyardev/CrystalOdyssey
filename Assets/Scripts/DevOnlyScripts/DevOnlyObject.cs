using UnityEngine;

public class DevOnlyObject : MonoBehaviour
{
    private void Awake()
    {
        if (!Debug.isDebugBuild)
        {
            gameObject.SetActive(false);
        }
    }
}