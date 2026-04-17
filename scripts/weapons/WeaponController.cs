using Godot;

namespace Delta2DFpsLike;

public partial class WeaponController : Node2D
{
    private const float FireIntervalSeconds = 0.09f;
    private const float MuzzleFlashDurationSeconds = 0.045f;
    private const float RecoilDistance = 4.0f;
    private const float RecoilRecoverSpeed = 36.0f;

    [Signal]
    public delegate void FiredEventHandler();

    [Export]
    private PackedScene? _bulletScene;

    [Export]
    private NodePath _muzzlePath = "Muzzle";

    private Marker2D? _muzzle;
    private Polygon2D? _muzzleFlash;
    private float _cooldownRemaining;
    private float _muzzleFlashRemaining;
    private bool _isTriggerHeld;
    private Vector2 _aimDirection = Vector2.Right;
    private Vector2 _restPosition;

    public override void _Ready()
    {
        _muzzle = GetNodeOrNull<Marker2D>(_muzzlePath);
        _muzzleFlash = GetNodeOrNull<Polygon2D>("MuzzleFlash");
        _restPosition = Position;
        if (_muzzleFlash != null)
        {
            _muzzleFlash.Visible = false;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float step = (float)delta;
        _cooldownRemaining = Mathf.Max(0.0f, _cooldownRemaining - step);
        _muzzleFlashRemaining = Mathf.Max(0.0f, _muzzleFlashRemaining - step);
        UpdatePresentation(step);

        if (!_isTriggerHeld || _cooldownRemaining > 0.0f)
        {
            return;
        }

        Fire();
    }

    public void SetAimDirection(Vector2 aimDirection)
    {
        if (aimDirection == Vector2.Zero)
        {
            return;
        }

        _aimDirection = aimDirection.Normalized();
    }

    public void SetTriggerHeld(bool isHeld)
    {
        _isTriggerHeld = isHeld;
    }

    private void Fire()
    {
        if (_bulletScene == null || _muzzle == null)
        {
            return;
        }

        Bullet? bullet = _bulletScene.InstantiateOrNull<Bullet>();
        if (bullet == null)
        {
            return;
        }

        GetTree().CurrentScene.AddChild(bullet);
        bullet.Fire(_muzzle.GlobalPosition, _aimDirection, GetParentOrNull<CollisionObject2D>());
        _cooldownRemaining = FireIntervalSeconds;
        _muzzleFlashRemaining = MuzzleFlashDurationSeconds;
        Position = _restPosition + (Vector2.Left * RecoilDistance);
        EmitSignal(SignalName.Fired);
    }

    private void UpdatePresentation(float delta)
    {
        Position = Position.Lerp(_restPosition, RecoilRecoverSpeed * delta);

        if (_muzzleFlash == null)
        {
            return;
        }

        _muzzleFlash.Visible = _muzzleFlashRemaining > 0.0f;
        if (!_muzzleFlash.Visible)
        {
            return;
        }

        float scaleJitter = 1.0f + (float)GD.RandRange(-0.12f, 0.18f);
        _muzzleFlash.Scale = new Vector2(scaleJitter, scaleJitter);
    }
}
