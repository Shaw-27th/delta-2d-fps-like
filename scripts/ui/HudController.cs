using Godot;

namespace Delta2DFpsLike;

public partial class HudController : CanvasLayer
{
    private Label? _healthLabel;
    private Label? _statusLabel;
    private ColorRect? _damageOverlay;
    private float _damageOverlayStrength;

    public override void _Ready()
    {
        _healthLabel = GetNode<Label>("MarginContainer/VBoxContainer/HealthLabel");
        _statusLabel = GetNode<Label>("MarginContainer/VBoxContainer/StatusLabel");
        _damageOverlay = GetNode<ColorRect>("DamageOverlay");
    }

    public override void _Process(double delta)
    {
        if (_damageOverlay == null)
        {
            return;
        }

        _damageOverlayStrength = Mathf.Max(0.0f, _damageOverlayStrength - ((float)delta * 2.6f));
        _damageOverlay.Color = new Color(0.84f, 0.12f, 0.12f, 0.22f * _damageOverlayStrength);
    }

    public void SetHealth(float currentHealth, float maxHealth)
    {
        if (_healthLabel == null)
        {
            return;
        }

        float ratio = maxHealth <= 0.0f ? 0.0f : (currentHealth / maxHealth);
        _healthLabel.Text = $"HP {Mathf.CeilToInt(currentHealth)} / {Mathf.CeilToInt(maxHealth)}";
        _healthLabel.Modulate = ratio <= 0.3f
            ? new Color(1.0f, 0.55f, 0.55f)
            : Colors.White;
    }

    public void ShowDamageFlash()
    {
        _damageOverlayStrength = 1.0f;
    }

    public void ShowDeathState()
    {
        if (_statusLabel == null)
        {
            return;
        }

        _statusLabel.Text = "You are down. Press R to restart.";
    }

    public void ClearStatus()
    {
        if (_statusLabel == null)
        {
            return;
        }

        _statusLabel.Text = "Clear the room.";
        _damageOverlayStrength = 0.0f;
    }
}
