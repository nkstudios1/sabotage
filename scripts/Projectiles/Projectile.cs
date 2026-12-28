using Godot;

public partial class Projectile : Area3D
{
    [ExportGroup("Configuration")]
    [Export] public ProjectileData Data = null!;

    private Vector3 _direction;
    private double _remainingLifetime;
    private bool _initialized;

    private ulong _shooterId;

    public override void _Ready()
    {
        if (Data == null)
        {
            GD.PushError("ProjectileData has not been assigned.");
            QueueFree();
            return;
        }

        _remainingLifetime = Data.Lifetime;

        BodyEntered += OnBodyEntered;
        AreaEntered += OnAreaEntered;
    }

    public void Initialize(
        Vector3 direction,
        ulong shooterId
    )
    {
        _direction = direction.Normalized();
        _shooterId = shooterId;
        _initialized = true;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!_initialized)
            return;

        float dt = (float)delta;

        _remainingLifetime -= dt;

        if (_remainingLifetime <= 0)
        {
            QueueFree();
            return;
        }

        if (Data.Gravity > 0)
        {
            _direction.Y -= Data.Gravity * dt;
            _direction = _direction.Normalized();
        }

        GlobalPosition += _direction * Data.Speed * dt;
    }

    private void OnBodyEntered(Node3D body)
    {
        HandleCollision(body);
    }

    private void OnAreaEntered(Area3D area)
    {
        HandleCollision(area);
    }

    private void HandleCollision(Node target)
    {
        if (target.GetInstanceId() == _shooterId)
            return;

        GD.Print($"{Data.ProjectileName} hit {target.Name}");

        // Damage handling will be connected to the shared
        // damage system.

        if (Data.ExplodesOnImpact)
        {
            // Explosion implementation comes later.
            GD.Print("Projectile exploded.");
        }

        QueueFree();
    }
}