using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class KeybindRebindUI : MonoBehaviour
{
    public KeybindAction action;
    public RebindDevice device;

    public TMP_Text actionNameText;
    public TMP_Text keyText;
    public AudioClip onClickRebindFX;

    private PlayerInputActions input;
    private bool isRebinding;

    private IEnumerator Start()
    {
        while (PlayerController.SharedActions == null)
            yield return null;

        input = PlayerController.SharedActions;

        yield return null;
        RefreshBindingDisplay();
    }

    public void OnClickRebind()
    {
        if (isRebinding)
            return;

        isRebinding = true;

        InputRebinder.Instance.StartRebind(action, device, this);

        if (onClickRebindFX != null)
            SFXPlayer.instance.PlaySFX(onClickRebindFX, 0.5f);
    }

    public void OnRebindFinished()
    {
        isRebinding = false;
        RefreshBindingDisplay();
    }

    public void RefreshBindingDisplay()
    {
        if (input == null)
            input = PlayerController.SharedActions;

        var info = InputRebinder.GetActionAndBinding(input, action, device);

        if (info.action == null || info.index < 0)
        {
            keyText.text = "---";
            return;
        }

        keyText.text = info.action.GetBindingDisplayString(info.index);
    }
}
