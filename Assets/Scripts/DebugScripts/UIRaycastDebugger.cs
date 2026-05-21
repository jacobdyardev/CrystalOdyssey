using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIRaycastDebugger : MonoBehaviour
{
    private PointerEventData _ped;
    private readonly List<RaycastResult> _hits = new();

    private void Awake()
    {
        _ped = new PointerEventData(EventSystem.current);
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        _ped.position = Mouse.current.position.ReadValue();
        _hits.Clear();
        EventSystem.current.RaycastAll(_ped, _hits);

        for (int i = 0; i < Mathf.Min(_hits.Count, 6); i++)
            Debug.Log($"[UI HIT {i}] {_hits[i].gameObject.name}");
    }
}
