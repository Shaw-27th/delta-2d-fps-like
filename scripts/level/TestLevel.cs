using Godot;

namespace Delta2DFpsLike;

public partial class TestLevel : Node2D
{
    private static readonly Rect2 WorldBounds = new(Vector2.Zero, new Vector2(1600.0f, 1000.0f));

    private Marker2D? _playerSpawn;

    public override void _Ready()
    {
        _playerSpawn = GetNode<Marker2D>("PlayerSpawn");
    }

    public Vector2 GetPlayerSpawnPosition()
    {
        return _playerSpawn?.GlobalPosition ?? Vector2.Zero;
    }

    public void ConfigureCamera(Camera2D? camera)
    {
        if (camera == null)
        {
            return;
        }

        camera.LimitLeft = Mathf.RoundToInt(WorldBounds.Position.X);
        camera.LimitTop = Mathf.RoundToInt(WorldBounds.Position.Y);
        camera.LimitRight = Mathf.RoundToInt(WorldBounds.End.X);
        camera.LimitBottom = Mathf.RoundToInt(WorldBounds.End.Y);
    }
}
