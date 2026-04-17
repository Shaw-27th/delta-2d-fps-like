using Godot;

namespace Delta2DFpsLike;

public partial class EnemyController : CharacterBody2D, IDamageable
{
    private const float MoveSpeed = 150.0f;
    private const float MaxHealth = 30.0f;
    private const float ContactDamage = 20.0f;
    private const float ContactDamageCooldownSeconds = 0.65f;
    private const float ContactDistance = 34.0f;
    private const float KnockbackImpulse = 280.0f;
    private const float KnockbackDecay = 1100.0f;

    [Export]
    private PackedScene? _deathEffectScene;

    private float _health = MaxHealth;
    private PlayerController? _player;
    private Polygon2D? _bodyVisual;
    private float _flashTimer;
    private float _contactDamageCooldownRemaining;
    private Vector2 _knockbackVelocity = Vector2.Zero;

    public override void _Ready()
    {
        _bodyVisual = GetNodeOrNull<Polygon2D>("Body");
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
    }

    public override void _PhysicsProcess(double delta)
    {
        UpdateTargetReference();
        float step = (float)delta;
        _contactDamageCooldownRemaining = Mathf.Max(0.0f, _contactDamageCooldownRemaining - step);
        _knockbackVelocity = _knockbackVelocity.MoveToward(Vector2.Zero, KnockbackDecay * step);

        if (_player == null)
        {
            Velocity = _knockbackVelocity;
            MoveAndSlide();
            return;
        }

        if (_player.IsDead)
        {
            Velocity = _knockbackVelocity;
            MoveAndSlide();
            return;
        }

        Vector2 toPlayer = _player.GlobalPosition - GlobalPosition;
        Vector2 direction = toPlayer.Normalized();
        Velocity = (direction * MoveSpeed) + _knockbackVelocity;

        if (toPlayer.LengthSquared() < 4.0f)
        {
            Velocity = Vector2.Zero;
        }

        MoveAndSlide();

        if (direction != Vector2.Zero)
        {
            Rotation = direction.Angle();
        }

        TryDealContactDamage(toPlayer);
    }

    public override void _Process(double delta)
    {
        if (_bodyVisual == null)
        {
            return;
        }

        _flashTimer = Mathf.Max(0.0f, _flashTimer - (float)delta);
        _bodyVisual.Modulate = _flashTimer > 0.0f
            ? new Color(1.0f, 0.72f, 0.72f)
            : Colors.White;
    }

    public void ApplyDamage(float damage, Node source)
    {
        _health -= damage;
        _flashTimer = 0.11f;
        _knockbackVelocity = ResolveImpactDirection(source) * KnockbackImpulse;

        if (_health <= 0.0f)
        {
            SpawnDeathEffect();
            QueueFree();
        }
    }

    private void UpdateTargetReference()
    {
        if (IsInstanceValid(_player))
        {
            return;
        }

        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
    }

    private void TryDealContactDamage(Vector2 toPlayer)
    {
        if (_player == null || _contactDamageCooldownRemaining > 0.0f)
        {
            return;
        }

        if (toPlayer.Length() > ContactDistance)
        {
            return;
        }

        _player.ApplyDamage(ContactDamage, this);
        _contactDamageCooldownRemaining = ContactDamageCooldownSeconds;
    }

    private Vector2 ResolveImpactDirection(Node source)
    {
        if (source is Node2D sourceNode)
        {
            Vector2 fromSource = (GlobalPosition - sourceNode.GlobalPosition).Normalized();
            if (fromSource != Vector2.Zero)
            {
                return fromSource;
            }
        }

        return Vector2.Right;
    }

    private void SpawnDeathEffect()
    {
        if (_deathEffectScene == null || GetTree().CurrentScene == null)
        {
            return;
        }

        EnemyDeathEffect? effect = _deathEffectScene.InstantiateOrNull<EnemyDeathEffect>();
        if (effect == null)
        {
            return;
        }

        GetTree().CurrentScene.AddChild(effect);
        effect.Setup(GlobalPosition, _knockbackVelocity);
    }
}
