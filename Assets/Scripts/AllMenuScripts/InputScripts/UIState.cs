using System;
using System.Collections.Generic;

public static class UIState
{
    private static Stack<Action> closeStack = new();

    // ---------------- ROOT MENU ----------------

    public static void PushRootMenu()
    {
        closeStack.Clear();
        closeStack.Push(null);
    }

    // ---------------- MENUS ----------------

    public static void PushMenu(Action onClose)
    {
        closeStack.Push(onClose);
    }

    public static void PushMenu()
    {
        closeStack.Push(null);
    }

    public static void CloseTopMenu()
    {
        if (closeStack.Count <= 1)
            return;

        closeStack.Pop()?.Invoke();
    }

    public static bool HasMenuOpen()
    {
        return closeStack.Count > 0;
    }

    // ---------------- GAMEPLAY ----------------

    public static void PopMenu()
    {
        closeStack.Clear();
    }

    public static bool MenuOpen => HasMenuOpen();

    // ---------------- LEGACY SUPPORT ----------------

    // Used by older scripts that expect this call
    public static void ResetMenus()
    {
        PopMenu();
    }

    public static bool CanCloseTopMenu()
    {
        return closeStack.Count > 1;
    }
}
