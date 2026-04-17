using Godot;

namespace Delta2DFpsLike;

public partial class Main : Node2D
{
    private LevelRoot? _level;
    private PlayerController? _player;
    private HudController? _hud;

    public override void _Ready()
    {
        InputActions.EnsureConfigured();

        _level = GetNodeOrNull<LevelRoot>("Level");
        _player = GetNodeOrNull<PlayerController>("Player");
        _hud = GetNodeOrNull<HudController>("Hud");

        if (_level == null || _player == null)
        {
            return;
        }

        _player.GlobalPosition = _level.GetPlayerSpawnPosition();
        _level.ConfigureCamera(_player.GetCamera());
        _player.HealthChanged += HandlePlayerHealthChanged;
        _player.Damaged += HandlePlayerDamaged;
        _player.Died += HandlePlayerDied;
        _hud?.ClearStatus();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_player == null || !_player.IsDead)
        {
            return;
        }

        if (!@event.IsActionPressed(InputActions.Restart))
        {
            return;
        }

        GetTree().ReloadCurrentScene();
    }

    private void HandlePlayerHealthChanged(float currentHealth, float maxHealth)
    {
        _hud?.SetHealth(currentHealth, maxHealth);
    }

    private void HandlePlayerDied()
    {
        _hud?.ShowDeathState();
    }

    private void HandlePlayerDamaged(float currentHealth, float maxHealth)
    {
        _hud?.ShowDamageFlash();
    }
}
