using UnityEngine;

public class UIInputUpdateDriver : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Update()
    {
        UIInputMode.Update();

        UICursorManager.UpdateCursor();
    }
}
