using Godot;

[GlobalClass]
public partial class ProjectileData : Resource
{
    [ExportGroup("General")]
    [Export] public string ProjectileName = "New Projectile";

    [ExportGroup("Movement")]
    [Export] public float Speed = 40.0f;
    [Export] public float Lifetime = 5.0f;
    [Export] public float Gravity = 0.0f;

    [ExportGroup("Damage")]
    [Export] public float Damage = 20.0f;

    [ExportGroup("Collision")]
    [Export] public float CollisionRadius = 0.1f;

    [ExportGroup("Explosion")]
    [Export] public bool ExplodesOnImpact = false;
    [Export] public float ExplosionRadius = 0.0f;
}