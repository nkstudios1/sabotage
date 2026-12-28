using Godot;

[GlobalClass]
public partial class HealthData : Resource
{
    [ExportGroup("Health")]
    [Export] public float MaxHealth = 100.0f;

    [ExportGroup("Regeneration")]
    [Export] public bool CanRegenerate = false;
    [Export] public float RegenerationRate = 5.0f;
    [Export] public float RegenerationDelay = 5.0f;
}