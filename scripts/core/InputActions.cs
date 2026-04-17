using Godot;

namespace Delta2DFpsLike;

public static class InputActions
{
    public const string MoveLeft = "move_left";
    public const string MoveRight = "move_right";
    public const string MoveUp = "move_up";
    public const string MoveDown = "move_down";
    public const string Shoot = "shoot";
    public const string Restart = "restart";
    public const string ToggleMap = "toggle_map";

    public static void EnsureConfigured()
    {
        EnsureKeyAction(MoveLeft, Key.A);
        EnsureKeyAction(MoveRight, Key.D);
        EnsureKeyAction(MoveUp, Key.W);
        EnsureKeyAction(MoveDown, Key.S);
        EnsureMouseButtonAction(Shoot, MouseButton.Left);
        EnsureKeyAction(Restart, Key.R);
        EnsureKeyAction(ToggleMap, Key.M);
    }

    private static void EnsureKeyAction(string actionName, Key key)
    {
        if (!InputMap.HasAction(actionName))
        {
            InputMap.AddAction(actionName);
        }

        if (ActionHasKey(actionName, key))
        {
            return;
        }

        InputMap.ActionAddEvent(actionName, new InputEventKey
        {
            PhysicalKeycode = key,
        });
    }

    private static void EnsureMouseButtonAction(string actionName, MouseButton button)
    {
        if (!InputMap.HasAction(actionName))
        {
            InputMap.AddAction(actionName);
        }

        if (ActionHasMouseButton(actionName, button))
        {
            return;
        }

        InputMap.ActionAddEvent(actionName, new InputEventMouseButton
        {
            ButtonIndex = button,
        });
    }

    private static bool ActionHasKey(string actionName, Key key)
    {
        foreach (InputEvent inputEvent in InputMap.ActionGetEvents(actionName))
        {
            if (inputEvent is InputEventKey keyEvent && keyEvent.PhysicalKeycode == key)
            {
                return true;
            }
        }

        return false;
    }

    private static bool ActionHasMouseButton(string actionName, MouseButton button)
    {
        foreach (InputEvent inputEvent in InputMap.ActionGetEvents(actionName))
        {
            if (inputEvent is InputEventMouseButton mouseButtonEvent && mouseButtonEvent.ButtonIndex == button)
            {
                return true;
            }
        }

        return false;
    }
}
