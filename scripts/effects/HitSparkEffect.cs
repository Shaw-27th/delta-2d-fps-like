using Godot;

namespace Delta2DFpsLike;

public partial class HitSparkEffect : Node2D
{
    private const float LifetimeSeconds = 0.08f;
    private const float MaxLength = 20.0f;

    private float _elapsed;
    private Vector2 _direction = Vector2.Right;

    public override void _Ready()
    {
        TopLevel = true;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        Modulate = new Color(1.0f, 1.0f, 1.0f, Mathf.Clamp(1.0f - (_elapsed / LifetimeSeconds), 0.0f, 1.0f));

        if (_elapsed >= LifetimeSeconds)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        DrawStreak(_direction, MaxLength, 3.0f, new Color(1.0f, 0.96f, 0.78f));
        DrawStreak(_direction.Rotated(0.32f), MaxLength * 0.7f, 2.0f, new Color(1.0f, 0.82f, 0.44f));
        DrawStreak(_direction.Rotated(-0.4f), MaxLength * 0.55f, 2.0f, new Color(1.0f, 0.76f, 0.32f));
        DrawCircle(Vector2.Zero, 2.0f, new Color(1.0f, 0.98f, 0.88f, 0.95f));
    }

    public void Setup(Vector2 position, Vector2 direction)
    {
        GlobalPosition = position;
        _direction = direction == Vector2.Zero ? Vector2.Right : direction.Normalized();
        Rotation = _direction.Angle();
        QueueRedraw();
    }

    private void DrawStreak(Vector2 direction, float length, float width, Color color)
    {
        DrawLine(Vector2.Zero, direction.Normalized() * length, color, width);
    }
}
