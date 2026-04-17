using Godot;

namespace Delta2DFpsLike;

public partial class Main : Node2D
{
    private TestLevel? _level;
    private PlayerController? _player;

    public override void _Ready()
    {
        InputActions.EnsureConfigured();

        _level = GetNodeOrNull<TestLevel>("Level");
        _player = GetNodeOrNull<PlayerController>("Player");

        if (_level == null || _player == null)
        {
            return;
        }

        _player.GlobalPosition = _level.GetPlayerSpawnPosition();
        _level.ConfigureCamera(_player.GetCamera());
    }
}
