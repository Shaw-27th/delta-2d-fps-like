using Godot;

namespace Delta2DFpsLike;

public partial class LevelRoot : Node2D
{
    [Export]
    private Rect2 _worldBounds = new(Vector2.Zero, new Vector2(1600.0f, 1000.0f));

    private Marker2D? _playerSpawn;

    public override void _Ready()
    {
        _playerSpawn = GetNodeOrNull<Marker2D>("PlayerSpawn");
    }

    public virtual Vector2 GetPlayerSpawnPosition()
    {
        return _playerSpawn?.GlobalPosition ?? Vector2.Zero;
    }

    public virtual void ConfigureCamera(Camera2D? camera)
    {
        if (camera == null)
        {
            return;
        }

        camera.LimitLeft = Mathf.RoundToInt(_worldBounds.Position.X);
        camera.LimitTop = Mathf.RoundToInt(_worldBounds.Position.Y);
        camera.LimitRight = Mathf.RoundToInt(_worldBounds.End.X);
        camera.LimitBottom = Mathf.RoundToInt(_worldBounds.End.Y);
    }
}
