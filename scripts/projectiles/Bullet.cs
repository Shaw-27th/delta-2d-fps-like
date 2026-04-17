using Godot;

namespace Delta2DFpsLike;

public partial class Bullet : Node2D
{
    private const float Damage = 10.0f;
    private const float Speed = 2200.0f;
    private const float MaxLifetimeSeconds = 0.7f;
    private const float VisualLength = 36.0f;

    [Export]
    private PackedScene? _hitSparkScene;

    private float _elapsed;
    private Vector2 _direction = Vector2.Right;
    private Rid _ignoredRid;
    private bool _hasIgnoredRid;

    public override void _Ready()
    {
        TopLevel = true;
        Rotation = _direction.Angle();
    }

    public override void _PhysicsProcess(double delta)
    {
        float step = (float)delta;
        Vector2 start = GlobalPosition;
        Vector2 end = start + (_direction * Speed * step);

        if (TryHit(start, end, out Vector2 hitPosition, out Node? hitNode))
        {
            GlobalPosition = hitPosition;
            SpawnHitSpark(hitPosition);
            if (hitNode is IDamageable damageable)
            {
                damageable.ApplyDamage(Damage, this);
            }
            QueueFree();
            return;
        }

        GlobalPosition = end;
        _elapsed += step;
        if (_elapsed >= MaxLifetimeSeconds)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        DrawLine(Vector2.Zero, Vector2.Left * VisualLength, new Color(1.0f, 0.93f, 0.78f, 0.95f), 3.5f);
    }

    public void Fire(Vector2 startPosition, Vector2 direction, CollisionObject2D? ignoredBody)
    {
        GlobalPosition = startPosition;
        _direction = direction.Normalized();
        if (_direction == Vector2.Zero)
        {
            _direction = Vector2.Right;
        }

        Rotation = _direction.Angle();

        if (ignoredBody != null)
        {
            _ignoredRid = ignoredBody.GetRid();
            _hasIgnoredRid = true;
        }

        QueueRedraw();
    }

    private bool TryHit(Vector2 start, Vector2 end, out Vector2 hitPosition, out Node? hitNode)
    {
        PhysicsRayQueryParameters2D query = PhysicsRayQueryParameters2D.Create(start, end);
        query.CollideWithAreas = false;
        query.CollideWithBodies = true;

        if (_hasIgnoredRid)
        {
            query.Exclude = new Godot.Collections.Array<Rid> { _ignoredRid };
        }

        var result = GetWorld2D().DirectSpaceState.IntersectRay(query);
        if (result.Count > 0)
        {
            hitPosition = result["position"].AsVector2();
            hitNode = result["collider"].AsGodotObject() as Node;
            return true;
        }

        hitPosition = Vector2.Zero;
        hitNode = null;
        return false;
    }

    private void SpawnHitSpark(Vector2 position)
    {
        if (_hitSparkScene == null || GetTree().CurrentScene == null)
        {
            return;
        }

        HitSparkEffect? effect = _hitSparkScene.InstantiateOrNull<HitSparkEffect>();
        if (effect == null)
        {
            return;
        }

        GetTree().CurrentScene.AddChild(effect);
        effect.Setup(position, _direction);
    }
}
