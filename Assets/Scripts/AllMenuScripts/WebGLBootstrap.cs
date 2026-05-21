using UnityEngine;
using System.Collections;

public class WebGLBootstrap : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

#if UNITY_WEBGL
    IEnumerator Start()
    {
        // wait for browser to settle
        yield return null;
        yield return null;

        Canvas.ForceUpdateCanvases();
    }
#endif
}