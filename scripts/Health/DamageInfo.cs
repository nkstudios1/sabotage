using Godot;

public readonly struct DamageInfo
{
    public float Amount { get; }
    public Node3D Source { get; }
    public Vector3 HitPosition { get; }
    public Vector3 HitDirection { get; }

    public DamageInfo(
        float amount,
        Node3D source = null,
        Vector3 hitPosition = default,
        Vector3 hitDirection = default
    )
    {
        Amount = Mathf.Max(0, amount);
        Source = source;
        HitPosition = hitPosition;
        HitDirection = hitDirection;
    }
}