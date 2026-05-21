using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class InputFieldFocusGuard : MonoBehaviour
{
    private TMP_InputField field;

    private void Awake()
    {
        field = GetComponent<TMP_InputField>();

        field.onSelect.AddListener(_ =>
        {
            UIFocusLock.InputFieldFocused = true;
        });

        field.onDeselect.AddListener(_ =>
        {
            UIFocusLock.InputFieldFocused = false;
        });
    }
}
