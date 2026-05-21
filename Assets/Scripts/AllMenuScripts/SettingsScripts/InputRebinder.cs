using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;

public enum KeybindAction
{
    MoveLeft,
    MoveRight,
    Jump,
    Dash,
    Restart
}

public enum RebindDevice
{
    Keyboard,
    Gamepad
}

public class InputRebinder : MonoBehaviour
{
    public static InputRebinder Instance;

    private InputActionRebindingExtensions.RebindingOperation currentRebind;

    [Header("Rebind UI Popup")]
    public GameObject rebindPanel;
    public TMP_Text rebindLabel;

    private PlayerInputActions input;
    private InputAction actionToRebind;
    private int bindingIndexToRebind;
    private KeybindRebindUI activeUI;

    private const string PREF_KEY = "input_rebinds";

    private string originalOverridePath;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (PlayerController.SharedActions == null)
            PlayerController.SharedActions = new PlayerInputActions();

        input = PlayerController.SharedActions;

        LoadOverrides(input);
        input.Enable();
    }

    private void Start()
    {
        if (rebindPanel != null)
            rebindPanel.SetActive(false);
    }

    public void StartRebind(KeybindAction what, RebindDevice device, KeybindRebindUI ui)
    {
        if (currentRebind != null)
            return;

        activeUI = ui;

        var result = GetActionAndBinding(input, what, device);
        actionToRebind = result.action;
        bindingIndexToRebind = result.index;

        if (actionToRebind == null || bindingIndexToRebind < 0)
            return;

        originalOverridePath = actionToRebind.bindings[bindingIndexToRebind].overridePath;

        ShowRebindPopup(actionToRebind.name);
        actionToRebind.Disable();

        currentRebind = actionToRebind
            .PerformInteractiveRebinding(bindingIndexToRebind)
            .OnMatchWaitForAnother(0.1f)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(op =>
            {
                var control = op.selectedControl;
                op.Dispose();
                currentRebind = null;

                if (control == null || control.path == "<Mouse>/leftButton")
                {
                    RevertBinding();
                    FinishRebind();
                    return;
                }

                string newEffectivePath =
                    actionToRebind.bindings[bindingIndexToRebind].effectivePath;

                if (string.IsNullOrEmpty(newEffectivePath))
                {
                    RevertBinding();
                    FinishRebind();
                    return;
                }

                ClearDuplicates(device, actionToRebind, bindingIndexToRebind, newEffectivePath);

                FinishRebind();
            })
            .OnCancel(op =>
            {
                op.Dispose();
                currentRebind = null;
                RevertBinding();
                FinishRebind();
            });

        if (device == RebindDevice.Keyboard)
        {
            currentRebind
                .WithControlsExcluding("<Gamepad>")
                .WithControlsExcluding("<Mouse>");
        }
        else
        {
            currentRebind
                .WithControlsExcluding("<Keyboard>")
                .WithControlsExcluding("<Mouse>");
        }

        currentRebind.Start();
    }

    private void FinishRebind()
    {
        actionToRebind.Enable();
        SaveOverrides();
        HideRebindPopup();
        RefreshAllKeybindUIs();
        activeUI?.OnRebindFinished();
    }

    private void RevertBinding()
    {
        if (string.IsNullOrEmpty(originalOverridePath))
            actionToRebind.RemoveBindingOverride(bindingIndexToRebind);
        else
            actionToRebind.ApplyBindingOverride(bindingIndexToRebind, originalOverridePath);
    }

    private void ClearDuplicates(
        RebindDevice device,
        InputAction sourceAction,
        int sourceIndex,
        string newEffectivePath
    )
    {
        foreach (var map in input.asset.actionMaps)
        {
            foreach (var action in map.actions)
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (action == sourceAction && i == sourceIndex)
                        continue;

                    var b = action.bindings[i];

                    if (!BindingMatchesDeviceGroup(b, device))
                        continue;

                    if (b.effectivePath == newEffectivePath)
                    {
                        action.ApplyBindingOverride(i, "");
                        Debug.Log($"[Rebind] Cleared duplicate '{newEffectivePath}' from {action.name}");
                    }
                }
            }
        }
    }

    private bool BindingMatchesDeviceGroup(InputBinding b, RebindDevice device)
    {
        string groups = b.groups ?? "";

        if (device == RebindDevice.Keyboard)
            return groups.Contains("Keyboard");

        return groups.Contains("Gamepad");
    }

    private void RefreshAllKeybindUIs()
    {
        var all = UnityEngine.Object.FindObjectsByType<KeybindRebindUI>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
            all[i].RefreshBindingDisplay();
    }

    private void ShowRebindPopup(string actionName)
    {
        if (rebindPanel != null)
        {
            rebindLabel.text = "Press a key or button...";
            rebindPanel.SetActive(true);
        }
    }

    private void HideRebindPopup()
    {
        if (rebindPanel != null)
            rebindPanel.SetActive(false);
    }

    private void SaveOverrides()
    {
        PlayerPrefs.SetString(PREF_KEY, input.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
    }

    public static void LoadOverrides(PlayerInputActions actions)
    {
        if (PlayerPrefs.HasKey(PREF_KEY))
            actions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(PREF_KEY));
    }

    public static (InputAction action, int index)
        GetActionAndBinding(PlayerInputActions actions, KeybindAction what, RebindDevice device)
    {
        var map = actions.Player;

        bool DeviceMatch(InputBinding b) =>
            device == RebindDevice.Keyboard
                ? (b.groups ?? "").Contains("Keyboard")
                : (b.groups ?? "").Contains("Gamepad");

        switch (what)
        {
            case KeybindAction.MoveLeft:
                return (map.Move, FindBindingIndex(
                    map.Move,
                    b => b.isPartOfComposite && b.name == "left" && DeviceMatch(b)));

            case KeybindAction.MoveRight:
                return (map.Move, FindBindingIndex(
                    map.Move,
                    b => b.isPartOfComposite && b.name == "right" && DeviceMatch(b)));

            case KeybindAction.Jump:
                return (map.Jump, FindBindingIndex(
                    map.Jump,
                    b => !b.isComposite && !b.isPartOfComposite && DeviceMatch(b)));

            case KeybindAction.Dash:
                return (map.Dash, FindBindingIndex(
                    map.Dash,
                    b => !b.isComposite && !b.isPartOfComposite && DeviceMatch(b)));
            case KeybindAction.Restart:
                return (map.Restart, FindBindingIndex(
                    map.Restart,
                    b => !b.isComposite && !b.isPartOfComposite && DeviceMatch(b)));
        }

        return (null, -1);
    }

    private static int FindBindingIndex(InputAction action, Func<InputBinding, bool> match)
    {
        for (int i = 0; i < action.bindings.Count; i++)
            if (match(action.bindings[i]))
                return i;

        return -1;
    }
}
