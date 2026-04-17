using Godot;

namespace Delta2DFpsLike;

public partial class PlayerController : CharacterBody2D, IDamageable
{
    private const float MoveSpeed = 320.0f;
    private const float Acceleration = 2200.0f;
    private const float Friction = 2600.0f;
    private const float BarrelLength = 30.0f;
    private const float BarrelStart = 10.0f;
    private const float MaxHealth = 100.0f;
    private const float DamageInvulnerabilitySeconds = 0.35f;
    private const float DamageShakeIntensity = 8.0f;

    [Signal]
    public delegate void HealthChangedEventHandler(float currentHealth, float maxHealth);

    [Signal]
    public delegate void DamagedEventHandler(float currentHealth, float maxHealth);

    [Signal]
    public delegate void DiedEventHandler();

    private Camera2D? _camera;
    private Marker2D? _aimMarker;
    private WeaponController? _weapon;
    private Polygon2D? _bodyVisual;
    private float _health = MaxHealth;
    private float _damageInvulnerabilityRemaining;
    private float _cameraShakeTimeRemaining;
    private bool _isDead;

    public bool IsDead => _isDead;

    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        AddToGroup("player");
        _camera = GetNode<Camera2D>("Camera2D");
        _aimMarker = GetNode<Marker2D>("AimMarker");
        _weapon = GetNodeOrNull<WeaponController>("Weapon");
        _bodyVisual = GetNodeOrNull<Polygon2D>("Body");
        EmitSignal(SignalName.HealthChanged, _health, MaxHealth);
    }

    public override void _PhysicsProcess(double delta)
    {
        float step = (float)delta;
        _damageInvulnerabilityRemaining = Mathf.Max(0.0f, _damageInvulnerabilityRemaining - step);

        if (_isDead)
        {
            Velocity = Vector2.Zero;
            MoveAndSlide();
            _weapon?.SetTriggerHeld(false);
            return;
        }

        Vector2 inputVector = Input.GetVector(
            InputActions.MoveLeft,
            InputActions.MoveRight,
            InputActions.MoveUp,
            InputActions.MoveDown
        );
        Vector2 targetVelocity = inputVector * MoveSpeed;
        float weight = inputVector.Length() > 0.0f ? Acceleration * step : Friction * step;

        Velocity = Velocity.MoveToward(targetVelocity, weight);
        MoveAndSlide();
        UpdateAim();
        UpdateFireState();
    }

    public override void _Process(double delta)
    {
        float step = (float)delta;

        if (_bodyVisual != null)
        {
            bool flashing = _damageInvulnerabilityRemaining > 0.0f && !_isDead;
            _bodyVisual.Modulate = flashing ? new Color(1.0f, 0.72f, 0.72f) : Colors.White;
        }

        UpdateCameraShake(step);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_aimMarker == null)
        {
            return;
        }

        Vector2 start = Vector2.Right * BarrelStart;
        DrawLine(start, _aimMarker.Position, new Color(0.95f, 0.71f, 0.29f, 0.9f), 4.0f);
    }

    public Camera2D? GetCamera()
    {
        return _camera;
    }

    public void ApplyDamage(float damage, Node source)
    {
        if (_isDead || _damageInvulnerabilityRemaining > 0.0f)
        {
            return;
        }

        _health = Mathf.Max(0.0f, _health - damage);
        _damageInvulnerabilityRemaining = DamageInvulnerabilitySeconds;
        _cameraShakeTimeRemaining = DamageInvulnerabilitySeconds;
        EmitSignal(SignalName.HealthChanged, _health, MaxHealth);
        EmitSignal(SignalName.Damaged, _health, MaxHealth);

        if (_health > 0.0f)
        {
            return;
        }

        _isDead = true;
        _weapon?.SetTriggerHeld(false);
        EmitSignal(SignalName.Died);
    }

    private void UpdateAim()
    {
        if (_isDead)
        {
            return;
        }

        Vector2 lookTarget = GetGlobalMousePosition();
        if (lookTarget.IsEqualApprox(GlobalPosition))
        {
            return;
        }

        LookAt(lookTarget);

        Vector2 aimDirection = (lookTarget - GlobalPosition).Normalized();
        _weapon?.SetAimDirection(aimDirection);

        if (_aimMarker != null)
        {
            _aimMarker.Position = Vector2.Right * BarrelLength;
        }
    }

    private void UpdateFireState()
    {
        if (_isDead)
        {
            _weapon?.SetTriggerHeld(false);
            return;
        }

        _weapon?.SetTriggerHeld(Input.IsActionPressed(InputActions.Shoot));
    }

    private void UpdateCameraShake(float delta)
    {
        if (_camera == null)
        {
            return;
        }

        _cameraShakeTimeRemaining = Mathf.Max(0.0f, _cameraShakeTimeRemaining - delta);
        if (_cameraShakeTimeRemaining <= 0.0f || _isDead)
        {
            _camera.Offset = _camera.Offset.Lerp(Vector2.Zero, 0.35f);
            return;
        }

        float strength = DamageShakeIntensity * (_cameraShakeTimeRemaining / DamageInvulnerabilitySeconds);
        _camera.Offset = new Vector2(
            (float)GD.RandRange(-strength, strength),
            (float)GD.RandRange(-strength, strength)
        );
    }
}
