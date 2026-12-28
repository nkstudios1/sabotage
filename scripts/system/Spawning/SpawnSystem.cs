using Godot;

public partial class SpawnSystem : Node
{
    [ExportGroup("References")]
    [Export] public Node SpawnContainer = null!;

    public Node Spawn(
        PackedScene scene,
        Transform3D transform
    )
    {
        if (scene == null)
        {
            GD.PushError("Cannot spawn: PackedScene is null.");
            return null;
        }

        Node instance = scene.Instantiate();

        Node parent = SpawnContainer ?? this;

        parent.AddChild(instance);

        if (instance is Node3D node3D)
        {
            node3D.GlobalTransform = transform;
        }

        return instance;
    }

    public Node SpawnAt(
        PackedScene scene,
        Vector3 position
    )
    {
        return Spawn(
            scene,
            new Transform3D(Basis.Identity, position)
        );
    }

    public Node SpawnAt(
        PackedScene scene,
        Node3D spawnPoint
    )
    {
        if (spawnPoint == null)
        {
            GD.PushError("Cannot spawn: SpawnPoint is null.");
            return null;
        }

        return Spawn(
            scene,
            spawnPoint.GlobalTransform
        );
    }
}