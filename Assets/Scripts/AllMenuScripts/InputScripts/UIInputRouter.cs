using UnityEngine;
using UnityEngine.InputSystem;

public class UIInputRouter : MonoBehaviour
{
    public InputActionReference navigate;
    public InputActionReference point;

    void OnEnable()
    {
        navigate.action.performed += UIInputMode.OnNavigate;
        point.action.performed += UIInputMode.OnPoint;
    }

    void OnDisable()
    {
        navigate.action.performed -= UIInputMode.OnNavigate;
        point.action.performed -= UIInputMode.OnPoint;
    }

    void LateUpdate()
    {
        UIInputMode.LateUpdateReset();
    }    
}
