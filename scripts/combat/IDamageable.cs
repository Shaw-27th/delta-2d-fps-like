using Godot;

namespace Delta2DFpsLike;

public interface IDamageable
{
    void ApplyDamage(float damage, Node source);
}
