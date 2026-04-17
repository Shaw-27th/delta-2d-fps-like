using Godot;

namespace Delta2DFpsLike;

public partial class EnemyDeathEffect : Node2D
{
    private const float LifetimeSeconds = 0.22f;

    private float _elapsed;
    private Vector2 _impactDirection = Vector2.Right;

    public override void _Ready()
    {
        TopLevel = true;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        float progress = Mathf.Clamp(_elapsed / LifetimeSeconds, 0.0f, 1.0f);
        Scale = Vector2.One * (1.0f + (progress * 0.45f));
        Modulate = new Color(1.0f, 1.0f, 1.0f, 1.0f - progress);

        if (_elapsed >= LifetimeSeconds)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        Color shardColor = new(0.95f, 0.46f, 0.42f, 0.95f);
        DrawShard(_impactDirection, 24.0f, 10.0f, shardColor);
        DrawShard(_impactDirection.Rotated(1.6f), 18.0f, 8.0f, shardColor);
        DrawShard(_impactDirection.Rotated(-1.3f), 16.0f, 7.0f, shardColor);
        DrawShard(_impactDirection.Rotated(2.7f), 14.0f, 6.0f, shardColor);
        DrawCircle(Vector2.Zero, 7.0f, new Color(1.0f, 0.86f, 0.8f, 0.7f));
    }

    public void Setup(Vector2 position, Vector2 impactDirection)
    {
        GlobalPosition = position;
        _impactDirection = impactDirection == Vector2.Zero ? Vector2.Right : impactDirection.Normalized();
        QueueRedraw();
    }

    private void DrawShard(Vector2 direction, float distance, float size, Color color)
    {
        Vector2 center = direction.Normalized() * distance;
        Vector2 tangent = direction.Orthogonal().Normalized() * (size * 0.45f);
        Vector2[] polygon =
        [
            center + (direction.Normalized() * size),
            center - tangent,
            center - (direction.Normalized() * (size * 0.6f)),
            center + tangent
        ];
        DrawColoredPolygon(polygon, color);
    }
}
