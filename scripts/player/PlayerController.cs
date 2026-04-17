using Godot;

namespace Delta2DFpsLike;

public partial class PlayerController : CharacterBody2D
{
    private const float MoveSpeed = 320.0f;
    private const float Acceleration = 2200.0f;
    private const float Friction = 2600.0f;
    private const float AimLineLength = 72.0f;

    private Camera2D? _camera;
    private Marker2D? _aimMarker;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        _camera = GetNode<Camera2D>("Camera2D");
        _aimMarker = GetNode<Marker2D>("AimMarker");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 inputVector = Input.GetVector(
            InputActions.MoveLeft,
            InputActions.MoveRight,
            InputActions.MoveUp,
            InputActions.MoveDown
        );
        Vector2 targetVelocity = inputVector * MoveSpeed;
        float step = (float)delta;
        float weight = inputVector.Length() > 0.0f ? Acceleration * step : Friction * step;

        Velocity = Velocity.MoveToward(targetVelocity, weight);
        MoveAndSlide();
        UpdateAim();
    }

    public override void _Process(double delta)
    {
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_aimMarker == null)
        {
            return;
        }

        DrawLine(Vector2.Zero, _aimMarker.Position, new Color(0.95f, 0.71f, 0.29f, 0.9f), 3.0f);
    }

    public Camera2D? GetCamera()
    {
        return _camera;
    }

    private void UpdateAim()
    {
        Vector2 lookTarget = GetGlobalMousePosition();
        if (lookTarget.IsEqualApprox(GlobalPosition))
        {
            return;
        }

        LookAt(lookTarget);

        if (_aimMarker != null)
        {
            _aimMarker.Position = Vector2.Right * AimLineLength;
        }
    }
}
